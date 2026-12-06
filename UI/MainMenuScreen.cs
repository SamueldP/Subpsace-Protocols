using Raylib_cs;
using SubspaceProtocols.Core;

namespace SubspaceProtocols.UI;

/// <summary>
/// 1280x720 Main Menu featuring 3 persistent Save Slots (%APPDATA%/SubspaceProtocols/save_slot_1..3.json)
/// with START NEW (always Day 1), LOAD, and DELETE controls, plus direct gallery/quarters routing.
/// Left half (x = 40..720) holds the menu UI cleanly over deep space; right half showcases Void Gate 3
/// over the Brown Dwarf with lightweight pixel-grid procedural animations.
/// </summary>
public sealed class MainMenuScreen : IScreen
{
    // =========================================================================
    // TUNING & ANCHOR CONSTANTS (1280x720 Virtual Canvas)
    // =========================================================================
    public static readonly bool DEBUG_SHOW_ANCHORS = false;
    public const int VirtualPixelSize = 2;

    // Brown Dwarf Star Rim Arc (bottom-right quadrant)
    private const float StarRimCenterX = 1260f;
    private const float StarRimCenterY = 956f;
    private const float StarRimRadius = 541f;
    private const float SiphonSpawnAngleMinRad = -2.62f;
    private const float SiphonSpawnAngleMaxRad = -2.02f;
    private const float CoronaAngleMinRad = -2.72f;
    private const float CoronaAngleMaxRad = -1.54f;

    // Solar Siphon Collector Target (station underside petals)
    private const float SiphonTargetX = 928f;
    private const float SiphonTargetY = 290f;
    private const float SiphonTargetSpreadX = 42f;
    private const int SiphonWispCount = 20;

    // Upper Gravity Torus Pulse
    private const float GravityTorusCenterX = 913f;
    private const float GravityTorusCenterY = 158f;
    private const float GravityTorusRadiusX = 38f;
    private const float GravityTorusRadiusY = 13f;
    private const float GravityTorusTiltRad = -0.13f;
    private const float GravityTorusCycleSeconds = 5.0f;
    private const int GravityTorusNodeCount = 28;

    // Tilted Orbiting Dust Halo around station midsection
    private const float DustHaloCenterX = 920f;
    private const float DustHaloCenterY = 212f;
    private const float DustHaloRadiusX = 182f;
    private const float DustHaloRadiusY = 44f;
    private const float DustHaloTiltRad = -0.133f;
    private const int DustHaloSpeckCount = 16;

    // Corona Shimmer & Pylon Nav-Lights
    private const int CoronaEmberCount = 28;
    private const float PylonBeaconOnSeconds = 0.25f;
    private static readonly (int X, int Y, float OffSeconds, float PhaseOffset, bool IsAmber)[] PylonBeacons =
    [
        (882, 116, 2.65f, 0.20f, false),
        (931, 108, 3.35f, 1.45f, true),
        (969, 112, 3.95f, 2.55f, false)
    ];

    // Pixel-art palette hex constants
    private const string HexSiphonAmber = "#ffb84d";
    private const string HexSiphonBurntOrange = "#d96b27";
    private const string HexSiphonDeepRed = "#8a281d";
    private const string HexTorusDimRust = "#7a301e";
    private const string HexTorusWarmAmber = "#f59e38";
    private const string HexDustNear = "#d6a468";
    private const string HexDustFar = "#5a4332";
    private const string HexCoronaCrimson = "#a82e24";
    private const string HexCoronaEmber = "#ea7b31";
    private const string HexBeaconRed = "#dc2626";
    private const string HexBeaconAmber = "#fbbf24";

