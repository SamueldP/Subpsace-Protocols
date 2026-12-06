using Raylib_cs;
using SubspaceProtocols.Core;

namespace SubspaceProtocols.UI;

public sealed record FieldBookletPage(
    string Tag,
    string HeaderTitle,
    string BodyText,
    string ScreenshotAssetKey,
    string ScreenshotPlaceholderLabel);

/// <summary>
/// Draggable, minimizable dark charcoal Pocket Memo Slate ("884-D — MY NOTES") shared
/// across Booth 04 (Desk) and Berth 04 (Quarters). Renders strictly in PixelOperatorMono-Bold
/// on a low-glare monochrome LCD panel and progressively unlocks pages by day and narrative events.
/// </summary>
public sealed class FieldBookletWidget
{
    public const string CoverTitle = "884-D \u2014 MY NOTES";
    public const int ClosedW = 232;
    public const int ClosedH = 44;
    public const int OpenW = 316;
    public const int OpenH = 264;

    public const int ClosedOpenBtnW = 52;
    public const int ClosedOpenBtnH = 24;
    public const int ClosedOpenBtnOffsetX = ClosedW - ClosedOpenBtnW - 8;
    public const int ClosedOpenBtnOffsetY = 10;

    // Dark Pocket Memo Slate Hardware & Low-Glare Monochrome LCD Palette
    private static readonly Color SlateShellBg = Palette.FromHex("#1c222b");
    private static readonly Color SlateShellBevel = Palette.FromHex("#262e3a");
    private static readonly Color SlateShellHighlight = Palette.FromHex("#3a4556");
    private static readonly Color SlateShellBorder = Palette.FromHex("#0c1015");
    private static readonly Color SlateRivet = Palette.FromHex("#4c596b");
    private static readonly Color SlatePipIdle = Palette.FromHex("#2d6b5f");
    private static readonly Color SlatePipAlert = Palette.FromHex("#d97706");

    private static readonly Color LcdScreenBg = Palette.FromHex("#141c19");
    private static readonly Color LcdScreenSubPanel = Palette.FromHex("#101715");
    private static readonly Color LcdRowLine = Palette.FromHex("#1c2723");
    private static readonly Color LcdDivider = Palette.FromHex("#283831");

    private static readonly Color PhosphorText = Palette.FromHex("#d6e2da");
    private static readonly Color PhosphorDim = Palette.FromHex("#7c9186");
    private static readonly Color PhosphorHeader = Palette.FromHex("#eab66a");
    private static readonly Color PhosphorDoneTick = Palette.FromHex("#4ade80");
    private static readonly Color PhosphorDoneFade = Palette.FromHex("#5d7268");
    private static readonly Color PhosphorFailRed = Palette.FromHex("#dc4c46");

    private const int TodoEntriesPerPage = 7;

    public bool IsOpen { get; set; }
    public int PageIndex { get; set; }

    public int CurrentWidth => IsOpen ? OpenW : ClosedW;
    public int CurrentHeight => IsOpen ? OpenH : ClosedH;

    public bool ContainsPoint(int mx, int my, int x, int y) =>
        mx >= x && mx < x + CurrentWidth &&
        my >= y && my < y + CurrentHeight;

    public void SyncWithGameState(GameState state, Core.ConfigFlags config, bool jumpToNewestOnNewUnlock = true)
    {
        if (!state.TerminalHackedUnlocked)
        {
            state.BookletActiveTab = 0;
            state.HasUnreadBookletTodo = false;
        }
        else
        {
            state.BookletActiveTab = Math.Clamp(state.BookletActiveTab, 0, 1);
            ReconcileCovertTodos(state);
        }

        List<FieldBookletPage> pages = GetUnlockedPages(state, config);
        if (pages.Count == 0)
        {
            PageIndex = 0;
            state.ActiveBookletPageIndex = 0;
            return;
        }

        if (jumpToNewestOnNewUnlock && pages.Count > state.SeenBookletPageCount)
        {
            state.SeenBookletPageCount = pages.Count;
            state.ActiveBookletPageIndex = pages.Count - 1;
            if (state.TerminalHackedUnlocked)
            {
                state.BookletActiveTab = 0;
            }
        }
        else if (state.SeenBookletPageCount <= 0)
        {
            state.SeenBookletPageCount = pages.Count;
        }

        PageIndex = Math.Clamp(state.ActiveBookletPageIndex, 0, pages.Count - 1);
        state.ActiveBookletPageIndex = PageIndex;
    }

