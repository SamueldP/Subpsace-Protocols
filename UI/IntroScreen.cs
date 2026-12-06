using Raylib_cs;
using SubspaceProtocols.Core;

namespace SubspaceProtocols.UI;

/// <summary>
/// 5-card new-game intro sequence framed inside a permanently anchored Void Gate 3 archive terminal.
/// Features character-by-character write-on text with snap-on-click/Space/Enter, subtle terminal audio ticks,
/// and a crisp 0.28s CRT feed-switch flash/snow/vsync transition between cards (zero fade-to-black between cards).
/// </summary>
public sealed class IntroScreen : IScreen
{
    private static readonly string[] Cards =
    [
        "Three years after the Concord War, Void Gate 3 remains the sole operational corridor through the rifts.",
        "Under the terms of the Bulwark Pact, joint control is split between Brengop logistics and Kordani military command.",
        "When the Far-Line Transit Corp sold the station, the stranded crew were transferred as part of the inventory under updated contracts.",
        "Due to a sudden vacancy at Booth 04, a replacement has been promoted to customs gate operations. Authority level: Provisional.",
        "Congratulations"
    ];

    public static IReadOnlyList<string> VerbatimCards => Cards;

    public const float CrtFlashDurationSeconds = 0.28f;
    private const float TypewriterCharsPerSecond = 52.0f;
    private const float OutroTransitionSeconds = 0.24f;

    // Anchored 1280x720 Terminal Bezel (Houses exact 688x384 2x pixel-art CRT viewport)
    private const int FrameX = 160;
    private const int FrameY = 24;
    private const int FrameW = 960;
    private const int FrameH = 672;

    private const int ArtX = 296;
    private const int ArtY = 72;
    private const int ArtW = 688;
    private const int ArtH = 384;

    private const int BoxX = FrameX + 32;
    private const int BoxY = 470;
    private const int BoxW = FrameW - 64;
    private const int BoxH = 148;

    private readonly ScreenManager _screenManager;
    private readonly DevDebugState? _devDebug;

    private int _cardIndex;
    private float _typewriterCharsAccum;
    private int _revealedCharCount;
    private float _crtFlashElapsed;
    private bool _crtFlashActive;
    private float _outroElapsed;
    private bool _exitingToQuarters;
    private float _visualTime;

    internal int CurrentCardIndex => _cardIndex;
    internal bool IsFadingToQuarters => _exitingToQuarters;
    internal bool IsTypingCardText => _revealedCharCount < CurrentCardText.Length;
    internal int RevealedCharCount => _revealedCharCount;
    internal bool IsCrtFlashActive => _crtFlashActive;
    internal bool HasBetweenCardScreenBlackout => false;

    private string CurrentCardText => Cards[Math.Clamp(_cardIndex, 0, Cards.Length - 1)];

    public IntroScreen(ScreenManager screenManager, DevDebugState? devDebug = null)
    {
        _screenManager = screenManager;
        _devDebug = devDebug;
    }

    public void OnEnter()
    {
        _cardIndex = 0;
        _typewriterCharsAccum = 0f;
        _revealedCharCount = 0;
        _crtFlashActive = false;
        _crtFlashElapsed = 0f;
        _outroElapsed = 0f;
        _exitingToQuarters = false;
        _visualTime = 0f;

        if (_devDebug?.SkipIntroSequence == true)
        {
            _screenManager.SwitchTo(ScreenId.Quarters);
        }
    }

    public void OnExit()
    {
        AudioHooks.StopActiveCommsVoices();
    }

    internal void SmokeAdvanceCard()
    {
        if (_exitingToQuarters)
            return;

        if (_cardIndex < Cards.Length - 1)
        {
            _cardIndex++;
            _typewriterCharsAccum = 0f;
            _revealedCharCount = 0;
            _crtFlashActive = true;
            _crtFlashElapsed = 0f;
        }
        else
        {
            _exitingToQuarters = true;
            _outroElapsed = 0f;
        }
    }

    internal void HandleAdvanceInput()
    {
        if (_exitingToQuarters)
            return;

        if (IsTypingCardText)
        {
            // First press while typing snaps the full card text onto screen immediately
            _revealedCharCount = CurrentCardText.Length;
            _typewriterCharsAccum = _revealedCharCount;
            AudioHooks.Play("terminal_key_click");
            return;
        }

        AudioHooks.Play("terminal_key_confirm");
        if (_cardIndex < Cards.Length - 1)
        {
            _cardIndex++;
            _typewriterCharsAccum = 0f;
            _revealedCharCount = 0;
            _crtFlashActive = true;
            _crtFlashElapsed = 0f;
        }
        else
        {
            _exitingToQuarters = true;
            _outroElapsed = 0f;
        }
    }

