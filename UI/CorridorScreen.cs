using System.Numerics;
using Raylib_cs;
using SubspaceProtocols.Core;
using SubspaceProtocols.Data;
using SubspaceProtocols.Procedural;
using SubspaceProtocols.Simulation;

namespace SubspaceProtocols.UI;

/// <summary>
/// Interactive Morning-Only 1280x720 Side-Scrolling Station Concourse bridging Quarters -> Booth 04.
/// Features 4 labeled back-wall zones with floating internal-thought banners, clickable wall posters
/// from data/corridor_posters.json, passing crew silhouettes with ambient barks from data/corridor_barks.json,
/// ConfigFlags-driven lighting/quarantine/trooper deterioration, and crisp 3x CorridorSpriteRenderer sprites.
/// </summary>
public sealed class CorridorScreen : IScreen
{
    public const float WorldWidth = 2400f;
    public const float StartPlayerX = 116f;
    public const float AirlockTriggerX = 2216f;
    public const float WalkSpeedPxPerSec = 232f;

    public sealed record CorridorZoneSpec(
        int ZoneIndex,
        string Label,
        int StartX,
        int EndX,
        string ThoughtText);

    public static readonly CorridorZoneSpec[] Zones =
    [
        new(1, "MAINTENANCE DECKS", 340, 560, "I don't work down there anymore. Need to head to the Docking Ring."),
        new(2, "QUARTERMASTER", 820, 1040, "Probably best to get to work. I'll order food on my terminal tonight."),
        new(3, "BURSAR'S DESK & ADMIN", 1300, 1520, "Closed before third shift. They still deduct berth rent on time."),
        new(4, "SECURITY CHECKPOINT LINE", 1780, 2020, "I'll get thrown out an airlock if I step foot over that line.")
    ];

    private sealed class AmbientCrewWalker
    {
        public float WorldX;
        public float SpeedPxPerSec;
        public CorridorFacing Facing;
        public CorridorSpriteRole Role;
        public PortraitSpecies Species;
        public int Seed;
        public string BarkText = string.Empty;
        public float BarkTimer;
        public readonly Texture2D[] Frames = new Texture2D[5];
    }

    private sealed class WallPosterSlot
    {
        public int WorldX;
        public CorridorPosterEntry Entry = new();
    }

    private readonly ScreenManager _screenManager;
    private readonly GameState _gameState;
    private readonly Core.ConfigFlags _config;

    private float _elapsedSeconds;
    private float _playerWorldX = StartPlayerX;
    private float? _clickWalkTargetX;
    private CorridorFacing _playerFacing = CorridorFacing.Right;
    private bool _isPlayerWalking;
    private float _walkAnimTime;
    private int _cameraX;

    private int _activeZoneIndex;
    private string _activeThoughtText = string.Empty;
    private float _thoughtTimer;
    private readonly HashSet<int> _triggeredZoneIndices = [];

    private CorridorPosterDatabase _posterDb = new();
    private CorridorBarkDatabase _barkDb = new();
    private readonly List<WallPosterSlot> _wallPosters = [];
    private CorridorPosterEntry? _inspectedPoster;

    private readonly List<AmbientCrewWalker> _ambientCrew = [];
    private readonly Texture2D[] _playerRightFrames = new Texture2D[5];
    private readonly Texture2D[] _playerLeftFrames = new Texture2D[5];
    private Texture2D _kordaniGuardTex;
    private bool _spritesBuilt;

    // Organic irregular power-sag state machine when NextDayPowerBrownout / Stoker window is active
    private Random _sagRng = new(1504);
    private float _sagNextGapRemaining;
    private float _sagBurstRemaining;
    private float _sagBurstTotalDuration;
    private int _sagBurstIndex;

    internal bool IsPowerSagBurstActive => _sagBurstRemaining > 0f;
    internal float LastSampledSagGapSeconds { get; private set; }
    internal float LastSampledSagBurstDurationSeconds { get; private set; }

    internal float PlayerWorldX => _playerWorldX;
    internal int ActiveZoneIndex => _activeZoneIndex;
    internal string ActiveThoughtText => _activeThoughtText;
    internal IReadOnlyCollection<int> TriggeredZoneIndices => _triggeredZoneIndices;
    internal IReadOnlyList<CorridorPosterEntry> LoadedWallPosters => _wallPosters.Select(p => p.Entry).ToList();
    internal CorridorPosterEntry? InspectedPoster => _inspectedPoster;
    internal bool CanSkipToBooth => _gameState.Day > 1;
    internal bool IsQuarantineTapeActive => _gameState.Day >= _config.DayUnlockCargoBioScan;
    internal bool IsKordaniCheckpointGuardActive => _gameState.Day >= _config.DayUnlockHostilityDestroy;

    public CorridorScreen(ScreenManager screenManager, GameState gameState, Core.ConfigFlags config)
    {
        _screenManager = screenManager;
        _gameState = gameState;
        _config = config;
    }

