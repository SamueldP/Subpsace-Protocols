using System.Numerics;
using Raylib_cs;
using SubspaceProtocols.Core;
using SubspaceProtocols.Data;
using SubspaceProtocols.Procedural;

namespace SubspaceProtocols.UI;

/// <summary>
/// Mandatory, solo, non-walkable Deck 4 Cage Lift morning commute (1280x720 on a 2x pixel grid)
/// bridging Morning Quarters to Booth 04 (DeskScreen).
/// - 6.25s standard climb (0.85s gate close -> 4.55s ascent 04->03->02->01 -> 0.85s gate open)
/// - 9.35s BrownoutStall when the player overloaded the Stellar Stoker on the previous shift
/// - Holds parked at Deck 1 with doors open until the player clicks [ ENTER BOOTH 04 ]
/// - Layered left-wall poster slot (ftc_torn + Day 12+ crooked kdf_chute_warning over-paste)
/// - Right-wall 272x368 poster slot with click-to-inspect pause modal & [PEEK UNDERNEATH]
/// - Intermittent & GameState-reactive PA broadcasts (strictly silent on unlisted days)
/// </summary>
public sealed class CageLiftScreen : IScreen
{
    public const float NormalDurationSeconds = 6.25f;
    public const float BrownoutDurationSeconds = 9.35f;

    private const float GateCloseDuration = 0.85f;
    private const float GateOpenDuration = 0.85f;
    private const float BrownoutCutTime = 2.80f;
    private const float BrownoutStallDuration = 3.10f;
    private const float BrownoutResumeTime = BrownoutCutTime + BrownoutStallDuration; // 5.90f
    private const float MotorPulseInterval = 0.94f;

    private const int PosterArtNativeW = 136;
    private const int PosterArtNativeH = 184;

    // 2x-snapped 1280x720 cage layout geometry
    private const int LeftColX = 16;
    private const int LeftColY = 20;
    private const int LeftColW = 328;
    private const int LeftColH = 628;

    private const int DialX = 40;
    private const int DialY = 42;
    private const int DialW = 280;
    private const int DialH = 88;

    private const int IntercomX = 40;
    private const int IntercomY = 146;
    private const int IntercomW = 280;
    private const int IntercomH = 98;

    private const int LeftBasePosterX = 52;
    private const int LeftBasePosterY = 272;
    private const int LeftPosterW = 224;
    private const int LeftPosterH = 304;
    private const int LeftOverpasteOffsetX = 14;
    private const int LeftOverpasteOffsetY = 12;

    private const int HoistFrameX = 360;
    private const int HoistFrameY = 20;
    private const int HoistFrameW = 560;
    private const int HoistFrameH = 628;
    private const int ShaftWinX = 384;
    private const int ShaftWinY = 52;
    private const int ShaftWinW = 512;
    private const int ShaftWinH = 572;

    private const int RightColX = 936;
    private const int RightColY = 20;
    private const int RightColW = 328;
    private const int RightColH = 628;
    private const int RightPosterX = 964;
    private const int RightPosterY = 148;
    private const int RightPosterW = 272; // 136 * 2
    private const int RightPosterH = 368; // 184 * 2

    private const int ModalW = 760;
    private const int ModalH = 468;
    private const int ModalX = (Constants.VirtualWidth - ModalW) / 2;
    private const int ModalY = (Constants.VirtualHeight - ModalH) / 2;

    private readonly ScreenManager _screenManager;
    private readonly GameState _gameState;
    private readonly Core.ConfigFlags _config;
    private readonly DevDebugState _devDebug;

    private LiftPosterDatabase _posterDb = new();
    private LiftScheduleDatabase _scheduleDb = new();
    private ResolvedLiftRidePlan _ridePlan = new();
    private readonly Dictionary<LiftFallbackTheme, Texture2D> _fallbackPosterTextures = [];

    private float _elapsedSeconds;
    private float _totalDurationSeconds = NormalDurationSeconds;
    private float _nextMotorPulseTime;
    private int _lastAnnouncedFloor = 4;
    private bool _scheduledPaTriggered;
    private bool _brownoutCutTriggered;
    private bool _stallPaTriggered;
    private bool _resumeMotorTriggered;
    private bool _gateOpenTriggered;
    private bool _transitioned;

    // Poster inspection modal state
    private bool _isModalOpen;
    private bool _modalOpenedFromLeftSlot;
    private bool _modalPeekingUnderneath;
    private LiftPosterEntry? _inspectedPoster;

    public CageLiftScreen(
        ScreenManager screenManager,
        GameState gameState,
        Core.ConfigFlags config,
        DevDebugState? devDebug = null)
    {
        _screenManager = screenManager;
        _gameState = gameState;
        _config = config;
        _devDebug = devDebug ?? new DevDebugState();
    }

    // Internal inspection hooks for automated verification
    internal ResolvedLiftRidePlan CurrentRidePlan => _ridePlan;
    internal float ElapsedSeconds => _elapsedSeconds;
    internal float TotalDurationSeconds => _totalDurationSeconds;
    internal int CurrentFloorNumber => _lastAnnouncedFloor;
    internal bool IsModalOpen => _isModalOpen;
    internal bool IsArrivedAndGateOpen => _elapsedSeconds >= _totalDurationSeconds;
    internal string InspectedPosterId => _inspectedPoster?.Id ?? string.Empty;
    internal bool CanPeekUnderneath => _isModalOpen && _modalOpenedFromLeftSlot && _ridePlan.HasLeftOverpaste;
    internal bool IsPaBroadcasting => !string.IsNullOrEmpty(ActivePaCaptionText);
    internal string ActivePaCaptionText => ResolveActivePaCaption(out _);

    internal (int X, int Y, int W, int H) EnterBoothButtonRect =>
        (ShaftWinX + (ShaftWinW - 264) / 2, ShaftWinY + ShaftWinH - 112, 264, 48);

    internal (int X, int Y, int W, int H) LeftPosterHitRect =>
        _ridePlan.HasLeftOverpaste
            ? (LeftBasePosterX, LeftBasePosterY, LeftPosterW + LeftOverpasteOffsetX, LeftPosterH + LeftOverpasteOffsetY)
            : (LeftBasePosterX, LeftBasePosterY, LeftPosterW, LeftPosterH);

    internal (int X, int Y, int W, int H) RightPosterHitRect =>
        (RightPosterX, RightPosterY, RightPosterW, RightPosterH);

    internal (int X, int Y, int W, int H) ModalCloseButtonRect =>
        (ModalX + ModalW - 36, ModalY + 12, 24, 24);

    internal (int X, int Y, int W, int H) ModalPeekButtonRect =>
        (ModalX + 316, ModalY + 382, 286, 32);

    internal void ReloadDatabases()
    {
        _posterDb = LiftPosterDatabase.Load();
        _scheduleDb = LiftScheduleDatabase.Load();
    }

    public void OnEnter()
    {
        ReloadDatabases();
        _ridePlan = _scheduleDb.ResolveRidePlan(_gameState, _posterDb, _devDebug.BrownoutForceMode);

        _elapsedSeconds = 0f;
        _totalDurationSeconds = _ridePlan.IsBrownoutStall ? BrownoutDurationSeconds : NormalDurationSeconds;
        _lastAnnouncedFloor = 4;
        _nextMotorPulseTime = GateCloseDuration + 0.05f;
        _scheduledPaTriggered = false;
        _brownoutCutTriggered = false;
        _stallPaTriggered = false;
        _resumeMotorTriggered = false;
        _gateOpenTriggered = false;
        _transitioned = false;

        _isModalOpen = false;
        _modalOpenedFromLeftSlot = false;
        _modalPeekingUnderneath = false;
        _inspectedPoster = null;

        EnsureFallbackPosterTextures();
        AudioHooks.PlayLiftGateClose();
    }

    public void OnExit()
    {
        _isModalOpen = false;
        _inspectedPoster = null;
        UnloadFallbackPosterTextures();
    }

    public void Unload()
    {
        UnloadFallbackPosterTextures();
    }

    public bool TryConsumeEscape()
    {
        if (!_isModalOpen)
            return false;

        ClosePosterModal();
        return true;
    }

    public void Update(float deltaTime, VirtualMouseState mouse)
    {
        if (_isModalOpen)
        {
            HandleModalInput(mouse);
            return;
        }

        // Fixed wall-clock ride timing (intentionally unscaled by AnimationSpeedMultiplier).
        float step = Math.Max(0f, deltaTime);
        _elapsedSeconds = Math.Min(_elapsedSeconds + step, _totalDurationSeconds);

        UpdateLiftAudioAndFloorEvents();

        if (mouse.LeftPressed && mouse.IsInsideViewport)
        {
            var leftRect = LeftPosterHitRect;
            if (mouse.IsHit(leftRect.X, leftRect.Y, leftRect.W, leftRect.H) && _ridePlan.PrimaryLeftPoster != null)
            {
                OpenPosterModal(fromLeftSlot: true);
                return;
            }

            if (mouse.IsHit(RightPosterX, RightPosterY, RightPosterW, RightPosterH) && _ridePlan.RightPoster != null)
            {
                OpenPosterModal(fromLeftSlot: false);
                return;
            }

            if (IsArrivedAndGateOpen && !_transitioned)
            {
                var eb = EnterBoothButtonRect;
                if (mouse.IsHit(eb.X, eb.Y, eb.W, eb.H))
                {
                    _transitioned = true;
                    AudioHooks.Play("bulkhead_door_lock");
                    _screenManager.SwitchTo(_screenManager.NextLiftDestination);
                    return;
                }
            }
        }
    }