    public void Update(float deltaTime, VirtualMouseState mouse)
    {
        if (_devDebug?.SkipIntroSequence == true)
        {
            _screenManager.SwitchTo(ScreenId.Quarters);
            return;
        }

        float dt = Math.Clamp(deltaTime, 0f, 0.1f);
        _visualTime += dt;
        AudioHooks.TickCommsCooldown(dt);

        if (_exitingToQuarters)
        {
            _outroElapsed += Math.Max(0f, deltaTime);
            if (_outroElapsed >= OutroTransitionSeconds)
            {
                _screenManager.SwitchTo(ScreenId.Quarters);
            }
            return;
        }

        if (_crtFlashActive)
        {
            _crtFlashElapsed += dt;
            if (_crtFlashElapsed >= CrtFlashDurationSeconds)
            {
                _crtFlashActive = false;
                _crtFlashElapsed = CrtFlashDurationSeconds;
            }
        }

        string cardText = CurrentCardText;
        if (_revealedCharCount < cardText.Length)
        {
            _typewriterCharsAccum += dt * TypewriterCharsPerSecond;
            int targetCount = Math.Min(cardText.Length, (int)MathF.Floor(_typewriterCharsAccum));
            if (targetCount > _revealedCharCount)
            {
                int prevCount = _revealedCharCount;
                _revealedCharCount = targetCount;
                for (int i = prevCount; i < targetCount; i++)
                {
                    if (AudioHooks.OnCommsCharRevealed(cardText[i], isOfficer: true, isCaptain: false))
                        break;
                }
            }
        }

        bool advancePressed = mouse.LeftPressed ||
                              Raylib.IsKeyPressed(KeyboardKey.Space) ||
                              Raylib.IsKeyPressed(KeyboardKey.Enter);
        if (advancePressed)
        {
            HandleAdvanceInput();
        }
    }