    public void OnEnter()
    {
        UnloadCorridorTextures();

        _elapsedSeconds = 0f;
        _playerWorldX = StartPlayerX;
        _clickWalkTargetX = null;
        _playerFacing = CorridorFacing.Right;
        _isPlayerWalking = false;
        _walkAnimTime = 0f;
        _cameraX = 0;

        _activeZoneIndex = 0;
        _activeThoughtText = string.Empty;
        _thoughtTimer = 0f;
        _triggeredZoneIndices.Clear();
        _inspectedPoster = null;

        int seed = (_gameState.RunSeed != 0 ? _gameState.RunSeed : 2026) ^ (_gameState.Day * 7919);
        _sagRng = new Random(seed);
        _sagBurstIndex = 0;
        _sagBurstRemaining = 0f;
        _sagBurstTotalDuration = 0f;
        _sagNextGapRemaining = SampleRandomRange(0.80f, 1.80f);
        LastSampledSagGapSeconds = _sagNextGapRemaining;

        _posterDb = CorridorPosterDatabase.Load();
        _barkDb = CorridorBarkDatabase.Load();
        BuildWallPosters();
        BuildCorridorSprites(seed);

        AudioHooks.Play("corridor_footsteps_loop");
    }

    public void OnExit()
    {
        _inspectedPoster = null;
        UnloadCorridorTextures();
    }

    public bool TryConsumeEscape()
    {
        if (_inspectedPoster != null)
        {
            _inspectedPoster = null;
            AudioHooks.Play("terminal_key_click");
            return true;
        }

        if (CanSkipToBooth)
        {
            CompleteTransitToDestination();
            return true;
        }

        return false;
    }

    internal void SmokeSetPlayerWorldX(float worldX)
    {
        _playerWorldX = Math.Clamp(worldX, 64f, AirlockTriggerX + 20f);
        UpdateCameraPosition();
        CheckZoneTriggers();
    }

    private void CompleteTransitToDestination()
    {
        AudioHooks.Play("bulkhead_door_lock");
        _screenManager.SwitchTo(_screenManager.NextCorridorDestination);
    }

    private void BuildWallPosters()
    {
        _wallPosters.Clear();
        List<CorridorPosterEntry> selected = _posterDb.SelectActivePosters(_gameState, _config, maxCount: 3);
        int[] posterXs = [660, 1150, 1630];
        for (int i = 0; i < selected.Count && i < posterXs.Length; i++)
        {
            _wallPosters.Add(new WallPosterSlot
            {
                WorldX = posterXs[i],
                Entry = selected[i]
            });
        }
    }

    private void BuildCorridorSprites(int seed)
    {
        CorridorSpritesConfig spriteCfg = CorridorSpritesConfig.Load();
        int playerSeed = spriteCfg.LockedPlayerCharacter.Seed > 0 ? spriteCfg.LockedPlayerCharacter.Seed : 4041;
        PortraitSpecies playerSpecies = PortraitRenderer.ParseSpecies(spriteCfg.LockedPlayerCharacter.Species);

        CorridorSpriteRenderOptions baseRight = new()
        {
            Seed = playerSeed,
            Species = playerSpecies,
            Role = CorridorSpriteRole.PlayerDeck4Worker,
            Facing = CorridorFacing.Right,
            AnimMode = CorridorAnimMode.Idle,
            WalkFrame = 0
        };
        _playerRightFrames[0] = CorridorSpriteRenderer.RenderTexture(baseRight);
        _playerLeftFrames[0] = CorridorSpriteRenderer.RenderTexture(baseRight with { Facing = CorridorFacing.Left });
        for (int f = 0; f < 4; f++)
        {
            _playerRightFrames[f + 1] = CorridorSpriteRenderer.RenderTexture(baseRight with
            {
                AnimMode = CorridorAnimMode.Walk,
                WalkFrame = f
            });
            _playerLeftFrames[f + 1] = CorridorSpriteRenderer.RenderTexture(baseRight with
            {
                Facing = CorridorFacing.Left,
                AnimMode = CorridorAnimMode.Walk,
                WalkFrame = f
            });
        }

        _ambientCrew.Clear();
        (CorridorSpriteRole Role, PortraitSpecies Species, float StartX, float Speed)[] crewSpecs =
        [
            (CorridorSpriteRole.Deck4Laborer, PortraitSpecies.Human, 980f, -44f),
            (_gameState.Day >= _config.DayUnlockCargoBioScan ? CorridorSpriteRole.BrengopClerk : CorridorSpriteRole.OffDutyCaptain,
             _gameState.Day >= _config.DayUnlockCargoBioScan ? PortraitSpecies.Brengop : PortraitSpecies.Klaasari,
             1690f, -38f)
        ];

        for (int i = 0; i < crewSpecs.Length; i++)
        {
            var spec = crewSpecs[i];
            int npcSeed = Math.Abs(seed + (i + 1) * 317) % 89999 + 1000;
            AmbientCrewWalker walker = new()
            {
                WorldX = spec.StartX,
                SpeedPxPerSec = spec.Speed,
                Facing = CorridorFacing.Left,
                Role = spec.Role,
                Species = spec.Species,
                Seed = npcSeed,
                BarkText = _barkDb.PickBarkForRole(_gameState, _config, spec.Role, i * 13),
                BarkTimer = 1.6f + i * 2.2f
            };
            CorridorSpriteRenderOptions opt = new()
            {
                Seed = npcSeed,
                Species = spec.Species,
                Role = spec.Role,
                Facing = CorridorFacing.Left,
                AnimMode = CorridorAnimMode.Idle
            };
            walker.Frames[0] = CorridorSpriteRenderer.RenderTexture(opt);
            for (int f = 0; f < 4; f++)
            {
                walker.Frames[f + 1] = CorridorSpriteRenderer.RenderTexture(opt with
                {
                    AnimMode = CorridorAnimMode.Walk,
                    WalkFrame = f
                });
            }
            _ambientCrew.Add(walker);
        }

        if (IsKordaniCheckpointGuardActive)
        {
            _kordaniGuardTex = CorridorSpriteRenderer.RenderTexture(new CorridorSpriteRenderOptions
            {
                Seed = 7701 + _gameState.Day,
                Species = PortraitSpecies.Kordani,
                Role = CorridorSpriteRole.KordaniSentry,
                Facing = CorridorFacing.Left,
                AnimMode = CorridorAnimMode.Idle
            });
        }

        _spritesBuilt = true;
    }