    private static void ReconcileCovertTodos(GameState state)
    {
        if (!string.IsNullOrWhiteSpace(state.ActiveCovertMissionId))
        {
            bool delivered = state.DeliveredCovertMissionIds.Contains(state.ActiveCovertMissionId, StringComparer.OrdinalIgnoreCase);
            if (!delivered)
            {
                state.UpsertCovertTodo(
                    state.ActiveCovertMissionId,
                    GameState.FormatCovertTodoShorthand(state.ActiveCovertTargetReg, state.ActiveCovertTargetPrefix, isDelivery: true),
                    state.Day);
            }
        }

        foreach (string deliveredId in state.DeliveredCovertMissionIds)
        {
            if (state.CovertTodos.Any(t => t.TaskId.Equals(deliveredId, StringComparison.OrdinalIgnoreCase)))
            {
                state.MarkCovertTodoCompleted(deliveredId);
            }
        }

        foreach (string interceptId in state.ActiveInterceptMissionIds)
        {
            if (interceptId.Equals("day6_mng_intro", StringComparison.OrdinalIgnoreCase))
            {
                (string targetReg, _) = Simulation.ShipGenerator.EnsureDay6IntroTargetAssigned(state);
                state.UpsertCovertTodo(
                    interceptId,
                    GameState.FormatCovertTodoShorthand(targetReg, "MNG-", isDelivery: false),
                    state.Day);
            }
        }

        foreach (string completedId in state.CompletedInterceptMissionIds)
        {
            if (state.CovertTodos.Any(t => t.TaskId.Equals(completedId, StringComparison.OrdinalIgnoreCase)))
            {
                state.MarkCovertTodoCompleted(completedId);
            }
        }
    }