    public void DrawVirtual(VirtualMouseState mouse)
    {
        _ = mouse;

        Raylib.DrawRectangle(0, 0, Constants.VirtualWidth, Constants.VirtualHeight, Palette.OutlineVoid);

        // Permanently anchored Void Gate 3 Archive Terminal Bezel (zero full-screen blackout between cards)
        Raylib.DrawRectangle(FrameX, FrameY, FrameW, FrameH, Palette.WeatheredGunmetalMid);
        Raylib.DrawRectangleLines(FrameX, FrameY, FrameW, FrameH, Palette.AlertCrimson);
        Raylib.DrawRectangleLines(FrameX + 4, FrameY + 4, FrameW - 8, FrameH - 8, Palette.BrownDwarfGlowRim);
        Raylib.DrawRectangleLines(FrameX + 8, FrameY + 8, FrameW - 16, FrameH - 16, Palette.OutlineVoid);

        // Corner steel rivets
        DrawFrameRivet(FrameX + 12, FrameY + 12);
        DrawFrameRivet(FrameX + FrameW - 16, FrameY + 12);
        DrawFrameRivet(FrameX + 12, FrameY + FrameH - 16);
        DrawFrameRivet(FrameX + FrameW - 16, FrameY + FrameH - 16);

        // Permanently anchored CRT Terminal Header Bar
        Raylib.DrawRectangle(FrameX + 20, FrameY + 14, FrameW - 40, 26, Palette.OutlineVoid);
        Raylib.DrawRectangleLines(FrameX + 20, FrameY + 14, FrameW - 40, 26, Palette.WeatheredGunmetalEdge);
        UiText.Draw("VOID GATE 3 // ARCHIVE TERMINAL", FrameX + 32, FrameY + 22, 10, Palette.CrtAmberDimmed, denseRow: true);

        string feedBadge = $"ARCHIVE FEED // {_cardIndex + 1:D2} OF {Cards.Length:D2}";
        int fbw = UiText.MeasureWidth(feedBadge, 10, denseRow: true);
        UiText.Draw(feedBadge, FrameX + FrameW - 32 - fbw, FrameY + 22, 10, Palette.CrtAmberPrimary, denseRow: true);

        // Upper 688x384 CRT Image Viewport (2x integer scale of 344x192 pixel art)
        Raylib.DrawRectangle(ArtX - 4, ArtY - 4, ArtW + 8, ArtH + 8, Palette.OutlineVoid);
        Raylib.DrawRectangleLines(ArtX - 2, ArtY - 2, ArtW + 4, ArtH + 4, Palette.AlertCrimson);

        bool isFinalCard = _cardIndex == Cards.Length - 1;
        Raylib.BeginScissorMode(ArtX, ArtY, ArtW, ArtH);

        int vsyncShiftY = 0;
        if (_crtFlashActive)
        {
            float p = Math.Clamp(_crtFlashElapsed / CrtFlashDurationSeconds, 0f, 1f);
            if (p >= 0.45f)
            {
                float decay = 1.0f - (p - 0.45f) / 0.55f;
                int jitterDir = (((int)(_crtFlashElapsed * 48f)) % 2 == 0) ? 1 : -1;
                vsyncShiftY = (int)MathF.Round(jitterDir * decay * 6f) & ~1;
            }
        }

        if (isFinalCard)
        {
            Raylib.DrawRectangle(ArtX, ArtY, ArtW, ArtH, Palette.DeepSpaceVoid);
            string endHeader = "ASSIGNMENT CONFIRMED // BOOTH 04";
            int ehw = UiText.MeasureWidth(endHeader, 14);
            UiText.Draw(endHeader, ArtX + (ArtW - ehw) / 2, ArtY + ArtH / 2 - 8 + vsyncShiftY, 14, Palette.CrtAmberDimmed);
        }
        else
        {
            string imageRelPath = $"intro/card_{_cardIndex + 1:D2}.png";
            AssetManager.DrawImageOrPlaceholder(
                imageRelPath,
                ArtX, ArtY + vsyncShiftY, ArtW, ArtH,
                Palette.DeepSpaceVoid,
                Palette.AlertCrimson,
                feedBadge);
        }

        // Subtle CRT horizontal scanlines across viewport
        for (int sy = ArtY + 2; sy < ArtY + ArtH - 2; sy += 4)
        {
            Raylib.DrawLine(ArtX, sy, ArtX + ArtW, sy, new Color(8, 10, 14, 52));
        }

        if (_crtFlashActive)
        {
            DrawCrtFeedSwitchEffect();
        }

        Raylib.EndScissorMode();

        // Lower Anchored Narrative Text Box
        Raylib.DrawRectangle(BoxX, BoxY, BoxW, BoxH, Palette.OutlineVoid);
        Raylib.DrawRectangleLines(BoxX, BoxY, BoxW, BoxH, Palette.AlertCrimson);
        Raylib.DrawRectangleLines(BoxX + 2, BoxY + 2, BoxW - 4, BoxH - 4, Palette.WeatheredGunmetalEdge);

        string fullText = CurrentCardText;
        int fontSize = isFinalCard ? 24 : 18;
        int lineStep = isFinalCard ? 28 : 24;
        List<string> fullWrapped = WrapCenteredLines(fullText, fontSize, BoxW - 48);
        int startY = BoxY + Math.Max(14, (BoxH - fullWrapped.Count * lineStep) / 2);
        Color textCol = isFinalCard ? Palette.CrtAmberPrimary : Palette.ClearanceTeal;

        // Render only characters revealed so far, while keeping multi-line wrapping pre-stabilized
        int charsRemaining = Math.Clamp(_revealedCharCount, 0, fullText.Length);
        bool cursorDrawn = false;
        for (int i = 0; i < fullWrapped.Count; i++)
        {
            string fullLine = fullWrapped[i];
            int fullLineW = UiText.MeasureWidth(fullLine, fontSize);
            int lx = BoxX + Math.Max(16, (BoxW - fullLineW) / 2);
            int ly = startY + i * lineStep;

            if (charsRemaining <= 0)
            {
                if (!cursorDrawn && IsTypingCardText && (((int)(_visualTime * 6f)) % 2 == 0))
                {
                    Raylib.DrawRectangle(lx, ly + 2, 8, fontSize - 4, textCol);
                    cursorDrawn = true;
                }
                continue;
            }

            string visibleSlice = charsRemaining >= fullLine.Length
                ? fullLine
                : fullLine[..charsRemaining];
            charsRemaining -= fullLine.Length;
            if (charsRemaining > 0)
            {
                charsRemaining--; // account for space between wrapped lines
            }

            UiText.Draw(visibleSlice, lx, ly, fontSize, textCol);

            if (!cursorDrawn && IsTypingCardText && charsRemaining <= 0 && (((int)(_visualTime * 6f)) % 2 == 0))
            {
                int vw = UiText.MeasureWidth(visibleSlice, fontSize);
                Raylib.DrawRectangle(lx + vw + 2, ly + 2, 8, fontSize - 4, textCol);
                cursorDrawn = true;
            }
        }

        // Permanently anchored Progress Pips (1..5) + Contextual Key Prompt
        int pipTotalW = Cards.Length * 18 + (Cards.Length - 1) * 10;
        int pipStartX = FrameX + (FrameW - pipTotalW) / 2;
        int pipY = FrameY + FrameH - 32;
        for (int i = 0; i < Cards.Length; i++)
        {
            int px = pipStartX + i * 28;
            Color pipCol = i == _cardIndex
                ? Palette.CrtAmberPrimary
                : (i < _cardIndex ? Palette.AlertCrimson : Palette.WeatheredGunmetalMid);
            Raylib.DrawRectangle(px, pipY, 18, 6, pipCol);
            Raylib.DrawRectangleLines(px, pipY, 18, 6, Palette.OutlineVoid);
        }

        string prompt = IsTypingCardText
            ? "[SPACE / CLICK TO COMPLETE]"
            : (isFinalCard ? "[SPACE / CLICK TO ENTER QUARTERS]" : "[SPACE / CLICK TO CONTINUE]");
        int pw = UiText.MeasureWidth(prompt, 10, denseRow: true);
        UiText.Draw(prompt, FrameX + FrameW - pw - 28, pipY - 2, 10, Palette.CrtAmberDimmed, denseRow: true);

        // Brief subtle shutter fade ONLY when leaving Card 5 into Quarters
        if (_exitingToQuarters)
        {
            float fade = Math.Clamp(_outroElapsed / OutroTransitionSeconds, 0f, 1f);
            byte a = (byte)Math.Clamp((int)MathF.Round(fade * 255f), 0, 255);
            Raylib.DrawRectangle(0, 0, Constants.VirtualWidth, Constants.VirtualHeight, new Color((byte)0, (byte)0, (byte)0, a));
        }
    }