    private void UpdateLiftAudioAndFloorEvents()
    {
        // Floor progression thresholds
        int targetFloor = ComputeFloorNumberForTime(_elapsedSeconds);
        while (_lastAnnouncedFloor > targetFloor)
        {
            _lastAnnouncedFloor--;
            AudioHooks.PlayLiftFloorTick();
        }

        // Motor pulse cadence during active hoist movement
        if (!_ridePlan.IsBrownoutStall)
        {
            if (_elapsedSeconds >= GateCloseDuration &&
                _elapsedSeconds < NormalDurationSeconds - GateOpenDuration &&
                _elapsedSeconds >= _nextMotorPulseTime)
            {
                AudioHooks.PlayLiftMotorPulse();
                _nextMotorPulseTime = _elapsedSeconds + MotorPulseInterval;
            }
        }
        else
        {
            if (_elapsedSeconds >= GateCloseDuration &&
                _elapsedSeconds < BrownoutCutTime &&
                _elapsedSeconds >= _nextMotorPulseTime)
            {
                AudioHooks.PlayLiftMotorPulse();
                _nextMotorPulseTime = _elapsedSeconds + MotorPulseInterval;
            }

            if (!_brownoutCutTriggered && _elapsedSeconds >= BrownoutCutTime)
            {
                _brownoutCutTriggered = true;
                AudioHooks.PlayLiftBrownoutCut();
            }

            if (!_stallPaTriggered && !string.IsNullOrEmpty(_ridePlan.BrownoutStallPaLine) && _elapsedSeconds >= 2.95f)
            {
                _stallPaTriggered = true;
                AudioHooks.PlayLiftPaChime();
            }

            if (!_resumeMotorTriggered && _elapsedSeconds >= BrownoutResumeTime)
            {
                _resumeMotorTriggered = true;
                AudioHooks.PlayLiftMotorPulse();
                _nextMotorPulseTime = _elapsedSeconds + MotorPulseInterval;
            }

            if (_elapsedSeconds >= BrownoutResumeTime &&
                _elapsedSeconds < BrownoutDurationSeconds - GateOpenDuration &&
                _elapsedSeconds >= _nextMotorPulseTime)
            {
                AudioHooks.PlayLiftMotorPulse();
                _nextMotorPulseTime = _elapsedSeconds + MotorPulseInterval;
            }
        }

        // Scheduled / reactive PA chime trigger
        if (!_scheduledPaTriggered && !string.IsNullOrEmpty(_ridePlan.ScheduledPaLine))
        {
            float start = _ridePlan.IsBrownoutStall ? 0.95f : 1.00f;
            if (_elapsedSeconds >= start)
            {
                _scheduledPaTriggered = true;
                AudioHooks.PlayLiftPaChime();
            }
        }

        float gateOpenStart = _totalDurationSeconds - GateOpenDuration;
        if (!_gateOpenTriggered && _elapsedSeconds >= gateOpenStart)
        {
            _gateOpenTriggered = true;
            AudioHooks.PlayLiftGateOpen();
        }
    }

    private int ComputeFloorNumberForTime(float t)
    {
        if (!_ridePlan.IsBrownoutStall)
        {
            if (t >= 4.65f) return 1;
            if (t >= 3.30f) return 2;
            if (t >= 2.00f) return 3;
            return 4;
        }

        if (t >= 7.75f) return 1;
        if (t >= 6.45f) return 2;
        if (t >= 2.00f) return 3;
        return 4;
    }

    private string ResolveActivePaCaption(out bool isEmergency)
    {
        isEmergency = false;
        if (_ridePlan.IsBrownoutStall)
        {
            if (!string.IsNullOrEmpty(_ridePlan.BrownoutStallPaLine) &&
                _elapsedSeconds >= 2.95f &&
                _elapsedSeconds <= 6.65f)
            {
                isEmergency = true;
                return _ridePlan.BrownoutStallPaLine;
            }

            if (!string.IsNullOrEmpty(_ridePlan.ScheduledPaLine) &&
                _elapsedSeconds >= 0.95f &&
                _elapsedSeconds <= 2.70f)
            {
                return _ridePlan.ScheduledPaLine;
            }

            return string.Empty;
        }

        if (!string.IsNullOrEmpty(_ridePlan.ScheduledPaLine) &&
            _elapsedSeconds >= 1.00f &&
            _elapsedSeconds <= 5.20f)
        {
            return _ridePlan.ScheduledPaLine;
        }

        return string.Empty;
    }

    private void OpenPosterModal(bool fromLeftSlot)
    {
        _modalOpenedFromLeftSlot = fromLeftSlot;
        _modalPeekingUnderneath = false;
        _inspectedPoster = fromLeftSlot
            ? (_ridePlan.LeftOverpastePoster ?? _ridePlan.LeftBasePoster)
            : _ridePlan.RightPoster;

        if (_inspectedPoster == null)
            return;

        _isModalOpen = true;
        AudioHooks.Play("terminal_key_tab");
    }

    private void ClosePosterModal()
    {
        _isModalOpen = false;
        _modalOpenedFromLeftSlot = false;
        _modalPeekingUnderneath = false;
        _inspectedPoster = null;
        AudioHooks.Play("terminal_key_click");
    }

    private void HandleModalInput(VirtualMouseState mouse)
    {
        if (!mouse.LeftPressed)
            return;

        var closeRect = ModalCloseButtonRect;
        if (mouse.IsHit(closeRect.X, closeRect.Y, closeRect.W, closeRect.H))
        {
            ClosePosterModal();
            return;
        }

        if (CanPeekUnderneath)
        {
            var peekRect = ModalPeekButtonRect;
            if (mouse.IsHit(peekRect.X, peekRect.Y, peekRect.W, peekRect.H))
            {
                _modalPeekingUnderneath = !_modalPeekingUnderneath;
                _inspectedPoster = _modalPeekingUnderneath
                    ? _ridePlan.LeftBasePoster
                    : _ridePlan.LeftOverpastePoster;
                AudioHooks.Play("terminal_key_tab");
                return;
            }
        }

        // Clicking outside the centered modal dismisses it cleanly and resumes the lift
        if (!mouse.IsHit(ModalX, ModalY, ModalW, ModalH))
        {
            ClosePosterModal();
        }
    }

    public void DrawVirtual(VirtualMouseState mouse)
    {
        Raylib.ClearBackground(Palette.OutlineVoid);

        bool inBrownoutBlackout = _ridePlan.IsBrownoutStall &&
                                  _elapsedSeconds >= BrownoutCutTime &&
                                  _elapsedSeconds < BrownoutResumeTime;

        bool isMoving = !inBrownoutBlackout &&
                        _elapsedSeconds >= GateCloseDuration &&
                        _elapsedSeconds < _totalDurationSeconds - GateOpenDuration;

        // Subtle quantized 2px vertical cage rattle while ascending, plus brake shudder at 2.3s
        int rattleY = 0;
        if (!_isModalOpen)
        {
            if (inBrownoutBlackout && _elapsedSeconds < BrownoutCutTime + 0.28f)
            {
                rattleY = ((int)(_elapsedSeconds * 30f) % 2 == 0) ? 4 : -2;
            }
            else if (isMoving)
            {
                rattleY = ((int)(_elapsedSeconds * 16f) % 2 == 0) ? 2 : 0;
            }
        }

        float climbProgress = ComputeNormalizedClimbProgress();
        float gateOpenFrac = ComputeGateOpenFraction();
        string activePa = ResolveActivePaCaption(out bool isEmergencyPa);

        // 1. Cage exterior framing & ceiling/floor steel deck
        DrawCageShell(inBrownoutBlackout, isMoving, rattleY);

        // 2. Center hoistway aperture (shaft background + passing decks -> wire mesh -> sliding gate bars)
        DrawCenterHoistway(climbProgress, gateOpenFrac, inBrownoutBlackout, rattleY);

        // 3. Left bulkhead column (Floor Dial, Intercom Grille + LED, Torn FTC + Day 12+ Over-paste)
        DrawLeftBulkhead(mouse, inBrownoutBlackout, !string.IsNullOrEmpty(activePa), rattleY);

        // 4. Right bulkhead column (3:4 272x368 notice frame)
        DrawRightBulkhead(mouse, inBrownoutBlackout, rattleY);

        // 5. Emergency crimson wash across interior when Stoker brownout stall is active
        if (inBrownoutBlackout)
        {
            float pulse = 0.55f + 0.45f * MathF.Sin((_elapsedSeconds - BrownoutCutTime) * 7.5f);
            byte washAlpha = (byte)(24 + pulse * 26);
            Raylib.DrawRectangle(0, 0, Constants.VirtualWidth, Constants.VirtualHeight,
                new Color((byte)180, (byte)22, (byte)22, washAlpha));
        }

        // 6. Active PA caption bar (rendered strictly while broadcasting)
        if (!string.IsNullOrEmpty(activePa))
        {
            DrawPaCaptionBar(activePa, isEmergencyPa);
        }

        // 7. Manual arrival CTA once docked at Deck 1 with cage doors wide open
        if (IsArrivedAndGateOpen)
        {
            DrawEnterBoothButton(mouse);
        }

        // 8. Click-to-inspect poster modal
        if (_isModalOpen && _inspectedPoster != null)
        {
            DrawPosterInspectionModal(mouse, _inspectedPoster);
        }
    }