    public static List<FieldBookletPage> GetUnlockedPages(GameState state, Core.ConfigFlags config)
    {
        List<FieldBookletPage> pages =
        [
            new(
                "day1_shift",
                "DAY 01 // TRANSPONDER & CLEARANCE",
                "Compare TRANSPONDER ID under the viewscreen against REG CODE on the Data Slate. If they match, slot Slate into Clearance Dock then Slate Bus. If they conflict, use Protocol Review and Detain.",
                "booklet/day1_shift.png",
                "TRANSPONDER vs REG CODE")
        ];

        if (state.Day > 1 || (state.Day == 1 && state.QuartersPhase == QuartersPhase.Evening))
        {
            pages.Add(new(
                "day1_evening",
                "DAY 01 PM // RENT & RATIONS",
                "Rent (30 Scrip) deducts automatically at shift end. Order rations in SUPPLIES before sleeping\u2014skipping meals leaves you exhausted and makes your hand shake on the hull scanner.",
                "booklet/day1_quarters.png",
                "SUPPLIES -> RATIONS"));
        }

        if (state.Day > 2 || (state.Day == 2 && state.Day2NixaHailCompleted))
        {
            pages.Add(new(
                "day2_sps",
                "DAY 02 // HULL SCANNER SWEEP",
                "1. Toggle HULL SCANNER & sweep hull. 2. Armed mounts auto-order weapons off. 3. If mounts stay hot, lock [!] HOT WPN on SCAN LOG (0.5s), then click it directly to challenge & flag.",
                "booklet/day2_sps.png",
                "SCAN LOG -> 1-CLICK ASK"));
        }

        if (state.Day > config.DayUnlockWarpScanner ||
            (state.Day == config.DayUnlockWarpScanner && state.Day4PreShiftHailCompleted))
        {
            pages.Add(new(
                "day4_warp",
                "DAY 04 // WARP CHECKER & STRIKES",
                "Warp Printer scan -> tear off strip -> align over Glowing Warp Checker (< REF: SYSTEM >). Red bleed or restricted Ashen Rift requires Detain. /3 Security Strikes system active.",
                "booklet/day4_warp.png",
                "< REF: SYSTEM > ALIGN"));
        }

        if (state.TerminalHackedUnlocked)
        {
            (string targetReg, _) = Simulation.ShipGenerator.EnsureDay6IntroTargetAssigned(state);
            pages.Add(new(
                "day6_crypto",
                "DAY 06 // BLANK SLATE & CRYPTO",
                $"TARGET RIG: {targetReg}\nSlot Blank Slate into Slate Bus before protocols hit -> capture packet -> swap Primary Slate back -> transmit in CRYPTOGRAPHY tonight and scrub logs.",
                "booklet/day6_crypto.png",
                "CRYPTOGRAPHY TAB"));
        }

        if (state.Day > config.DayUnlockManualPart1 ||
            (state.Day == config.DayUnlockManualPart1 && state.Day8NixaHailCompleted))
        {
            pages.Add(new(
                "day8_manual",
                "DAY 08 // BRENGOP MANUAL",
                "Open Brengop Reference Manual -> check EXP: CYC against Station Cycle -> click prefix in SHIP REGISTRAR -> verify organization and species in SPECIES REGISTRAR.",
                "booklet/day8_manual.png",
                "SHIP & SPECIES REG"));
        }

        if (state.Day >= config.DayUnlockManualHulls)
        {
            pages.Add(new(
                "day10_hulls",
                "DAY 10 // HULL SILHOUETTES",
                "Open HULLS tab -> verify viewport hull silhouette matches declared ship class and prefix.",
                "booklet/day10_hulls.png",
                "HULLS SILHOUETTE"));
        }

        if (state.Day >= config.DayUnlockWaferCargo)
        {
            pages.Add(new(
                "day12_cargo",
                "DAY 12 // WAFERS & CARGO",
                "Wafer Writer prints Cargo Manifests. Check CARGO tab for banned items. Lock Violet [!] CRG PWR on SCAN LOG and click it directly to challenge hold power or request wafers.",
                "booklet/day12_cargo.png",
                "WAFER & VIOLET CARGO"));
        }

        if (state.Day > config.DayUnlockStoker ||
            (state.Day == config.DayUnlockStoker && state.Day15ForemanHailCompleted))
        {
            pages.Add(new(
                "day15_stoker",
                "DAY 15 // STELLAR STOKER",
                "Press [ANCHOR] to check MEASURED tons against Data Slate MASS. Flag undeclared mass in Protocol Review and Detain. Keep the dial out of the red band to avoid brownouts.",
                "booklet/day15_stoker.png",
                "[ANCHOR] & STRAIN DIAL"));
        }

        if (state.Day >= config.DayUnlockFaceBribes)
        {
            pages.Add(new(
                "day18_face_bribes",
                "DAY 18 // FACE, CAM & BRIBES",
                "Match Viewscreen face to Slate holo. If cam is static: sweep Bridge/Comms with Scanner. Dead link earns [VISUAL WAIVER]; steady cyan locks [!] CAM SPF -> click to demand feed.",
                "booklet/day18_face_bribes.png",
                "FACE MATCH & SCAN COMMS"));
        }

        if (state.Day >= config.DayUnlockBioQuarantine)
        {
            pages.Add(new(
                "day21_bio_quarantine",
                "DAY 21 // BIO-QUARANTINE",
                "Outbreak ships print a green Bio-Clearance wafer. Sweep holds to lock [!] BIO HIT on SCAN LOG, then click it to challenge. Check MED seals. Ashen Spores/Silt Worms = forged.",
                "booklet/day21_bio_quarantine.png",
                "BIO-SCAN & BIO WAFER"));
        }

        if (state.Day >= config.DayUnlockHostilityDestroy)
        {
            pages.Add(new(
                "day22_hostility_destroy",
                "DAY 22 // DESTROY OVERRIDE",
                "Hostile captains may refuse detention and arm weapons on a breach countdown. Click [LIFT GUARD] on the Destroy Override bay, then fire [DESTROY] before timeout. Unlawful fire = +2 Strikes.",
                "booklet/day22_hostility_destroy.png",
                "GUARD LATCH -> DESTROY"));
        }

        if (state.Day >= config.DayUnlockTransitPass)
        {
            pages.Add(new(
                "day24_transit_pass",
                "DAY 24 // BRENGOP TRANSIT PASS",
                "Every vessel (zero faction exemptions) now prints a 3rd Transit Pass Wafer. Check Reg, EXP Cycle, BMC-TRN-9 seal, and VG3-CORE corridor stamp. Wipe used wafers in the top slot.",
                "booklet/day24_transit_pass.png",
                "3-WAFER FAN & SEAL"));
        }

        if (state.Day >= config.DayUnlockClimax)
        {
            pages.Add(new(
                "day26_climax",
                "DAY 26 // PACT CLIMAX WATCH",
                "Late-campaign vessels stack faults across Warp, Cargo, Stoker Mass, Face, Bio, and Transit Pass with heightened refusal risk. Stay alert through Day 28 to seal your outcome.",
                "booklet/day26_climax.png",
                "CLIMAX MULTI-SYSTEM"));
        }

        return pages;
    }

    public static string? GetUnlockTagForDay(int day, Core.ConfigFlags config)
    {
        if (day == 1) return "day1_shift";
        if (day == 2) return "day2_sps";
        if (day == config.DayUnlockWarpScanner) return "day4_warp";
        if (day == config.DayUnlockManualPart1) return "day8_manual";
        if (day == config.DayUnlockManualHulls) return "day10_hulls";
        if (day == config.DayUnlockWaferCargo) return "day12_cargo";
        if (day == config.DayUnlockStoker) return "day15_stoker";
        if (day == config.DayUnlockFaceBribes) return "day18_face_bribes";
        if (day == config.DayUnlockBioQuarantine) return "day21_bio_quarantine";
        if (day == config.DayUnlockHostilityDestroy) return "day22_hostility_destroy";
        if (day == config.DayUnlockTransitPass) return "day24_transit_pass";
        if (day == config.DayUnlockClimax) return "day26_climax";
        return null;
    }