    private static readonly Color ColSiphonAmber = Palette.FromHex(HexSiphonAmber);
    private static readonly Color ColSiphonBurntOrange = Palette.FromHex(HexSiphonBurntOrange);
    private static readonly Color ColSiphonDeepRed = Palette.FromHex(HexSiphonDeepRed);
    private static readonly Color ColTorusDimRust = Palette.FromHex(HexTorusDimRust);
    private static readonly Color ColTorusWarmAmber = Palette.FromHex(HexTorusWarmAmber);
    private static readonly Color ColDustNear = Palette.FromHex(HexDustNear);
    private static readonly Color ColDustFar = Palette.FromHex(HexDustFar);
    private static readonly Color ColCoronaCrimson = Palette.FromHex(HexCoronaCrimson);
    private static readonly Color ColCoronaEmber = Palette.FromHex(HexCoronaEmber);
    private static readonly Color ColBeaconRed = Palette.FromHex(HexBeaconRed);
    private static readonly Color ColBeaconAmber = Palette.FromHex(HexBeaconAmber);

    // Menu Layout (strictly left half so Void Gate 3 & Brown Dwarf remain unobstructed)
    private const int ContentX = 40;
    private const int ContentW = 680;
    private const int SlotStartY = 240;
    private const int SlotStepY = 60;
    private const int SlotH = 48;

    private struct SiphonWisp
    {
        public float Progress;
        public float Speed;
        public float StartAngle;
        public float TargetOffsetX;
        public float WobbleFreq;
        public float WobbleAmp;
        public float Phase;
    }

    private struct DustSpeck
    {
        public float Angle;
        public float AngularSpeed;
        public float RadialOffset;
        public int Size;
    }

    private struct CoronaEmber
    {
        public float Angle;
        public float RadialOffset;
        public float Freq;
        public float Phase;
    }

    private readonly ScreenManager _screenManager;
    private readonly GameState _gameState;
    private readonly Core.ConfigFlags _config;
    private readonly DevDebugState? _devDebug;
    private readonly SiphonWisp[] _siphonWisps = new SiphonWisp[SiphonWispCount];
    private readonly DustSpeck[] _dustSpecks = new DustSpeck[DustHaloSpeckCount];
    private readonly CoronaEmber[] _coronaEmbers = new CoronaEmber[CoronaEmberCount];

    private SaveSlotSummary[] _slotSummaries = [];
    private float _animTime;
    private uint _rngState = 0x56473304u;

    public MainMenuScreen(ScreenManager screenManager, GameState gameState, Core.ConfigFlags config, DevDebugState? devDebug = null)
    {
        _screenManager = screenManager;
        _gameState = gameState;
        _config = config;
        _devDebug = devDebug;
        InitializeProceduralEffects();
    }

    public void OnEnter()
    {
        RefreshSlots();
    }

    public void OnExit() { }

    private void RefreshSlots()
    {
        _slotSummaries = GameState.GetAllSlotSummaries();
    }

    private float NextUnit()
    {
        _rngState ^= _rngState << 13;
        _rngState ^= _rngState >> 17;
        _rngState ^= _rngState << 5;
        return (_rngState & 0x00FFFFFFu) / (float)0x00FFFFFFu;
    }

    private void InitializeProceduralEffects()
    {
        for (int i = 0; i < _siphonWisps.Length; i++)
        {
            _siphonWisps[i] = new SiphonWisp
            {
                Progress = i / (float)_siphonWisps.Length,
                Speed = 0.14f + NextUnit() * 0.11f,
                StartAngle = SiphonSpawnAngleMinRad + NextUnit() * (SiphonSpawnAngleMaxRad - SiphonSpawnAngleMinRad),
                TargetOffsetX = (NextUnit() - 0.5f) * 2f * SiphonTargetSpreadX,
                WobbleFreq = 2.2f + NextUnit() * 2.4f,
                WobbleAmp = 4.0f + NextUnit() * 8.0f,
                Phase = NextUnit() * MathF.Tau
            };
        }

        for (int i = 0; i < _dustSpecks.Length; i++)
        {
            _dustSpecks[i] = new DustSpeck
            {
                Angle = (i / (float)_dustSpecks.Length) * MathF.Tau + (NextUnit() - 0.5f) * 0.25f,
                AngularSpeed = 0.085f + NextUnit() * 0.045f,
                RadialOffset = (NextUnit() - 0.5f) * 14f,
                Size = (i % 5 == 0) ? VirtualPixelSize : 1
            };
        }

        for (int i = 0; i < _coronaEmbers.Length; i++)
        {
            _coronaEmbers[i] = new CoronaEmber
            {
                Angle = CoronaAngleMinRad + NextUnit() * (CoronaAngleMaxRad - CoronaAngleMinRad),
                RadialOffset = (NextUnit() - 0.5f) * 10f,
                Freq = 1.6f + NextUnit() * 2.8f,
                Phase = NextUnit() * MathF.Tau
            };
        }
    }