    private float ComputeNormalizedClimbProgress()
    {
        float climbStart = GateCloseDuration;
        if (_elapsedSeconds <= climbStart)
            return 0f;

        if (!_ridePlan.IsBrownoutStall)
        {
            float climbDur = NormalDurationSeconds - GateCloseDuration - GateOpenDuration;
            return Math.Clamp((_elapsedSeconds - climbStart) / Math.Max(0.01f, climbDur), 0f, 1f);
        }

        if (_elapsedSeconds < BrownoutCutTime)
        {
            return 0.42f * Math.Clamp((_elapsedSeconds - climbStart) / (BrownoutCutTime - climbStart), 0f, 1f);
        }

        if (_elapsedSeconds < BrownoutResumeTime)
        {
            return 0.42f;
        }

        float resumeDur = (BrownoutDurationSeconds - GateOpenDuration) - BrownoutResumeTime;
        return 0.42f + 0.58f * Math.Clamp((_elapsedSeconds - BrownoutResumeTime) / Math.Max(0.01f, resumeDur), 0f, 1f);
    }

    private float ComputeGateOpenFraction()
    {
        if (_elapsedSeconds < GateCloseDuration)
        {
            return 1.0f - Math.Clamp(_elapsedSeconds / GateCloseDuration, 0f, 1f);
        }

        float gateOpenStart = _totalDurationSeconds - GateOpenDuration;
        if (_elapsedSeconds >= gateOpenStart)
        {
            return Math.Clamp((_elapsedSeconds - gateOpenStart) / GateOpenDuration, 0f, 1f);
        }

        return 0f;
    }

    private void DrawCageShell(bool inBrownoutBlackout, bool isMoving, int rattleY)
    {
        // Outer shaft surround
        Raylib.DrawRectangle(0, 0, Constants.VirtualWidth, Constants.VirtualHeight, Palette.DeepSpaceVoid);

        // Top structural beam & sodium ceiling lamp bar
        Raylib.DrawRectangle(0, 0, Constants.VirtualWidth, 20, Palette.WeatheredGunmetalMid);
        Raylib.DrawLine(0, 20, Constants.VirtualWidth, 20, Palette.OutlineVoid);

        Color ceilingLampCol = inBrownoutBlackout
            ? Palette.AlertCrimson
            : (isMoving ? Palette.CrtAmberPrimary : Palette.CrtAmberDimmed);
        Raylib.DrawRectangle(440, 4, 400, 10, ceilingLampCol);
        Raylib.DrawRectangleLines(440, 4, 400, 10, Palette.OutlineVoid);

        // Bottom ribbed steel cage floor grating (y = 648..720)
        int floorY = 648 + rattleY;
        Raylib.DrawRectangle(0, floorY, Constants.VirtualWidth, 720 - floorY, new Color(20, 24, 30, 255));
        Raylib.DrawLine(0, floorY, Constants.VirtualWidth, floorY, Palette.OxidizedBronzeWorn);
        Raylib.DrawLine(0, floorY + 2, Constants.VirtualWidth, floorY + 2, Palette.OutlineVoid);
        for (int gx = 16; gx < Constants.VirtualWidth; gx += 24)
        {
            Raylib.DrawRectangle(gx, floorY + 10, 12, 56, new Color(13, 17, 22, 255));
            Raylib.DrawRectangleLines(gx, floorY + 10, 12, 56, Palette.WeatheredGunmetalMid);
        }

        // Vertical bulkhead base plates
        DrawRivetedPanel(LeftColX, LeftColY + rattleY, LeftColW, LeftColH, inBrownoutBlackout);
        DrawRivetedPanel(RightColX, RightColY + rattleY, RightColW, RightColH, inBrownoutBlackout);
    }

    private static void DrawRivetedPanel(int x, int y, int w, int h, bool dim)
    {
        Color fill = dim ? new Color(22, 26, 32, 255) : Palette.WeatheredGunmetalMid;
        Color border = dim ? new Color(36, 42, 50, 255) : Palette.WeatheredGunmetalEdge;
        Raylib.DrawRectangle(x, y, w, h, fill);
        Raylib.DrawRectangleLines(x, y, w, h, Palette.OutlineVoid);
        Raylib.DrawRectangleLines(x + 2, y + 2, w - 4, h - 4, border);

        // Horizontal plate seam
        Raylib.DrawLine(x + 4, y + h / 2, x + w - 4, y + h / 2, Palette.OutlineVoid);
        Raylib.DrawLine(x + 4, y + h / 2 + 2, x + w - 4, y + h / 2 + 2, border);

        // Corner rivets (2px snapped)
        int[] rx = [x + 8, x + w - 14];
        int[] ry = [y + 8, y + h - 14];
        for (int ix = 0; ix < 2; ix++)
        {
            for (int iy = 0; iy < 2; iy++)
            {
                Raylib.DrawRectangle(rx[ix], ry[iy], 6, 6, Palette.OxidizedBronzeShadow);
                Raylib.DrawRectangle(rx[ix] + 2, ry[iy] + 2, 2, 2, Palette.OxidizedBronzeWorn);
            }
        }
    }

    private void DrawCenterHoistway(float climbProgress, float gateOpenFrac, bool inBrownoutBlackout, int rattleY)
    {
        int fy = HoistFrameY + rattleY;
        int wy = ShaftWinY + rattleY;

        // Heavy outer cage doorway frame
        Raylib.DrawRectangle(HoistFrameX, fy, HoistFrameW, HoistFrameH, Palette.WeatheredGunmetalMid);
        Raylib.DrawRectangleLines(HoistFrameX, fy, HoistFrameW, HoistFrameH, Palette.OutlineVoid);
        Raylib.DrawRectangleLines(HoistFrameX + 4, fy + 4, HoistFrameW - 8, HoistFrameH - 8, Palette.OxidizedBronzeWorn);

        // Top hoist mechanism header plate
        Raylib.DrawRectangle(ShaftWinX, fy + 8, ShaftWinW, 20, Palette.OutlineVoid);
        Raylib.DrawRectangle(ShaftWinX + 16, fy + 14, ShaftWinW - 32, 6, Palette.OxidizedBronzeShadow);

        // Non-nested scissor passes so diamond wire mesh retracts cleanly with the sliding gate wings
        Raylib.BeginScissorMode(ShaftWinX, wy, ShaftWinW, ShaftWinH);
        DrawShaftBackgroundAndDecks(ShaftWinX, wy, ShaftWinW, ShaftWinH, climbProgress, inBrownoutBlackout);
        Raylib.EndScissorMode();

        DrawCageWireMesh(ShaftWinX, wy, ShaftWinW, ShaftWinH, gateOpenFrac, inBrownoutBlackout);

        Raylib.BeginScissorMode(ShaftWinX, wy, ShaftWinW, ShaftWinH);
        DrawSlidingAccordionGate(ShaftWinX, wy, ShaftWinW, ShaftWinH, gateOpenFrac, inBrownoutBlackout);
        Raylib.EndScissorMode();

        Raylib.DrawRectangleLines(ShaftWinX, wy, ShaftWinW, ShaftWinH, Palette.OutlineVoid);
        Raylib.DrawRectangleLines(ShaftWinX - 2, wy - 2, ShaftWinW + 4, ShaftWinH + 4, Palette.OxidizedBronzeShadow);
    }

    private void DrawShaftBackgroundAndDecks(
        int wx,
        int wy,
        int ww,
        int wh,
        float climbProgress,
        bool inBrownoutBlackout)
    {
        // Dark shaft void
        Raylib.DrawRectangle(wx, wy, ww, wh, Palette.OutlineVoid);

        // Side hoistway steel rails & vertical guide beams
        Raylib.DrawRectangle(wx, wy, 36, wh, new Color(18, 22, 28, 255));
        Raylib.DrawRectangle(wx + ww - 36, wy, 36, wh, new Color(18, 22, 28, 255));
        Raylib.DrawLine(wx + 36, wy, wx + 36, wy + wh, Palette.WeatheredGunmetalMid);
        Raylib.DrawLine(wx + ww - 36, wy, wx + ww - 36, wy + wh, Palette.WeatheredGunmetalMid);

        // Total virtual shaft travel height in 2px steps (Deck 4 bottom -> Deck 1 top)
        int travelPx = (int)MathF.Round(climbProgress * 1500f / 2f) * 2;

        // Vertical guide cable & repeating steel shaft ribs scrolling downward as cage ascends
        int ribStep = 96;
        int ribOffset = travelPx % ribStep;
        for (int ry = wy - ribStep + ribOffset; ry < wy + wh + ribStep; ry += ribStep)
        {
            Raylib.DrawRectangle(wx + 38, ry, ww - 76, 8, new Color(16, 20, 26, 255));
            Raylib.DrawLine(wx + 38, ry + 8, wx + ww - 38, ry + 8, new Color(28, 34, 42, 255));

            // Passing sodium light wash bands on shaft wall every 2nd rib (dark during brownout)
            if (!inBrownoutBlackout)
            {
                Raylib.DrawRectangle(wx + 44, ry + 12, ww - 88, 12, new Color(255, 184, 77, 14));
            }
        }

        // Passing steel hoist cables
        Raylib.DrawRectangle(wx + 64, wy, 4, wh, new Color(28, 34, 44, 255));
        Raylib.DrawRectangle(wx + ww - 68, wy, 4, wh, new Color(28, 34, 44, 255));

        // Passing Deck 3 Utility Landing (centered around travel = 460px)
        int deck3Y = wy + 460 - travelPx + 60;
        if (deck3Y < wy + wh && deck3Y + 280 > wy)
        {
            DrawPassingDeck3(wx + 38, deck3Y, ww - 76, 260, inBrownoutBlackout);
        }

        // Passing Deck 2 Concourse Landing (centered around travel = 980px)
        int deck2Y = wy + 980 - travelPx + 60;
        if (deck2Y < wy + wh && deck2Y + 300 > wy)
        {
            DrawPassingDeck2(wx + 38, deck2Y, ww - 76, 280, inBrownoutBlackout);
        }

        // Arriving Deck 1 Docking Ring Bulkhead (centered around travel = 1500px)
        int deck1Y = wy + 1500 - travelPx + 20;
        if (deck1Y < wy + wh && deck1Y + 460 > wy)
        {
            DrawDeck1DockingRingLanding(wx + 38, deck1Y, ww - 76, 460, inBrownoutBlackout);
        }

        // Crimson emergency shaft strip lights during brownout stall
        if (inBrownoutBlackout)
        {
            float pulse = 0.5f + 0.5f * MathF.Sin((_elapsedSeconds - BrownoutCutTime) * 8.0f);
            byte alpha = (byte)(140 + pulse * 115);
            Color emerCol = new((byte)220, (byte)38, (byte)38, alpha);
            Raylib.DrawRectangle(wx + 12, wy + 24, 8, 96, emerCol);
            Raylib.DrawRectangle(wx + ww - 20, wy + 24, 8, 96, emerCol);
            Raylib.DrawRectangle(wx + 12, wy + wh - 120, 8, 96, emerCol);
            Raylib.DrawRectangle(wx + ww - 20, wy + wh - 120, 8, 96, emerCol);
        }
    }