    private void UnloadCorridorTextures()
    {
        for (int i = 0; i < _playerRightFrames.Length; i++)
            PixelBuffer.UnloadTexture(ref _playerRightFrames[i]);
        for (int i = 0; i < _playerLeftFrames.Length; i++)
            PixelBuffer.UnloadTexture(ref _playerLeftFrames[i]);

        foreach (AmbientCrewWalker w in _ambientCrew)
        {
            for (int i = 0; i < w.Frames.Length; i++)
                PixelBuffer.UnloadTexture(ref w.Frames[i]);
        }
        _ambientCrew.Clear();

        PixelBuffer.UnloadTexture(ref _kordaniGuardTex);
        _spritesBuilt = false;
    }

    private float SampleRandomRange(float min, float max) =>
        min + (float)_sagRng.NextDouble() * (max - min);

    public void Update(float deltaTime, VirtualMouseState mouse)
    {
        float dt = Math.Clamp(deltaTime, 0f, 0.1f);
        _elapsedSeconds += dt;
        UpdatePowerSagState(dt);

        if (_thoughtTimer > 0f)
        {
            _thoughtTimer = Math.Max(0f, _thoughtTimer - dt);
        }

        // Ambient crew silhouettes walk opposite (right-to-left) and cycle short barks
        foreach (AmbientCrewWalker w in _ambientCrew)
        {
            w.WorldX += w.SpeedPxPerSec * dt;
            if (w.WorldX < 180f)
            {
                w.WorldX = 2040f;
            }
            w.BarkTimer -= dt;
            if (w.BarkTimer <= -3.2f)
            {
                w.BarkTimer = 4.2f;
            }
        }

        if (_inspectedPoster != null)
        {
            if (Raylib.IsKeyPressed(KeyboardKey.Space) ||
                Raylib.IsKeyPressed(KeyboardKey.Enter) ||
                (mouse.LeftPressed && !mouse.IsHit(320, 120, 640, 460)) ||
                (mouse.LeftPressed && mouse.IsHit(920, 128, 32, 24)))
            {
                _inspectedPoster = null;
                AudioHooks.Play("terminal_key_click");
            }
            return;
        }

        // Day 2+ subtle skip-to-booth shortcut
        if (CanSkipToBooth && Raylib.IsKeyPressed(KeyboardKey.Tab))
        {
            CompleteTransitToDestination();
            return;
        }

        if (CanSkipToBooth && mouse.LeftPressed && mouse.IsHit(1040, 10, 224, 24))
        {
            CompleteTransitToDestination();
            return;
        }

        // Mouse interactions inside corridor (posters, airlock button, zone click, or click-to-walk)
        if (mouse.LeftPressed && mouse.IsInsideViewport && mouse.Y >= 86 && mouse.Y <= 634)
        {
            int clickWorldX = mouse.X + _cameraX;

            // 1. Check clickable wall posters
            for (int i = 0; i < _wallPosters.Count; i++)
            {
                int px = _wallPosters[i].WorldX - _cameraX;
                if (mouse.IsHit(px - 4, 290, 68, 86))
                {
                    _inspectedPoster = _wallPosters[i].Entry;
                    _clickWalkTargetX = null;
                    AudioHooks.Play("terminal_key_confirm");
                    return;
                }
            }

            // 2. Check Docking Ring Airlock button at far right
            int airlockScreenX = 2200 - _cameraX;
            if (mouse.IsHit(airlockScreenX, 270, 148, 224))
            {
                if (Math.Abs(_playerWorldX - AirlockTriggerX) <= 180f)
                {
                    CompleteTransitToDestination();
                    return;
                }
                _clickWalkTargetX = AirlockTriggerX + 8f;
            }
            else
            {
                // 3. Clicking a zone alcove shows its thought immediately AND walks toward it
                foreach (CorridorZoneSpec z in Zones)
                {
                    if (clickWorldX >= z.StartX && clickWorldX <= z.EndX && mouse.Y >= 190 && mouse.Y <= 490)
                    {
                        TriggerZoneThought(z);
                        break;
                    }
                }
                _clickWalkTargetX = Math.Clamp(clickWorldX, 72f, AirlockTriggerX + 12f);
            }
        }

        // Keyboard movement overrides click-to-walk
        bool moveRight = Raylib.IsKeyDown(KeyboardKey.D) || Raylib.IsKeyDown(KeyboardKey.Right);
        bool moveLeft = Raylib.IsKeyDown(KeyboardKey.A) || Raylib.IsKeyDown(KeyboardKey.Left);

        float moveDir = 0f;
        if (moveRight && !moveLeft)
        {
            moveDir = 1f;
            _clickWalkTargetX = null;
        }
        else if (moveLeft && !moveRight)
        {
            moveDir = -1f;
            _clickWalkTargetX = null;
        }
        else if (_clickWalkTargetX.HasValue)
        {
            float diff = _clickWalkTargetX.Value - _playerWorldX;
            if (MathF.Abs(diff) <= 6f)
            {
                _clickWalkTargetX = null;
            }
            else
            {
                moveDir = MathF.Sign(diff);
            }
        }

        _isPlayerWalking = MathF.Abs(moveDir) > 0.01f;
        if (_isPlayerWalking)
        {
            _playerFacing = moveDir > 0f ? CorridorFacing.Right : CorridorFacing.Left;
            _playerWorldX = Math.Clamp(_playerWorldX + moveDir * WalkSpeedPxPerSec * dt, 72f, AirlockTriggerX + 16f);
            _walkAnimTime += dt;
        }

        UpdateCameraPosition();
        CheckZoneTriggers();

        if (_playerWorldX >= AirlockTriggerX)
        {
            CompleteTransitToDestination();
        }
    }

