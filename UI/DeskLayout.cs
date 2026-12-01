using Raylib_cs;
using SubspaceProtocols.Core;

namespace SubspaceProtocols.UI;

public readonly record struct DeskRect(int X, int Y, int W, int H)
{
    public int Right => X + W;
    public int Bottom => Y + H;

    public Rectangle ToRaylib() => new(X, Y, W, H);

    public bool Intersects(DeskRect other) =>
        X < other.Right && Right > other.X && Y < other.Bottom && Bottom > other.Y;

    public bool Contains(DeskRect inner) =>
        inner.X >= X && inner.Y >= Y && inner.Right <= Right && inner.Bottom <= Bottom;
}

/// <summary>
/// Single shared Booth 04 layout coordinate struct computed from the active DeskLayoutMode
/// and 3x/2x portrait scale toggle each frame. Eliminates hardcoded upper/lower-right magic numbers.
/// Left region (x = 8..672) and Top HUD bar (y = 0..32) stay 100% identical across all four modes.
/// </summary>
public readonly record struct DeskLayoutRects
{
    public const int ScrollbarW = 16;
    public const int DataSlateW = 184;
    public const int DataSlateH = 216;
    public const int ClearanceHeaderH = 24;

    public DeskLayoutMode Mode { get; init; }
    public bool Use3xPortrait { get; init; }
    public bool IsTransponderSeparatePanel { get; init; }
    public bool IsCompactTransponderPanel { get; init; }
    public bool IsConduitStraightDrop { get; init; }

    // Fixed Top HUD Bar & Left Region (identical across Layouts A / B / C / D)
    public DeskRect TopBar { get; init; }
    public DeskRect DetainLever { get; init; }
    public DeskRect Viewport { get; init; }
    public DeskRect SpsToggle { get; init; }
    public DeskRect SpsMini { get; init; }
    public DeskRect StokerDial { get; init; }
    public DeskRect WarpPrinter { get; init; }
    public DeskRect WarpRefSpot { get; init; }
    public DeskRect LapPocket { get; init; }

    // Dynamic Upper-Center / Upper-Right / Lower-Right / Slate Bus / Wafer Writer Regions
    public DeskRect Viewscreen { get; init; }
    public DeskRect Portrait { get; init; }
    public DeskRect FeedBox { get; init; }
    public DeskRect Transcript { get; init; }
    public DeskRect CommsLog => Transcript;
    public int TranscriptVisibleRows { get; init; }
    public int TranscriptTextMaxPx { get; init; }
    public DeskRect CommsStrip { get; init; }
    public DeskRect NextHailBtn { get; init; }
    public DeskRect ProtocolReviewBtn { get; init; }
    public DeskRect SlateBus { get; init; }
    public DeskRect SlateBusDockedSlate { get; init; }
    public DeskRect WaferWriter { get; init; }
    public DeskRect WaferFeedSlot { get; init; }

    // One-Way Armored Data Conduit Waypoints (Slate Bus -> Wafer Writer)
    public int ConduitStartX { get; init; }
    public int ConduitStartY { get; init; }
    public int ConduitGutterX { get; init; }
    public int ConduitBendY { get; init; }
    public int ConduitEndX { get; init; }
    public int ConduitEndY { get; init; }

    // Lower-Right Hardware (Clearance Upload Dock & Destroy Override)
    public DeskRect ClearanceDock { get; init; }
    public DeskRect ClearanceSlot { get; init; }
    public DeskRect ClearanceBar { get; init; }
    public DeskRect DestroyOverride { get; init; }

    // Free Desk Document Drag Bounds
    public DeskRect FreeDragBounds { get; init; }

    public int FreeDeskRestMinY => FreeDragBounds.Y;
    public int SlateBusDockedX => SlateBusDockedSlate.X;
    public int SlateBusDockedY => SlateBusDockedSlate.Y;
    public int DeskSeamRightX => FreeDragBounds.Right;
    public int DeskSeamVerticalX => ClearanceDock.X - 4;

    public static DeskLayoutRects Compute(DeskLayoutMode mode, bool use3xPortraitInLayoutB = true)
    {
        DeskRect topBar = new(0, 0, Constants.VirtualWidth, 32);
        DeskRect detainLever = new(8, 40, 96, 216);
        DeskRect viewport = new(112, 40, 448, 216);
        DeskRect spsToggle = new(568, 40, 104, 60);
        DeskRect spsMini = new(568, 108, 104, 148);
        DeskRect stokerDial = new(8, 264, 96, 88);
        DeskRect warpPrinter = new(112, 264, 320, 88);
        DeskRect warpRefSpot = new(440, 264, 232, 88);
        DeskRect lapPocket = new(8, 656, 280, 56);

        if (mode == DeskLayoutMode.LayoutC_VerticalSpine)
        {
            DeskRect viewscreenC = new(680, 40, 220, 216);
            DeskRect portraitC = use3xPortraitInLayoutB
                ? new DeskRect(694, 52, 192, 192)
                : new DeskRect(726, 72, 128, 128);
            DeskRect feedBoxC = new(680, 264, 220, 52);
            DeskRect slateBusC = new(680, 324, 220, 44);
            DeskRect dockedSlateC = new(698, 368, DataSlateW, DataSlateH);
            DeskRect waferWriterC = new(680, 624, 220, 88);
            DeskRect waferFeedSlotC = new(692, 624, 196, 16);

            // Right shoulder at x = 894 stays clear of docked Data Slate (698..882) and WaferFeedSlot (692..888)
            const int conduitSpineX = 894;

            DeskRect transcriptC = new(908, 40, 364, 160);
            DeskRect commsStripC = new(908, 208, 364, 36);
            DeskRect protocolReviewC = new(908, 252, 364, 36);
            DeskRect clearanceDockC = new(1052, 360, 220, 272);
            DeskRect clearanceSlotC = new(1070, 384, DataSlateW, DataSlateH);
            DeskRect clearanceBarC = new(1070, 604, DataSlateW, 20);
            DeskRect destroyOverrideC = new(1052, 640, 220, 72);
            DeskRect freeDragBoundsC = new(8, 360, 1036, 352);

            return new DeskLayoutRects
            {
                Mode = mode,
                Use3xPortrait = use3xPortraitInLayoutB,
                IsTransponderSeparatePanel = true,
                IsCompactTransponderPanel = true,
                IsConduitStraightDrop = true,
                TopBar = topBar,
                DetainLever = detainLever,
                Viewport = viewport,
                SpsToggle = spsToggle,
                SpsMini = spsMini,
                StokerDial = stokerDial,
                WarpPrinter = warpPrinter,
                WarpRefSpot = warpRefSpot,
                LapPocket = lapPocket,
                Viewscreen = viewscreenC,
                Portrait = portraitC,
                FeedBox = feedBoxC,
                Transcript = transcriptC,
                TranscriptVisibleRows = 10,
                TranscriptTextMaxPx = 364 - ScrollbarW - 14,
                CommsStrip = commsStripC,
                NextHailBtn = commsStripC,
                ProtocolReviewBtn = protocolReviewC,
                SlateBus = slateBusC,
                SlateBusDockedSlate = dockedSlateC,
                WaferWriter = waferWriterC,
                WaferFeedSlot = waferFeedSlotC,
                ConduitStartX = conduitSpineX,
                ConduitStartY = slateBusC.Bottom,
                ConduitGutterX = conduitSpineX,
                ConduitBendY = 604,
                ConduitEndX = conduitSpineX,
                ConduitEndY = waferWriterC.Y,
                ClearanceDock = clearanceDockC,
                ClearanceSlot = clearanceSlotC,
                ClearanceBar = clearanceBarC,
                DestroyOverride = destroyOverrideC,
                FreeDragBounds = freeDragBoundsC
            };
        }

        // Layouts A (Baseline), B (Bubbles), and D (Split Comms) share the exact verbatim B1 hardware grid
        DeskRect viewscreenB = new(1052, 40, 220, 216);
        DeskRect portraitB = use3xPortraitInLayoutB
            ? new DeskRect(1066, 52, 192, 192)
            : new DeskRect(1098, 72, 128, 128);
        DeskRect feedBoxB = new(1052, 264, 220, 88);
        DeskRect transcriptB = new(680, 40, 364, 172);
        DeskRect commsStripB = new(680, 220, 364, 36);
        DeskRect nextHailB = new(680, 220, 364, 36);
        DeskRect protocolReviewB = new(680, 264, 364, 36);
        DeskRect slateBusB = new(752, 308, 220, 44);
        DeskRect dockedSlateB = new(770, 352, DataSlateW, DataSlateH);
        DeskRect waferWriterB = new(752, 624, 220, 88);
        DeskRect waferFeedSlotB = new(764, 624, 196, 16);

        // Straight vertical drop along right shoulder x = 966 (clear of docked Data Slate x=770..954 & Wipe Feed Slot x=764..960)
        const int conduitStraightX = 966;

        DeskRect clearanceDockB = new(1072, 360, 200, 272);
        DeskRect clearanceSlotB = new(1080, 384, DataSlateW, DataSlateH);
        DeskRect clearanceBarB = new(1080, 604, DataSlateW, 20);
        DeskRect destroyOverrideB = new(1072, 640, 200, 72);
        DeskRect freeDragBoundsB = new(8, 352, 1056, 360);

        return new DeskLayoutRects
        {
            Mode = mode,
            Use3xPortrait = use3xPortraitInLayoutB,
            IsTransponderSeparatePanel = true,
            IsCompactTransponderPanel = false,
            IsConduitStraightDrop = true,
            TopBar = topBar,
            DetainLever = detainLever,
            Viewport = viewport,
            SpsToggle = spsToggle,
            SpsMini = spsMini,
            StokerDial = stokerDial,
            WarpPrinter = warpPrinter,
            WarpRefSpot = warpRefSpot,
            LapPocket = lapPocket,
            Viewscreen = viewscreenB,
            Portrait = portraitB,
            FeedBox = feedBoxB,
            Transcript = transcriptB,
            TranscriptVisibleRows = 11,
            TranscriptTextMaxPx = 364 - ScrollbarW - 14,
            CommsStrip = commsStripB,
            NextHailBtn = nextHailB,
            ProtocolReviewBtn = protocolReviewB,
            SlateBus = slateBusB,
            SlateBusDockedSlate = dockedSlateB,
            WaferWriter = waferWriterB,
            WaferFeedSlot = waferFeedSlotB,
            ConduitStartX = conduitStraightX,
            ConduitStartY = slateBusB.Bottom,
            ConduitGutterX = conduitStraightX,
            ConduitBendY = 604,
            ConduitEndX = conduitStraightX,
            ConduitEndY = waferWriterB.Y,
            ClearanceDock = clearanceDockB,
            ClearanceSlot = clearanceSlotB,
            ClearanceBar = clearanceBarB,
            DestroyOverride = destroyOverrideB,
            FreeDragBounds = freeDragBoundsB
        };
    }

    /// <summary>
    /// Validates zero overlapping hardware hitboxes, exact containment of child bays (Portrait, ClearanceSlot,
    /// WaferFeedSlot, docked Data Slate), and exact 1280x720 virtual canvas bounds.
    /// </summary>
    public void ValidateGeometry()
    {
        DeskRect canvas = new(0, 0, Constants.VirtualWidth, Constants.VirtualHeight);

        List<(string Name, DeskRect Rect)> topLevelModules =
        [
            ("TopBar", TopBar),
            ("DetainLever", DetainLever),
            ("Viewport", Viewport),
            ("SpsToggle", SpsToggle),
            ("SpsMini", SpsMini),
            ("StokerDial", StokerDial),
            ("WarpPrinter", WarpPrinter),
            ("WarpRefSpot", WarpRefSpot),
            ("LapPocket", LapPocket),
            ("Viewscreen", Viewscreen),
            ("Transcript", Transcript),
            ("NextHailBtn", NextHailBtn),
            ("ProtocolReviewBtn", ProtocolReviewBtn),
            ("SlateBus", SlateBus),
            ("WaferWriter", WaferWriter),
            ("ClearanceDock", ClearanceDock),
            ("DestroyOverride", DestroyOverride)
        ];

        if (IsTransponderSeparatePanel)
        {
            topLevelModules.Add(("FeedBox", FeedBox));
        }

        foreach (var (name, rect) in topLevelModules)
        {
            if (!canvas.Contains(rect))
            {
                throw new InvalidOperationException($"Layout {Mode}: module '{name}' {rect} exceeds 1280x720 virtual canvas.");
            }
        }

        for (int i = 0; i < topLevelModules.Count; i++)
        {
            for (int j = i + 1; j < topLevelModules.Count; j++)
            {
                if (topLevelModules[i].Rect.Intersects(topLevelModules[j].Rect))
                {
                    throw new InvalidOperationException(
                        $"Layout {Mode}: hitbox overlap between '{topLevelModules[i].Name}' {topLevelModules[i].Rect} and '{topLevelModules[j].Name}' {topLevelModules[j].Rect}.");
                }
            }
        }

        if (!Viewscreen.Contains(Portrait))
            throw new InvalidOperationException($"Layout {Mode}: Portrait {Portrait} is not inside Viewscreen {Viewscreen}.");

        if (!IsTransponderSeparatePanel)
        {
            if (!Viewscreen.Contains(FeedBox))
                throw new InvalidOperationException($"Layout {Mode}: Classic FeedBox {FeedBox} is not inside Viewscreen {Viewscreen}.");
            if (Portrait.Intersects(FeedBox))
                throw new InvalidOperationException($"Layout {Mode}: Classic Portrait {Portrait} overlaps FeedBox {FeedBox}.");
        }

        if (!ClearanceDock.Contains(ClearanceSlot) || !ClearanceDock.Contains(ClearanceBar) || ClearanceSlot.Intersects(ClearanceBar))
            throw new InvalidOperationException($"Layout {Mode}: ClearanceDock child slots invalid.");

        if (!WaferWriter.Contains(WaferFeedSlot))
            throw new InvalidOperationException($"Layout {Mode}: WaferFeedSlot {WaferFeedSlot} is not inside WaferWriter {WaferWriter}.");

        if (!FreeDragBounds.Contains(SlateBusDockedSlate))
            throw new InvalidOperationException($"Layout {Mode}: Docked Data Slate {SlateBusDockedSlate} is outside FreeDragBounds {FreeDragBounds}.");

        if (SlateBusDockedSlate.Intersects(WaferWriter) || SlateBusDockedSlate.Intersects(ClearanceDock) || SlateBusDockedSlate.Intersects(LapPocket))
            throw new InvalidOperationException($"Layout {Mode}: Docked Data Slate {SlateBusDockedSlate} collides with lower desk hardware.");
    }
}