    private static void DrawPassingDeck3(int x, int y, int w, int h, bool dim)
    {
        // Dim utility pipe bay & low sodium work strip
        Raylib.DrawRectangle(x, y, w, h, new Color(20, 25, 32, 255));
        Raylib.DrawRectangleLines(x, y, w, h, Palette.WeatheredGunmetalEdge);
        Raylib.DrawRectangle(x + 16, y + 14, w - 32, 10, dim ? new Color(40, 26, 12, 255) : Palette.CrtAmberDimmed);
        for (int py = y + 48; py < y + h - 48; py += 24)
        {
            Raylib.DrawRectangle(x + 12, py, w - 24, 8, Palette.OxidizedBronzeShadow);
            Raylib.DrawLine(x + 12, py, x + w - 12, py, Palette.OxidizedBronzeWorn);
        }
        UiText.Draw("DECK 03 // UTILITY CONDUIT", x + 20, y + h - 32, 12, Palette.WeatheredGunmetalEdge);
    }

    private void DrawPassingDeck2(int x, int y, int w, int h, bool dim)
    {
        LiftShaftEvent visual = _ridePlan.Deck2VisualEvent;

        if (visual == LiftShaftEvent.QuarantineDeck)
        {
            // Green quarantine plastic sheeting & amber hazard tape across Deck 2 concourse
            Raylib.DrawRectangle(x, y, w, h, new Color(14, 34, 24, 255));
            Raylib.DrawRectangleLines(x, y, w, h, Palette.FromHex("#22c55e"));

            // Vertical hung quarantine plastic strips with ordered vertical fold lines
            for (int sx = x + 16; sx < x + w - 16; sx += 28)
            {
                Raylib.DrawRectangle(sx, y + 20, 24, h - 52, new Color(20, 68, 44, 255));
                Raylib.DrawLine(sx + 6, y + 20, sx + 6, y + h - 32, new Color(34, 139, 80, 255));
            }

            // Amber/black hazard tape across upper & mid landing
            for (int hx = x + 8; hx < x + w - 24; hx += 24)
            {
                Raylib.DrawRectangle(hx, y + 84, 12, 12, Palette.CrtAmberPrimary);
                Raylib.DrawRectangle(hx + 12, y + 84, 12, 12, Palette.OutlineVoid);
                Raylib.DrawRectangle(hx, y + 188, 12, 12, Palette.CrtAmberPrimary);
                Raylib.DrawRectangle(hx + 12, y + 188, 12, 12, Palette.OutlineVoid);
            }
            UiText.Draw("DECK 02 // BIO-PROTOCOL SEAL", x + 20, y + 36, 12, Palette.FromHex("#22c55e"));
            return;
        }

        if (visual == LiftShaftEvent.MartialLockdown)
        {
            // Harsh crimson alert strips + Kordani trooper silhouettes strictly OUTSIDE behind wire mesh
            Raylib.DrawRectangle(x, y, w, h, new Color(24, 14, 18, 255));
            Raylib.DrawRectangleLines(x, y, w, h, Palette.AlertCrimson);
            Raylib.DrawRectangle(x + 12, y + 10, w - 24, 10, Palette.AlertCrimson);
            Raylib.DrawRectangle(x + 12, y + 26, w - 24, 48, new Color(180, 24, 24, 26));

            // Two armed Kordani sentry silhouettes outside on the concourse deck (2px pixel blocks)
            DrawKordaniSilhouette(x + 96, y + 110);
            DrawKordaniSilhouette(x + w - 154, y + 114);

            UiText.Draw("DECK 02 // CURFEW CHECKPOINT", x + 20, y + h - 32, 12, Palette.AlertCrimson);
            return;
        }

        // Normal Deck 2 warm amber concourse flash
        Raylib.DrawRectangle(x, y, w, h, dim ? new Color(20, 22, 26, 255) : new Color(34, 30, 26, 255));
        Raylib.DrawRectangleLines(x, y, w, h, Palette.OxidizedBronzeWorn);
        if (!dim)
        {
            Raylib.DrawRectangle(x + 24, y + 16, w - 48, 10, Palette.CrtAmberPrimary);
            Raylib.DrawRectangle(x + 24, y + 28, w - 48, 80, new Color(255, 184, 77, 22));
        }
        // Corridor doorway silhouettes
        Raylib.DrawRectangle(x + 48, y + 72, 110, h - 96, Palette.DeepSpaceVoid);
        Raylib.DrawRectangleLines(x + 48, y + 72, 110, h - 96, Palette.OxidizedBronzeShadow);
        Raylib.DrawRectangle(x + w - 158, y + 72, 110, h - 96, Palette.DeepSpaceVoid);
        Raylib.DrawRectangleLines(x + w - 158, y + 72, 110, h - 96, Palette.OxidizedBronzeShadow);
        UiText.Draw("DECK 02 // HABITAT CONCOURSE", x + 20, y + h - 32, 12, dim ? Palette.WeatheredGunmetalEdge : Palette.CrtAmberPrimary);
    }

    private static void DrawKordaniSilhouette(int sx, int sy)
    {
        Color armor = Palette.FromHex("#0a2730");
        Color shadow = Palette.OutlineVoid;
        Color visor = Palette.AlertCrimson;

        // Helmet + Kordani snout ridge + visor slit
        Raylib.DrawRectangle(sx + 12, sy, 24, 24, shadow);
        Raylib.DrawRectangle(sx + 14, sy + 2, 20, 20, armor);
        Raylib.DrawRectangle(sx + 20, sy + 8, 12, 4, visor);
        // Broad armored shoulders & chest plate
        Raylib.DrawRectangle(sx + 2, sy + 24, 44, 52, shadow);
        Raylib.DrawRectangle(sx + 4, sy + 26, 40, 46, armor);
        // Carbine silhouette held across chest
        Raylib.DrawRectangle(sx - 6, sy + 42, 60, 8, shadow);
        Raylib.DrawRectangle(sx + 48, sy + 44, 14, 4, Palette.WeatheredGunmetalEdge);
        // Legs
        Raylib.DrawRectangle(sx + 8, sy + 76, 12, 54, shadow);
        Raylib.DrawRectangle(sx + 28, sy + 76, 12, 54, shadow);
    }

    private static void DrawDeck1DockingRingLanding(int x, int y, int w, int h, bool dim)
    {
        Raylib.DrawRectangle(x, y, w, h, new Color(22, 28, 36, 255));
        Raylib.DrawRectangleLines(x, y, w, h, Palette.ClearanceTeal);

        // Twin blast doors to Docking Ring / Booth 04 corridor
        int doorW = (w - 80) / 2;
        Raylib.DrawRectangle(x + 36, y + 72, doorW, h - 104, new Color(32, 40, 50, 255));
        Raylib.DrawRectangle(x + 44 + doorW, y + 72, doorW, h - 104, new Color(32, 40, 50, 255));
        Raylib.DrawRectangleLines(x + 36, y + 72, doorW, h - 104, Palette.WeatheredGunmetalEdge);
        Raylib.DrawRectangleLines(x + 44 + doorW, y + 72, doorW, h - 104, Palette.WeatheredGunmetalEdge);

        // Overhead teal docking ring status lamp
        Raylib.DrawRectangle(x + 36, y + 24, w - 72, 28, Palette.OutlineVoid);
        Raylib.DrawRectangleLines(x + 36, y + 24, w - 72, 28, dim ? Palette.CrtAmberDimmed : Palette.ClearanceTeal);
        UiText.Draw("DECK 01 // DOCKING RING -> BOOTH 04", x + 64, y + 32, 12, dim ? Palette.CrtAmberDimmed : Palette.ClearanceTeal);
    }