    private void UpdateCameraPosition()
    {
        float targetCam = _playerWorldX - Constants.VirtualWidth * 0.36f;
        _cameraX = Math.Clamp((int)MathF.Round(targetCam), 0, (int)WorldWidth - Constants.VirtualWidth);
    }

    private void CheckZoneTriggers()
    {
        for (int i = 0; i < Zones.Length; i++)
        {
            CorridorZoneSpec z = Zones[i];
            if (_playerWorldX >= z.StartX && _playerWorldX <= z.EndX)
            {
                if (_activeZoneIndex != z.ZoneIndex)
                {
                    TriggerZoneThought(z);
                }
                return;
            }
        }
    }

    private void TriggerZoneThought(CorridorZoneSpec z)
    {
        _activeZoneIndex = z.ZoneIndex;
        _activeThoughtText = z.ThoughtText;
        _thoughtTimer = 4.6f;
        _triggeredZoneIndices.Add(z.ZoneIndex);
    }

    private bool IsBrownoutFlickerWindowActive() =>
        _gameState.NextDayPowerBrownout ||
        _gameState.StokerOverloadedToday ||
        (_gameState.Day >= _config.DayUnlockStoker && _gameState.Day < _config.DayUnlockCargoBioScan);

    private void UpdatePowerSagState(float deltaTime)
    {
        if (!IsBrownoutFlickerWindowActive() || deltaTime <= 0f)
        {
            _sagBurstRemaining = 0f;
            return;
        }

        float rem = deltaTime;
        while (rem > 0f)
        {
            if (_sagBurstRemaining > 0f)
            {
                float step = Math.Min(rem, _sagBurstRemaining);
                _sagBurstRemaining -= step;
                rem -= step;
                if (_sagBurstRemaining <= 0.0001f)
                {
                    _sagBurstRemaining = 0f;
                    _sagNextGapRemaining = SampleRandomRange(0.80f, 1.80f);
                    LastSampledSagGapSeconds = _sagNextGapRemaining;
                }
            }
            else
            {
                float step = Math.Min(rem, _sagNextGapRemaining);
                _sagNextGapRemaining -= step;
                rem -= step;
                if (_sagNextGapRemaining <= 0.0001f)
                {
                    _sagBurstIndex++;
                    _sagBurstTotalDuration = SampleRandomRange(0.15f, 0.45f);
                    _sagBurstRemaining = _sagBurstTotalDuration;
                    LastSampledSagBurstDurationSeconds = _sagBurstTotalDuration;
                }
            }
        }
    }