    public void Update(float deltaTime, VirtualMouseState mouse)
    {
        float dt = Math.Clamp(deltaTime, 0f, 0.1f);
        _animTime += dt;

        for (int i = 0; i < _siphonWisps.Length; i++)
        {
            ref SiphonWisp w = ref _siphonWisps[i];
            w.Progress += w.Speed * dt;
            if (w.Progress >= 1f)
            {
                w.Progress -= 1f;
                w.StartAngle = SiphonSpawnAngleMinRad + NextUnit() * (SiphonSpawnAngleMaxRad - SiphonSpawnAngleMinRad);
                w.TargetOffsetX = (NextUnit() - 0.5f) * 2f * SiphonTargetSpreadX;
                w.Speed = 0.14f + NextUnit() * 0.11f;
                w.Phase = NextUnit() * MathF.Tau;
            }
        }

        for (int i = 0; i < _dustSpecks.Length; i++)
        {
            _dustSpecks[i].Angle = (_dustSpecks[i].Angle + _dustSpecks[i].AngularSpeed * dt) % MathF.Tau;
        }

        if (!mouse.LeftPressed)
            return;

        for (int i = 0; i < _slotSummaries.Length; i++)
        {
            SaveSlotSummary slot = _slotSummaries[i];
            int rowY = SlotStartY + i * SlotStepY;

            if (!slot.Exists)
            {
                if (mouse.IsHit(ContentX + 428, rowY + 10, 236, 28))
                {
                    AudioHooks.Play("terminal_key_confirm");
                    _gameState.SuppressDiskPersistence = false;
                    _gameState.ResetForNewSave(slot.SlotNumber);
                    RefreshSlots();
                    _screenManager.SwitchTo(_devDebug?.SkipIntroSequence == true ? ScreenId.Quarters : ScreenId.Intro);
                    return;
                }
            }
            else
            {
                if (mouse.IsHit(ContentX + 428, rowY + 10, 128, 28))
                {
                    AudioHooks.Play("terminal_key_confirm");
                    _gameState.SuppressDiskPersistence = false;
                    if (_gameState.LoadSlotIntoCurrent(slot.SlotNumber))
                    {
                        _screenManager.SwitchTo(ScreenId.Quarters);
                    }
                    return;
                }

                if (mouse.IsHit(ContentX + 564, rowY + 10, 100, 28))
                {
                    AudioHooks.Play("citation_buzz");
                    GameState.DeleteSlot(slot.SlotNumber);
                    RefreshSlots();
                    return;
                }
            }
        }

        // Bottom Utility Buttons (y=444)
        if (mouse.IsHit(ContentX, 444, 330, 32))
        {
            AudioHooks.Play("terminal_key_confirm");
            _gameState.StartSandboxedBerthPreview();
            _screenManager.SwitchTo(ScreenId.Quarters);
        }
        else if (mouse.IsHit(ContentX + 350, 444, 330, 32))
        {
            AudioHooks.Play("terminal_key_confirm");
            _screenManager.SwitchTo(ScreenId.ArtTest);
        }
    }