    private static void DrawCageWireMesh(int wx, int wy, int ww, int wh, float gateOpenFrac, bool dim)
    {
        if (gateOpenFrac <= 0.001f)
        {
            Raylib.BeginScissorMode(wx, wy, ww, wh);
            DrawWireMeshLatticeAndBar(wx, wy, ww, wh, dim);
            Raylib.EndScissorMode();
            return;
        }

        int halfW = ww / 2;
        int wingSpan = (int)(MathF.Round((26 + (halfW - 26) * (1.0f - gateOpenFrac)) / 2f) * 2);

        Raylib.BeginScissorMode(wx, wy, wingSpan, wh);
        DrawWireMeshLatticeAndBar(wx, wy, ww, wh, dim);
        Raylib.EndScissorMode();

        Raylib.BeginScissorMode(wx + ww - wingSpan, wy, wingSpan, wh);
        DrawWireMeshLatticeAndBar(wx, wy, ww, wh, dim);
        Raylib.EndScissorMode();
    }

    private static void DrawWireMeshLatticeAndBar(int wx, int wy, int ww, int wh, bool dim)
    {
        Color wireCol = dim ? new Color(24, 28, 34, 200) : new Color(46, 54, 66, 210);
        // Stepped 2px pixel diagonal lattice (diamond wire mesh)
        const int pitch = 32;
        for (int offset = -wh; offset < ww + wh; offset += pitch)
        {
            Raylib.DrawLine(wx + offset, wy, wx + offset + wh, wy + wh, wireCol);
            Raylib.DrawLine(wx + offset, wy + wh, wx + offset + wh, wy, wireCol);
        }

        // Reinforced horizontal safety cross-bar across center aperture
        int barY = wy + wh / 2 - 4;
        Raylib.DrawRectangle(wx, barY, ww, 8, Palette.WeatheredGunmetalMid);
        Raylib.DrawLine(wx, barY, wx + ww, barY, Palette.WeatheredGunmetalEdge);
        Raylib.DrawLine(wx, barY + 8, wx + ww, barY + 8, Palette.OutlineVoid);
    }

    private static void DrawSlidingAccordionGate(int wx, int wy, int ww, int wh, float gateOpenFrac, bool dim)
    {
        // When gateOpenFrac == 0, left & right gate wings meet at center; when 1, they fold back to ~26px.
        int halfW = ww / 2;
        int wingSpan = (int)(MathF.Round((26 + (halfW - 26) * (1.0f - gateOpenFrac)) / 2f) * 2);

        Color barFill = dim ? new Color(30, 34, 40, 255) : Palette.OxidizedBronzeShadow;
        Color barEdge = dim ? Palette.WeatheredGunmetalEdge : Palette.OxidizedBronzeWorn;

        void DrawWing(int startX, int span, bool anchorLeft)
        {
            const int pickets = 5;
            for (int i = 0; i < pickets; i++)
            {
                float frac = i / (float)(pickets - 1);
                int px = anchorLeft
                    ? startX + (int)(MathF.Round((span - 8) * frac / 2f) * 2)
                    : startX + span - 8 - (int)(MathF.Round((span - 8) * frac / 2f) * 2);
                Raylib.DrawRectangle(px, wy, 8, wh, barFill);
                Raylib.DrawLine(px, wy, px, wy + wh, barEdge);
                Raylib.DrawLine(px + 8, wy, px + 8, wy + wh, Palette.OutlineVoid);
            }

            // Accordion scissor cross-braces
            int stepY = 88;
            for (int y = wy + 32; y < wy + wh - 64; y += stepY)
            {
                Raylib.DrawLine(startX, y, startX + span, y + 40, barEdge);
                Raylib.DrawLine(startX, y + 40, startX + span, y, barEdge);
            }
        }

        DrawWing(wx, wingSpan, anchorLeft: true);
        DrawWing(wx + ww - wingSpan, wingSpan, anchorLeft: false);

        // Center latch clasp when gate is shut
        if (gateOpenFrac < 0.08f)
        {
            int cx = wx + halfW - 10;
            int cy = wy + wh / 2 - 18;
            Raylib.DrawRectangle(cx, cy, 20, 36, Palette.OutlineVoid);
            Raylib.DrawRectangleLines(cx, cy, 20, 36, barEdge);
        }
    }

    private void DrawLeftBulkhead(VirtualMouseState mouse, bool inBrownoutBlackout, bool isPaActive, int rattleY)
    {
        // 1. Bolted Amber Floor Indicator Dial (04, 03, 02, 01)
        int dy = DialY + rattleY;
        Raylib.DrawRectangle(DialX, dy, DialW, DialH, Palette.OutlineVoid);
        Raylib.DrawRectangleLines(DialX, dy, DialW, DialH, Palette.OxidizedBronzeWorn);
        Raylib.DrawRectangle(DialX + 10, dy + 10, 114, 68, Palette.DeepSpaceVoid);
        Raylib.DrawRectangleLines(DialX + 10, dy + 10, 114, 68, Palette.WeatheredGunmetalEdge);

        Color dialAmber = inBrownoutBlackout ? Palette.AlertCrimson : Palette.CrtAmberPrimary;
        UiText.Draw("DECK", DialX + 20, dy + 16, 10, Palette.CrtAmberDimmed);
        string floorText = $"{_lastAnnouncedFloor:D2}";
        UiText.Draw(floorText, DialX + 22, dy + 34, 28, dialAmber);
        string statusText = IsArrivedAndGateOpen ? "READY" : (inBrownoutBlackout ? "HOLD" : "ASC ^");
        Color statusCol = IsArrivedAndGateOpen ? Palette.ClearanceTeal : dialAmber;
        UiText.Draw(statusText, DialX + 76, dy + 44, 10, statusCol);

        // Floor indicator pips 01..04 stacked vertically on right half of dial
        for (int f = 1; f <= 4; f++)
        {
            int rowIdx = f - 1;
            int px = DialX + 140;
            int py = dy + 12 + rowIdx * 16;
            bool isCurrent = _lastAnnouncedFloor == f;
            bool isPassed = _lastAnnouncedFloor < f;
            Color pipCol = isCurrent
                ? dialAmber
                : (isPassed ? Palette.ClearanceTeal : new Color(28, 34, 42, 255));
            Raylib.DrawRectangle(px, py + 2, 10, 10, pipCol);
            Raylib.DrawRectangleLines(px, py + 2, 10, 10, Palette.WeatheredGunmetalEdge);
            UiText.Draw($"DECK 0{f}", px + 18, py, 10, isCurrent ? dialAmber : Palette.WeatheredGunmetalEdge);
        }

        // 2. Intercom Grille (PA) with Status LED (strictly dead on silent days; flickering amber-red while broadcasting)
        int iy = IntercomY + rattleY;
        Raylib.DrawRectangle(IntercomX, iy, IntercomW, IntercomH, Palette.OutlineVoid);
        Raylib.DrawRectangleLines(IntercomX, iy, IntercomW, IntercomH, Palette.WeatheredGunmetalEdge);
        UiText.Draw("PA // INTERCOM", IntercomX + 12, iy + 10, 10, Palette.WeatheredGunmetalEdge);

        // Status LED
        int ledX = IntercomX + IntercomW - 28;
        int ledY = iy + 10;
        Raylib.DrawRectangle(ledX - 2, ledY - 2, 16, 16, Palette.DeepSpaceVoid);
        Raylib.DrawRectangleLines(ledX - 2, ledY - 2, 16, 16, Palette.WeatheredGunmetalEdge);
        Color ledCol = new(20, 24, 30, 255); // completely dead/unlit
        if (isPaActive)
        {
            bool toggle = ((int)(_elapsedSeconds * 10f)) % 2 == 0;
            ledCol = toggle ? Palette.CrtAmberPrimary : Palette.AlertCrimson;
        }
        Raylib.DrawRectangle(ledX, ledY, 12, 12, ledCol);

        // Speaker louver slots
        for (int s = 0; s < 5; s++)
        {
            int sy = iy + 34 + s * 10;
            Raylib.DrawRectangle(IntercomX + 14, sy, IntercomW - 28, 4, new Color(14, 18, 22, 255));
            Raylib.DrawLine(IntercomX + 14, sy + 4, IntercomX + IntercomW - 14, sy + 4, Palette.WeatheredGunmetalMid);
        }

        // 3. Under-Intercom Poster Slot: always renders ftc_torn first; Days 12..28 layer kdf_chute_warning over-paste
        int baseX = LeftBasePosterX;
        int baseY = LeftBasePosterY + rattleY;
        var leftRect = LeftPosterHitRect;
        bool leftHover = !_isModalOpen && mouse.IsHit(leftRect.X, leftRect.Y + rattleY, leftRect.W, leftRect.H);

        // Dark recessed bulletin plate behind poster
        Color steelBacking = inBrownoutBlackout ? new Color(22, 26, 32, 255) : Palette.WeatheredGunmetalMid;
        Raylib.DrawRectangle(baseX - 6, baseY - 6, LeftPosterW + LeftOverpasteOffsetX + 12, LeftPosterH + LeftOverpasteOffsetY + 12, new Color(16, 20, 26, 255));
        Raylib.DrawRectangleLines(baseX - 6, baseY - 6, LeftPosterW + LeftOverpasteOffsetX + 12, LeftPosterH + LeftOverpasteOffsetY + 12,
            leftHover ? Palette.CrtAmberPrimary : Palette.WeatheredGunmetalEdge);

        if (_ridePlan.LeftBasePoster != null)
        {
            DrawPosterSlotGraphic(_ridePlan.LeftBasePoster, baseX, baseY, LeftPosterW, LeftPosterH, applyDiagonalTear: true, steelBacking);
        }

        if (_ridePlan.LeftOverpastePoster != null)
        {
            int overX = baseX + LeftOverpasteOffsetX;
            int overY = baseY + LeftOverpasteOffsetY;
            // Subtle drop border behind the over-pasted Kordani notice so old ftc_torn edges pop clearly
            Raylib.DrawRectangle(overX - 2, overY - 2, LeftPosterW + 4, LeftPosterH + 4, Palette.OutlineVoid);
            DrawPosterSlotGraphic(_ridePlan.LeftOverpastePoster, overX, overY, LeftPosterW, LeftPosterH, applyDiagonalTear: false, steelBacking);

            // Tiny corner tape tabs holding the over-paste onto the old poster
            Raylib.DrawRectangle(overX - 4, overY + 4, 16, 6, Palette.FromHex("#8a6d33"));
            Raylib.DrawRectangle(overX + LeftPosterW - 12, overY + 4, 16, 6, Palette.FromHex("#8a6d33"));
        }

        if (leftHover)
        {
            Raylib.DrawRectangleLines(leftRect.X - 2, leftRect.Y + rattleY - 2, leftRect.W + 4, leftRect.H + 4, Palette.CrtAmberPrimary);
            UiText.Draw("[INSPECT]", leftRect.X, leftRect.Y + rattleY + leftRect.H + 6, 10, Palette.CrtAmberPrimary);
        }
    }