    public void DrawVirtual(VirtualMouseState mouse)
    {
        Raylib.ClearBackground(Palette.OutlineVoid);

        const int stripY = (Constants.VirtualHeight - Constants.CorridorHeight) / 2; // 86
        const int stripH = Constants.CorridorHeight; // 548
        const int ceilH = 84;
        const int floorY = stripY + stripH - 124; // 510

        bool stokerBrownout = IsBrownoutFlickerWindowActive();
        bool lightsFlickerOff = false;
        if (stokerBrownout && _sagBurstRemaining > 0f && _sagBurstTotalDuration > 0.001f)
        {
            float burstFrac = 1.0f - (_sagBurstRemaining / _sagBurstTotalDuration);
            lightsFlickerOff = (_sagBurstIndex % 2 == 0)
                ? (burstFrac < 0.42f || burstFrac > 0.64f)
                : (burstFrac < 0.58f || burstFrac > 0.78f);
        }

        // Top HUD Strip (y = 0..86)
        string topText = $"DAY {_gameState.Day:D2} // MORNING TRANSIT  |  SCRIP: {_gameState.PactScrip} SC  |  POCKET: {_gameState.PocketItems.Count}/{_gameState.PocketCapacity}";
        UiText.Draw(topText, 16, 16, 10, Palette.CrtAmberDimmed, denseRow: true);

        if (CanSkipToBooth)
        {
            bool skipHov = mouse.IsHit(1040, 10, 224, 24);
            Raylib.DrawRectangle(1040, 10, 224, 24, skipHov ? Palette.OxidizedBronzeShadow : Palette.WeatheredGunmetalMid);
            Raylib.DrawRectangleLines(1040, 10, 224, 24, skipHov ? Palette.CrtAmberPrimary : Palette.WeatheredGunmetalEdge);
            const string skipLbl = "[TAB / ESC] SKIP TO BOOTH";
            int skw = UiText.MeasureWidth(skipLbl, 10, denseRow: true);
            UiText.Draw(skipLbl, 1040 + (224 - skw) / 2, 17, 10, skipHov ? Palette.CrtAmberPrimary : Palette.CrtAmberDimmed, denseRow: true);
        }

        Raylib.BeginScissorMode(0, stripY, Constants.CorridorWidth, stripH);

        // 1. Backdrop Wall & Parallax Pipe Silhouettes
        Color wallBase = lightsFlickerOff
            ? new Color(13, 15, 19, 255)
            : (stokerBrownout ? new Color(21, 25, 31, 255) : new Color(26, 31, 38, 255));
        Raylib.DrawRectangle(0, stripY, Constants.CorridorWidth, stripH, wallBase);

        int parallaxOffset = (_cameraX * 3) / 5;
        for (int px = -(parallaxOffset % 240); px < Constants.VirtualWidth; px += 240)
        {
            Raylib.DrawRectangle(px + 20, stripY + ceilH, 12, floorY - (stripY + ceilH), new Color(18, 22, 28, 255));
            Raylib.DrawRectangle(px + 140, stripY + ceilH + 26, 200, 6, new Color(19, 23, 30, 255));
            Raylib.DrawRectangle(px + 140, stripY + ceilH + 42, 200, 4, Palette.OxidizedBronzeShadow);
        }

        // Ceiling Conduit Bay & Grated Catwalk Floor
        Color ceilCol = lightsFlickerOff ? new Color(10, 12, 16, 255) : new Color(19, 23, 29, 255);
        Color floorCol = lightsFlickerOff ? new Color(11, 13, 17, 255) : new Color(21, 25, 31, 255);
        Raylib.DrawRectangle(0, stripY, Constants.CorridorWidth, ceilH, ceilCol);
        Raylib.DrawLine(0, stripY + ceilH, Constants.CorridorWidth, stripY + ceilH, Palette.WeatheredGunmetalEdge);
        Raylib.DrawRectangle(0, floorY, Constants.CorridorWidth, stripY + stripH - floorY, floorCol);
        Raylib.DrawLine(0, floorY, Constants.CorridorWidth, floorY, Palette.OxidizedBronzeShadow);

        for (int fy = floorY + 12; fy < stripY + stripH; fy += 14)
        {
            Raylib.DrawLine(0, fy, Constants.CorridorWidth, fy, new Color(15, 19, 24, 255));
        }

        for (int gx = -(_cameraX % 48); gx < Constants.VirtualWidth; gx += 48)
        {
            Raylib.DrawLine(gx, floorY + 2, gx - 16, stripY + stripH, new Color(32, 38, 46, 255));
        }

        // 2. Repeating Ribbed Bulkhead Bays, Overhead Sodium Strip Lights & Brown Dwarf Portholes
        int firstBay = Math.Max(0, (_cameraX / 180) - 1);
        int lastBay = (int)(WorldWidth / 180) + 1;
        for (int b = firstBay; b <= lastBay; b++)
        {
            int bx = b * 180 - _cameraX;
            if (bx > Constants.VirtualWidth + 40 || bx + 180 < -40)
                continue;

            int bayTop = stripY + ceilH;
            int bayH = floorY - bayTop;
            Raylib.DrawRectangle(bx, bayTop, 20, bayH, lightsFlickerOff ? new Color(20, 24, 30, 255) : Palette.WeatheredGunmetalEdge);
            Raylib.DrawRectangleLines(bx, bayTop, 20, bayH, Palette.OutlineVoid);

            Color lampCol = lightsFlickerOff
                ? new Color(40, 26, 12, 255)
                : (stokerBrownout ? Palette.CrtAmberDimmed : Palette.CrtAmberPrimary);
            Raylib.DrawRectangle(bx + 46, stripY + ceilH - 12, 88, 6, lampCol);
            if (!lightsFlickerOff)
            {
                Raylib.DrawRectangle(bx + 54, stripY + ceilH + 1, 72, 28, new Color(255, 184, 77, 14));
            }

            // Portholes on non-alcove bays
            if (b % 3 == 0)
            {
                int portX = bx + 52;
                int portY = bayTop + 34;
                Raylib.DrawRectangle(portX, portY, 74, 118, Palette.DeepSpaceVoid);
                Raylib.DrawRectangle(portX + 2, portY + 62, 70, 54, Palette.BrownDwarfGlowDeep);
                Raylib.DrawLine(portX + 2, portY + 62, portX + 71, portY + 62, Palette.BrownDwarfGlowRim);
                Raylib.DrawRectangleLines(portX, portY, 74, 118, Palette.OxidizedBronzeWorn);
            }
        }

        // 3. Habitat Ring Hatch (Far Left, X = 44) & 4 Back-Wall Zones + Docking Ring Airlock (Far Right)
        DrawHabitatHatch(44 - _cameraX, floorY);
        DrawCorridorZones(floorY);
        DrawDockingRingAirlock(2200 - _cameraX, floorY, mouse);

        // 4. Clickable Wall Posters (data/corridor_posters.json)
        DrawWallPosters(mouse, floorY);

        // 5. Stationary Kordani Trooper behind Security Line (Days 22-28)
        if (IsKordaniCheckpointGuardActive && _kordaniGuardTex.Id != 0)
        {
            int guardScreenX = 2048 - _cameraX;
            if (guardScreenX > -64 && guardScreenX < Constants.VirtualWidth + 64)
            {
                Raylib.DrawTexturePro(
                    _kordaniGuardTex,
                    new Rectangle(0, 0, Constants.CorridorSpriteWidth, Constants.CorridorSpriteHeight),
                    new Rectangle(guardScreenX, floorY - 96, 48, 96),
                    Vector2.Zero,
                    0f,
                    Color.White);
            }
        }

        // 6. Ambient Opposite-Walking Crew Silhouettes + <100 char Barks (data/corridor_barks.json)
        DrawAmbientCrew(floorY);

        // 7. Officer 884-D Player Sprite + Floating Internal-Thought Banner
        DrawPlayerSpriteAndThought(floorY);

        // 8. Inspected Poster Modal (if clicked)
        if (_inspectedPoster != null)
        {
            DrawInspectedPosterModal(mouse, _inspectedPoster);
        }

        Raylib.EndScissorMode();

        // Letterbox Border Lines & Controls Footer
        Raylib.DrawLine(0, stripY, Constants.VirtualWidth, stripY, Palette.OxidizedBronzeWorn);
        Raylib.DrawLine(0, stripY + stripH, Constants.VirtualWidth, stripY + stripH, Palette.OxidizedBronzeWorn);

        string footer = _inspectedPoster != null
            ? "POSTER INSPECTION  |  CLICK OUTSIDE OR PRESS [SPACE / ESC] TO CLOSE"
            : "HOLD [D / RIGHT ARROW] OR CLICK TO WALK TO BOOTH 04  |  CLICK WALL POSTERS TO READ  |  [ESC] PAUSE";
        int fw = UiText.MeasureWidth(footer, 10, denseRow: true);
        UiText.Draw(footer, Math.Max(16, (Constants.VirtualWidth - fw) / 2), Constants.VirtualHeight - 44, 10, Palette.CrtAmberDimmed, denseRow: true);
    }