    public void DrawVirtual(VirtualMouseState mouse)
    {
        // Static crisp point-filtered 16:9 wallpaper (zero bob/pan/blur)
        AssetManager.DrawImageOrPlaceholder(
            "ui/main_menu_banner.png",
            0, 0, Constants.VirtualWidth, Constants.VirtualHeight,
            Palette.DeepSpaceVoid,
            Palette.WeatheredGunmetalEdge,
            string.Empty);

        // Lightweight pixel-grid procedural animations over the station & Brown Dwarf (right half)
        DrawCoronaShimmer();
        DrawSolarSiphonWisps();
        DrawOrbitingDustHalo();
        DrawGravityTorusPulse();
        DrawStaggeredPylonNavLights();

        if (DEBUG_SHOW_ANCHORS)
        {
            DrawAnchorDebugGuides();
        }

        // Left-Half Title Header Panel (x = 40..720) with crisp 2x (128x128) app_icon Station Logo Emblem
        const int titleX = ContentX;
        const int titleY = 38;
        const int titleW = ContentW;
        const int titleH = 148;
        Raylib.DrawRectangle(titleX, titleY, titleW, titleH, Palette.WeatheredGunmetalMid);
        Raylib.DrawRectangleLines(titleX, titleY, titleW, titleH, Palette.OxidizedBronzeWorn);
        Raylib.DrawRectangleLines(titleX + 4, titleY + 4, titleW - 8, titleH - 8, Palette.OutlineVoid);

        int textPaneX = titleX + 12;
        int textPaneW = titleW - 24;

        if (AssetManager.TryGetAppLogoTexture(out Texture2D logoTex))
        {
            const int logoSize = 128;
            int logoX = titleX + 12;
            int logoY = titleY + (titleH - logoSize) / 2;
            Raylib.DrawRectangle(logoX - 2, logoY - 2, logoSize + 4, logoSize + 4, Palette.OutlineVoid);
            Raylib.DrawTexturePro(
                logoTex,
                new Rectangle(0, 0, logoTex.Width, logoTex.Height),
                new Rectangle(logoX, logoY, logoSize, logoSize),
                System.Numerics.Vector2.Zero,
                0f,
                Color.White);
            Raylib.DrawRectangleLines(logoX - 1, logoY - 1, logoSize + 2, logoSize + 2, Palette.CrtAmberDimmed);
            Raylib.DrawRectangleLines(logoX - 2, logoY - 2, logoSize + 4, logoSize + 4, Palette.OxidizedBronzeWorn);

            textPaneX = logoX + logoSize + 14;
            textPaneW = (titleX + titleW - 10) - textPaneX;
        }

        string titleStr = UiText.TruncateToWidth("SUBSPACE PROTOCOLS", 20, textPaneW - 8);
        int titleTw = UiText.MeasureWidth(titleStr, 20);
        UiText.Draw(titleStr, textPaneX + Math.Max(4, (textPaneW - titleTw) / 2), titleY + 28, 20, Palette.CrtAmberPrimary);

        string sub1 = UiText.TruncateToWidth("VOID GATE 3 (VG-3) // BOOTH 04 CUSTOMS & DOCKING TERMINAL", 10, textPaneW - 8, denseRow: true);
        int sub1W = UiText.MeasureWidth(sub1, 10, denseRow: true);
        UiText.Draw(sub1, textPaneX + Math.Max(4, (textPaneW - sub1W) / 2), titleY + 70, 10, Palette.CrtAmberDimmed, denseRow: true);

        string sub2 = UiText.TruncateToWidth("LEGACY FTC CONSORTIUM OS v4.08 -- BULWARK PACT OVERRIDE", 10, textPaneW - 8, denseRow: true);
        int sub2W = UiText.MeasureWidth(sub2, 10, denseRow: true);
        UiText.Draw(sub2, textPaneX + Math.Max(4, (textPaneW - sub2W) / 2), titleY + 96, 10, Palette.ClearanceTeal, denseRow: true);

        // Save Slot Panel Header
        UiText.Draw(
            "PORT OFFICER ASSIGNMENT PROFILES (3 SAVE SLOTS -- NEW SAVE STARTS ON DAY 01)",
            ContentX, 214, 10, Palette.CrtAmberPrimary);

        for (int i = 0; i < _slotSummaries.Length; i++)
        {
            SaveSlotSummary slot = _slotSummaries[i];
            int rowY = SlotStartY + i * SlotStepY;

            Raylib.DrawRectangle(ContentX, rowY, ContentW, SlotH, Palette.OutlineVoid);
            Raylib.DrawRectangleLines(ContentX, rowY, ContentW, SlotH,
                slot.Exists ? Palette.CrtAmberDimmed : Palette.WeatheredGunmetalEdge);

            UiText.Draw($"SAVE SLOT {slot.SlotNumber:D2}", ContentX + 16, rowY + 9, 10, Palette.CrtAmberPrimary);

            if (!slot.Exists)
            {
                UiText.Draw("STATUS: [ EMPTY ]", ContentX + 16, rowY + 27, 10, Palette.WeatheredGunmetalEdge);
                DrawMenuButton(mouse, ContentX + 428, rowY + 10, 236, 28, "START NEW SAVE (DAY 01)", Palette.ClearanceTeal);
            }
            else
            {
                string phaseTag = slot.QuartersPhase == QuartersPhase.Morning ? "AM" : "PM";
                string strikesPart = (slot.SecurityStrikesActive || slot.Day >= _config.DayUnlockWarpScanner)
                    ? $"  |  STRIKES: {slot.SecurityStrikes}/{_config.MaxStrikesBeforeAudit}"
                    : string.Empty;
                string summary = $"DAY {slot.Day:D2} ({phaseTag})  |  {slot.PactScrip} SC{strikesPart}";
                UiText.Draw(summary, ContentX + 16, rowY + 27, 10, Palette.ClearanceTeal);

                DrawMenuButton(mouse, ContentX + 428, rowY + 10, 128, 28, "LOAD SAVE", Palette.CrtAmberPrimary);
                DrawMenuButton(mouse, ContentX + 564, rowY + 10, 100, 28, "DELETE", Palette.AlertCrimson);
            }
        }

        // Secondary Dev/Preview Tools
        DrawMenuButton(mouse, ContentX, 444, 330, 32, "OFFICER QUARTERS (BERTH PREVIEW)", Palette.CrtAmberDimmed);
        DrawMenuButton(mouse, ContentX + 350, 444, 330, 32, "PROCEDURAL ART & PALETTE GALLERY", Palette.CrtAmberDimmed);

        // Footer bar (pure ASCII)
        Raylib.DrawRectangle(0, Constants.VirtualHeight - 28, Constants.VirtualWidth, 28, Palette.OutlineVoid);
        Raylib.DrawLine(0, Constants.VirtualHeight - 28, Constants.VirtualWidth, Constants.VirtualHeight - 28, Palette.WeatheredGunmetalEdge);
        UiText.Draw(
            $"ACTIVE SLOT: {_gameState.ActiveSaveSlot:D2}  |  DAY {_gameState.Day:D2}  |  1280x720 NATIVE  |  F1 / `: DEV DEBUG & DAY JUMP  |  F11 / ALT+ENTER: FULLSCREEN",
            20, Constants.VirtualHeight - 19, 10, Palette.CrtAmberDimmed);
    }