    private void DrawRightBulkhead(VirtualMouseState mouse, bool inBrownoutBlackout, int rattleY)
    {
        int rx = RightPosterX;
        int ry = RightPosterY + rattleY;
        bool rightHover = !_isModalOpen && mouse.IsHit(rx, ry, RightPosterW, RightPosterH);

        UiText.Draw("NOTICE BOARD // RING B", rx + 4, ry - 26, 10, Palette.CrtAmberDimmed);

        // Generous 3:4 steel notice frame (272x368 = 136x184 @ 2x)
        Raylib.DrawRectangle(rx - 8, ry - 8, RightPosterW + 16, RightPosterH + 16, Palette.OutlineVoid);
        Raylib.DrawRectangleLines(rx - 8, ry - 8, RightPosterW + 16, RightPosterH + 16,
            rightHover ? Palette.CrtAmberPrimary : Palette.OxidizedBronzeWorn);
        Raylib.DrawRectangleLines(rx - 4, ry - 4, RightPosterW + 8, RightPosterH + 8, Palette.WeatheredGunmetalEdge);

        // Corner mounting brackets
        int[][] corners =
        [
            [rx - 8, ry - 8],
            [rx + RightPosterW, ry - 8],
            [rx - 8, ry + RightPosterH],
            [rx + RightPosterW, ry + RightPosterH]
        ];
        for (int i = 0; i < corners.Length; i++)
        {
            Raylib.DrawRectangle(corners[i][0], corners[i][1], 8, 8, Palette.OxidizedBronzeShadow);
        }

        Color backing = inBrownoutBlackout ? new Color(22, 26, 32, 255) : Palette.WeatheredGunmetalMid;
        if (_ridePlan.RightPoster != null)
        {
            DrawPosterSlotGraphic(_ridePlan.RightPoster, rx, ry, RightPosterW, RightPosterH, applyDiagonalTear: false, backing);
        }

        if (rightHover)
        {
            Raylib.DrawRectangleLines(rx - 2, ry - 2, RightPosterW + 4, RightPosterH + 4, Palette.CrtAmberPrimary);
            UiText.Draw("[CLICK TO INSPECT]", rx + 62, ry + RightPosterH + 14, 10, Palette.CrtAmberPrimary);
        }
        else
        {
            // Diegetic stamped unit plate below notice frame
            int plateY = ry + RightPosterH + 22;
            Raylib.DrawRectangle(rx + 16, plateY, RightPosterW - 32, 32, Palette.OutlineVoid);
            Raylib.DrawRectangleLines(rx + 16, plateY, RightPosterW - 32, 32, Palette.WeatheredGunmetalEdge);
            UiText.Draw("HOISTWAY 04-B // DECK 4-1", rx + 34, plateY + 11, 10, Palette.WeatheredGunmetalEdge);
        }
    }

    private void DrawEnterBoothButton(VirtualMouseState mouse)
    {
        var eb = EnterBoothButtonRect;
        bool hover = !_isModalOpen && mouse.IsHit(eb.X, eb.Y, eb.W, eb.H);

        Raylib.DrawRectangle(eb.X - 4, eb.Y - 4, eb.W + 8, eb.H + 8, Palette.DeepSpaceVoid);
        Raylib.DrawRectangle(eb.X, eb.Y, eb.W, eb.H, hover ? Palette.OxidizedBronzeShadow : Palette.OutlineVoid);
        Raylib.DrawRectangleLines(eb.X, eb.Y, eb.W, eb.H, hover ? Palette.CrtAmberPrimary : Palette.ClearanceTeal);
        Raylib.DrawRectangleLines(eb.X + 2, eb.Y + 2, eb.W - 4, eb.H - 4,
            hover ? Palette.OxidizedBronzeWorn : Palette.WeatheredGunmetalEdge);

        const string rawLabel = "[ ENTER BOOTH 04 ]";
        string label = UiText.TruncateToWidth(rawLabel, 14, eb.W - 16, denseRow: true);
        int lw = UiText.MeasureWidth(label, 14, denseRow: true);
        UiText.Draw(label, eb.X + Math.Max(8, (eb.W - lw) / 2), eb.Y + 17, 14,
            hover ? Palette.CrtAmberPrimary : Palette.ClearanceTeal, denseRow: true);
    }

    private void DrawPaCaptionBar(string text, bool isEmergency)
    {
        const int barW = 920;
        const int barX = (Constants.VirtualWidth - barW) / 2;
        const int barY = 638;
        const int barH = 68;

        Color border = isEmergency ? Palette.AlertCrimson : Palette.CrtAmberPrimary;
        Raylib.DrawRectangle(barX, barY, barW, barH, new Color(8, 11, 16, 240));
        Raylib.DrawRectangleLines(barX, barY, barW, barH, border);
        Raylib.DrawRectangleLines(barX + 2, barY + 2, barW - 4, barH - 4,
            isEmergency ? Palette.BrownDwarfGlowRim : Palette.OxidizedBronzeWorn);

        string tag = isEmergency ? "PA // EMERGENCY" : "PA // STATION";
        UiText.Draw(tag, barX + 14, barY + 10, 10, border);

        List<string> lines = UiText.Wrap(text, 12, barW - 32, maxLines: 2);
        for (int i = 0; i < lines.Count; i++)
        {
            UiText.Draw(lines[i], barX + 14, barY + 26 + i * 18, 12,
                isEmergency ? Palette.CrtAmberPrimary : Palette.FromHex("#e8dcc5"));
        }
    }