    private static void DrawHabitatHatch(int sx, int floorY)
    {
        if (sx > Constants.VirtualWidth || sx + 110 < 0)
            return;

        Raylib.DrawRectangle(sx, floorY - 196, 98, 196, new Color(26, 32, 40, 255));
        Raylib.DrawRectangleLines(sx, floorY - 196, 98, 196, Palette.OxidizedBronzeWorn);
        Raylib.DrawRectangle(sx + 10, floorY - 178, 78, 22, Palette.OutlineVoid);
        UiText.Draw("HABITAT RING", sx + 14, floorY - 172, 10, Palette.ClearanceTeal, denseRow: true);
        Raylib.DrawRectangle(sx + 18, floorY - 140, 62, 128, new Color(18, 22, 28, 255));
        Raylib.DrawRectangleLines(sx + 18, floorY - 140, 62, 128, Palette.WeatheredGunmetalEdge);
    }

    private void DrawCorridorZones(int floorY)
    {
        foreach (CorridorZoneSpec z in Zones)
        {
            int sx = z.StartX - _cameraX;
            int w = z.EndX - z.StartX;
            if (sx > Constants.VirtualWidth || sx + w < 0)
                continue;

            int alcoveTop = floorY - 210;
            bool isActive = _activeZoneIndex == z.ZoneIndex;
            Color frameCol = isActive ? Palette.CrtAmberPrimary : Palette.WeatheredGunmetalEdge;

            Raylib.DrawRectangle(sx, alcoveTop, w, 210, new Color(18, 22, 28, 255));
            Raylib.DrawRectangleLines(sx, alcoveTop, w, 210, frameCol);

            // Top sign plaque
            Raylib.DrawRectangle(sx + 10, alcoveTop + 10, w - 20, 24, Palette.OutlineVoid);
            Raylib.DrawRectangleLines(sx + 10, alcoveTop + 10, w - 20, 24, frameCol);
            string lbl = UiText.TruncateToWidth(z.Label, 10, w - 32, denseRow: true);
            int lw = UiText.MeasureWidth(lbl, 10, denseRow: true);
            UiText.Draw(lbl, sx + (w - lw) / 2, alcoveTop + 17, 10, isActive ? Palette.CrtAmberPrimary : Palette.CrtAmberDimmed, denseRow: true);

            if (z.ZoneIndex == 1)
            {
                // Maintenance Decks: shuttered cargo lift + yellow hazard stripe
                for (int sy = alcoveTop + 48; sy < floorY - 14; sy += 18)
                {
                    Raylib.DrawRectangle(sx + 24, sy, w - 48, 12, new Color(28, 34, 42, 255));
                    Raylib.DrawLine(sx + 24, sy + 12, sx + w - 25, sy + 12, Palette.OutlineVoid);
                }
                for (int hx = sx + 20; hx < sx + w - 24; hx += 20)
                {
                    Raylib.DrawRectangle(hx, floorY - 10, 10, 8, Palette.FromHex("#c28e1c"));
                }
            }
            else if (z.ZoneIndex == 2)
            {
                // Quartermaster: shuttered supply counter
                Raylib.DrawRectangle(sx + 20, alcoveTop + 48, w - 40, 84, Palette.OutlineVoid);
                Raylib.DrawRectangleLines(sx + 20, alcoveTop + 48, w - 40, 84, Palette.OxidizedBronzeShadow);
                for (int sy = alcoveTop + 56; sy < alcoveTop + 126; sy += 12)
                {
                    Raylib.DrawLine(sx + 24, sy, sx + w - 25, sy, new Color(36, 44, 54, 255));
                }
                Raylib.DrawRectangle(sx + 14, floorY - 68, w - 28, 68, new Color(28, 34, 42, 255));
                Raylib.DrawRectangleLines(sx + 14, floorY - 68, w - 28, 68, Palette.OxidizedBronzeWorn);
            }
            else if (z.ZoneIndex == 3)
            {
                // Bursar's Desk & Admin: frosted-glass pay window
                Raylib.DrawRectangle(sx + 28, alcoveTop + 48, w - 56, 86, new Color(24, 34, 42, 255));
                Raylib.DrawRectangleLines(sx + 28, alcoveTop + 48, w - 56, 86, Palette.ClearanceTeal);
                Raylib.DrawLine(sx + 38, alcoveTop + 62, sx + 82, alcoveTop + 106, new Color(46, 68, 80, 255));
                Raylib.DrawRectangle(sx + w / 2 - 28, floorY - 64, 56, 12, Palette.OutlineVoid);
                Raylib.DrawRectangle(sx + 20, floorY - 52, w - 40, 52, new Color(26, 31, 38, 255));
            }
            else if (z.ZoneIndex == 4)
            {
                // Security Checkpoint Line: barred Security alcove + painted red/amber hazard floor stripe
                Raylib.DrawRectangle(sx + 22, alcoveTop + 46, w - 44, 108, Palette.DeepSpaceVoid);
                for (int bx = sx + 34; bx < sx + w - 34; bx += 18)
                {
                    Raylib.DrawRectangle(bx, alcoveTop + 48, 4, 104, Palette.WeatheredGunmetalEdge);
                }
                Raylib.DrawRectangleLines(sx + 22, alcoveTop + 46, w - 44, 108, Palette.AlertCrimson);

                // Painted red/amber hazard stripe on floor
                int lineX = sx + w - 34;
                Raylib.DrawRectangle(lineX - 6, floorY, 12, 124, Palette.AlertCrimson);
                for (int hy = floorY + 6; hy < floorY + 120; hy += 18)
                {
                    Raylib.DrawRectangle(lineX - 6, hy, 12, 8, Palette.CrtAmberPrimary);
                }
            }
        }
    }