    // =========================================================================
    // LIGHTWEIGHT PIXEL-GRID PROCEDURAL ANIMATIONS
    // =========================================================================
    private static int SnapToPixelGrid(float value) =>
        (int)MathF.Floor(value / VirtualPixelSize) * VirtualPixelSize;

    private static (float X, float Y) SampleTiltedEllipse(
        float cx,
        float cy,
        float rx,
        float ry,
        float tiltRad,
        float angleRad)
    {
        float lx = MathF.Cos(angleRad) * rx;
        float ly = MathF.Sin(angleRad) * ry;
        float ct = MathF.Cos(tiltRad);
        float st = MathF.Sin(tiltRad);
        return (cx + lx * ct - ly * st, cy + lx * st + ly * ct);
    }

    private void DrawCoronaShimmer()
    {
        for (int i = 0; i < _coronaEmbers.Length; i++)
        {
            CoronaEmber e = _coronaEmbers[i];
            float flicker = MathF.Sin(_animTime * e.Freq + e.Phase);
            if (flicker < 0.05f)
                continue;

            float r = StarRimRadius + e.RadialOffset;
            float px = StarRimCenterX + MathF.Cos(e.Angle) * r;
            float py = StarRimCenterY + MathF.Sin(e.Angle) * r;
            int sx = SnapToPixelGrid(px);
            int sy = SnapToPixelGrid(py);
            if (sx < 730 || sx >= Constants.VirtualWidth - 2 || sy < 396 || sy >= Constants.VirtualHeight - 30)
                continue;

            Color col = flicker > 0.65f ? ColCoronaEmber : ColCoronaCrimson;
            Raylib.DrawRectangle(sx, sy, VirtualPixelSize, VirtualPixelSize, col);
        }
    }