    private void DrawPosterInspectionModal(VirtualMouseState mouse, LiftPosterEntry poster)
    {
        // Dim background over paused lift
        Raylib.DrawRectangle(0, 0, Constants.VirtualWidth, Constants.VirtualHeight, new Color(8, 11, 16, 206));

        Raylib.DrawRectangle(ModalX, ModalY, ModalW, ModalH, Palette.OutlineVoid);
        Raylib.DrawRectangleLines(ModalX, ModalY, ModalW, ModalH, Palette.CrtAmberPrimary);
        Raylib.DrawRectangleLines(ModalX + 2, ModalY + 2, ModalW - 4, ModalH - 4, Palette.OxidizedBronzeWorn);

        // Header strip
        Raylib.DrawRectangle(ModalX + 4, ModalY + 4, ModalW - 8, 32, Palette.OxidizedBronzeShadow);
        UiText.Draw(UiText.TruncateToWidth($"NOTICE INSPECTION // {poster.Title}", 12, ModalW - 64, denseRow: true),
            ModalX + 16, ModalY + 13, 12, Palette.CrtAmberPrimary, denseRow: true);

        // Close [X] button
        var closeRect = ModalCloseButtonRect;
        bool closeHover = mouse.IsHit(closeRect.X, closeRect.Y, closeRect.W, closeRect.H);
        Raylib.DrawRectangle(closeRect.X, closeRect.Y, closeRect.W, closeRect.H,
            closeHover ? Palette.AlertCrimson : Palette.WeatheredGunmetalMid);
        Raylib.DrawRectangleLines(closeRect.X, closeRect.Y, closeRect.W, closeRect.H,
            closeHover ? Palette.CrtAmberPrimary : Palette.WeatheredGunmetalEdge);
        UiText.Draw("X", closeRect.X + 8, closeRect.Y + 6, 10, closeHover ? Palette.OutlineVoid : Palette.CrtAmberPrimary);

        // Large 272x368 poster artwork on left side of modal
        int artX = ModalX + 24;
        int artY = ModalY + 58;
        Raylib.DrawRectangle(artX - 2, artY - 2, RightPosterW + 4, RightPosterH + 4, Palette.WeatheredGunmetalEdge);
        bool isTornFtc = string.Equals(poster.Id, "ftc_torn", StringComparison.OrdinalIgnoreCase);
        DrawPosterSlotGraphic(poster, artX, artY, RightPosterW, RightPosterH, applyDiagonalTear: isTornFtc, Palette.DeepSpaceVoid);

        // Headline, Body, Footer on right side of modal
        int textX = ModalX + 316;
        int textW = ModalW - 340;
        int curY = ModalY + 62;

        List<string> headLines = UiText.Wrap(poster.Headline, 14, textW, maxLines: 4);
        for (int i = 0; i < headLines.Count; i++)
        {
            UiText.Draw(headLines[i], textX, curY, 14, Palette.CrtAmberPrimary);
            curY += 20;
        }

        curY += 6;
        Raylib.DrawLine(textX, curY, textX + textW, curY, Palette.WeatheredGunmetalEdge);
        curY += 14;

        List<string> bodyLines = UiText.Wrap(poster.Body, 12, textW, maxLines: 8);
        for (int i = 0; i < bodyLines.Count; i++)
        {
            UiText.Draw(bodyLines[i], textX, curY, 12, Palette.FromHex("#e8dcc5"));
            curY += 18;
        }

        // Footer stamp
        int footerY = ModalY + 342;
        Raylib.DrawLine(textX, footerY - 10, textX + textW, footerY - 10, Palette.WeatheredGunmetalMid);
        List<string> footerLines = UiText.Wrap(poster.Footer, 10, textW, maxLines: 2, denseRow: true);
        for (int i = 0; i < footerLines.Count; i++)
        {
            UiText.Draw(footerLines[i], textX, footerY + i * 14, 10, Palette.ClearanceTeal, denseRow: true);
        }

        // Optional [PEEK UNDERNEATH] toggle when viewing the Day 12+ left over-pasted slot
        if (CanPeekUnderneath)
        {
            var peekRect = ModalPeekButtonRect;
            bool peekHover = mouse.IsHit(peekRect.X, peekRect.Y, peekRect.W, peekRect.H);
            Raylib.DrawRectangle(peekRect.X, peekRect.Y, peekRect.W, peekRect.H,
                peekHover ? Palette.OxidizedBronzeShadow : Palette.WeatheredGunmetalMid);
            Raylib.DrawRectangleLines(peekRect.X, peekRect.Y, peekRect.W, peekRect.H,
                peekHover ? Palette.CrtAmberPrimary : Palette.ClearanceTeal);
            string peekLabel = _modalPeekingUnderneath
                ? "[BACK TO TOP NOTICE]"
                : "[PEEK UNDERNEATH]";
            int pw = UiText.MeasureWidth(peekLabel, 10, denseRow: true);
            UiText.Draw(peekLabel, peekRect.X + Math.Max(8, (peekRect.W - pw) / 2), peekRect.Y + 10, 10,
                peekHover ? Palette.CrtAmberPrimary : Palette.ClearanceTeal, denseRow: true);
        }

        const string hint = "LIFT PAUSED  |  CLICK OUTSIDE OR PRESS [ESC] TO RESUME";
        int hw = UiText.MeasureWidth(hint, 10, denseRow: true);
        UiText.Draw(hint, ModalX + (ModalW - hw) / 2, ModalY + ModalH - 22, 10, Palette.CrtAmberDimmed, denseRow: true);
    }

    private void DrawPosterSlotGraphic(
        LiftPosterEntry poster,
        int x,
        int y,
        int w,
        int h,
        bool applyDiagonalTear,
        Color exposedBackingColor)
    {
        Texture2D tex = default;
        if (!AssetManager.TryGetTexture(poster.AssetKey, out tex) || tex.Id == 0)
        {
            EnsureFallbackPosterTextures();
            _fallbackPosterTextures.TryGetValue(poster.FallbackTheme, out tex);
        }

        if (tex.Id != 0)
        {
            Rectangle src = new(0, 0, tex.Width, tex.Height);
            Rectangle dst = new(x, y, w, h);
            Raylib.DrawTexturePro(tex, src, dst, Vector2.Zero, 0f, Color.White);
        }
        else
        {
            Raylib.DrawRectangle(x, y, w, h, Palette.WeatheredGunmetalMid);
        }

        if (applyDiagonalTear)
        {
            DrawJaggedDiagonalTearOverlay(x, y, w, h, exposedBackingColor);
        }
    }

    private static void DrawJaggedDiagonalTearOverlay(int x, int y, int w, int h, Color backingColor)
    {
        // Deterministic 2px-stepped jagged tear cutting away the lower-right diagonal half
        // so both drop-in PNGs and procedural fallbacks expose the steel plate underneath.
        const int step = 4;
        Color tearPaper = Palette.FromHex("#dcd7c9");
        Color tearShade = Palette.FromHex("#827d6e");

        for (int row = 0; row < h; row += step)
        {
            float t = row / (float)h;
            if (t < 0.28f)
                continue;

            float diagNorm = 1.0f - (t - 0.28f) / 0.72f * 0.68f;
            int jag = (((row / step) * 7 + 3) % 5 - 2) * 2;
            int cutX = Math.Clamp((int)(MathF.Round((w * diagNorm + jag) / 2f) * 2), 20, w - 4);
            int spanW = w - cutX;
            if (spanW <= 0)
                continue;

            int stripH = Math.Min(step, h - row);
            // Exposed steel plate backing
            Raylib.DrawRectangle(x + cutX, y + row, spanW, stripH, backingColor);
            // Subtle horizontal steel seam visible behind the torn poster
            if (row == h / 2 || row == h / 2 + step)
            {
                Raylib.DrawRectangle(x + cutX, y + row, spanW, 2, Palette.OutlineVoid);
            }
            // Crisp jagged torn paper lip
            Raylib.DrawRectangle(x + cutX - 4, y + row, 4, stripH, tearShade);
            Raylib.DrawRectangle(x + cutX - 2, y + row, 2, stripH, tearPaper);
        }
    }

    private void EnsureFallbackPosterTextures()
    {
        foreach (LiftFallbackTheme theme in Enum.GetValues<LiftFallbackTheme>())
        {
            if (_fallbackPosterTextures.TryGetValue(theme, out Texture2D existing) && existing.Id != 0)
                continue;

            PixelBuffer buf = RenderProceduralPosterBuffer(theme);
            _fallbackPosterTextures[theme] = buf.ToTexture2D();
        }
    }

    private void UnloadFallbackPosterTextures()
    {
        foreach (LiftFallbackTheme theme in _fallbackPosterTextures.Keys.ToList())
        {
            Texture2D tex = _fallbackPosterTextures[theme];
            PixelBuffer.UnloadTexture(ref tex);
        }
        _fallbackPosterTextures.Clear();
    }

    internal static PixelBuffer RenderProceduralPosterBuffer(LiftFallbackTheme theme)
    {
        PixelBuffer buf = new(PosterArtNativeW, PosterArtNativeH);
        switch (theme)
        {
            case LiftFallbackTheme.FtcScraped:
                RenderFtcScrapedPoster(buf);
                break;
            case LiftFallbackTheme.BrengopYellow:
                RenderBrengopYellowPoster(buf);
                break;
            case LiftFallbackTheme.FlareAmber:
                RenderFlareAmberPoster(buf);
                break;
            case LiftFallbackTheme.KordaniRed:
                RenderKordaniRedPoster(buf);
                break;
            case LiftFallbackTheme.AmberWarning:
                RenderAmberWarningPoster(buf);
                break;
            case LiftFallbackTheme.KordaniMonochrome:
                RenderKordaniMonochromePoster(buf);
                break;
        }
        return buf;
    }

    private static void RenderFtcScrapedPoster(PixelBuffer buf)
    {
        buf.FillRect(0, 0, PosterArtNativeW, PosterArtNativeH, (px, py) =>
            Dither.SampleRamp(px, py, Palette.FarLinePrimaryCreamRamp, 0.72f - py / 340f));

        // Retro navy orbital gate arch
        buf.FillRect(6, 6, PosterArtNativeW - 12, 22, Palette.FarLineAccentNavyRamp[1]);
        buf.FillEllipse(68, 92, 42, 42, (_, _, _, _, d) =>
            d > 0.72f ? Palette.FarLineAccentNavyRamp[2] : null);
        buf.FillRect(22, 92, 92, 44, Palette.FarLinePrimaryCreamRamp[2]);

        // Streamlined shuttle silhouette piercing arch
        (int X, int Y)[] shuttle = [(68, 34), (80, 74), (92, 108), (68, 100), (44, 108), (56, 74)];
        buf.FillPoly(shuttle, (px, py) => Dither.SampleRamp(px, py, Palette.FarLineAccentNavyRamp, 0.78f));

        // Gouged scraper scratches & rust streaks
        for (int i = 0; i < 6; i++)
        {
            int sy = 22 + i * 24;
            buf.DrawLine(10 + (i * 9) % 24, sy, 106 - (i * 7) % 20, sy + 14, Palette.HexOxidizedBronzeShadow);
            buf.DrawLine(12 + (i * 9) % 24, sy + 2, 104 - (i * 7) % 20, sy + 16, Palette.HexWeatheredGunmetalMid);
        }

        // Crooked blank mustard-yellow takeover sticker on lower left
        buf.FillRect(14, 134, 48, 28, (px, py) => Dither.SampleRamp(px, py, Palette.BrengopPrimaryGrossYellowRamp, 0.75f));
        buf.DrawLine(14, 134, 62, 134, Palette.HexOutlineVoid);
        buf.DrawLine(14, 162, 62, 162, Palette.HexOutlineVoid);
        buf.FillRect(2, 2, PosterArtNativeW - 4, 2, Palette.HexOutlineVoid);
    }