    private void DrawDockingRingAirlock(int sx, int floorY, VirtualMouseState mouse)
    {
        if (sx > Constants.VirtualWidth || sx + 160 < 0)
            return;

        bool hov = mouse.IsHit(sx, floorY - 224, 148, 224);
        Color border = hov ? Palette.ClearanceTeal : Palette.CrtAmberPrimary;

        Raylib.DrawRectangle(sx, floorY - 224, 148, 224, new Color(24, 30, 38, 255));
        Raylib.DrawRectangleLines(sx, floorY - 224, 148, 224, border);
        Raylib.DrawRectangle(sx + 10, floorY - 210, 128, 26, Palette.OutlineVoid);
        Raylib.DrawRectangleLines(sx + 10, floorY - 210, 128, 26, border);
        const string airlockLbl = "ENTER BOOTH 04";
        int alw = UiText.MeasureWidth(airlockLbl, 10, denseRow: true);
        UiText.Draw(airlockLbl, sx + (148 - alw) / 2, floorY - 202, 10, border, denseRow: true);

        // Heavy airlock door leaves
        Raylib.DrawRectangle(sx + 18, floorY - 172, 54, 172, new Color(34, 42, 52, 255));
        Raylib.DrawRectangle(sx + 76, floorY - 172, 54, 172, new Color(34, 42, 52, 255));
        Raylib.DrawRectangleLines(sx + 18, floorY - 172, 112, 172, Palette.OutlineVoid);

        // Days 21+: Quarantine warning tape near Docking Ring airlock
        if (IsQuarantineTapeActive)
        {
            Raylib.DrawRectangle(sx - 24, floorY - 76, 176, 12, Palette.FromHex("#22c55e"));
            for (int tx = sx - 20; tx < sx + 148; tx += 18)
            {
                Raylib.DrawRectangle(tx, floorY - 76, 8, 12, Palette.OutlineVoid);
            }
            UiText.Draw("BIO QUARANTINE", sx - 16, floorY - 92, 10, Palette.FromHex("#22c55e"), denseRow: true);
        }
    }

    private void DrawWallPosters(VirtualMouseState mouse, int floorY)
    {
        for (int i = 0; i < _wallPosters.Count; i++)
        {
            WallPosterSlot slot = _wallPosters[i];
            int px = slot.WorldX - _cameraX;
            int py = floorY - 190;
            if (px > Constants.VirtualWidth || px + 60 < 0)
                continue;

            bool hov = _inspectedPoster == null && mouse.IsHit(px - 4, py - 4, 68, 86);
            Color accent = slot.Entry.Style switch
            {
                "BrengopYellow" => Palette.FromHex("#bdb040"),
                "QuarantineGreen" => Palette.FromHex("#22c55e"),
                "MartialAlert" => Palette.AlertCrimson,
                "AmberWarning" => Palette.CrtAmberPrimary,
                _ => Palette.ClearanceTeal
            };

            Raylib.DrawRectangle(px, py, 60, 78, new Color(20, 24, 30, 255));
            Raylib.DrawRectangleLines(px, py, 60, 78, hov ? Color.White : accent);
            UiText.Draw(UiText.TruncateToWidth(slot.Entry.WallLabelTop, 10, 52, denseRow: true), px + 4, py + 8, 10, accent, denseRow: true);
            Raylib.DrawLine(px + 6, py + 24, px + 54, py + 24, accent);
            Raylib.DrawRectangle(px + 10, py + 30, 40, 22, new Color(32, 38, 46, 255));
            UiText.Draw(UiText.TruncateToWidth(slot.Entry.WallLabelBottom, 10, 52, denseRow: true), px + 4, py + 58, 10, Palette.CrtAmberDimmed, denseRow: true);
        }
    }