    public bool SelectPageByTag(string tag, GameState state, Core.ConfigFlags config)
    {
        List<FieldBookletPage> pages = GetUnlockedPages(state, config);
        state.SeenBookletPageCount = Math.Max(state.SeenBookletPageCount, pages.Count);
        for (int i = 0; i < pages.Count; i++)
        {
            if (pages[i].Tag.Equals(tag, StringComparison.OrdinalIgnoreCase))
            {
                PageIndex = i;
                state.ActiveBookletPageIndex = i;
                state.BookletActiveTab = 0;
                return true;
            }
        }
        return false;
    }

    public FieldBookletPage CurrentPage(GameState state, Core.ConfigFlags config)
    {
        List<FieldBookletPage> pages = GetUnlockedPages(state, config);
        int idx = Math.Clamp(PageIndex, 0, Math.Max(0, pages.Count - 1));
        return pages[idx];
    }

    /// <summary>
    /// Handles internal button clicks (minimize [-], tab switches [NOTES]/[TO-DO], page nav &lt; / &gt;, or minimized cover open).
    /// Returns true if an internal control consumed the click; returns false so drags can start on the booklet body.
    /// </summary>
    public bool HandleInternalClick(VirtualMouseState mouse, int x, int y, GameState state, Core.ConfigFlags config)
    {
        List<FieldBookletPage> pages = GetUnlockedPages(state, config);
        SyncWithGameState(state, config, jumpToNewestOnNewUnlock: true);

        if (!IsOpen)
        {
            if (mouse.IsHit(x + ClosedOpenBtnOffsetX, y + ClosedOpenBtnOffsetY, ClosedOpenBtnW, ClosedOpenBtnH))
            {
                IsOpen = true;
                if (pages.Count > 0 && state.SeenBookletPageCount <= pages.Count)
                {
                    state.SeenBookletPageCount = pages.Count;
                }
                PageIndex = Math.Clamp(state.ActiveBookletPageIndex, 0, Math.Max(0, pages.Count - 1));
                state.ActiveBookletPageIndex = PageIndex;
                if (state.TerminalHackedUnlocked && state.BookletActiveTab == 1)
                {
                    state.HasUnreadBookletTodo = false;
                }
                AudioHooks.Play("terminal_key_tab");
                return true;
            }
            return false;
        }

        // Minimize [-] button in top-right corner of header (26px wide for zero bracket clipping)
        if (mouse.IsHit(x + OpenW - 32, y + 4, 26, 16))
        {
            IsOpen = false;
            AudioHooks.Play("terminal_key_click");
            return true;
        }

        // Covert [NOTES] / [TO-DO] tab strip in header (strictly hidden on Days 1-5 before TerminalHackedUnlocked)
        if (state.TerminalHackedUnlocked)
        {
            if (mouse.IsHit(x + 152, y + 4, 54, 16))
            {
                state.BookletActiveTab = 0;
                AudioHooks.Play("terminal_key_tab");
                return true;
            }

            if (mouse.IsHit(x + 208, y + 4, 58, 16))
            {
                state.BookletActiveTab = 1;
                state.HasUnreadBookletTodo = false;
                AudioHooks.Play("terminal_key_tab");
                return true;
            }
        }

        bool viewingTodo = state.TerminalHackedUnlocked && state.BookletActiveTab == 1;
        if (viewingTodo)
        {
            int todoPageCount = Math.Max(1, (state.CovertTodos.Count + TodoEntriesPerPage - 1) / TodoEntriesPerPage);
            state.BookletTodoPageIndex = Math.Clamp(state.BookletTodoPageIndex, 0, todoPageCount - 1);

            if (mouse.IsHit(x + 14, y + 26, 24, 16))
            {
                if (todoPageCount > 1)
                {
                    state.BookletTodoPageIndex = (state.BookletTodoPageIndex - 1 + todoPageCount) % todoPageCount;
                    AudioHooks.Play("terminal_key_tab");
                }
                return true;
            }

            if (mouse.IsHit(x + OpenW - 38, y + 26, 24, 16))
            {
                if (todoPageCount > 1)
                {
                    state.BookletTodoPageIndex = (state.BookletTodoPageIndex + 1) % todoPageCount;
                    AudioHooks.Play("terminal_key_tab");
                }
                return true;
            }

            return false;
        }

        // Prev / Next page buttons in top page strip (y + 26 .. y + 42)
        if (mouse.IsHit(x + 14, y + 26, 24, 16))
        {
            if (pages.Count > 1)
            {
                PageIndex = (PageIndex - 1 + pages.Count) % pages.Count;
                state.ActiveBookletPageIndex = PageIndex;
                AudioHooks.Play("terminal_key_tab");
            }
            return true;
        }

        if (mouse.IsHit(x + OpenW - 38, y + 26, 24, 16))
        {
            if (pages.Count > 1)
            {
                PageIndex = (PageIndex + 1) % pages.Count;
                state.ActiveBookletPageIndex = PageIndex;
                AudioHooks.Play("terminal_key_tab");
            }
            return true;
        }

        return false;
    }