    private static void RenderBrengopYellowPoster(PixelBuffer buf)
    {
        buf.FillRect(0, 0, PosterArtNativeW, PosterArtNativeH, (px, py) =>
            Dither.SampleRamp(px, py, Palette.BrengopPrimaryGrossYellowRamp, 0.85f - py / 380f));

        // Frame border & header block
        buf.FillRect(6, 6, PosterArtNativeW - 12, 22, Palette.BrengopSecondaryGrimyBrassRamp[0]);
        buf.FillRect(12, 12, PosterArtNativeW - 24, 10, Palette.BrengopPrimaryGrossYellowRamp[3]);

        // Mechanical tariff balance beam & pans
        buf.FillRect(64, 48, 8, 92, Palette.HexOutlineVoid);
        buf.FillRect(46, 136, 44, 12, Palette.BrengopSecondaryGrimyBrassRamp[1]);
        buf.FillRect(24, 54, 88, 6, Palette.HexOutlineVoid);

        // Left pan (bullion ingots) & right pan (dock gate)
        buf.DrawLine(28, 60, 20, 96, Palette.HexOutlineVoid);
        buf.DrawLine(28, 60, 36, 96, Palette.HexOutlineVoid);
        buf.FillRect(14, 96, 28, 6, Palette.HexOutlineVoid);
        buf.FillRect(18, 86, 20, 10, Palette.ZenithTrimPolishedGoldRamp[2]);

        buf.DrawLine(108, 60, 100, 96, Palette.HexOutlineVoid);
        buf.DrawLine(108, 60, 116, 96, Palette.HexOutlineVoid);
        buf.FillRect(94, 96, 28, 6, Palette.HexOutlineVoid);
        buf.FillRect(98, 88, 20, 8, Palette.HexWeatheredGunmetalMid);

        // Open lane chevron bottom band
        buf.FillRect(8, 156, PosterArtNativeW - 16, 20, Palette.BrengopSecondaryGrimyBrassRamp[0]);
        for (int cx = 18; cx < PosterArtNativeW - 26; cx += 22)
        {
            buf.FillRect(cx, 160, 12, 12, Palette.BrengopPrimaryGrossYellowRamp[3]);
        }
    }

    private static void RenderFlareAmberPoster(PixelBuffer buf)
    {
        buf.FillRect(0, 0, PosterArtNativeW, PosterArtNativeH, (px, py) =>
            py > 106 ? Palette.HexBrownDwarfGlowDeep : Palette.HexDeepSpaceVoid);

        // Brown Dwarf lower-horizon arc
        buf.FillEllipse(68, 166, 86, 62, (px, py, _, _, dist) =>
            Dither.SampleRamp(px, py, [Palette.HexBrownDwarfGlowDeep, Palette.HexBrownDwarfGlowRim, Palette.HexCrtAmberDimmed, Palette.HexCrtAmberPrimary], 1.0f - dist));

        // Magnetic flare loop arcs
        for (int r = 0; r < 3; r++)
        {
            int rx = 34 + r * 14;
            int ry = 28 + r * 12;
            buf.FillEllipse(68, 114, rx, ry, (_, _, _, _, d) =>
                d > 0.84f && d < 0.98f ? (r == 0 ? Palette.HexCrtAmberPrimary : Palette.HexCrtAmberDimmed) : null);
        }

        // Orbital outer comm buoy silhouette & broken signal chevrons
        buf.FillRect(58, 36, 20, 32, Palette.HexWeatheredGunmetalEdge);
        buf.FillRect(64, 20, 8, 16, Palette.HexOxidizedBronzeWorn);
        buf.DrawLine(34, 48, 56, 48, Palette.HexCrtAmberPrimary);
        buf.DrawLine(80, 48, 102, 48, Palette.HexCrtAmberPrimary);
        buf.FillRect(66, 16, 4, 4, Palette.HexAlertCrimson);

        // Bottom advisory bar
        buf.FillRect(6, 162, PosterArtNativeW - 12, 16, Palette.HexOutlineVoid);
        buf.FillRect(10, 166, PosterArtNativeW - 20, 8, Palette.HexCrtAmberDimmed);
    }

    private static void RenderKordaniRedPoster(PixelBuffer buf)
    {
        buf.FillRect(0, 0, PosterArtNativeW, PosterArtNativeH, Palette.KordaniSecondaryDarkSlateRamp[0]);
        buf.FillRect(6, 6, PosterArtNativeW - 12, PosterArtNativeH - 12, (px, py) =>
            Dither.SampleRamp(px, py, Palette.KordaniSecondaryDarkSlateRamp, 0.45f));

        // Red hazard bars top & bottom
        for (int hx = 8; hx < PosterArtNativeW - 20; hx += 20)
        {
            buf.FillRect(hx, 8, 10, 14, Palette.HexAlertCrimson);
            buf.FillRect(hx, PosterArtNativeH - 22, 10, 14, Palette.HexAlertCrimson);
        }

        // Tribunal eye/camera reticle over prohibited conduit/slate symbol
        buf.FillEllipse(68, 64, 34, 22, Palette.HexAlertCrimson);
        buf.FillEllipse(68, 64, 22, 14, Palette.FarLinePrimaryCreamRamp[3]);
        buf.FillEllipse(68, 64, 9, 9, Palette.HexOutlineVoid);

        // Crossed-out slate silhouette below
        buf.FillRect(48, 104, 40, 44, Palette.KordaniSecondaryDarkSlateRamp[2]);
        buf.FillRect(54, 112, 28, 22, Palette.HexOutlineVoid);
        buf.DrawLine(42, 100, 94, 152, Palette.HexAlertCrimson);
        buf.DrawLine(43, 100, 95, 152, Palette.HexAlertCrimson);
        buf.DrawLine(94, 100, 42, 152, Palette.HexAlertCrimson);
        buf.DrawLine(95, 100, 43, 152, Palette.HexAlertCrimson);
    }

    private static void RenderAmberWarningPoster(PixelBuffer buf)
    {
        buf.FillRect(0, 0, PosterArtNativeW, PosterArtNativeH, Palette.MiningGuildPrimaryCharcoalRamp[1]);

        // Caution stripes top & bottom
        for (int hx = 6; hx < PosterArtNativeW - 16; hx += 16)
        {
            buf.FillRect(hx, 6, 8, 12, Palette.HexCrtAmberPrimary);
            buf.FillRect(hx, PosterArtNativeH - 18, 8, 12, Palette.HexCrtAmberPrimary);
        }

        // Large analog overload dial gauge
        buf.FillEllipse(68, 80, 44, 44, Palette.HexOutlineVoid);
        buf.FillEllipse(68, 80, 38, 38, (px, py, dx, dy, dist) =>
        {
            if (dist < 0.72f)
                return Palette.MiningGuildPrimaryCharcoalRamp[0];
            if (dx > 0.15f && dy < 0.45f)
                return Palette.HexAlertCrimson;
            return Palette.HexCrtAmberPrimary;
        });

        // Pinned needle into red danger arc
        buf.DrawLine(68, 80, 96, 56, Palette.FarLinePrimaryCreamRamp[3]);
        buf.DrawLine(68, 81, 96, 57, Palette.FarLinePrimaryCreamRamp[3]);
        buf.FillEllipse(68, 80, 5, 5, Palette.HexCrtAmberPrimary);

        // Stark lightning bolt below gauge
        (int X, int Y)[] bolt = [(72, 124), (54, 146), (68, 146), (60, 164), (84, 140), (70, 140)];
        buf.FillPoly(bolt, Palette.HexCrtAmberPrimary);
    }

    private static void RenderKordaniMonochromePoster(PixelBuffer buf)
    {
        buf.FillRect(0, 0, PosterArtNativeW, PosterArtNativeH, (px, py) =>
            Dither.SampleRamp(px, py, Palette.KordaniPrimaryBlueGreenRamp, 0.55f - py / 420f));

        // Stern Constructivist chevrons & winged iron padlock crest
        buf.FillRect(8, 8, PosterArtNativeW - 16, 16, Palette.KordaniSecondaryDarkSlateRamp[0]);
        buf.FillRect(8, 152, PosterArtNativeW - 16, 22, Palette.HexAlertCrimson);

        // Winged geometric bars
        buf.FillRect(16, 48, 104, 12, Palette.FarLinePrimaryCreamRamp[3]);
        buf.FillRect(26, 64, 84, 10, Palette.KordaniPrimaryBlueGreenRamp[3]);

        // Heavy padlock over freighter hull silhouette
        buf.FillEllipse(68, 84, 18, 18, (_, _, _, _, d) =>
            d > 0.65f ? Palette.FarLinePrimaryCreamRamp[3] : null);
        buf.FillRect(46, 86, 44, 40, Palette.KordaniSecondaryDarkSlateRamp[0]);
        buf.FillRect(50, 90, 36, 32, Palette.KordaniSecondaryDarkSlateRamp[2]);
        buf.FillRect(64, 98, 8, 14, Palette.HexAlertCrimson);

        // Freighter silhouette across lower third
        (int X, int Y)[] hull = [(20, 138), (52, 128), (114, 128), (118, 144), (24, 144)];
        buf.FillPoly(hull, Palette.HexOutlineVoid);
    }
}