    private void DrawSolarSiphonWisps()
    {
        for (int i = 0; i < _siphonWisps.Length; i++)
        {
            SiphonWisp w = _siphonWisps[i];
            float p = w.Progress;

            // Ordered-dither fade-out as motes enter the station underside collector
            if (p > 0.86f && ((i + (int)(_animTime * 8f)) % 2 == 0))
                continue;

            float startX = StarRimCenterX + MathF.Cos(w.StartAngle) * (StarRimRadius - 4f);
            float startY = StarRimCenterY + MathF.Sin(w.StartAngle) * (StarRimRadius - 4f);
            float endX = SiphonTargetX + w.TargetOffsetX * (1.0f - p * 0.45f);
            float endY = SiphonTargetY;

            // Gentle curved path + sinusoidal plasma drift
            float arcPull = MathF.Sin(p * MathF.PI) * 14f;
            float wobble = MathF.Sin(_animTime * w.WobbleFreq + w.Phase + p * 4.5f) * w.WobbleAmp * (1.0f - p * 0.6f);
            float curX = startX + (endX - startX) * p + wobble + arcPull;
            float curY = startY + (endY - startY) * (p * (0.88f + 0.12f * p));

            int sx = SnapToPixelGrid(curX);
            int sy = SnapToPixelGrid(curY);
            if (sx < 730 || sx >= Constants.VirtualWidth - 2 || sy < 276 || sy >= Constants.VirtualHeight - 30)
                continue;

            Color moteCol = p < 0.34f
                ? ColSiphonDeepRed
                : (p < 0.72f ? ColSiphonBurntOrange : ColSiphonAmber);
            Raylib.DrawRectangle(sx, sy, VirtualPixelSize, VirtualPixelSize, moteCol);
        }
    }

    private void DrawOrbitingDustHalo()
    {
        for (int i = 0; i < _dustSpecks.Length; i++)
        {
            DustSpeck d = _dustSpecks[i];
            var (px, py) = SampleTiltedEllipse(
                DustHaloCenterX,
                DustHaloCenterY,
                DustHaloRadiusX + d.RadialOffset,
                DustHaloRadiusY + d.RadialOffset * 0.25f,
                DustHaloTiltRad,
                d.Angle);

            int sx = SnapToPixelGrid(px);
            int sy = SnapToPixelGrid(py);
            bool farSide = MathF.Sin(d.Angle) < 0f;

            // Hide far-side specks when passing behind the solid central hull body
            if (farSide && sx >= 836 && sx <= 994 && sy >= 146 && sy <= 224)
                continue;

            Color col = farSide ? ColDustFar : ColDustNear;
            int size = farSide ? 1 : d.Size;
            Raylib.DrawRectangle(sx, sy, size, size, col);
        }
    }

    private void DrawGravityTorusPulse()
    {
        float cycle = 0.5f - 0.5f * MathF.Cos((_animTime / GravityTorusCycleSeconds) * MathF.Tau);
        // Discrete 4-step quantized pulse matching retro pixel art
        int step = (int)MathF.Floor(cycle * 4f);
        if (step <= 0)
            return;

        Color pulseCol = step >= 3 ? ColTorusWarmAmber : ColTorusDimRust;
        byte alpha = (byte)(step * 38);
        Color drawCol = new(pulseCol.R, pulseCol.G, pulseCol.B, alpha);

        for (int i = 0; i < GravityTorusNodeCount; i++)
        {
            // Checkerboard dither skip on lower intensity steps
            if (step == 1 && (i % 2 == 1))
                continue;

            float angle = (i / (float)GravityTorusNodeCount) * MathF.Tau;
            var (px, py) = SampleTiltedEllipse(
                GravityTorusCenterX,
                GravityTorusCenterY,
                GravityTorusRadiusX,
                GravityTorusRadiusY,
                GravityTorusTiltRad,
                angle);
            int sx = SnapToPixelGrid(px);
            int sy = SnapToPixelGrid(py);
            Raylib.DrawRectangle(sx, sy, VirtualPixelSize, VirtualPixelSize, drawCol);
        }
    }