    public void Draw(VirtualMouseState mouse, int x, int y, GameState state, Core.ConfigFlags config, bool isTopmost)
    {
        List<FieldBookletPage> pages = GetUnlockedPages(state, config);
        SyncWithGameState(state, config, jumpToNewestOnNewUnlock: true);

        if (!IsOpen)
        {
            DrawMinimizedCover(mouse, x, y, pages.Count, state, isTopmost);
            return;
        }

        bool viewingTodo = state.TerminalHackedUnlocked && state.BookletActiveTab == 1;
        FieldBookletPage page = pages[PageIndex];

        // Drop shadow + matte dark charcoal pocket memo slate casing
        Raylib.DrawRectangle(x + 3, y + 3, OpenW, OpenH, new Color(4, 6, 9, 190));
        Raylib.DrawRectangle(x, y, OpenW, OpenH, SlateShellBg);
        Raylib.DrawRectangle(x + 2, y + 2, OpenW - 4, OpenH - 4, SlateShellBevel);
        Raylib.DrawLine(x + 1, y + 1, x + OpenW - 2, y + 1, SlateShellHighlight);
        Raylib.DrawLine(x + 1, y + 1, x + 1, y + OpenH - 2, SlateShellHighlight);
        Raylib.DrawRectangleLines(x, y, OpenW, OpenH, isTopmost ? Palette.CrtAmberPrimary : SlateShellBorder);

        // 4 recessed corner screws/rivets
        DrawCornerRivet(x + 4, y + 4);
        DrawCornerRivet(x + OpenW - 8, y + 4);
        DrawCornerRivet(x + 4, y + OpenH - 8);
        DrawCornerRivet(x + OpenW - 8, y + OpenH - 8);

        // Dim hardware status pip in top-left bezel
        Color pipCol = state.TerminalHackedUnlocked && state.HasUnreadBookletTodo ? SlatePipAlert : SlatePipIdle;
        Raylib.DrawRectangle(x + 12, y + 9, 5, 5, pipCol);
        Raylib.DrawRectangleLines(x + 12, y + 9, 5, 5, SlateShellBorder);

        // Header bar ("884-D — MY NOTES" + optional [NOTES]/[TO-DO] tabs + [-] minimize button)
        UiText.DrawMemoSlate(CoverTitle, x + 21, y + 7, PhosphorText);

        if (state.TerminalHackedUnlocked)
        {
            bool notesActive = !viewingTodo;
            bool notesHov = mouse.IsHit(x + 152, y + 4, 54, 16);
            Raylib.DrawRectangle(x + 152, y + 4, 54, 16, notesActive ? LcdScreenBg : (notesHov ? SlateShellHighlight : SlateShellBg));
            Raylib.DrawRectangleLines(x + 152, y + 4, 54, 16, notesActive ? PhosphorHeader : LcdDivider);
            UiText.Draw("NOTES", x + 159, y + 7, 10, notesActive ? PhosphorHeader : (notesHov ? PhosphorText : PhosphorDim), denseRow: true);

            bool todoActive = viewingTodo;
            bool todoHov = mouse.IsHit(x + 208, y + 4, 58, 16);
            Raylib.DrawRectangle(x + 208, y + 4, 58, 16, todoActive ? LcdScreenBg : (todoHov ? SlateShellHighlight : SlateShellBg));
            Raylib.DrawRectangleLines(x + 208, y + 4, 58, 16, todoActive ? PhosphorFailRed : LcdDivider);
            UiText.Draw("TO-DO", x + 214, y + 7, 10, todoActive ? PhosphorFailRed : (todoHov ? PhosphorText : PhosphorDim), denseRow: true);

            if (state.HasUnreadBookletTodo && !todoActive)
            {
                Raylib.DrawRectangle(x + 258, y + 6, 4, 4, PhosphorFailRed);
            }
        }

        int minBtnX = x + OpenW - 32;
        bool minHov = mouse.IsHit(minBtnX, y + 4, 26, 16);
        Raylib.DrawRectangle(minBtnX, y + 4, 26, 16, minHov ? SlateShellHighlight : SlateShellBg);
        Raylib.DrawRectangleLines(minBtnX, y + 4, 26, 16, minHov ? PhosphorHeader : LcdDivider);
        int minTw = UiText.MeasureWidth("[-]", 10, denseRow: true);
        UiText.Draw("[-]", minBtnX + (26 - minTw) / 2, y + 7, 10, minHov ? PhosphorHeader : PhosphorText, denseRow: true);

        // Recessed Low-Glare Monochrome LCD Screen Bezel (x+8..x+OpenW-8, y+23..y+OpenH-8)
        int lcdX = x + 8;
        int lcdY = y + 23;
        int lcdW = OpenW - 16;
        int lcdH = OpenH - 31;
        Raylib.DrawRectangle(lcdX, lcdY, lcdW, lcdH, LcdScreenBg);
        Raylib.DrawRectangleLines(lcdX, lcdY, lcdW, lcdH, SlateShellBorder);
        Raylib.DrawRectangleLines(lcdX + 1, lcdY + 1, lcdW - 2, lcdH - 2, LcdDivider);

        if (viewingTodo)
        {
            DrawTodoTabBody(mouse, x, y, lcdX, lcdY, lcdW, lcdH, state);
            return;
        }

        // Page navigation strip (< PAGE X/Y >) inside top of LCD
        bool prevHov = mouse.IsHit(x + 14, y + 26, 24, 16);
        bool nextHov = mouse.IsHit(x + OpenW - 38, y + 26, 24, 16);
        Raylib.DrawRectangle(x + 14, y + 26, 24, 16, prevHov ? LcdDivider : LcdScreenSubPanel);
        Raylib.DrawRectangleLines(x + 14, y + 26, 24, 16, prevHov ? PhosphorHeader : LcdDivider);
        UiText.Draw("<", x + 23, y + 29, 10, prevHov ? PhosphorHeader : PhosphorText, denseRow: true);

        Raylib.DrawRectangle(x + OpenW - 38, y + 26, 24, 16, nextHov ? LcdDivider : LcdScreenSubPanel);
        Raylib.DrawRectangleLines(x + OpenW - 38, y + 26, 24, 16, nextHov ? PhosphorHeader : LcdDivider);
        UiText.Draw(">", x + OpenW - 29, y + 29, 10, nextHov ? PhosphorHeader : PhosphorText, denseRow: true);

        string pageCountLabel = $"PAGE {PageIndex + 1}/{pages.Count}";
        int pW = UiText.MeasureMemoSlateWidth(pageCountLabel);
        UiText.DrawMemoSlate(pageCountLabel, x + (OpenW - pW) / 2, y + 29, PhosphorHeader);
        Raylib.DrawLine(lcdX + 4, y + 45, lcdX + lcdW - 5, y + 45, LcdDivider);

        // Subtle low-glare horizontal LCD scanlines inside reading zone
        for (int ly = y + 60; ly <= y + 186; ly += 12)
        {
            Raylib.DrawLine(lcdX + 4, ly, lcdX + lcdW - 5, ly, LcdRowLine);
        }

        int contentX = lcdX + 6;
        int contentMaxW = lcdW - 12;

        UiText.DrawMemoSlate(UiText.TruncateMemoSlateToWidth(page.HeaderTitle, contentMaxW), contentX, y + 49, PhosphorHeader);
        List<string> lines = UiText.WrapMemoSlate(page.BodyText, contentMaxW, maxLines: 10);
        int textY = y + 63;
        for (int i = 0; i < lines.Count; i++)
        {
            Color lineColor = lines[i].StartsWith("TARGET RIG:", StringComparison.OrdinalIgnoreCase) ? PhosphorHeader : PhosphorText;
            UiText.DrawMemoSlate(lines[i], contentX, textY + i * 12, lineColor);
        }

        // Native reference diagram sub-panel inside the memo slate (clean 1px divider, zero clashing jump, zero CRT REF //)
        int boxX = lcdX + 6;
        int boxY = y + OpenH - 68;
        int boxW = lcdW - 12;
        const int boxH = 54;

        Raylib.DrawLine(lcdX + 4, boxY - 4, lcdX + lcdW - 5, boxY - 4, LcdDivider);
        Raylib.DrawRectangle(boxX, boxY, boxW, boxH, LcdScreenSubPanel);
        if (AssetManager.TryGetTexture(page.ScreenshotAssetKey, out Texture2D diagramTex))
        {
            Raylib.DrawTexturePro(
                diagramTex,
                new Rectangle(0, 0, diagramTex.Width, diagramTex.Height),
                new Rectangle(boxX + 1, boxY + 1, boxW - 2, boxH - 2),
                System.Numerics.Vector2.Zero,
                0f,
                new Color(210, 224, 214, 255));
        }
        else
        {
            // Minimal monochrome schematic corner ticks inside LCD sub-panel
            Raylib.DrawLine(boxX + 4, boxY + 4, boxX + 10, boxY + 4, LcdDivider);
            Raylib.DrawLine(boxX + 4, boxY + 4, boxX + 4, boxY + 10, LcdDivider);
            Raylib.DrawLine(boxX + boxW - 11, boxY + 4, boxX + boxW - 5, boxY + 4, LcdDivider);
            Raylib.DrawLine(boxX + boxW - 5, boxY + 4, boxX + boxW - 5, boxY + 10, LcdDivider);
            Raylib.DrawLine(boxX + 4, boxY + boxH - 5, boxX + 10, boxY + boxH - 5, LcdDivider);
            Raylib.DrawLine(boxX + 4, boxY + boxH - 11, boxX + 4, boxY + boxH - 5, LcdDivider);
            Raylib.DrawLine(boxX + boxW - 11, boxY + boxH - 5, boxX + boxW - 5, boxY + boxH - 5, LcdDivider);
            Raylib.DrawLine(boxX + boxW - 5, boxY + boxH - 11, boxX + boxW - 5, boxY + boxH - 5, LcdDivider);
        }

        Raylib.DrawRectangleLines(boxX, boxY, boxW, boxH, LcdDivider);
        string caption = UiText.TruncateMemoSlateToWidth(page.ScreenshotPlaceholderLabel, boxW - 12);
        int capW = UiText.MeasureMemoSlateWidth(caption);
        UiText.DrawMemoSlate(caption, boxX + Math.Max(6, (boxW - capW) / 2), boxY + (boxH - 10) / 2, PhosphorDim);
    }