    private void DrawCrtFeedSwitchEffect()
    {
        float p = Math.Clamp(_crtFlashElapsed / CrtFlashDurationSeconds, 0f, 1f);
        int quantFrame = (int)(_crtFlashElapsed * 24f);

        // Stage 1 (0.00s..0.07s): Horizontal phosphor flash/bloom bar across CRT viewport
        if (p < 0.28f)
        {
            float bloomT = 1.0f - (p / 0.28f);
            int barH = Math.Max(4, (int)MathF.Round(42f * bloomT));
            int midY = ArtY + ArtH / 2 - barH / 2;
            Raylib.DrawRectangle(ArtX, ArtY, ArtW, ArtH, new Color((byte)18, (byte)22, (byte)26, (byte)160));
            Raylib.DrawRectangle(ArtX, midY, ArtW, barH, new Color((byte)255, (byte)226, (byte)176, (byte)(210 * bloomT)));
            Raylib.DrawRectangle(ArtX, ArtY + ArtH / 2 - 2, ArtW, 4, Color.White);
        }

        // Stage 2 (0.04s..0.20s): 3-4 crisp discrete frames of monochrome scanline static/snow
        if (p is >= 0.14f and <= 0.72f)
        {
            int bandCount = 34;
            for (int i = 0; i < bandCount; i++)
            {
                uint h = Procedural.DeterministicRng.HashSeedFnv1a($"intro_crt_{_cardIndex}_{quantFrame}_{i}");
                int sx = ArtX + ((int)(h % (uint)(ArtW / 2))) * 2;
                int sy = ArtY + ((int)((h >> 8) % (uint)(ArtH / 4))) * 4;
                int sw = 24 + (int)((h >> 16) % 140);
                byte lum = (byte)(120 + ((h >> 22) % 120));
                byte alpha = (byte)(85 + ((h >> 26) % 90));
                Raylib.DrawRectangle(sx, sy, Math.Min(sw, ArtX + ArtW - sx), 2, new Color(lum, lum, lum, alpha));
            }
        }

        // Stage 3 (0.15s..0.28s): Tracking roll bar settling downward
        if (p >= 0.45f)
        {
            float rollT = (p - 0.45f) / 0.55f;
            int rollY = ArtY + (int)(rollT * (ArtH - 18));
            Raylib.DrawRectangle(ArtX, rollY, ArtW, 14, new Color((byte)255, (byte)184, (byte)77, (byte)(90 * (1f - rollT))));
        }
    }

    private static void DrawFrameRivet(int x, int y)
    {
        Raylib.DrawRectangle(x, y, 4, 4, Palette.OxidizedBronzeWorn);
        Raylib.DrawRectangleLines(x, y, 4, 4, Palette.OutlineVoid);
    }

    private static List<string> WrapCenteredLines(string text, int fontSize, int maxWidth)
    {
        List<string> lines = [];
        string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string current = string.Empty;

        foreach (string word in words)
        {
            string candidate = string.IsNullOrEmpty(current) ? word : $"{current} {word}";
            if (UiText.MeasureWidth(candidate, fontSize) <= maxWidth || string.IsNullOrEmpty(current))
            {
                current = candidate;
            }
            else
            {
                lines.Add(current);
                current = word;
            }
        }

        if (!string.IsNullOrEmpty(current))
        {
            lines.Add(current);
        }

        return lines;
    }

    public void Unload() { }
}