    private void DrawStaggeredPylonNavLights()
    {
        for (int i = 0; i < PylonBeacons.Length; i++)
        {
            var (bx, by, offSec, phase, isAmber) = PylonBeacons[i];
            float period = PylonBeaconOnSeconds + offSec;
            float t = (_animTime + phase) % period;
            if (t > PylonBeaconOnSeconds)
                continue;

            int sx = SnapToPixelGrid(bx);
            int sy = SnapToPixelGrid(by);
            Raylib.DrawRectangle(sx, sy, VirtualPixelSize, VirtualPixelSize, isAmber ? ColBeaconAmber : ColBeaconRed);
        }
    }

    private static void DrawAnchorDebugGuides()
    {
        // Star rim siphon & corona arc
        for (int i = 0; i < 48; i++)
        {
            float a = CoronaAngleMinRad + (i / 47f) * (CoronaAngleMaxRad - CoronaAngleMinRad);
            int x = (int)(StarRimCenterX + MathF.Cos(a) * StarRimRadius);
            int y = (int)(StarRimCenterY + MathF.Sin(a) * StarRimRadius);
            Raylib.DrawPixel(x, y, Color.Lime);
        }

        // Siphon target crosshair
        Raylib.DrawLine((int)(SiphonTargetX - 10), (int)SiphonTargetY, (int)(SiphonTargetX + 10), (int)SiphonTargetY, Color.Yellow);
        Raylib.DrawLine((int)SiphonTargetX, (int)(SiphonTargetY - 10), (int)SiphonTargetX, (int)(SiphonTargetY + 10), Color.Yellow);

        // Gravity torus ellipse
        for (int i = 0; i < 36; i++)
        {
            var (x, y) = SampleTiltedEllipse(GravityTorusCenterX, GravityTorusCenterY, GravityTorusRadiusX, GravityTorusRadiusY, GravityTorusTiltRad, i * MathF.Tau / 36f);
            Raylib.DrawPixel((int)x, (int)y, Color.SkyBlue);
        }

        // Dust halo ellipse
        for (int i = 0; i < 72; i++)
        {
            var (x, y) = SampleTiltedEllipse(DustHaloCenterX, DustHaloCenterY, DustHaloRadiusX, DustHaloRadiusY, DustHaloTiltRad, i * MathF.Tau / 72f);
            Raylib.DrawPixel((int)x, (int)y, Color.Magenta);
        }

        // Pylon beacon crosshairs
        foreach (var (bx, by, _, _, _) in PylonBeacons)
        {
            Raylib.DrawRectangleLines(bx - 3, by - 3, 7, 7, Color.Red);
        }
    }

    private static void DrawMenuButton(VirtualMouseState mouse, int x, int y, int w, int h, string text, Color fg)
    {
        bool hovered = mouse.IsHit(x, y, w, h);
        Color bg = hovered ? Palette.OxidizedBronzeShadow : Palette.WeatheredGunmetalMid;
        Color border = hovered ? Palette.CrtAmberPrimary : Palette.WeatheredGunmetalEdge;

        Raylib.DrawRectangle(x, y, w, h, bg);
        Raylib.DrawRectangleLines(x, y, w, h, border);
        int tw = UiText.MeasureWidth(text, 10);
        UiText.Draw(text, x + Math.Max(8, (w - tw) / 2), y + (h - 10) / 2, 10, hovered ? Palette.CrtAmberPrimary : fg);
    }

    public void Unload() { }
}