    private static void DrawTodoTabBody(
        VirtualMouseState mouse,
        int x,
        int y,
        int lcdX,
        int lcdY,
        int lcdW,
        int lcdH,
        GameState state)
    {
        int todoCount = state.CovertTodos.Count;
        int todoPageCount = Math.Max(1, (todoCount + TodoEntriesPerPage - 1) / TodoEntriesPerPage);
        state.BookletTodoPageIndex = Math.Clamp(state.BookletTodoPageIndex, 0, todoPageCount - 1);

        bool prevHov = mouse.IsHit(x + 14, y + 26, 24, 16);
        bool nextHov = mouse.IsHit(x + OpenW - 38, y + 26, 24, 16);
        Raylib.DrawRectangle(x + 14, y + 26, 24, 16, prevHov ? LcdDivider : LcdScreenSubPanel);
        Raylib.DrawRectangleLines(x + 14, y + 26, 24, 16, prevHov ? PhosphorHeader : LcdDivider);
        UiText.Draw("<", x + 23, y + 29, 10, prevHov ? PhosphorHeader : PhosphorText, denseRow: true);

        Raylib.DrawRectangle(x + OpenW - 38, y + 26, 24, 16, nextHov ? LcdDivider : LcdScreenSubPanel);
        Raylib.DrawRectangleLines(x + OpenW - 38, y + 26, 24, 16, nextHov ? PhosphorHeader : LcdDivider);
        UiText.Draw(">", x + OpenW - 29, y + 29, 10, nextHov ? PhosphorHeader : PhosphorText, denseRow: true);

        string listLabel = $"TO-DO {state.BookletTodoPageIndex + 1}/{todoPageCount}";
        int lW = UiText.MeasureMemoSlateWidth(listLabel);
        UiText.DrawMemoSlate(listLabel, x + (OpenW - lW) / 2, y + 29, PhosphorFailRed);
        Raylib.DrawLine(lcdX + 4, y + 45, lcdX + lcdW - 5, y + 45, LcdDivider);

        for (int ly = y + 66; ly <= lcdY + lcdH - 10; ly += 24)
        {
            Raylib.DrawLine(lcdX + 4, ly, lcdX + lcdW - 5, ly, LcdRowLine);
        }

        int contentMaxW = lcdW - 14;
        UiText.DrawMemoSlate(UiText.TruncateMemoSlateToWidth("OFF-THE-BOOKS // CLERK SLIPS", contentMaxW), lcdX + 8, y + 49, PhosphorHeader);

        if (todoCount == 0)
        {
            UiText.DrawMemoSlate("no active slips yet", lcdX + 8, y + 70, PhosphorDim);
            return;
        }

        int start = state.BookletTodoPageIndex * TodoEntriesPerPage;
        int end = Math.Min(todoCount, start + TodoEntriesPerPage);
        int textX = x + 36;
        int maxEntryW = lcdX + lcdW - textX - 8;

        for (int i = start; i < end; i++)
        {
            int row = i - start;
            int rowY = y + 68 + row * 24;
            CovertTodoEntry entry = state.CovertTodos[i];
            string entryText = UiText.TruncateMemoSlateToWidth(entry.ShorthandText, maxEntryW);
            int entryW = Math.Max(16, UiText.MeasureMemoSlateWidth(entryText));

            if (entry.Status == CovertTodoStatus.Completed)
            {
                Raylib.DrawLine(x + 18, rowY + 6, x + 21, rowY + 9, PhosphorDoneTick);
                Raylib.DrawLine(x + 21, rowY + 9, x + 27, rowY + 2, PhosphorDoneTick);
                Raylib.DrawLine(x + 18, rowY + 7, x + 21, rowY + 10, PhosphorDoneTick);
                Raylib.DrawLine(x + 21, rowY + 10, x + 27, rowY + 3, PhosphorDoneTick);

                UiText.DrawMemoSlate(entryText, textX, rowY, PhosphorDoneFade);
                Raylib.DrawLine(textX - 2, rowY + 6, textX + entryW + 2, rowY + 6, PhosphorDoneFade);
            }
            else if (entry.Status == CovertTodoStatus.Failed)
            {
                Raylib.DrawLine(x + 18, rowY + 2, x + 26, rowY + 10, PhosphorFailRed);
                Raylib.DrawLine(x + 26, rowY + 2, x + 18, rowY + 10, PhosphorFailRed);
                Raylib.DrawLine(x + 19, rowY + 2, x + 27, rowY + 10, PhosphorFailRed);

                UiText.DrawMemoSlate(entryText, textX, rowY, PhosphorFailRed);
                Raylib.DrawLine(textX - 2, rowY + 4, textX + entryW + 2, rowY + 7, PhosphorFailRed);
                Raylib.DrawLine(textX - 2, rowY + 8, textX + entryW + 2, rowY + 4, PhosphorFailRed);
            }
            else
            {
                Raylib.DrawRectangle(x + 20, rowY + 5, 4, 4, PhosphorText);
                UiText.DrawMemoSlate(entryText, textX, rowY, PhosphorText);
            }
        }
    }