    private void DrawAmbientCrew(int floorY)
    {
        foreach (AmbientCrewWalker w in _ambientCrew)
        {
            int sx = (int)MathF.Round(w.WorldX) - _cameraX;
            if (sx < -80 || sx > Constants.VirtualWidth + 80)
                continue;

            int frameIdx = 1 + (((int)(_elapsedSeconds * 5f) + w.Seed) % 4);
            Texture2D tex = w.Frames[frameIdx];
            if (tex.Id != 0)
            {
                Raylib.DrawTexturePro(
                    tex,
                    new Rectangle(0, 0, Constants.CorridorSpriteWidth, Constants.CorridorSpriteHeight),
                    new Rectangle(sx - 24, floorY - 96, 48, 96),
                    Vector2.Zero,
                    0f,
                    new Color(200, 210, 220, 255));
            }

            if (!string.IsNullOrWhiteSpace(w.BarkText) && w.BarkTimer > 0f)
            {
                int bw = Math.Min(360, UiText.MeasureWidth(w.BarkText, 10, denseRow: true) + 18);
                int bx = Math.Clamp(sx - bw / 2, 12, Constants.VirtualWidth - bw - 12);
                int by = floorY - 134;
                Raylib.DrawRectangle(bx, by, bw, 24, new Color(8, 11, 16, 228));
                Raylib.DrawRectangleLines(bx, by, bw, 24, Palette.WeatheredGunmetalEdge);
                UiText.Draw(UiText.TruncateToWidth(w.BarkText, 10, bw - 14, denseRow: true), bx + 7, by + 7, 10, Palette.CrtAmberDimmed, denseRow: true);
            }
        }
    }

    private void DrawPlayerSpriteAndThought(int floorY)
    {
        int sx = (int)MathF.Round(_playerWorldX) - _cameraX;
        int frameIdx = _isPlayerWalking ? (1 + ((int)(_walkAnimTime * 7f) % 4)) : 0;
        Texture2D tex = _playerFacing == CorridorFacing.Right
            ? _playerRightFrames[frameIdx]
            : _playerLeftFrames[frameIdx];

        if (_spritesBuilt && tex.Id != 0)
        {
            Raylib.DrawTexturePro(
                tex,
                new Rectangle(0, 0, Constants.CorridorSpriteWidth, Constants.CorridorSpriteHeight),
                new Rectangle(sx - 24, floorY - 96, 48, 96),
                Vector2.Zero,
                0f,
                Color.White);
        }
        else
        {
            Raylib.DrawRectangle(sx - 16, floorY - 88, 32, 88, Palette.ClearanceTeal);
        }

        if (_thoughtTimer > 0f && !string.IsNullOrWhiteSpace(_activeThoughtText))
        {
            int maxBubbleW = 460;
            List<string> lines = UiText.Wrap(_activeThoughtText, 10, maxBubbleW - 24, maxLines: 2, denseRow: true);
            int longest = 180;
            foreach (string l in lines)
                longest = Math.Max(longest, UiText.MeasureWidth(l, 10, denseRow: true) + 24);
            int bw = Math.Min(maxBubbleW, longest);
            int bh = 16 + lines.Count * 14;
            int bx = Math.Clamp(sx - bw / 2, 16, Constants.VirtualWidth - bw - 16);
            int by = floorY - 108 - bh;

            Raylib.DrawRectangle(bx, by, bw, bh, new Color(8, 12, 18, 242));
            Raylib.DrawRectangleLines(bx, by, bw, bh, Palette.ClearanceTeal);
            for (int i = 0; i < lines.Count; i++)
            {
                UiText.Draw(lines[i], bx + 12, by + 8 + i * 14, 10, Palette.ClearanceTeal, denseRow: true);
            }
        }
    }

    private static void DrawInspectedPosterModal(VirtualMouseState mouse, CorridorPosterEntry poster)
    {
        Raylib.DrawRectangle(0, 86, Constants.VirtualWidth, Constants.CorridorHeight, new Color(6, 8, 12, 196));
        const int mx = 320;
        const int my = 120;
        const int mw = 640;
        const int mh = 460;

        Raylib.DrawRectangle(mx, my, mw, mh, new Color(14, 18, 24, 255));
        Raylib.DrawRectangleLines(mx, my, mw, mh, Palette.CrtAmberPrimary);
        Raylib.DrawRectangleLines(mx + 4, my + 4, mw - 8, mh - 8, Palette.WeatheredGunmetalEdge);

        bool closeHov = mouse.IsHit(mx + mw - 40, my + 8, 32, 24);
        Raylib.DrawRectangle(mx + mw - 40, my + 8, 32, 24, closeHov ? Palette.AlertCrimson : Palette.WeatheredGunmetalMid);
        Raylib.DrawRectangleLines(mx + mw - 40, my + 8, 32, 24, Palette.AlertCrimson);
        UiText.Draw("X", mx + mw - 28, my + 15, 10, closeHov ? Palette.OutlineVoid : Palette.AlertCrimson, denseRow: true);

        UiText.Draw(UiText.TruncateToWidth(poster.Headline, 14, mw - 64), mx + 24, my + 28, 14, Palette.CrtAmberPrimary);
        Raylib.DrawLine(mx + 24, my + 58, mx + mw - 24, my + 58, Palette.OxidizedBronzeWorn);

        List<string> bodyLines = UiText.Wrap(poster.Body, 12, mw - 48, maxLines: 14);
        for (int i = 0; i < bodyLines.Count; i++)
        {
            UiText.Draw(bodyLines[i], mx + 24, my + 84 + i * 20, 12, Palette.ClearanceTeal);
        }

        Raylib.DrawLine(mx + 24, my + mh - 48, mx + mw - 24, my + mh - 48, Palette.WeatheredGunmetalEdge);
        UiText.Draw(UiText.TruncateToWidth(poster.Footer, 10, mw - 48, denseRow: true), mx + 24, my + mh - 32, 10, Palette.CrtAmberDimmed, denseRow: true);
    }

    public void Unload()
    {
        UnloadCorridorTextures();
    }
}