    private static void DrawMinimizedCover(VirtualMouseState mouse, int x, int y, int unlockedCount, GameState state, bool isTopmost)
    {
        bool hov = mouse.IsHit(x, y, ClosedW, ClosedH);
        Raylib.DrawRectangle(x + 2, y + 2, ClosedW, ClosedH, new Color(4, 6, 9, 185));
        Raylib.DrawRectangle(x, y, ClosedW, ClosedH, hov ? SlateShellBevel : SlateShellBg);
        Raylib.DrawLine(x + 1, y + 1, x + ClosedW - 2, y + 1, SlateShellHighlight);
        Raylib.DrawLine(x + 1, y + 1, x + 1, y + ClosedH - 2, SlateShellHighlight);

        Color border = isTopmost || hov ? Palette.CrtAmberPrimary : SlateShellBorder;
        Raylib.DrawRectangleLines(x, y, ClosedW, ClosedH, border);

        // Corner rivets + status pip
        DrawCornerRivet(x + 3, y + 3);
        DrawCornerRivet(x + 3, y + ClosedH - 7);
        Color pipCol = state.TerminalHackedUnlocked && state.HasUnreadBookletTodo ? SlatePipAlert : SlatePipIdle;
        Raylib.DrawRectangle(x + 10, y + 19, 4, 6, pipCol);

        // Recessed mini LCD strip on left
        int miniLcdW = ClosedOpenBtnOffsetX - 20;
        Raylib.DrawRectangle(x + 17, y + 5, miniLcdW, ClosedH - 10, LcdScreenBg);
        Raylib.DrawRectangleLines(x + 17, y + 5, miniLcdW, ClosedH - 10, LcdDivider);

        UiText.DrawMemoSlate(UiText.TruncateMemoSlateToWidth(CoverTitle, miniLcdW - 8), x + 21, y + 9, PhosphorText);
        string sub = state.TerminalHackedUnlocked && state.HasUnreadBookletTodo
            ? $"NOTES ({unlockedCount} PG) * TO-DO"
            : $"NOTES ({unlockedCount} PG)";
        UiText.DrawMemoSlate(
            UiText.TruncateMemoSlateToWidth(sub, miniLcdW - 8),
            x + 21,
            y + 24,
            state.TerminalHackedUnlocked && state.HasUnreadBookletTodo ? PhosphorHeader : PhosphorDim);

        // Widened, generously padded OPEN button (52x24, 8px from right edge -> zero clipping!)
        int btnX = x + ClosedOpenBtnOffsetX;
        int btnY = y + ClosedOpenBtnOffsetY;
        bool btnHov = mouse.IsHit(btnX, btnY, ClosedOpenBtnW, ClosedOpenBtnH);
        Raylib.DrawRectangle(btnX, btnY, ClosedOpenBtnW, ClosedOpenBtnH, btnHov ? LcdDivider : SlateShellBevel);
        Raylib.DrawRectangleLines(btnX, btnY, ClosedOpenBtnW, ClosedOpenBtnH, btnHov ? PhosphorHeader : SlateShellHighlight);
        int openW = UiText.MeasureWidth("OPEN", 10, denseRow: true);
        UiText.Draw("OPEN", btnX + Math.Max(4, (ClosedOpenBtnW - openW) / 2), btnY + 7, 10, btnHov ? PhosphorHeader : PhosphorText, denseRow: true);
    }

    private static void DrawCornerRivet(int x, int y)
    {
        Raylib.DrawRectangle(x, y, 4, 4, SlateRivet);
        Raylib.DrawRectangleLines(x, y, 4, 4, SlateShellBorder);
    }
}
