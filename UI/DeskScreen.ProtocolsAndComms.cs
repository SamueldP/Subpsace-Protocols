using Raylib_cs;
using SubspaceProtocols.Core;
using SubspaceProtocols.Data;
using SubspaceProtocols.Procedural;
using SubspaceProtocols.Simulation;

namespace SubspaceProtocols.UI;

public sealed partial class DeskScreen
{
    // =========================================================================
    // Pre-Shift Live Kordani Viewscreen Hails (Day 1 Commander Vorst & Day 3 Officer)
    // =========================================================================
    private void StartDay1PreShiftVorstLiveHail()
    {
        _preShiftStage = PreShiftStage.Day1VorstLiveHail;
        _shiftController.IsPreShiftSequenceActive = true;
        _activeShip = null;

        PixelBuffer.UnloadTexture(ref _cachedPreShiftKordaniPortraitTex);
        PixelBuffer officerBuf = PortraitRenderer.RenderKordaniSecurityOfficerBuffer();
        _cachedPreShiftKordaniPortraitTex = officerBuf.ToTexture2D();

        _kordaniHailLines = Day2And3ScriptedDialogue.Day1CommanderVorstHailLines;

        AudioHooks.Play("hail_incoming_chime");
        AudioHooks.BeginEncounterVoice(
            "Kordani",
            (int)DeterministicRng.HashSeedFnv1a("day1-vorst-hail"),
            useRadioSquelch: false);

        _commsQueue.Clear();
        _transcriptScrollTopLine = 0;
        _transcriptAutoFollowBottom = true;

        AddSystemLogLine($"[INTERNAL HAIL] {Day2And3ScriptedDialogue.Day1VorstOfficerName}", CommsTextTone.AlertCrimson);

        for (int i = 0; i < _kordaniHailLines.Length; i++)
        {
            EnqueueTalkingHeadLine(
                _kordaniHailLines[i],
                CommsTextTone.AmberPrimary,
                preDelaySeconds: i == 0 ? 0.25f : 0f,
                onStart: () => AudioHooks.Play("comms_reply_blip"));
        }
    }

    private void StartDay2PreShiftNixaLiveHail()
    {
        _preShiftStage = PreShiftStage.Day2NixaLiveHail;
        _shiftController.IsPreShiftSequenceActive = true;
        _activeShip = null;

        PixelBuffer.UnloadTexture(ref _cachedPreShiftKordaniPortraitTex);
        PixelBuffer nixaBuf = PortraitRenderer.RenderRegeerNixaBuffer();
        _cachedPreShiftKordaniPortraitTex = nixaBuf.ToTexture2D();

        _kordaniHailLines = Day2And3ScriptedDialogue.Day2RegeerNixaHailLines;

        AudioHooks.Play("hail_incoming_chime");
        AudioHooks.BeginEncounterVoice(
            "Brengop",
            (int)DeterministicRng.HashSeedFnv1a("regeer-nixa-hail"),
            useRadioSquelch: false);

        _commsQueue.Clear();
        _transcriptScrollTopLine = 0;
        _transcriptAutoFollowBottom = true;

        AddSystemLogLine($"[INTERNAL HAIL] {Day2And3ScriptedDialogue.RegeerNixaOfficerName}", CommsTextTone.AmberPrimary);

        for (int i = 0; i < _kordaniHailLines.Length; i++)
        {
            EnqueueTalkingHeadLine(
                _kordaniHailLines[i],
                CommsTextTone.AmberPrimary,
                preDelaySeconds: i == 0 ? 0.25f : 0f,
                onStart: () => AudioHooks.Play("comms_reply_blip"));
        }
    }

    private void StartDay8PreShiftNixaLiveHail()
    {
        _preShiftStage = PreShiftStage.Day8NixaLiveHail;
        _shiftController.IsPreShiftSequenceActive = true;
        _activeShip = null;

        PixelBuffer.UnloadTexture(ref _cachedPreShiftKordaniPortraitTex);
        PixelBuffer nixaBuf = PortraitRenderer.RenderRegeerNixaBuffer();
        _cachedPreShiftKordaniPortraitTex = nixaBuf.ToTexture2D();

        _kordaniHailLines = Day2And3ScriptedDialogue.Day8RegeerNixaHailLines;

        AudioHooks.Play("hail_incoming_chime");
        AudioHooks.BeginEncounterVoice(
            "Brengop",
            (int)DeterministicRng.HashSeedFnv1a("regeer-nixa-hail"),
            useRadioSquelch: false);

        _commsQueue.Clear();
        _transcriptScrollTopLine = 0;
        _transcriptAutoFollowBottom = true;

        AddSystemLogLine($"[INTERNAL HAIL] {Day2And3ScriptedDialogue.RegeerNixaOfficerName}", CommsTextTone.AmberPrimary);

        for (int i = 0; i < _kordaniHailLines.Length; i++)
        {
            EnqueueTalkingHeadLine(
                _kordaniHailLines[i],
                CommsTextTone.AmberPrimary,
                preDelaySeconds: i == 0 ? 0.25f : 0f,
                onStart: () => AudioHooks.Play("comms_reply_blip"));
        }
    }

    private void StartDay3PreShiftKordaniLiveHail()
    {
        _preShiftStage = PreShiftStage.Day3KordaniLiveHail;
        _shiftController.IsPreShiftSequenceActive = true;
        _activeShip = null;

        PixelBuffer.UnloadTexture(ref _cachedPreShiftKordaniPortraitTex);
        PixelBuffer officerBuf = PortraitRenderer.RenderKordaniSecurityOfficerBuffer();
        _cachedPreShiftKordaniPortraitTex = officerBuf.ToTexture2D();

        _kordaniHailLines = Day2And3ScriptedDialogue.BuildDay4KordaniHailLines(
            _gameState.GhostRouteSuspectDetained,
            _gameState.Day2SuspectRegistration,
            _gameState.Day2SuspectDeclaredOrigin);

        AudioHooks.Play("hail_incoming_chime");
        AudioHooks.BeginEncounterVoice(
            "Kordani",
            (int)DeterministicRng.HashSeedFnv1a("day1-vorst-hail"),
            useRadioSquelch: false);

        _commsQueue.Clear();
        _transcriptScrollTopLine = 0;
        _transcriptAutoFollowBottom = true;

        // Wire Day 4 Morning Shift Directive (Variants A & B based on GhostRouteSuspectDetained)
        // immediately prior to the mandatory Day 4 Live Commander Vorst Hail while timer remains paused at t = 0
        string[] day4DirectiveLines = Day2And3ScriptedDialogue.BuildDay4ShiftDirectiveLines(
            _gameState.GhostRouteSuspectDetained,
            _gameState.Day2SuspectRegistration,
            _gameState.Day2SuspectDeclaredOrigin);
        for (int i = 0; i < day4DirectiveLines.Length; i++)
        {
            AddSystemLogLine(day4DirectiveLines[i], i == 0 ? CommsTextTone.AmberPrimary : CommsTextTone.AmberDimmed);
        }
        AddSystemLogLine($"[INTERNAL HAIL] {Day2And3ScriptedDialogue.Day3KordaniOfficerName}", CommsTextTone.AlertCrimson);

        for (int i = 0; i < _kordaniHailLines.Length; i++)
        {
            EnqueueTalkingHeadLine(
                _kordaniHailLines[i],
                CommsTextTone.AmberPrimary,
                preDelaySeconds: i == 0 ? 0.25f : 0f,
                onStart: () => AudioHooks.Play("comms_reply_blip"));
        }
    }

    private void StartDay15PreShiftForemanLiveHail()
    {
        _preShiftStage = PreShiftStage.Day15ForemanLiveHail;
        _shiftController.IsPreShiftSequenceActive = true;
        _activeShip = null;

        PixelBuffer.UnloadTexture(ref _cachedPreShiftKordaniPortraitTex);
        PixelBuffer nixaBuf = PortraitRenderer.RenderRegeerNixaBuffer();
        _cachedPreShiftKordaniPortraitTex = nixaBuf.ToTexture2D();

        _kordaniHailLines = Day2And3ScriptedDialogue.Day15BrengopForemanHailLines;

        AudioHooks.Play("hail_incoming_chime");
        AudioHooks.BeginEncounterVoice(
            "Brengop",
            (int)DeterministicRng.HashSeedFnv1a("regeer-nixa-hail"),
            useRadioSquelch: false);

        _commsQueue.Clear();
        _transcriptScrollTopLine = 0;
        _transcriptAutoFollowBottom = true;

        AddSystemLogLine($"[INTERNAL HAIL] {Day2And3ScriptedDialogue.RegeerNixaOfficerName}", CommsTextTone.AmberPrimary);

        for (int i = 0; i < _kordaniHailLines.Length; i++)
        {
            EnqueueTalkingHeadLine(
                _kordaniHailLines[i],
                CommsTextTone.AmberPrimary,
                preDelaySeconds: i == 0 ? 0.25f : 0f,
                onStart: () => AudioHooks.Play("comms_reply_blip"));
        }
    }

    private void HandlePreShiftStageInput(VirtualMouseState mouse)
    {
        if (!IsPreShiftTalkingHeadHailActive)
            return;

        if (Raylib.IsKeyPressed(KeyboardKey.Space) || Raylib.IsKeyPressed(KeyboardKey.Enter))
        {
            HandlePreShiftAdvanceAction();
            return;
        }

        if (!mouse.LeftPressed)
            return;

        if (mouse.IsHit(_layout.CommsStrip.X, _layout.CommsStrip.Y, _layout.CommsStrip.W, _layout.CommsStrip.H))
        {
            // If lines are still streaming or held, flush all immediately; otherwise acknowledge and begin watch
            if (_commsQueue.HasPendingOrActive)
            {
                _commsQueue.FlushAllImmediately();
                AudioHooks.Play("terminal_key_click");
                return;
            }

            ClosePreShiftLiveHail();
        }
    }

    private void HandlePreShiftAdvanceAction()
    {
        if (_commsQueue.IsTypingActiveLine)
        {
            _commsQueue.FinishActiveLineImmediately(_config.TalkingHeadAdvanceMode, _config.TalkingHeadLinePauseSeconds);
            AudioHooks.Play("terminal_key_click");
            return;
        }

        if (_commsQueue.IsWaitingTalkingHeadClickAdvance)
        {
            _commsQueue.AdvanceTalkingHeadAfterClick();
            AudioHooks.Play("terminal_key_click");
            return;
        }

        if (_commsQueue.IsWaitingTalkingHeadAutoPause)
        {
            _commsQueue.SkipTalkingHeadPauseImmediately();
            AudioHooks.Play("terminal_key_click");
            return;
        }

        if (_commsQueue.IsWaitingPreDelay)
        {
            _commsQueue.SkipPreDelayImmediately();
            AudioHooks.Play("terminal_key_click");
            return;
        }

        if (!_commsQueue.HasPendingOrActive)
        {
            ClosePreShiftLiveHail();
        }
    }

    private void ClosePreShiftLiveHail()
    {
        AudioHooks.StopActiveCommsVoices();
        PixelBuffer.UnloadTexture(ref _cachedPreShiftKordaniPortraitTex);

        PreShiftStage completedStage = _preShiftStage;
        _preShiftStage = PreShiftStage.None;
        _shiftController.IsPreShiftSequenceActive = false;

        AudioHooks.Play("terminal_key_confirm");

        if (completedStage == PreShiftStage.Day1VorstLiveHail)
        {
            _gameState.Day1VorstHailCompleted = true;
            _gameState.SaveToDisk();

            AddSystemLogLine("[SYS] INTERNAL HAIL CLOSED -- BOOTH 04 CONSOLE ONLINE.", CommsTextTone.ClearanceTeal);
            string[] day1Directive = Day2And3ScriptedDialogue.BuildDailyShiftDirectiveLines(
                _gameState.Day,
                _gameState.Day2SuspectDetained,
                _gameState.Day2SuspectRegistration,
                _gameState.Day2SuspectDeclaredOrigin,
                _config,
                _gameState);
            for (int d = 0; d < day1Directive.Length; d++)
            {
                AddSystemLogLine(day1Directive[d], d == 0 ? CommsTextTone.AmberPrimary : CommsTextTone.AmberDimmed);
            }
            AddSystemLogLine("PRESS [NEXT HAIL] TO BEGIN DAY 01 WATCH.", CommsTextTone.AmberDimmed);
        }
        else if (completedStage == PreShiftStage.Day2NixaLiveHail)
        {
            _gameState.Day2NixaHailCompleted = true;
            _gameState.SaveToDisk();

            AddSystemLogLine("[SYS] CONSORTIUM HAIL CLOSED -- HULL SCANNER ONLINE.", CommsTextTone.ClearanceTeal);
            string[] day2Directive = Day2And3ScriptedDialogue.BuildDailyShiftDirectiveLines(
                _gameState.Day,
                _gameState.Day2SuspectDetained,
                _gameState.Day2SuspectRegistration,
                _gameState.Day2SuspectDeclaredOrigin,
                _config,
                _gameState);
            for (int d = 0; d < day2Directive.Length; d++)
            {
                AddSystemLogLine(day2Directive[d], d == 0 ? CommsTextTone.AmberPrimary : CommsTextTone.AmberDimmed);
            }
            AddSystemLogLine("PRESS [NEXT HAIL] TO BEGIN DAY 02 WATCH.", CommsTextTone.AmberDimmed);
        }
        else if (completedStage == PreShiftStage.Day8NixaLiveHail)
        {
            _gameState.Day8NixaHailCompleted = true;
            _gameState.SaveToDisk();

            AddSystemLogLine("[SYS] CONSORTIUM HAIL CLOSED -- BRENGOP REFERENCE MANUAL ISSUED.", CommsTextTone.ClearanceTeal);
            string[] day8Directive = Day2And3ScriptedDialogue.BuildDailyShiftDirectiveLines(
                _gameState.Day,
                _gameState.Day2SuspectDetained,
                _gameState.Day2SuspectRegistration,
                _gameState.Day2SuspectDeclaredOrigin,
                _config,
                _gameState);
            for (int d = 0; d < day8Directive.Length; d++)
            {
                AddSystemLogLine(day8Directive[d], d == 0 ? CommsTextTone.AmberPrimary : CommsTextTone.AmberDimmed);
            }
            AddSystemLogLine($"PRESS [NEXT HAIL] TO BEGIN DAY {_gameState.Day:D2} WATCH.", CommsTextTone.AmberDimmed);
        }
        else if (completedStage == PreShiftStage.Day15ForemanLiveHail)
        {
            _gameState.Day15ForemanHailCompleted = true;
            _gameState.SaveToDisk();

            AddSystemLogLine("[SYS] CONSORTIUM HAIL CLOSED -- STELLAR STOKER MASS DIAL ONLINE.", CommsTextTone.ClearanceTeal);
            string[] day15Directive = Day2And3ScriptedDialogue.BuildDailyShiftDirectiveLines(
                _gameState.Day,
                _gameState.Day2SuspectDetained,
                _gameState.Day2SuspectRegistration,
                _gameState.Day2SuspectDeclaredOrigin,
                _config,
                _gameState);
            for (int d = 0; d < day15Directive.Length; d++)
            {
                AddSystemLogLine(day15Directive[d], d == 0 ? CommsTextTone.AmberPrimary : CommsTextTone.AmberDimmed);
            }
            AddSystemLogLine($"PRESS [NEXT HAIL] TO BEGIN DAY {_gameState.Day:D2} WATCH.", CommsTextTone.AmberDimmed);
        }
        else
        {
            _gameState.Day4PreShiftHailCompleted = true;
            _gameState.SecurityStrikesActive = true;
            _gameState.SaveToDisk();

            AddSystemLogLine("[SYS] INTERNAL HAIL CLOSED -- WARP SPECTROMETER & SECURITY STRIKES ONLINE.", CommsTextTone.ClearanceTeal);
            AddSystemLogLine($"PRESS [NEXT HAIL] TO BEGIN DAY {_gameState.Day:D2} WATCH.", CommsTextTone.AmberDimmed);
        }

        TryAutoUnfoldBookletForCurrentDay();
    }

    // =========================================================================
    // Tactile Inspection Weight: 0.5s PROTOCOL FAULT Beat Integrated into Typewriter Queue
    // =========================================================================
    private void BeginProtocolFaultSequence(
        ShipInfractionType violationType,
        string summary,
        ReviewTarget highlightA,
        ReviewTarget highlightB)
    {
        if (_activeShip == null)
            return;

        _activeShip.ProtocolReviewVerified = true;
        _activeShip.FlaggedInfractions.Add(violationType);
        _verifiedViolationSummary = summary;
        _protocolReviewModeActive = false;
        _reviewFirstSelection = ReviewTarget.None;
        _reviewStatusNote = "PROTOCOL VIOLATED";
        _duplicateFaultNoteTimer = 0f;
        _noFaultTraceTimer = 0f;
        _noFaultTargetA = ReviewTarget.None;
        _noFaultTargetB = ReviewTarget.None;
        _faultTraceTimer = FaultTraceDurationSeconds;

        BuildConfrontationLines(violationType, out string officerPrompt, out string captainExcuse);

        if (!_hostileRefusalActive &&
            IsDestroyOverrideUnlocked &&
            _activeShip.GroundTruth.WillTriggerHostileRefusal)
        {
            TriggerHostileRefusalStandoff(fromDetainAttempt: false);
            return;
        }

        // Cleanly complete any earlier routine dialogue so the 0.5s PROTOCOL FAULT beat never collides or overlaps
        _commsQueue.FlushAllImmediately(invokeCallbacks: false);

        _faultStage = FaultSequenceStage.FaultBeat;
        _faultHighlightA = highlightA;
        _faultHighlightB = highlightB;

        AudioHooks.Play("protocol_fault_pulse");

        string tag = IsProtocolReviewUnlocked ? "[PROTOCOL FAULT]" : "[SPS FAULT]";
        ShipSpec targetShip = _activeShip;

        // 1. 0.50s PROTOCOL FAULT beat -> commits fault banner cleanly
        AddSystemLogLine(
            $"{tag} {summary}",
            CommsTextTone.AlertCrimson,
            preDelaySeconds: FaultBeatDurationSeconds,
            onStart: () =>
            {
                if (_activeShip != targetShip)
                    return;
                AudioHooks.Play("terminal_key_confirm");
                if (_faultStage == FaultSequenceStage.FaultBeat)
                {
                    _faultStage = FaultSequenceStage.OfficerAccusationPause;
                }
            });

        // 2. Officer accusation streams at 65 chars/sec -> triggers viewscreen static flicker on completion
        EnqueueOfficerLine(
            officerPrompt,
            CommsTextTone.ClearanceTeal,
            onComplete: () =>
            {
                if (_activeShip == targetShip)
                {
                    _portraitStaticFlickerTimer = 0.28f;
                    if (violationType == ShipInfractionType.SpoofedBrokenCamera &&
                        targetShip.GroundTruth.UsesStaticViewscreen &&
                        targetShip.GroundTruth.HasHiddenFaceImpostorBehindStatic)
                    {
                        targetShip.GroundTruth.UsesStaticViewscreen = false;
                        targetShip.GroundTruth.CameraSpoofConfronted = true;
                        RebuildLivePortraitTexture();
                    }
                    else if (violationType == ShipInfractionType.SpoofedBrokenCamera)
                    {
                        targetShip.GroundTruth.CameraSpoofConfronted = true;
                    }
                }
            });

        // 3. Automatic 0.55-0.65s (0.60s) [RECEIVING...] subspace lag beat -> Captain excuse streams cleanly
        EnqueueCaptainLine(
            $"CAPT: \"{captainExcuse}\"",
            CommsTextTone.AmberPrimary,
            onStart: () =>
            {
                if (_activeShip != targetShip)
                    return;
                AudioHooks.Play("comms_reply_blip");
                _faultStage = FaultSequenceStage.None;
            });
    }

    private void BuildConfrontationLines(ShipInfractionType violationType, out string officerPrompt, out string captainExcuse)
    {
        if (_activeShip == null)
        {
            officerPrompt = string.Empty;
            captainExcuse = string.Empty;
            return;
        }

        switch (violationType)
        {
            case ShipInfractionType.TransponderIdMismatch:
                officerPrompt = $"Our raw transponder reads '{_activeShip.GroundTruth.RawTransponderId}', which does not match your Data Slate code '{_activeShip.Slate.RegistrationCode}'.";
                captainExcuse = _activeShip.ConfrontationGuiltyExcuseTransponderId;
                break;

            case ShipInfractionType.ExpiredRegistration:
                (int cy, int cm) = Constants.GetStationCycle(_gameState.Day);
                officerPrompt = $"Your registration expired on {_activeShip.Slate.RegistrationExpiryDisplay}. Current cycle is {Constants.FormatStationCycle(cy, cm)}.";
                captainExcuse = _activeShip.ConfrontationGuiltyExcuseExpired;
                break;

            case ShipInfractionType.PrefixOrganizationMismatch:
                officerPrompt = $"Prefix '{_activeShip.Slate.DeclaredPrefix}' does not belong to '{_activeShip.Slate.DeclaredFactionName}'.";
                captainExcuse = _activeShip.ConfrontationGuiltyExcuseOrgMismatch;
                break;

            case ShipInfractionType.PrefixSpeciesMismatch:
                officerPrompt = $"Prefix '{_activeShip.Slate.DeclaredPrefix}' is restricted and does not permit a {_activeShip.Slate.DeclaredCaptainSpecies} captain.";
                captainExcuse = _activeShip.ConfrontationGuiltyExcuseSpeciesMismatch;
                break;

            case ShipInfractionType.PrefixHullSilhouetteMismatch:
                if (_activeShip.GroundTruth.IsClassSilhouetteMismatch)
                {
                    officerPrompt = $"Your Data Slate declares a {ShortClass(_activeShip.Slate.DeclaredShipClass)} vessel, yet sensors show a {ShortClass(_activeShip.GroundTruth.ActualShipClass)} hull silhouette.";
                    captainExcuse = _activeShip.ConfrontationGuiltyExcuseClassMismatch;
                }
                else
                {
                    officerPrompt = $"Your Data Slate declares '{_activeShip.Slate.DeclaredPrefix}', which does not match your hull silhouette.";
                    captainExcuse = _activeShip.ConfrontationGuiltyExcuseHull;
                }
                break;

            case ShipInfractionType.SpoofedWeaponsHot:
                officerPrompt = "Your Data Slate claims weapons OFFLINE, yet the Hull Scanner shows live power feeding forward mounts.";
                captainExcuse = _activeShip.ConfrontationGuiltyExcuseWeapons;
                break;

            case ShipInfractionType.UnexplainedCargoPowerDraw:
                officerPrompt = "Your manifest declares an empty unpowered hold, yet the Hull Scanner shows high-draw violet power in your cargo bay.";
                captainExcuse = _activeShip.ConfrontationGuiltyExcuseCargoPower;
                break;

            case ShipInfractionType.FalsifiedOriginWaveform:
                officerPrompt = $"Your thermal warp strip does not match your declared departure from {_activeShip.Slate.OriginSystem}.";
                captainExcuse = _activeShip.ConfrontationGuiltyExcuseOrigin;
                break;

            case ShipInfractionType.SpokenRouteDiscrepancy:
                officerPrompt = $"You stated departure from {_activeShip.GroundTruth.SpokenOriginSystem} on comms, contradicting your filed origin {_activeShip.Slate.OriginSystem}.";
                captainExcuse = _activeShip.ConfrontationGuiltyExcuseSpokenRoute;
                break;

            case ShipInfractionType.SpokenCargoDiscrepancy:
                officerPrompt = $"You declared {_activeShip.GroundTruth.SpokenCargoItem} on comms, contradicting your Cargo Manifest ({_activeShip.GroundTruth.WaferCargoManifestItem}).";
                captainExcuse = _activeShip.ConfrontationGuiltyExcuseSpokenCargo;
                break;

            case ShipInfractionType.BannedCargoItem:
                officerPrompt = $"Your Cargo Manifest lists {_activeShip.GroundTruth.WaferCargoManifestItem}, which is permanently banned at Void Gate 3.";
                captainExcuse = _activeShip.ConfrontationGuiltyExcuseBannedCargo;
                break;

            case ShipInfractionType.CargoManifestDiscrepancy:
                officerPrompt = $"Your Cargo Manifest cert-wafer lists {_activeShip.GroundTruth.WaferCargoManifestItem}, contradicting your Data Slate ({_activeShip.Slate.CargoManifest}).";
                captainExcuse = _activeShip.ConfrontationGuiltyExcuseManifestMismatch;
                break;

            case ShipInfractionType.WithheldIllicitCargoManifest:
                officerPrompt = "Your subspace bundle omitted the mandatory Cargo Manifest cert-wafer. Produce it or prepare for detention.";
                captainExcuse = _activeShip.ConfrontationGuiltyExcuseWithheldManifest;
                break;

            case ShipInfractionType.StokerMassMismatch:
                officerPrompt = $"Measured mass {_activeShip.GroundTruth.ActualMass:N0} T exceeds declared {_activeShip.Slate.DeclaredTonnage:N0} T."; // [AI-DRAFT] USER DIALOGUE PASS
                captainExcuse = string.IsNullOrWhiteSpace(_activeShip.ConfrontationGuiltyExcuseMassMismatch)
                    ? "Ballast trim runs heavy out of dock. Check the coil." // [AI-DRAFT] USER DIALOGUE PASS
                    : _activeShip.ConfrontationGuiltyExcuseMassMismatch;
                break;

            case ShipInfractionType.PortraitFaceMismatch:
                officerPrompt = "Viewscreen does not match slate photo."; // [AI-DRAFT] USER DIALOGUE PASS
                captainExcuse = _activeShip.ConfrontationGuiltyExcuseFaceMismatch;
                break;

            case ShipInfractionType.CrudeCrayonForgedHolo:
                officerPrompt = "Slate holo-portrait is forged."; // [AI-DRAFT] USER DIALOGUE PASS
                captainExcuse = _activeShip.ConfrontationGuiltyExcuseCrudeHolo;
                break;

            case ShipInfractionType.SpoofedBrokenCamera:
                officerPrompt = "Restore camera feed now."; // [AI-DRAFT] USER DIALOGUE PASS
                captainExcuse = _activeShip.ConfrontationGuiltyExcuseSpoofedCamera;
                break;

            case ShipInfractionType.UndeclaredBioContamination:
                officerPrompt = "Hull Scanner shows live bio-contamination in hold."; // [AI-DRAFT] USER DIALOGUE PASS
                captainExcuse = _activeShip.ConfrontationExcuseBioContam;
                break;

            case ShipInfractionType.MissingBioClearanceWafer:
                officerPrompt = "Outbreak vessel missing Bio-Clearance wafer."; // [AI-DRAFT] USER DIALOGUE PASS
                captainExcuse = _activeShip.ConfrontationExcuseMissingBio;
                break;

            case ShipInfractionType.ForgedBioClearanceWafer:
                officerPrompt = "Bio-Clearance seal or specimen invalid."; // [AI-DRAFT] USER DIALOGUE PASS
                captainExcuse = _activeShip.ConfrontationExcuseBioForgery;
                break;

            case ShipInfractionType.MissingTransitPass:
                officerPrompt = "Required Brengop Transit Pass missing."; // [AI-DRAFT] USER DIALOGUE PASS
                captainExcuse = _activeShip.ConfrontationExcuseMissingTransit;
                break;

            case ShipInfractionType.ForgedTransitPass:
                officerPrompt = "Brengop Transit Pass seal invalid."; // [AI-DRAFT] USER DIALOGUE PASS
                captainExcuse = _activeShip.ConfrontationExcuseTransitFault;
                break;

            default:
                officerPrompt = "Protocol discrepancy verified on your vessel.";
                captainExcuse = _activeShip.RefusalLine;
                break;
        }
    }

    // =========================================================================
    // Day 1+ Protocol Review Mode (Claim vs. Reality)
    // =========================================================================
    private bool IsReviewTargetUnlocked(ReviewTarget target) =>
        target switch
        {
            ReviewTarget.DataSlatePrefix => true,
            ReviewTarget.VisualSignalTransponderId => true,
            ReviewTarget.DataSlateWeapons => IsSpsUnlocked,
            ReviewTarget.SpsLensConduit => IsSpsUnlocked,
            ReviewTarget.SpsMiniScreenHotWeapons => IsSpsUnlocked,
            ReviewTarget.DataSlateOrigin => IsSpectrometerOperational,
            ReviewTarget.WarpStripPaper => IsSpectrometerOperational,
            ReviewTarget.TopHeaderCycle => IsManualUnlocked,
            ReviewTarget.DataSlateOrg => IsManualUnlocked,
            ReviewTarget.DataSlateExpiry => IsManualUnlocked,
            ReviewTarget.DataSlateSpecies => IsManualUnlocked,
            ReviewTarget.DataSlateClass => IsManualHullsEnforced,
            ReviewTarget.ViewportShipHull => IsManualHullsEnforced || _captainRefusedCompliance,
            ReviewTarget.DataSlateCargo => IsCargoPowerUnlocked,
            ReviewTarget.SpsMiniScreenCargoPower => IsCargoPowerUnlocked,
            ReviewTarget.ReferenceManualPrefixEntry => IsManualUnlocked,
            ReviewTarget.ReferenceManualSpeciesEntry => IsManualUnlocked,
            ReviewTarget.ReferenceManualHullEntry => IsManualHullsEnforced,
            ReviewTarget.CommsTranscriptStatement => IsSpectrometerOperational || IsCargoPowerUnlocked,
            ReviewTarget.CargoManifestWafer => IsWaferWriterOperational,
            ReviewTarget.ReferenceManualCargoBannedEntry => IsCargoManualTabUnlocked,
            ReviewTarget.WaferWriterModule => IsWaferWriterOperational,
            ReviewTarget.DataSlateMass => IsStokerOperational,
            ReviewTarget.StokerMeasuredMassLed => IsStokerOperational && _stokerMassAnchoredForShip,
            ReviewTarget.ViewscreenPortrait => IsFaceBribesUnlocked,
            ReviewTarget.DataSlateHoloPortrait => IsFaceBribesUnlocked,
            ReviewTarget.SpsMiniScreenCommsSpoof => IsFaceBribesUnlocked,
            ReviewTarget.SpsMiniScreenBioAnomaly => IsBioQuarantineUnlocked,
            ReviewTarget.BioClearanceWafer => IsBioQuarantineUnlocked,
            ReviewTarget.BioClearanceWaferReg => IsBioQuarantineUnlocked,
            ReviewTarget.BioClearanceWaferExpiry => IsBioQuarantineUnlocked,
            ReviewTarget.BioClearanceWaferSeal => IsBioQuarantineUnlocked,
            ReviewTarget.TransitPassWafer => IsTransitPassUnlocked,
            ReviewTarget.TransitPassWaferReg => IsTransitPassUnlocked,
            ReviewTarget.TransitPassWaferExpiry => IsTransitPassUnlocked,
            ReviewTarget.TransitPassWaferSeal => IsTransitPassUnlocked,
            _ => false
        };

    private bool TryHandleProtocolReviewClick(VirtualMouseState mouse)
    {
        if (_faultStage != FaultSequenceStage.None)
            return false;

        // Allow clicking [ANCHOR] on the Stellar Stoker even while Protocol Review mode is active
        if (IsStokerOperational && mouse.IsHit(StokerAnchorBtnX, StokerAnchorBtnY, StokerAnchorBtnW, StokerAnchorBtnH))
        {
            TryAnchorStokerMassForActiveShip();
            return true;
        }

        ReviewTarget hitTarget = DetectProtocolReviewTargetAtMouse(mouse);
        if (hitTarget == ReviewTarget.None || _activeShip == null)
            return false;

        if (hitTarget == ReviewTarget.ReferenceManualPrefixEntry &&
            _deskItems.TryGetValue(DeskItemId.ReferenceManual, out DraggableDeskItem? manualItem))
        {
            int rowStartY = manualItem.Y + 39;
            int clickedIdx = (mouse.Y - rowStartY) / 12;
            if (clickedIdx >= 0 && clickedIdx < ManualPrefixDirectory.Length)
            {
                SyncManualSelectionToDirectoryIndex(clickedIdx);
            }
        }

        AudioHooks.Play("terminal_key_click");

        // Standalone violation: Day 14+ compliance refusal
        if (hitTarget == ReviewTarget.ViewportShipHull && _captainRefusedCompliance)
        {
            TryTriggerOrReportDuplicateFault(
                ShipInfractionType.RefusedShieldsOrWeaponsCompliance,
                "OUTRIGHT REFUSAL TO LOWER SHIELDS / POWER DOWN WEAPONS",
                ReviewTarget.ViewportShipHull,
                ReviewTarget.None);
            return true;
        }

        if (_reviewFirstSelection == ReviewTarget.None)
        {
            _reviewFirstSelection = hitTarget;
            _reviewStatusNote = $"REVIEW 1/2: {FormatReviewTargetLabel(hitTarget)}";
            return true;
        }

        if (_reviewFirstSelection == hitTarget)
        {
            _reviewFirstSelection = ReviewTarget.None;
            _reviewStatusNote = "SELECTION CLEARED.";
            return true;
        }

        EvaluateProtocolReviewPair(_reviewFirstSelection, hitTarget);
        _reviewFirstSelection = ReviewTarget.None;
        return true;
    }

    private ReviewTarget DetectProtocolReviewTargetAtMouse(VirtualMouseState mouse)
    {
        if (_activeShip == null)
            return ReviewTarget.None;

        if (IsReviewTargetUnlocked(ReviewTarget.TopHeaderCycle) &&
            mouse.IsHit(TopCycleX, TopCycleY, TopCycleW, TopCycleH))
        {
            return ReviewTarget.TopHeaderCycle;
        }

        if (IsReviewTargetUnlocked(ReviewTarget.VisualSignalTransponderId) &&
            mouse.IsHit(_layout.FeedBox.X, _layout.FeedBox.Y, _layout.FeedBox.W, _layout.FeedBox.H))
        {
            return ReviewTarget.VisualSignalTransponderId;
        }

        if (IsReviewTargetUnlocked(ReviewTarget.ViewscreenPortrait) &&
            IsShipInspectableForReview &&
            mouse.IsHit(GetLivePortraitDestRect()))
        {
            return ReviewTarget.ViewscreenPortrait;
        }

        // Clickable Captain Auto-Interrogation Statement inside CRT Comms Log (scroll-aware hitbox)
        if (IsReviewTargetUnlocked(ReviewTarget.CommsTranscriptStatement) &&
            TryGetVisibleTranscriptStatementRect(out Rectangle stmtRect) &&
            mouse.IsHit(stmtRect))
        {
            return ReviewTarget.CommsTranscriptStatement;
        }

        // Day 12+ Printed Cert-Wafers on desk (topmost first): Cargo Manifest, Day 21+ Bio-Clearance, Day 24+ Transit Pass
        if (IsWaferWriterOperational && _deskWafers.Count > 0)
        {
            for (int wIdx = _deskWafers.Count - 1; wIdx >= 0; wIdx--)
            {
                CertWaferCard wCard = _deskWafers[wIdx];
                if (!mouse.IsHit(wCard.X, wCard.Y, WaferCardW, WaferCardH))
                    continue;

                if (wCard.WaferType == CertWaferType.BioClearance && IsBioQuarantineUnlocked && _bioWaferPrintedForActiveShip)
                {
                    bool matchesBio = string.Equals(wCard.ShipRegistration, _activeShip.Slate.RegistrationCode, StringComparison.OrdinalIgnoreCase) ||
                                      (_activeShip.GroundTruth.BioClearanceWafer != null &&
                                       string.Equals(wCard.ShipRegistration, _activeShip.GroundTruth.BioClearanceWafer.VesselRegistration, StringComparison.OrdinalIgnoreCase));
                    if (matchesBio)
                    {
                        int ey = wCard.Y + 26;
                        if (mouse.Y < ey + 21) return ReviewTarget.BioClearanceWaferReg;
                        if (mouse.Y >= ey + 68 && mouse.Y < ey + 88) return ReviewTarget.BioClearanceWaferExpiry;
                        return ReviewTarget.BioClearanceWaferSeal;
                    }
                }
                else if (wCard.WaferType == CertWaferType.TransitPass && IsTransitPassUnlocked && _transitWaferPrintedForActiveShip)
                {
                    bool matchesTransit = string.Equals(wCard.ShipRegistration, _activeShip.Slate.RegistrationCode, StringComparison.OrdinalIgnoreCase) ||
                                          (_activeShip.GroundTruth.TransitPassWafer != null &&
                                           string.Equals(wCard.ShipRegistration, _activeShip.GroundTruth.TransitPassWafer.VesselRegistration, StringComparison.OrdinalIgnoreCase));
                    if (matchesTransit)
                    {
                        int ey = wCard.Y + 26;
                        if (mouse.Y < ey + 21) return ReviewTarget.TransitPassWaferReg;
                        if (mouse.Y >= ey + 68 && mouse.Y < ey + 88) return ReviewTarget.TransitPassWaferExpiry;
                        return ReviewTarget.TransitPassWaferSeal;
                    }
                }
                else if (wCard.WaferType == CertWaferType.CargoManifest &&
                         string.Equals(wCard.ShipRegistration, _activeShip.Slate.RegistrationCode, StringComparison.OrdinalIgnoreCase))
                {
                    return ReviewTarget.CargoManifestWafer;
                }
                break;
            }
        }

        // Day 15+ Stellar Stoker 2-line Digital LED readout (once [ANCHOR] has measured physical mass)
        if (IsReviewTargetUnlocked(ReviewTarget.StokerMeasuredMassLed) &&
            mouse.IsHit(StokerLedX, StokerLedY, StokerLedW, StokerLedH))
        {
            return ReviewTarget.StokerMeasuredMassLed;
        }

        // Day 12+ Wafer Writer module (for flagging omitted / withheld Cargo Manifest, Bio-Clearance, or Transit Pass packet)
        if (IsReviewTargetUnlocked(ReviewTarget.WaferWriterModule) &&
            mouse.IsHit(_layout.WaferWriter.X, _layout.WaferWriter.Y, _layout.WaferWriter.W, _layout.WaferWriter.H))
        {
            return ReviewTarget.WaferWriterModule;
        }

        // Day 2+ SPS Anomaly Mini-Screen rows act as direct 1-click Interrogate triggers (Addendum A),
        // never 2-item Protocol Review pairing targets (eliminating SPS-vs-SPS false contradictions).

        if (IsReviewTargetUnlocked(ReviewTarget.SpsLensConduit) && _spsEnabled && mouse.IsHit(_lastSpsLensRect))
        {
            Rectangle shipRect = GetActiveShipHullScreenRect();
            bool lensOverlapsShip =
                _lastSpsLensRect.X < shipRect.X + shipRect.Width &&
                _lastSpsLensRect.X + _lastSpsLensRect.Width > shipRect.X &&
                _lastSpsLensRect.Y < shipRect.Y + shipRect.Height &&
                _lastSpsLensRect.Y + _lastSpsLensRect.Height > shipRect.Y;

            if (lensOverlapsShip)
                return ReviewTarget.SpsLensConduit;
        }

        if (IsReviewTargetUnlocked(ReviewTarget.ViewportShipHull) &&
            mouse.IsHit(ViewportInnerX, ViewportInnerY, ViewportInnerW, ViewportInnerH))
        {
            return ReviewTarget.ViewportShipHull;
        }

        if (IsReviewTargetUnlocked(ReviewTarget.WarpStripPaper) &&
            _warpPhase == WarpPrinterPhase.AnchoredReadyToTear &&
            mouse.IsHit(StripAnchorX, StripAnchorY, StripWidth, StripFullHeight))
        {
            return ReviewTarget.WarpStripPaper;
        }

        for (int i = _zOrder.Count - 1; i >= 0; i--)
        {
            DeskItemId id = _zOrder[i];
            DraggableDeskItem item = _deskItems[id];
            if (!item.IsVisible)
                continue;

            if (id == DeskItemId.DataSlate && IsDataSlateInClearanceDock && _phase == EncounterPhase.UploadingClearance)
                continue;

            if (!mouse.IsHit(item.X, item.Y, item.Width, item.Height))
                continue;

            if (id == DeskItemId.WarpStrip &&
                IsReviewTargetUnlocked(ReviewTarget.WarpStripPaper) &&
                _warpPhase == WarpPrinterPhase.TornOffFreeDocument)
            {
                return ReviewTarget.WarpStripPaper;
            }

            if (id == DeskItemId.DataSlate && IsShipInspectableForReview && IsSlateReadableForReview)
            {
                if (IsReviewTargetUnlocked(ReviewTarget.DataSlateHoloPortrait) &&
                    mouse.IsHit(GetDataSlateHoloPortraitRect()))
                {
                    return ReviewTarget.DataSlateHoloPortrait;
                }

                int rightHotW = item.Width - 78; // 106px

                if (_gameState.Day == 1)
                {
                    if (mouse.IsHit(item.X + 73, item.Y + 22, rightHotW, 30) ||
                        mouse.IsHit(item.X + 73, item.Y + 55, rightHotW, 26))
                    {
                        return ReviewTarget.DataSlatePrefix;
                    }
                    return ReviewTarget.None;
                }

                if (_gameState.Day < _config.DayUnlockWarpScanner)
                {
                    if (mouse.IsHit(item.X + 73, item.Y + 21, rightHotW, 26))
                        return ReviewTarget.DataSlatePrefix;

                    if (mouse.IsHit(item.X + 73, item.Y + 50, rightHotW, 15))
                        return ReviewTarget.DataSlateWeapons;

                    return ReviewTarget.None;
                }

                if (mouse.IsHit(item.X + 73, item.Y + 21, rightHotW, 22))
                    return ReviewTarget.DataSlatePrefix;

                if (mouse.IsHit(item.X + 73, item.Y + 44, rightHotW, 13))
                    return IsReviewTargetUnlocked(ReviewTarget.DataSlateClass) ? ReviewTarget.DataSlateClass : ReviewTarget.None;

                if (mouse.IsHit(item.X + 73, item.Y + 58, rightHotW, 13))
                    return IsReviewTargetUnlocked(ReviewTarget.DataSlateWeapons) ? ReviewTarget.DataSlateWeapons : ReviewTarget.None;

                if (mouse.IsHit(item.X + 73, item.Y + 72, rightHotW, 13))
                    return IsReviewTargetUnlocked(ReviewTarget.DataSlateMass) ? ReviewTarget.DataSlateMass : ReviewTarget.None;

                int rowW = item.Width - 8;
                if (mouse.IsHit(item.X + 4, item.Y + 103, rowW, 12))
                    return IsReviewTargetUnlocked(ReviewTarget.DataSlateOrg) ? ReviewTarget.DataSlateOrg : ReviewTarget.None;

                if (mouse.IsHit(item.X + 4, item.Y + 115, rowW, 12))
                    return IsReviewTargetUnlocked(ReviewTarget.DataSlateExpiry) ? ReviewTarget.DataSlateExpiry : ReviewTarget.None;

                if (mouse.IsHit(item.X + 4, item.Y + 139, rowW, 12))
                    return IsReviewTargetUnlocked(ReviewTarget.DataSlateSpecies) ? ReviewTarget.DataSlateSpecies : ReviewTarget.None;

                if (mouse.IsHit(item.X + 4, item.Y + 151, rowW, 12))
                    return IsReviewTargetUnlocked(ReviewTarget.DataSlateOrigin) ? ReviewTarget.DataSlateOrigin : ReviewTarget.None;

                if (mouse.IsHit(item.X + 4, item.Y + 175, rowW, 24))
                    return IsReviewTargetUnlocked(ReviewTarget.DataSlateCargo) ? ReviewTarget.DataSlateCargo : ReviewTarget.None;
            }
            else if (id == DeskItemId.ReferenceManual && IsManualUnlocked)
            {
                int mx = item.X;
                int my = item.Y;
                int maxTab = IsCargoManualTabUnlocked ? 3 : (IsManualHullsEnforced ? 2 : 1);
                int activeTab = Math.Clamp(_manualActiveTab, 0, maxTab);

                // Leave tab header bar and faction/class cycling buttons free for navigation
                if (mouse.IsHit(mx, my, item.Width, 38))
                    return ReviewTarget.None;

                if (activeTab == 0)
                {
                    int rowsH = ManualPrefixDirectory.Length * 12;
                    if (mouse.IsHit(mx + 6, my + 39, item.Width - 12, rowsH))
                        return ReviewTarget.ReferenceManualPrefixEntry;
                }
                else if (activeTab == 1)
                {
                    if (mouse.IsHit(mx + 6, my + 60, item.Width - 12, item.Height - 66))
                        return ReviewTarget.ReferenceManualSpeciesEntry;
                }
                else if (activeTab == 2 && IsManualHullsEnforced)
                {
                    if (mouse.IsHit(mx + 6, my + 60, item.Width - 12, 88))
                        return ReviewTarget.ReferenceManualHullEntry;
                }
                else if (activeTab == 3 && IsCargoManualTabUnlocked)
                {
                    int bannedRowsH = CargoCatalog.Load().BannedCargoList.Count * 18 + 4;
                    if (mouse.IsHit(mx + 6, my + 50, item.Width - 12, bannedRowsH))
                        return ReviewTarget.ReferenceManualCargoBannedEntry;
                }

                return ReviewTarget.None;
            }

            return ReviewTarget.None;
        }

        return ReviewTarget.None;
    }

    /// <summary>
    /// Addendum A: Clicking any active [!] alert on the SPS Anomaly Mini-Screen issues a direct 1-click
    /// Comms Interrogation challenge to the vessel (both inside and outside Protocol Review mode).
    /// </summary>
    internal bool TryHandleSpsMiniScreenDirectInterrogate(VirtualMouseState mouse)
    {
        if (!mouse.LeftPressed || !IsSpsUnlocked || _activeShip == null || !IsShipInspectableForReview)
            return false;

        if (_hostileRefusalActive || HasActiveProtocolFaultTrace || _isTransmittingMissingWafer)
            return false;

        if (_spsLoggedAnomalies.Count == 0 || !mouse.IsHit(SpsMiniX, SpsMiniY, SpsMiniW, SpsMiniH))
            return false;

        int maxRows = Math.Min(4, _spsLoggedAnomalies.Count);
        for (int i = 0; i < maxRows; i++)
        {
            SpsAnomalyEntry entry = _spsLoggedAnomalies[i];
            if (entry.IsCooled)
                continue;

            Rectangle rowRect = GetSpsMiniAnomalyRowRect(i, maxRows);
            if (!mouse.IsHit(rowRect))
                continue;

            _protocolReviewModeActive = false;
            _reviewFirstSelection = ReviewTarget.None;
            InterrogateSpsLoggedAnomaly(entry);
            return true;
        }

        return false;
    }

    private void InterrogateSpsLoggedAnomaly(SpsAnomalyEntry entry)
    {
        if (_activeShip == null)
            return;

        ShipGroundTruth truth = _activeShip.GroundTruth;
        switch (entry.Kind)
        {
            case SpsAnomalyKind.SpoofedComms:
            {
                if (!IsFaceBribesUnlocked)
                    return;

                entry.WasVerified = true;
                if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.SpoofedBrokenCamera) ||
                    (truth.UsesStaticViewscreen && truth.ActualCommsPowered))
                {
                    TryTriggerOrReportDuplicateFault(
                        ShipInfractionType.SpoofedBrokenCamera,
                        "SPOOFED CAMERA: BRIDGE COMMS POWERED ON SPS",
                        ReviewTarget.SpsMiniScreenCommsSpoof,
                        ReviewTarget.ViewscreenPortrait);
                }
                else
                {
                    LogNoDiscrepancyDetected(ReviewTarget.SpsMiniScreenCommsSpoof, ReviewTarget.ViewscreenPortrait);
                }
                return;
            }

            case SpsAnomalyKind.HotWeaponMount:
            {
                if (_pendingWeaponsOrder)
                {
                    _reviewStatusNote = "AWAITING WEAPONS...";
                    AudioHooks.Play("terminal_key_click");
                    return;
                }

                if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.SpoofedWeaponsHot) ||
                    (truth.HasSpoofedWeapons && truth.ActualWeaponsHot && !truth.ActualShieldsUp))
                {
                    entry.WasVerified = true;
                    TryTriggerOrReportDuplicateFault(
                        ShipInfractionType.SpoofedWeaponsHot,
                        "SPOOFED WEAPONS: SLATE 'OFFLINE' vs HOT SPS MOUNT",
                        ReviewTarget.SpsMiniScreenHotWeapons,
                        ReviewTarget.DataSlateWeapons);
                }
                else if (_captainRefusedCompliance)
                {
                    entry.WasVerified = true;
                    TryTriggerOrReportDuplicateFault(
                        ShipInfractionType.RefusedShieldsOrWeaponsCompliance,
                        "OUTRIGHT REFUSAL TO POWER DOWN WEAPONS",
                        ReviewTarget.SpsMiniScreenHotWeapons,
                        ReviewTarget.ViewportShipHull);
                }
                else if (truth.ActualWeaponsHot && !truth.ActualShieldsUp)
                {
                    _pendingWeaponsOrder = true;
                    _complianceTimer = _activeShip.ComplianceDelaySeconds;
                    _reviewStatusNote = "ORDER: PWR DOWN WPN.";
                    AudioHooks.Play("terminal_key_confirm");
                    EnqueueOfficerLine("Power down weapons.", CommsTextTone.ClearanceTeal);
                }
                else
                {
                    LogNoDiscrepancyDetected(ReviewTarget.SpsMiniScreenHotWeapons, ReviewTarget.DataSlateWeapons);
                }
                return;
            }

            case SpsAnomalyKind.VioletCargoPower:
            {
                if (!IsCargoPowerUnlocked || truth.ActualShieldsUp)
                    return;

                if (IsWaferWriterOperational &&
                    truth.ExpectsCargoManifestWafer &&
                    truth.CargoManifestInitiallyOmitted &&
                    !truth.CargoManifestTransmitted &&
                    !truth.OmittedManifestIsDishonest)
                {
                    entry.IsCooled = true;
                    entry.WasVerified = true;
                    _noFaultTraceTimer = NoFaultTraceDurationSeconds;
                    _noFaultTargetA = ReviewTarget.SpsMiniScreenCargoPower;
                    _noFaultTargetB = ReviewTarget.WaferWriterModule;
                    _reviewStatusNote = "REQUESTING MANIFEST...";
                    _transmittingMissingWaferType = CertWaferType.CargoManifest;
                    _isTransmittingMissingWafer = true;
                    _missingWaferTransmitElapsed = 0f;
                    AudioHooks.Play("terminal_key_confirm");
                    EnqueueOfficerLine("Cargo power detected. Transmit Cargo Manifest.", CommsTextTone.ClearanceTeal); // [AI-DRAFT] USER DIALOGUE PASS
                    EnqueueCaptainLine(
                        $"CAPT: \"{_activeShip.HonestOmittedManifestReplyLine}\"",
                        CommsTextTone.AmberPrimary,
                        preDelaySeconds: 0.18f,
                        showReceivingIndicatorDuringPreDelay: true,
                        suppressAutoReceivingLag: true);
                    return;
                }

                if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.WithheldIllicitCargoManifest) ||
                    (truth.ExpectsCargoManifestWafer &&
                     truth.CargoManifestInitiallyOmitted &&
                     !truth.CargoManifestTransmitted &&
                     truth.OmittedManifestIsDishonest))
                {
                    entry.WasVerified = true;
                    TryTriggerOrReportDuplicateFault(
                        ShipInfractionType.WithheldIllicitCargoManifest,
                        "WITHHELD CARGO MANIFEST PACKET",
                        ReviewTarget.SpsMiniScreenCargoPower,
                        ReviewTarget.WaferWriterModule);
                    return;
                }

                if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.BannedCargoItem))
                {
                    entry.WasVerified = true;
                    TryTriggerOrReportDuplicateFault(
                        ShipInfractionType.BannedCargoItem,
                        $"SPS VIOLET POWERED CONTRABAND ({truth.WaferCargoManifestItem.ToUpperInvariant()})",
                        ReviewTarget.SpsMiniScreenCargoPower,
                        ReviewTarget.CargoManifestWafer);
                    return;
                }

                if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.UnexplainedCargoPowerDraw))
                {
                    entry.WasVerified = true;
                    TryTriggerOrReportDuplicateFault(
                        ShipInfractionType.UnexplainedCargoPowerDraw,
                        "SPS VIOLET POWER DRAW IN DECLARED HOLD",
                        ReviewTarget.SpsMiniScreenCargoPower,
                        ReviewTarget.DataSlateCargo);
                    return;
                }

                // Honest powered freight (or draw already explained by manifest)
                entry.IsCooled = true;
                entry.WasVerified = true;
                _noFaultTraceTimer = NoFaultTraceDurationSeconds;
                _noFaultTargetA = ReviewTarget.SpsMiniScreenCargoPower;
                _noFaultTargetB = ReviewTarget.CargoManifestWafer;
                _reviewStatusNote = "CARGO DRAW ACCOUNTED.";
                AudioHooks.Play("terminal_key_confirm");
                EnqueueOfficerLine("Hold power active under declared manifest.", CommsTextTone.ClearanceTeal); // [AI-DRAFT] USER DIALOGUE PASS
                EnqueueCaptainLine( // [AI-DRAFT] USER DIALOGUE PASS
                    "CAPT: \"Cargo draw is logged and paid.\"",
                    CommsTextTone.AmberPrimary,
                    preDelaySeconds: 0.16f,
                    showReceivingIndicatorDuringPreDelay: true,
                    suppressAutoReceivingLag: true);
                return;
            }

            case SpsAnomalyKind.BioContamination:
            {
                if (!IsBioQuarantineUnlocked || truth.ActualShieldsUp)
                    return;

                if (IsWaferWriterOperational &&
                    truth.ExpectsBioClearanceWafer &&
                    truth.BioClearanceInitiallyOmitted &&
                    !truth.BioClearanceTransmitted &&
                    !truth.BioClearanceOmittedIsDishonest)
                {
                    entry.IsCooled = true;
                    entry.WasVerified = true;
                    _noFaultTraceTimer = NoFaultTraceDurationSeconds;
                    _noFaultTargetA = ReviewTarget.SpsMiniScreenBioAnomaly;
                    _noFaultTargetB = ReviewTarget.WaferWriterModule;
                    _reviewStatusNote = "REQUESTING BIO WAFER...";
                    _transmittingMissingWaferType = CertWaferType.BioClearance;
                    _isTransmittingMissingWafer = true;
                    _missingWaferTransmitElapsed = 0f;
                    AudioHooks.Play("terminal_key_confirm");
                    EnqueueOfficerLine("Biological trace in hold. Send Bio-Clearance.", CommsTextTone.ClearanceTeal); // [AI-DRAFT] USER DIALOGUE PASS
                    EnqueueCaptainLine(
                        $"CAPT: \"{_activeShip.HonestOmittedBioWaferReplyLine}\"",
                        CommsTextTone.AmberPrimary,
                        preDelaySeconds: 0.18f,
                        showReceivingIndicatorDuringPreDelay: true,
                        suppressAutoReceivingLag: true);
                    return;
                }

                if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.MissingBioClearanceWafer) ||
                    (truth.ExpectsBioClearanceWafer &&
                     truth.BioClearanceInitiallyOmitted &&
                     !truth.BioClearanceTransmitted &&
                     truth.BioClearanceOmittedIsDishonest))
                {
                    entry.WasVerified = true;
                    TryTriggerOrReportDuplicateFault(
                        ShipInfractionType.MissingBioClearanceWafer,
                        "MISSING REQUIRED BIO-CLEARANCE WAFER",
                        ReviewTarget.SpsMiniScreenBioAnomaly,
                        ReviewTarget.WaferWriterModule);
                    return;
                }

                if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.UndeclaredBioContamination) ||
                    !truth.ExpectsBioClearanceWafer)
                {
                    entry.WasVerified = true;
                    TryTriggerOrReportDuplicateFault(
                        ShipInfractionType.UndeclaredBioContamination,
                        "UNDECLARED BIO-CONTAMINATION (SPS GREEN)",
                        ReviewTarget.SpsMiniScreenBioAnomaly,
                        ReviewTarget.DataSlateCargo);
                    return;
                }

                // Vessel carries declared biological lot + Bio-Clearance wafer (valid OR forged permit for inspection)
                entry.IsCooled = true;
                entry.WasVerified = true;
                _noFaultTraceTimer = NoFaultTraceDurationSeconds;
                _noFaultTargetA = ReviewTarget.SpsMiniScreenBioAnomaly;
                _noFaultTargetB = ReviewTarget.BioClearanceWafer;
                _reviewStatusNote = "CHECK BIO WAFER.";
                AudioHooks.Play("terminal_key_confirm");
                EnqueueOfficerLine("Biological cargo flagged in cargo bay.", CommsTextTone.ClearanceTeal); // [AI-DRAFT] USER DIALOGUE PASS
                EnqueueCaptainLine( // [AI-DRAFT] USER DIALOGUE PASS
                    "CAPT: \"Declared specimen. Bio-Clearance wafer transmitted.\"",
                    CommsTextTone.AmberPrimary,
                    preDelaySeconds: 0.16f,
                    showReceivingIndicatorDuringPreDelay: true,
                    suppressAutoReceivingLag: true);
                return;
            }
        }
    }

    private void TryTriggerOrReportDuplicateFault(
        ShipInfractionType violationType,
        string summary,
        ReviewTarget highlightA,
        ReviewTarget highlightB)
    {
        if (_activeShip == null)
            return;

        if (_activeShip.FlaggedInfractions.Contains(violationType))
        {
            _protocolReviewModeActive = false;
            _reviewFirstSelection = ReviewTarget.None;
            _duplicateFaultNoteTimer = DuplicateFaultNoteDurationSeconds;
            _reviewStatusNote = "MISMATCH ALREADY FOUND";
            AddSystemLogLine("[SYS] PROTOCOL REVIEW: MISMATCH ALREADY FOUND.", CommsTextTone.AmberPrimary);
            AudioHooks.Play("terminal_key_click");
            return;
        }

        BeginProtocolFaultSequence(violationType, summary, highlightA, highlightB);
    }

    private void EvaluateProtocolReviewPair(ReviewTarget a, ReviewTarget b)
    {
        if (_activeShip == null)
            return;

        static bool IsSpsMiniScreenTarget(ReviewTarget t) =>
            t is ReviewTarget.SpsMiniScreenHotWeapons
                or ReviewTarget.SpsMiniScreenCargoPower
                or ReviewTarget.SpsMiniScreenCommsSpoof
                or ReviewTarget.SpsMiniScreenBioAnomaly;

        // Addendum A: SPS LOG alerts are direct 1-click Interrogate prompts; never pair SPS rows against each other.
        if (IsSpsMiniScreenTarget(a) && IsSpsMiniScreenTarget(b))
        {
            LogNoDiscrepancyDetected(a, b);
            return;
        }

        bool IsPair(ReviewTarget x, ReviewTarget y) => (a == x && b == y) || (a == y && b == x);
        static bool IsManualRegistryTarget(ReviewTarget t) =>
            t is ReviewTarget.ReferenceManualPrefixEntry or ReviewTarget.ReferenceManualSpeciesEntry;

        ShipGroundTruth truth = _activeShip.GroundTruth;

        // 0b. Day 18+ Spoofed Broken Camera: SPS Mini-Screen [!] SPOOFED COMMS vs. Viewscreen Portrait (or SPS Lens Conduit)
        if (IsFaceBribesUnlocked &&
            (IsPair(ReviewTarget.SpsMiniScreenCommsSpoof, ReviewTarget.ViewscreenPortrait) ||
             IsPair(ReviewTarget.SpsMiniScreenCommsSpoof, ReviewTarget.SpsLensConduit) ||
             (IsPair(ReviewTarget.ViewscreenPortrait, ReviewTarget.SpsLensConduit) && truth.UsesStaticViewscreen)))
        {
            if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.SpoofedBrokenCamera) ||
                (truth.UsesStaticViewscreen && truth.ActualCommsPowered))
            {
                foreach (SpsAnomalyEntry entry in _spsLoggedAnomalies)
                {
                    if (entry.Kind == SpsAnomalyKind.SpoofedComms && !entry.IsCooled)
                    {
                        entry.WasVerified = true;
                    }
                }

                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.SpoofedBrokenCamera,
                    "SPOOFED CAMERA: BRIDGE COMMS POWERED ON SPS",
                    ReviewTarget.SpsMiniScreenCommsSpoof,
                    ReviewTarget.ViewscreenPortrait);
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 0c. Day 18+ Mandatory Viewscreen Face Match (Live Viewscreen Portrait vs. Data Slate 64x64 Holo Photo)
        if (IsFaceBribesUnlocked &&
            IsPair(ReviewTarget.ViewscreenPortrait, ReviewTarget.DataSlateHoloPortrait))
        {
            if (truth.UsesStaticViewscreen)
            {
                if (truth.ActualCommsPowered &&
                    _spsLoggedAnomalies.Any(e => e.Kind == SpsAnomalyKind.SpoofedComms && !e.IsCooled))
                {
                    TryTriggerOrReportDuplicateFault(
                        ShipInfractionType.SpoofedBrokenCamera,
                        "SPOOFED CAMERA: BRIDGE COMMS POWERED ON SPS",
                        ReviewTarget.SpsMiniScreenCommsSpoof,
                        ReviewTarget.ViewscreenPortrait);
                }
                else
                {
                    _protocolReviewModeActive = false;
                    _reviewFirstSelection = ReviewTarget.None;
                    _reviewStatusNote = "STATIC FEED -- SWEEP SCANNER.";
                    AddSystemLogLine("[REVIEW] VIDEO FEED STATIC -- SWEEP BRIDGE/COMMS ARRAY ON HULL SCANNER.", CommsTextTone.AmberPrimary);
                    AudioHooks.Play("terminal_key_click");
                }
                return;
            }

            if (_activeShip.Slate.CrudeCrayon ||
                truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.CrudeCrayonForgedHolo))
            {
                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.CrudeCrayonForgedHolo,
                    "FORGED SLATE HOLO PHOTO (CRUDE DRAWING)",
                    a, b);
            }
            else if (truth.ActualCaptainSpecies != _activeShip.Slate.HoloPortraitSpecies ||
                     (!string.IsNullOrWhiteSpace(truth.LivePortraitSeedId) &&
                      !string.Equals(truth.LivePortraitSeedId, _activeShip.Slate.PortraitSeedId, StringComparison.Ordinal)) ||
                     truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.PortraitFaceMismatch))
            {
                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.PortraitFaceMismatch,
                    "FACE IMPOSTOR: LIVE FEED vs SLATE HOLO PHOTO",
                    a, b);
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 0a. Day 15+ Stellar Stoker MEASURED LED vs. Data Slate MASS (or Cargo Manifest Wafer / Data Slate Cargo)
        if (IsPair(ReviewTarget.StokerMeasuredMassLed, ReviewTarget.DataSlateMass) ||
            IsPair(ReviewTarget.StokerMeasuredMassLed, ReviewTarget.CargoManifestWafer) ||
            IsPair(ReviewTarget.StokerMeasuredMassLed, ReviewTarget.DataSlateCargo))
        {
            if (IsStokerOperational && _stokerMassAnchoredForShip)
            {
                if (IsWaferWriterOperational &&
                    truth.ExpectsCargoManifestWafer &&
                    truth.CargoManifestInitiallyOmitted &&
                    !truth.CargoManifestTransmitted &&
                    !truth.OmittedManifestIsDishonest)
                {
                    // Honest captain omitted a legal Cargo Manifest accounting for extra freight mass -> transmits wafer!
                    _protocolReviewModeActive = false;
                    _reviewFirstSelection = ReviewTarget.None;
                    _noFaultTraceTimer = NoFaultTraceDurationSeconds;
                    _noFaultTargetA = a;
                    _noFaultTargetB = b;
                    _reviewStatusNote = "REQUESTING MANIFEST...";
                    _isTransmittingMissingWafer = true;
                    _missingWaferTransmitElapsed = 0f;
                    AudioHooks.Play("terminal_key_confirm");
                    EnqueueOfficerLine("Your hull mass exceeds your Data Slate. Transmit your Cargo Manifest cert-wafer.", CommsTextTone.ClearanceTeal);
                    EnqueueCaptainLine(
                        $"CAPT: \"{_activeShip.HonestOmittedManifestReplyLine}\"",
                        CommsTextTone.AmberPrimary,
                        preDelaySeconds: 0.18f,
                        showReceivingIndicatorDuringPreDelay: true,
                        suppressAutoReceivingLag: true);
                    return;
                }

                StokerCalibrationResult cal = ValidationEngine.EvaluateStokerMassCalibration(
                    _activeShip,
                    _gameState.Day,
                    _config,
                    _stokerSafeLoad,
                    _stokerShock);

                if (!cal.IsCalibrated || truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.StokerMassMismatch))
                {
                    TryTriggerOrReportDuplicateFault(
                        ShipInfractionType.StokerMassMismatch,
                        $"MEASURED {truth.ActualMass:N0} T vs DECLARED {_activeShip.Slate.DeclaredTonnage:N0} T",
                        a, b);
                }
                else
                {
                    LogNoDiscrepancyDetected(a, b);
                }
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 0. Data Slate REG CODE vs. Raw Transponder ID
        if (IsPair(ReviewTarget.DataSlatePrefix, ReviewTarget.VisualSignalTransponderId))
        {
            if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.TransponderIdMismatch) ||
                !string.Equals(truth.RawTransponderId, _activeShip.Slate.RegistrationCode, StringComparison.OrdinalIgnoreCase))
            {
                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.TransponderIdMismatch,
                    $"RAW ID '{truth.RawTransponderId}' vs SLATE '{_activeShip.Slate.RegistrationCode}'",
                    a, b);
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 1. Data Slate EXP vs. Top Console Station Cycle
        if (IsPair(ReviewTarget.DataSlateExpiry, ReviewTarget.TopHeaderCycle))
        {
            if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.ExpiredRegistration))
            {
                (int curY, int curM) = Constants.GetStationCycle(_gameState.Day);
                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.ExpiredRegistration,
                    $"EXPIRED REG ({_activeShip.Slate.RegistrationExpiryDisplay} < CYC {Constants.FormatStationCycle(curY, curM)})",
                    a, b);
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 2. Data Slate Prefix/ORG/Species vs. Brengop Reference Manual Registrar Entries (or direct Slate Prefix vs Org)
        if (IsPair(ReviewTarget.DataSlatePrefix, ReviewTarget.DataSlateOrg) ||
            ((a is ReviewTarget.DataSlatePrefix or ReviewTarget.DataSlateOrg) && IsManualRegistryTarget(b)) ||
            ((b is ReviewTarget.DataSlatePrefix or ReviewTarget.DataSlateOrg) && IsManualRegistryTarget(a)))
        {
            if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.PrefixOrganizationMismatch))
            {
                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.PrefixOrganizationMismatch,
                    $"PREFIX '{_activeShip.Slate.DeclaredPrefix}' vs ORG '{_activeShip.Slate.DeclaredFactionName}'",
                    a, b);
            }
            else if (IsManualRegistryTarget(a) || IsManualRegistryTarget(b))
            {
                if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.PrefixSpeciesMismatch))
                {
                    TryTriggerOrReportDuplicateFault(
                        ShipInfractionType.PrefixSpeciesMismatch,
                        $"PREFIX '{_activeShip.Slate.DeclaredPrefix}' PROHIBITS {_activeShip.Slate.DeclaredCaptainSpecies.ToString().ToUpperInvariant()}",
                        a, b);
                }
                else
                {
                    LogNoDiscrepancyDetected(a, b);
                }
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 3. Data Slate Prefix/ORG/SPEC vs. Data Slate SPEC or Brengop Reference Manual Registrar
        if (IsPair(ReviewTarget.DataSlatePrefix, ReviewTarget.DataSlateSpecies) ||
            IsPair(ReviewTarget.DataSlateOrg, ReviewTarget.DataSlateSpecies) ||
            (a == ReviewTarget.DataSlateSpecies && IsManualRegistryTarget(b)) ||
            (b == ReviewTarget.DataSlateSpecies && IsManualRegistryTarget(a)))
        {
            if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.PrefixSpeciesMismatch))
            {
                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.PrefixSpeciesMismatch,
                    $"PREFIX '{_activeShip.Slate.DeclaredPrefix}' PROHIBITS {_activeShip.Slate.DeclaredCaptainSpecies.ToString().ToUpperInvariant()}",
                    a, b);
            }
            else if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.PrefixOrganizationMismatch) &&
                     (IsManualRegistryTarget(a) || IsManualRegistryTarget(b)))
            {
                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.PrefixOrganizationMismatch,
                    $"PREFIX '{_activeShip.Slate.DeclaredPrefix}' vs ORG '{_activeShip.Slate.DeclaredFactionName}'",
                    a, b);
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 4. Data Slate Prefix/ORG/CLASS or Viewport Hull vs. Viewport Hull or Brengop Reference Manual HULLS tab (Day 10+)
        if (IsPair(ReviewTarget.DataSlatePrefix, ReviewTarget.ViewportShipHull) ||
            IsPair(ReviewTarget.DataSlateOrg, ReviewTarget.ViewportShipHull) ||
            IsPair(ReviewTarget.DataSlateClass, ReviewTarget.ViewportShipHull) ||
            IsPair(ReviewTarget.ViewportShipHull, ReviewTarget.ReferenceManualHullEntry) ||
            IsPair(ReviewTarget.DataSlateClass, ReviewTarget.ReferenceManualHullEntry) ||
            IsPair(ReviewTarget.DataSlatePrefix, ReviewTarget.ReferenceManualHullEntry) ||
            IsPair(ReviewTarget.DataSlateOrg, ReviewTarget.ReferenceManualHullEntry))
        {
            if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.PrefixHullSilhouetteMismatch))
            {
                string summary = truth.IsClassSilhouetteMismatch
                    ? $"CLASS '{ShortClass(_activeShip.Slate.DeclaredShipClass)}' vs {ShortClass(truth.ActualShipClass)} HULL"
                    : $"PREFIX '{_activeShip.Slate.DeclaredPrefix}' vs {ShipGenerator.GetHullFactionReadableName(truth.ActualVisualFaction)} HULL";
                TryTriggerOrReportDuplicateFault(ShipInfractionType.PrefixHullSilhouetteMismatch, summary, a, b);
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 5. Data Slate WPN: OFFLINE vs. SPS Anomaly Mini-Screen [!] HOT WPN or SPS Lens Conduit
        if (IsPair(ReviewTarget.DataSlateWeapons, ReviewTarget.SpsMiniScreenHotWeapons) ||
            IsPair(ReviewTarget.DataSlateWeapons, ReviewTarget.SpsLensConduit))
        {
            if (truth.HasSpoofedWeapons && truth.ActualWeaponsHot && !truth.ActualShieldsUp)
            {
                foreach (SpsAnomalyEntry entry in _spsLoggedAnomalies)
                {
                    if (entry.Kind == SpsAnomalyKind.HotWeaponMount && !entry.IsCooled)
                    {
                        entry.WasVerified = true;
                    }
                }

                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.SpoofedWeaponsHot,
                    "SPOOFED WEAPONS: SLATE 'OFFLINE' vs HOT SPS MOUNT",
                    a, b);
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 6. Data Slate CARGO / Cargo Manifest Wafer vs. SPS Anomaly Mini-Screen [!] POWERED CARGO or SPS Lens Conduit
        if (IsPair(ReviewTarget.DataSlateCargo, ReviewTarget.SpsMiniScreenCargoPower) ||
            IsPair(ReviewTarget.DataSlateCargo, ReviewTarget.SpsLensConduit) ||
            IsPair(ReviewTarget.CargoManifestWafer, ReviewTarget.SpsMiniScreenCargoPower) ||
            IsPair(ReviewTarget.CargoManifestWafer, ReviewTarget.SpsLensConduit))
        {
            if (IsCargoPowerUnlocked && truth.ActualCargoPowerDraw && !truth.ActualShieldsUp)
            {
                foreach (SpsAnomalyEntry entry in _spsLoggedAnomalies)
                {
                    if (entry.Kind == SpsAnomalyKind.VioletCargoPower && !entry.IsCooled)
                    {
                        entry.WasVerified = true;
                    }
                }

                if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.BannedCargoItem))
                {
                    TryTriggerOrReportDuplicateFault(
                        ShipInfractionType.BannedCargoItem,
                        $"SPS VIOLET POWERED CONTRABAND ({truth.WaferCargoManifestItem.ToUpperInvariant()})",
                        a, b);
                }
                else
                {
                    TryTriggerOrReportDuplicateFault(
                        ShipInfractionType.UnexplainedCargoPowerDraw,
                        "SPS VIOLET POWER DRAW IN DECLARED HOLD",
                        a, b);
                }
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 7. Data Slate Origin vs. Thermal Warp Strip
        if (IsPair(ReviewTarget.DataSlateOrigin, ReviewTarget.WarpStripPaper))
        {
            if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.FalsifiedOriginWaveform))
            {
                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.FalsifiedOriginWaveform,
                    $"WARP STRIP '{truth.ActualOriginSystem.ToUpperInvariant()}' vs SLATE '{_activeShip.Slate.OriginSystem.ToUpperInvariant()}'",
                    a, b);
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 8. Clickable Comms Transcript Statement vs. Origin (DataSlateOrigin / WarpStripPaper) on Day 4+
        if (IsPair(ReviewTarget.CommsTranscriptStatement, ReviewTarget.DataSlateOrigin) ||
            IsPair(ReviewTarget.CommsTranscriptStatement, ReviewTarget.WarpStripPaper))
        {
            if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.SpokenRouteDiscrepancy))
            {
                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.SpokenRouteDiscrepancy,
                    $"COMMS ORIGIN '{truth.SpokenOriginSystem.ToUpperInvariant()}' vs FILED '{_activeShip.Slate.OriginSystem.ToUpperInvariant()}'",
                    a, b);
            }
            else if ((a == ReviewTarget.WarpStripPaper || b == ReviewTarget.WarpStripPaper) &&
                     truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.FalsifiedOriginWaveform))
            {
                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.FalsifiedOriginWaveform,
                    $"WARP STRIP '{truth.ActualOriginSystem.ToUpperInvariant()}' vs SPOKEN '{_activeShip.Slate.OriginSystem.ToUpperInvariant()}'",
                    a, b);
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 9. Clickable Comms Transcript Statement vs. Cargo Manifest Cert-Wafer or Data Slate Cargo on Day 12+
        if (IsPair(ReviewTarget.CommsTranscriptStatement, ReviewTarget.CargoManifestWafer) ||
            IsPair(ReviewTarget.CommsTranscriptStatement, ReviewTarget.DataSlateCargo))
        {
            if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.SpokenCargoDiscrepancy))
            {
                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.SpokenCargoDiscrepancy,
                    $"COMMS CARGO '{truth.SpokenCargoItem.ToUpperInvariant()}' vs MANIFEST '{truth.WaferCargoManifestItem.ToUpperInvariant()}'",
                    a, b);
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 10. Cargo Manifest Cert-Wafer / Data Slate Cargo vs. Manual CARGO Banned List on Day 12+
        if (IsPair(ReviewTarget.CargoManifestWafer, ReviewTarget.ReferenceManualCargoBannedEntry) ||
            IsPair(ReviewTarget.DataSlateCargo, ReviewTarget.ReferenceManualCargoBannedEntry))
        {
            if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.BannedCargoItem) ||
                CargoCatalog.Load().IsBannedCargo(truth.WaferCargoManifestItem, out _) ||
                CargoCatalog.Load().IsBannedCargo(_activeShip.Slate.CargoManifest, out _))
            {
                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.BannedCargoItem,
                    $"BANNED CONTRABAND CARGO: '{truth.WaferCargoManifestItem.ToUpperInvariant()}'",
                    a, b);
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 11. Cargo Manifest Cert-Wafer vs. Data Slate Cargo on Day 12+
        if (IsPair(ReviewTarget.CargoManifestWafer, ReviewTarget.DataSlateCargo))
        {
            if (truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.CargoManifestDiscrepancy) ||
                (!string.IsNullOrWhiteSpace(truth.WaferCargoManifestItem) &&
                 !_activeShip.Slate.CargoManifest.Contains(truth.WaferCargoManifestItem, StringComparison.OrdinalIgnoreCase) &&
                 !truth.WaferCargoManifestItem.Contains("Empty", StringComparison.OrdinalIgnoreCase)))
            {
                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.CargoManifestDiscrepancy,
                    $"MANIFEST WAFER '{truth.WaferCargoManifestItem.ToUpperInvariant()}' vs SLATE '{_activeShip.Slate.CargoManifest}'",
                    a, b);
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 12. Missing / Withheld Cert-Wafer Packet Interrogation (WaferWriterModule vs DataSlate / Manual / Comms)
        if (a == ReviewTarget.WaferWriterModule || b == ReviewTarget.WaferWriterModule)
        {
            if (IsWaferWriterOperational &&
                truth.ExpectsCargoManifestWafer &&
                truth.CargoManifestInitiallyOmitted &&
                !truth.CargoManifestTransmitted)
            {
                if (!truth.OmittedManifestIsDishonest)
                {
                    _protocolReviewModeActive = false;
                    _reviewFirstSelection = ReviewTarget.None;
                    _noFaultTraceTimer = NoFaultTraceDurationSeconds;
                    _noFaultTargetA = a;
                    _noFaultTargetB = b;
                    _reviewStatusNote = "REQUESTING MANIFEST...";
                    _transmittingMissingWaferType = CertWaferType.CargoManifest;
                    _isTransmittingMissingWafer = true;
                    _missingWaferTransmitElapsed = 0f;
                    AudioHooks.Play("terminal_key_confirm");
                    EnqueueOfficerLine("Your subspace bundle omitted a Cargo Manifest cert-wafer. Transmit it now.", CommsTextTone.ClearanceTeal);
                    EnqueueCaptainLine(
                        $"CAPT: \"{_activeShip.HonestOmittedManifestReplyLine}\"",
                        CommsTextTone.AmberPrimary,
                        preDelaySeconds: 0.18f,
                        showReceivingIndicatorDuringPreDelay: true,
                        suppressAutoReceivingLag: true);
                }
                else
                {
                    TryTriggerOrReportDuplicateFault(
                        ShipInfractionType.WithheldIllicitCargoManifest,
                        "WITHHELD CARGO MANIFEST PACKET",
                        a, b);
                }
            }
            else if (IsBioQuarantineUnlocked &&
                     truth.ExpectsBioClearanceWafer &&
                     truth.BioClearanceInitiallyOmitted &&
                     !truth.BioClearanceTransmitted)
            {
                if (!truth.BioClearanceOmittedIsDishonest)
                {
                    _protocolReviewModeActive = false;
                    _reviewFirstSelection = ReviewTarget.None;
                    _noFaultTraceTimer = NoFaultTraceDurationSeconds;
                    _noFaultTargetA = a;
                    _noFaultTargetB = b;
                    _reviewStatusNote = "REQUESTING BIO WAFER...";
                    _transmittingMissingWaferType = CertWaferType.BioClearance;
                    _isTransmittingMissingWafer = true;
                    _missingWaferTransmitElapsed = 0f;
                    AudioHooks.Play("terminal_key_confirm");
                    EnqueueOfficerLine("Transmit your Bio-Clearance wafer.", CommsTextTone.ClearanceTeal); // [AI-DRAFT] USER DIALOGUE PASS
                    EnqueueCaptainLine(
                        $"CAPT: \"{_activeShip.HonestOmittedBioWaferReplyLine}\"",
                        CommsTextTone.AmberPrimary,
                        preDelaySeconds: 0.18f,
                        showReceivingIndicatorDuringPreDelay: true,
                        suppressAutoReceivingLag: true);
                }
                else
                {
                    TryTriggerOrReportDuplicateFault(
                        ShipInfractionType.MissingBioClearanceWafer,
                        "MISSING REQUIRED BIO-CLEARANCE WAFER",
                        a, b);
                }
            }
            else if (IsTransitPassUnlocked &&
                     truth.ExpectsTransitPassWafer &&
                     truth.TransitPassInitiallyOmitted &&
                     !truth.TransitPassTransmitted)
            {
                if (!truth.TransitPassOmittedIsDishonest)
                {
                    _protocolReviewModeActive = false;
                    _reviewFirstSelection = ReviewTarget.None;
                    _noFaultTraceTimer = NoFaultTraceDurationSeconds;
                    _noFaultTargetA = a;
                    _noFaultTargetB = b;
                    _reviewStatusNote = "REQUESTING TRANSIT PASS...";
                    _transmittingMissingWaferType = CertWaferType.TransitPass;
                    _isTransmittingMissingWafer = true;
                    _missingWaferTransmitElapsed = 0f;
                    AudioHooks.Play("terminal_key_confirm");
                    EnqueueOfficerLine("Transmit your Brengop Transit Pass.", CommsTextTone.ClearanceTeal); // [AI-DRAFT] USER DIALOGUE PASS
                    EnqueueCaptainLine(
                        $"CAPT: \"{_activeShip.HonestOmittedTransitPassReplyLine}\"",
                        CommsTextTone.AmberPrimary,
                        preDelaySeconds: 0.18f,
                        showReceivingIndicatorDuringPreDelay: true,
                        suppressAutoReceivingLag: true);
                }
                else
                {
                    TryTriggerOrReportDuplicateFault(
                        ShipInfractionType.MissingTransitPass,
                        "MISSING BRENGOP TRANSIT PASS",
                        a, b);
                }
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 13. Day 21+ Bio-Quarantine SPS Green Bio-Contamination vs. Bio-Clearance Wafer / Data Slate / Cargo / Comms
        static bool IsBioWaferTarget(ReviewTarget t) =>
            t is ReviewTarget.BioClearanceWafer
                or ReviewTarget.BioClearanceWaferReg
                or ReviewTarget.BioClearanceWaferExpiry
                or ReviewTarget.BioClearanceWaferSeal;

        static bool IsTransitWaferTarget(ReviewTarget t) =>
            t is ReviewTarget.TransitPassWafer
                or ReviewTarget.TransitPassWaferReg
                or ReviewTarget.TransitPassWaferExpiry
                or ReviewTarget.TransitPassWaferSeal;

        if (IsBioQuarantineUnlocked &&
            (a == ReviewTarget.SpsMiniScreenBioAnomaly || b == ReviewTarget.SpsMiniScreenBioAnomaly))
        {
            bool isUndeclaredBio = truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.UndeclaredBioContamination) ||
                                   (truth.ActualCargoBioSignature && !truth.ExpectsBioClearanceWafer);
            if (isUndeclaredBio && !truth.ActualShieldsUp)
            {
                foreach (SpsAnomalyEntry entry in _spsLoggedAnomalies)
                {
                    if (entry.Kind == SpsAnomalyKind.BioContamination && !entry.IsCooled)
                    {
                        entry.WasVerified = true;
                    }
                }
                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.UndeclaredBioContamination,
                    "UNDECLARED BIO-CONTAMINATION (SPS GREEN)",
                    a, b);
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 14. Day 21+ Bio-Clearance Wafer Verification (Reg, Expiry vs Cycle, Medical Seal KDF-MED-7, Hard Contraband Ashen Spores/Silt Worms)
        if (IsBioQuarantineUnlocked && (IsBioWaferTarget(a) || IsBioWaferTarget(b)))
        {
            BioClearanceWaferData? bio = truth.BioClearanceWafer;
            bool hasBioForgery = truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.ForgedBioClearanceWafer) ||
                                 (bio != null &&
                                  (!string.Equals(bio.VesselRegistration, _activeShip.Slate.RegistrationCode, StringComparison.OrdinalIgnoreCase) ||
                                   bio.IsExpired ||
                                   bio.IsForgedSeal ||
                                   !string.Equals(bio.MedicalSealCode, BioClearanceWaferData.ValidMedicalSealCode, StringComparison.OrdinalIgnoreCase) ||
                                   bio.DeclaredBioSpecimen.Contains("Ashen Spores", StringComparison.OrdinalIgnoreCase) ||
                                   bio.DeclaredBioSpecimen.Contains("Silt Worms", StringComparison.OrdinalIgnoreCase)));
            if (hasBioForgery)
            {
                string summary = bio != null && (bio.DeclaredBioSpecimen.Contains("Ashen Spores", StringComparison.OrdinalIgnoreCase) ||
                                                 bio.DeclaredBioSpecimen.Contains("Silt Worms", StringComparison.OrdinalIgnoreCase))
                    ? $"BANNED SPECIMEN '{bio.DeclaredBioSpecimen.ToUpperInvariant()}' -- BIO-WAFER FORGED"
                    : "FORGED / INVALID BIO-CLEARANCE WAFER";
                TryTriggerOrReportDuplicateFault(ShipInfractionType.ForgedBioClearanceWafer, summary, a, b);
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        // 15. Day 24+ Brengop Transit Pass Verification (Reg, Expiry vs Cycle, Consortium Seal BMC-TRN-9, Corridor VG3-CORE)
        if (IsTransitPassUnlocked && (IsTransitWaferTarget(a) || IsTransitWaferTarget(b)))
        {
            TransitPassWaferData? pass = truth.TransitPassWafer;
            bool hasTransitFault = truth.ActiveInfractions.Any(inf => inf.Type == ShipInfractionType.ForgedTransitPass) ||
                                   (pass != null &&
                                    (!string.Equals(pass.VesselRegistration, _activeShip.Slate.RegistrationCode, StringComparison.OrdinalIgnoreCase) ||
                                     pass.IsExpired ||
                                     pass.IsForgedSeal ||
                                     pass.IsInvalidCorridor ||
                                     !string.Equals(pass.ConsortiumSealCode, TransitPassWaferData.ValidConsortiumSealCode, StringComparison.OrdinalIgnoreCase) ||
                                     !string.Equals(pass.CorridorEndorsement, TransitPassWaferData.ValidCorridorEndorsement, StringComparison.OrdinalIgnoreCase)));
            if (hasTransitFault)
            {
                TryTriggerOrReportDuplicateFault(
                    ShipInfractionType.ForgedTransitPass,
                    "FORGED / INVALID BRENGOP TRANSIT PASS",
                    a, b);
            }
            else
            {
                LogNoDiscrepancyDetected(a, b);
            }
            return;
        }

        LogNoDiscrepancyDetected(a, b);
    }

    private void LogNoDiscrepancyDetected(ReviewTarget a, ReviewTarget b)
    {
        _protocolReviewModeActive = false;
        _reviewFirstSelection = ReviewTarget.None;
        _noFaultTraceTimer = NoFaultTraceDurationSeconds;
        _noFaultTargetA = a;
        _noFaultTargetB = b;
        _reviewStatusNote = "PROTOCOLS MATCH // NO FAULT";
        AddSystemLogLine("[SYS] PROTOCOL REVIEW: PROTOCOLS MATCH // NO FAULT.", CommsTextTone.ClearanceTeal);
        AudioHooks.Play("terminal_key_click");
    }

    private static string FormatReviewTargetLabel(ReviewTarget target) =>
        target switch
        {
            ReviewTarget.DataSlatePrefix => "SLATE REG CODE",
            ReviewTarget.DataSlateClass => "SLATE CLASS",
            ReviewTarget.DataSlateWeapons => "SLATE WPN STATUS",
            ReviewTarget.DataSlateOrigin => "SLATE ORIGIN",
            ReviewTarget.DataSlateOrg => "SLATE ORG",
            ReviewTarget.DataSlateExpiry => "SLATE EXPIRY",
            ReviewTarget.DataSlateSpecies => "SLATE SPECIES",
            ReviewTarget.DataSlateCargo => "SLATE CARGO",
            ReviewTarget.VisualSignalTransponderId => "RAW TRANSPONDER ID",
            ReviewTarget.TopHeaderCycle => "STATION CYCLE",
            ReviewTarget.ViewportShipHull => "VIEWPORT HULL",
            ReviewTarget.SpsLensConduit => "SCANNER CONDUIT",
            ReviewTarget.WarpStripPaper => "WARP STRIP PAPER",
            ReviewTarget.SpsMiniScreenHotWeapons => "SCAN LOG: HOT WPN",
            ReviewTarget.SpsMiniScreenCargoPower => "SCAN LOG: CARGO PWR",
            ReviewTarget.ReferenceManualPrefixEntry => "MANUAL: SHIP REG",
            ReviewTarget.ReferenceManualSpeciesEntry => "MANUAL: SPECIES REG",
            ReviewTarget.ReferenceManualHullEntry => "MANUAL: HULL CHART",
            ReviewTarget.CommsTranscriptStatement => "COMMS STATEMENT",
            ReviewTarget.CargoManifestWafer => "CARGO MANIFEST WAFER",
            ReviewTarget.ReferenceManualCargoBannedEntry => "MANUAL: BANNED CARGO",
            ReviewTarget.WaferWriterModule => "WAFER WRITER DEMUX",
            ReviewTarget.DataSlateMass => "SLATE DECLARED MASS",
            ReviewTarget.StokerMeasuredMassLed => "STOKER MEASURED LED",
            ReviewTarget.ViewscreenPortrait => "VIEWSCREEN FEED",
            ReviewTarget.DataSlateHoloPortrait => "SLATE HOLO PHOTO",
            ReviewTarget.SpsMiniScreenCommsSpoof => "SCAN LOG: SPOOFED COMMS",
            ReviewTarget.SpsMiniScreenBioAnomaly => "SCAN LOG: BIO-CONTAM",
            ReviewTarget.BioClearanceWafer => "BIO-CLEARANCE WAFER",
            ReviewTarget.BioClearanceWaferReg => "BIO WAFER REG",
            ReviewTarget.BioClearanceWaferExpiry => "BIO WAFER EXPIRY",
            ReviewTarget.BioClearanceWaferSeal => "BIO WAFER SEAL/SPEC",
            ReviewTarget.TransitPassWafer => "TRANSIT PASS WAFER",
            ReviewTarget.TransitPassWaferReg => "TRANSIT PASS REG",
            ReviewTarget.TransitPassWaferExpiry => "TRANSIT PASS EXPIRY",
            ReviewTarget.TransitPassWaferSeal => "TRANSIT SEAL/CORR",
            _ => "NONE"
        };

    private void GetEncryptedBribeBarRects(out Rectangle barRect, out Rectangle acceptBtn, out Rectangle rejectBtn)
    {
        DeskRect tr = _layout.Transcript;
        int bx = tr.X + 4;
        int by = tr.Bottom - 25;
        int bw = tr.W - ScrollbarW - 8;
        const int bh = 22;
        barRect = new Rectangle(bx, by, bw, bh);

        const int btnW = 66;
        const int btnH = 16;
        int btnY = by + 3;
        rejectBtn = new Rectangle(bx + bw - btnW - 4, btnY, btnW, btnH);
        acceptBtn = new Rectangle(rejectBtn.X - btnW - 4, btnY, btnW, btnH);
    }

    private bool TryHandleEncryptedBribeBarClick(VirtualMouseState mouse)
    {
        if (!HasActiveEncryptedBribePromptBar || _protocolReviewModeActive || _bribeArmDelayTimer > 0f || _activeShip == null)
            return false;

        GetEncryptedBribeBarRects(out Rectangle barRect, out Rectangle acceptBtn, out Rectangle rejectBtn);
        if (!mouse.IsHit(barRect))
            return false;

        if (_bribeState == EncounterBribeState.OfferedPending)
        {
            if (mouse.IsHit(acceptBtn))
            {
                _bribeState = EncounterBribeState.Accepted;
                AudioHooks.Play("terminal_key_confirm");
                AddSystemLogLine($"[ENC-CH] BRIBE ARMED: +{_activeShip.Slate.BribeOfferScrip} SC ON GRANT ACCESS.", CommsTextTone.AmberPrimary);
                if (!string.IsNullOrWhiteSpace(_activeShip.EncryptedBribeAcceptedLine))
                {
                    EnqueueCaptainLine($"CAPT: \"{_activeShip.EncryptedBribeAcceptedLine}\"", CommsTextTone.AmberDimmed, suppressAutoReceivingLag: true);
                }
                return true;
            }

            if (mouse.IsHit(rejectBtn))
            {
                _bribeState = EncounterBribeState.Rejected;
                AudioHooks.Play("terminal_key_click");
                AddSystemLogLine("[ENC-CH] ENCRYPTED BRIBE REJECTED.", CommsTextTone.ClearanceTeal);
                if (!string.IsNullOrWhiteSpace(_activeShip.EncryptedBribeRejectedLine))
                {
                    EnqueueCaptainLine($"CAPT: \"{_activeShip.EncryptedBribeRejectedLine}\"", CommsTextTone.AmberDimmed, suppressAutoReceivingLag: true);
                }
                return true;
            }
        }
        else if (_bribeState == EncounterBribeState.Accepted && mouse.IsHit(rejectBtn))
        {
            _bribeState = EncounterBribeState.Rejected;
            AudioHooks.Play("terminal_key_click");
            AddSystemLogLine("[ENC-CH] BRIBE CANCELED -- STANDARD PROTOCOL REVIEW.", CommsTextTone.ClearanceTeal);
            return true;
        }

        return false;
    }

    // =========================================================================
    // Thematic CRT Dialogue Transcript Scrolling & Click-to-Finish (w = 16 amber pixel scrollbar)
    // =========================================================================
    private int GetEffectiveTranscriptVisibleRows(DeskLayoutRects layout)
    {
        bool bribeBarVisible = HasActiveEncryptedBribePromptBar;
        return bribeBarVisible
            ? Math.Max(3, layout.TranscriptVisibleRows - 2)
            : layout.TranscriptVisibleRows;
    }

    internal Rectangle GetLayoutBTranscriptToggleRect() =>
        new(_layout.Transcript.X + 4, _layout.Transcript.Y + 2, 104, 14);

    private bool TryHandleLayoutBTranscriptToggleClick(VirtualMouseState mouse)
    {
        if (_layout.Mode != DeskLayoutMode.LayoutB_B1Bubbles)
            return false;

        if (!mouse.IsHit(GetLayoutBTranscriptToggleRect()))
            return false;

        if (IsProtocolReviewUnlocked && _protocolReviewModeActive)
        {
            AudioHooks.Play("terminal_key_click");
            return true;
        }

        _layoutBManualTranscriptView = !_layoutBManualTranscriptView;
        AudioHooks.Play("terminal_key_tab");
        return true;
    }

    private void HandleTranscriptScrollInput(VirtualMouseState mouse)
    {
        if (MathF.Abs(mouse.WheelMove) < 0.01f)
            return;

        if (!mouse.IsHit(_layout.Transcript.X, _layout.Transcript.Y, _layout.Transcript.W, _layout.Transcript.H))
            return;

        int visibleRows = GetEffectiveTranscriptVisibleRows(_layout);
        List<WrappedTranscriptRow> wrapped = WrapTranscriptForDisplay(_layout.TranscriptTextMaxPx);
        int maxTop = Math.Max(0, wrapped.Count - visibleRows);
        if (maxTop == 0)
            return;

        int delta = mouse.WheelMove > 0 ? -2 : 2;
        _transcriptScrollTopLine = Math.Clamp(_transcriptScrollTopLine + delta, 0, maxTop);
        _transcriptAutoFollowBottom = (_transcriptScrollTopLine >= maxTop);
    }

    private bool TryHandleTranscriptScrollButtonClicks(VirtualMouseState mouse)
    {
        int barX = _layout.Transcript.Right - ScrollbarW - 2;
        int upBtnY = _layout.Transcript.Y + 18;
        int downBtnY = _layout.Transcript.Bottom - 18;

        int visibleRows = GetEffectiveTranscriptVisibleRows(_layout);
        List<WrappedTranscriptRow> wrapped = WrapTranscriptForDisplay(_layout.TranscriptTextMaxPx);
        int maxTop = Math.Max(0, wrapped.Count - visibleRows);

        if (mouse.IsHit(barX, upBtnY, ScrollbarW, 16))
        {
            _transcriptScrollTopLine = Math.Max(0, _transcriptScrollTopLine - 2);
            _transcriptAutoFollowBottom = (_transcriptScrollTopLine >= maxTop);
            AudioHooks.Play("terminal_key_click");
            return true;
        }
        if (mouse.IsHit(barX, downBtnY, ScrollbarW, 16))
        {
            _transcriptScrollTopLine = Math.Min(maxTop, _transcriptScrollTopLine + 2);
            _transcriptAutoFollowBottom = (_transcriptScrollTopLine >= maxTop);
            AudioHooks.Play("terminal_key_click");
            return true;
        }
        return false;
    }

    private bool TryHandleTranscriptClickToFinish(VirtualMouseState mouse)
    {
        int clickableW = IsLayoutBBubbleViewActive ? _layout.Transcript.W - 8 : _layout.Transcript.W - ScrollbarW - 4;
        if (!mouse.IsHit(_layout.Transcript.X, _layout.Transcript.Y, clickableW, _layout.Transcript.H))
            return false;

        if (_commsQueue.IsTypingActiveLine &&
            _commsQueue.FinishActiveLineImmediately(_config.TalkingHeadAdvanceMode, _config.TalkingHeadLinePauseSeconds))
        {
            AudioHooks.Play("terminal_key_click");
            return true;
        }

        if (_commsQueue.IsWaitingTalkingHeadClickAdvance && _commsQueue.AdvanceTalkingHeadAfterClick())
        {
            AudioHooks.Play("terminal_key_click");
            return true;
        }

        if (_commsQueue.IsWaitingTalkingHeadAutoPause && _commsQueue.SkipTalkingHeadPauseImmediately())
        {
            AudioHooks.Play("terminal_key_click");
            return true;
        }

        if (IsPreShiftTalkingHeadHailActive && _commsQueue.IsWaitingPreDelay && _commsQueue.SkipPreDelayImmediately())
        {
            AudioHooks.Play("terminal_key_click");
            return true;
        }

        return false;
    }

    internal static void StripCommsConsolePrefix(
        string rawText,
        CommsSpeakerKind speaker,
        out string speakerTag,
        out string cleanBody)
    {
        string text = rawText.Trim();
        speakerTag = speaker == CommsSpeakerKind.Officer ? "BOOTH 04" : "CAPTAIN";

        if (text.StartsWith("> BOOTH 04:", StringComparison.OrdinalIgnoreCase))
        {
            speakerTag = "BOOTH 04";
            text = text["> BOOTH 04:".Length..].Trim();
        }
        else if (text.StartsWith("CAPT:", StringComparison.OrdinalIgnoreCase))
        {
            speakerTag = "CAPTAIN";
            text = text["CAPT:".Length..].Trim();
        }
        else if (text.StartsWith("HAIL [", StringComparison.OrdinalIgnoreCase))
        {
            int closeBracket = text.IndexOf("]:", StringComparison.Ordinal);
            if (closeBracket >= 0)
            {
                speakerTag = text[6..closeBracket].Trim();
                text = text[(closeBracket + 2)..].Trim();
            }
        }
        else if (speaker == CommsSpeakerKind.Captain)
        {
            int colonIdx = text.IndexOf(':');
            if (colonIdx > 0 && colonIdx <= 24)
            {
                string prefix = text[..colonIdx].Trim();
                speakerTag = prefix.ToUpperInvariant();
                text = text[(colonIdx + 1)..].Trim();
            }
        }

        if (text.Length >= 2 && text[0] == '"' && text[^1] == '"')
        {
            text = text[1..^1].Trim();
        }
        else if (text.StartsWith('"'))
        {
            text = text[1..].TrimStart();
        }

        cleanBody = text;
    }

    // =========================================================================
    // CRT Comms Dialogue Log (Layouts A / B / C / D)
    // =========================================================================
    private void DrawCrtCommsDialogueLog(VirtualMouseState mouse)
    {
        DeskRect tr = _layout.Transcript;
        bool bribeBarVisible = HasActiveEncryptedBribePromptBar;
        int visibleRows = GetEffectiveTranscriptVisibleRows(_layout);
        bool faultLocked = HasActiveProtocolFaultTrace;
        bool isLayoutC = _layout.Mode == DeskLayoutMode.LayoutC_VerticalSpine;
        bool isLayoutD = _layout.Mode == DeskLayoutMode.LayoutD_B1SplitComms;
        bool isLayoutB = _layout.Mode == DeskLayoutMode.LayoutB_B1Bubbles;

        Color borderCol = faultLocked
            ? Palette.AlertCrimson
            : (isLayoutC && !(_protocolReviewModeActive && IsProtocolReviewUnlocked)
                ? Palette.WeatheredGunmetalEdge
                : Palette.OxidizedBronzeWorn);

        Raylib.DrawRectangle(tr.X, tr.Y, tr.W, tr.H, Palette.DeepSpaceVoid);
        Raylib.DrawRectangleLines(tr.X, tr.Y, tr.W, tr.H, borderCol);

        // Header bar
        Raylib.DrawRectangle(tr.X + 1, tr.Y + 1, tr.W - 2, 16, Palette.OutlineVoid);
        Raylib.DrawLine(tr.X + 1, tr.Y + 17, tr.Right - 1, tr.Y + 17, Palette.WeatheredGunmetalEdge);

        string channelTitle = _preShiftStage switch
        {
            PreShiftStage.Day1VorstLiveHail or PreShiftStage.Day3KordaniLiveHail => "INTERNAL COMMS // CMDR. VORST",
            PreShiftStage.Day2NixaLiveHail or PreShiftStage.Day8NixaLiveHail or PreShiftStage.Day15ForemanLiveHail => "INTERNAL COMMS // REGEER NIXA",
            _ => isLayoutC ? "COMMS TRANSCRIPT" : (isLayoutD ? "CRT COMMS // SPLIT" : "CRT COMMS DIALOGUE LOG")
        };
        Color channelCol = IsPreShiftTalkingHeadHailActive
            ? (IsPreShiftBrengopHailActive ? Palette.CrtAmberPrimary : Palette.AlertCrimson)
            : (isLayoutC ? Palette.CrtAmberDimmed : Palette.CrtAmberPrimary);

        if (isLayoutB)
        {
            DrawLayoutBHeaderToggleAndChannel(mouse, tr, channelTitle, channelCol);
        }
        else
        {
            UiText.Draw(TruncateByPixelWidth(channelTitle, 10, tr.W - 14), tr.X + 8, tr.Y + 4, 10, channelCol);
        }

        if (IsLayoutBBubbleViewActive)
        {
            DrawLayoutBBubbleStage(tr, bribeBarVisible);
        }
        else
        {
            List<WrappedTranscriptRow> wrapped = WrapTranscriptForDisplay(_layout.TranscriptTextMaxPx);
            int maxTop = Math.Max(0, wrapped.Count - visibleRows);
            if (_transcriptAutoFollowBottom)
            {
                _transcriptScrollTopLine = maxTop;
            }
            else
            {
                _transcriptScrollTopLine = Math.Clamp(_transcriptScrollTopLine, 0, maxTop);
            }

            int drawY = tr.Y + 22;
            int endIdx = Math.Min(wrapped.Count, _transcriptScrollTopLine + visibleRows);
            bool cursorBlinkOn = ((int)(_elapsedVisualTime * 7.0f) % 2) == 0;
            int innerRight = tr.Right - ScrollbarW - 6;
            int firstVisibleStmtRow = -1;
            int lastVisibleStmtRow = -1;

            for (int i = _transcriptScrollTopLine; i < endIdx; i++)
            {
                if (wrapped[i].IsStatementEvidence)
                {
                    int visOffset = i - _transcriptScrollTopLine;
                    if (firstVisibleStmtRow < 0) firstVisibleStmtRow = visOffset;
                    lastVisibleStmtRow = visOffset;
                }
            }

            if (firstVisibleStmtRow >= 0)
            {
                int stmtX = tr.X + 4;
                int stmtY = tr.Y + 21 + firstVisibleStmtRow * 13;
                int stmtW = isLayoutD
                    ? Math.Min(tr.W - ScrollbarW - 8, (int)MathF.Floor(_layout.TranscriptTextMaxPx * 0.78f) + 12)
                    : tr.W - ScrollbarW - 8;
                int stmtH = (lastVisibleStmtRow - firstVisibleStmtRow + 1) * 13 + 1;

                if (IsTargetFaultHighlighted(ReviewTarget.CommsTranscriptStatement))
                {
                    Color fCol = GetFaultPulseColor();
                    Raylib.DrawRectangle(stmtX, stmtY, stmtW, stmtH, Palette.BrownDwarfGlowDeep);
                    Raylib.DrawRectangleLines(stmtX, stmtY, stmtW, stmtH, fCol);
                }
                else if (_protocolReviewModeActive && IsShipInspectableForReview && IsReviewTargetUnlocked(ReviewTarget.CommsTranscriptStatement))
                {
                    bool hovered = mouse.IsHit(stmtX, stmtY, stmtW, stmtH);
                    bool selected = _reviewFirstSelection == ReviewTarget.CommsTranscriptStatement;
                    if (hovered || selected)
                    {
                        Raylib.DrawRectangle(stmtX, stmtY, stmtW, stmtH, new Color(46, 36, 18, 180));
                    }
                    DrawReviewHotspotOutline(mouse, stmtX, stmtY, stmtW, stmtH, selected);
                }
            }

            for (int i = _transcriptScrollTopLine; i < endIdx; i++)
            {
                WrappedTranscriptRow row = wrapped[i];
                int rowW = UiText.MeasureWidth(row.Line, 10);
                int rowX = tr.X + 8;

                if (isLayoutD)
                {
                    if (row.Speaker == CommsSpeakerKind.Officer)
                    {
                        rowX = Math.Max(tr.X + 10, innerRight - 4 - rowW);
                        Raylib.DrawRectangle(innerRight - 1, drawY + 1, 2, 10, Palette.ClearanceTeal);
                    }
                    else if (row.Speaker == CommsSpeakerKind.Captain)
                    {
                        rowX = tr.X + 11;
                        Raylib.DrawRectangle(tr.X + 5, drawY + 1, 2, 10, Palette.CrtAmberDimmed);
                    }
                    else
                    {
                        rowX = tr.X + 8 + Math.Max(0, (innerRight - (tr.X + 8) - rowW) / 2);
                    }
                }

                UiText.Draw(row.Line, rowX, drawY, 10, row.Col);
                if (row.ShowTypingCursor && cursorBlinkOn)
                {
                    int cx = rowX + rowW + 2;
                    if (cx + 5 <= innerRight)
                    {
                        Raylib.DrawRectangle(cx, drawY + 1, 5, 8, row.Col);
                    }
                }
                drawY += 13;
            }

            DrawThematicCrtScrollbar(mouse, wrapped.Count, maxTop, visibleRows);
        }

        if (bribeBarVisible && _activeShip != null)
        {
            DrawEncryptedBribePromptBar(mouse);
        }

        float crtCollapseT = Math.Clamp((ClockOutPowerDownProgress - 0.06f) / 0.28f, 0f, 1f);
        if (crtCollapseT > 0.001f)
        {
            DrawCrtPowerDownCollapse(tr.X + 1, tr.Y + 18, tr.W - 2, tr.H - 19, crtCollapseT);
        }
    }

    private void DrawLayoutBHeaderToggleAndChannel(VirtualMouseState mouse, DeskRect tr, string channelTitle, Color channelCol)
    {
        Rectangle togRect = GetLayoutBTranscriptToggleRect();
        bool inReview = IsProtocolReviewUnlocked && _protocolReviewModeActive;
        bool hovered = !inReview && mouse.IsHit(togRect);
        string btnTxt = inReview
            ? "[REVIEW LOG]"
            : (_layoutBManualTranscriptView ? "[BUBBLES]" : "[TRANSCRIPT]");

        Color btnBg = hovered ? Palette.OxidizedBronzeShadow : Palette.WeatheredGunmetalMid;
        Color btnBorder = inReview
            ? Palette.ClearanceTeal
            : (hovered ? Palette.CrtAmberPrimary : (_layoutBManualTranscriptView ? Palette.CrtAmberPrimary : Palette.ClearanceTeal));
        Color btnFg = inReview ? Palette.ClearanceTeal : (hovered ? Palette.CrtAmberPrimary : btnBorder);

        Raylib.DrawRectangle((int)togRect.X, (int)togRect.Y, (int)togRect.Width, (int)togRect.Height, btnBg);
        Raylib.DrawRectangleLines((int)togRect.X, (int)togRect.Y, (int)togRect.Width, (int)togRect.Height, btnBorder);
        int btw = UiText.MeasureWidth(btnTxt, 10, denseRow: true);
        UiText.Draw(UiText.TruncateToWidth(btnTxt, 10, (int)togRect.Width - 6, denseRow: true),
            (int)togRect.X + Math.Max(3, ((int)togRect.Width - btw) / 2), (int)togRect.Y + 2, 10, btnFg, denseRow: true);

        int titleX = (int)togRect.X + (int)togRect.Width + 8;
        int titleMaxW = tr.Right - titleX - 8;
        string headerStatus = IsPreShiftTalkingHeadHailActive
            ? channelTitle
            : (_commsQueue.IsWaitingReceiving
                ? "[RECEIVING...]"
                : (_activeShip != null ? $"LIVE // {_activeShip.Slate.RegistrationCode}" : "COMMS // STANDBY"));
        UiText.Draw(UiText.TruncateToWidth(headerStatus, 10, titleMaxW, denseRow: true), titleX, tr.Y + 4, 10,
            IsPreShiftTalkingHeadHailActive ? channelCol : Palette.CrtAmberDimmed, denseRow: true);
    }

    private void DrawLayoutBBubbleStage(DeskRect tr, bool bribeBarVisible)
    {
        int stageTop = tr.Y + 21;
        int stageBottom = bribeBarVisible ? (tr.Bottom - 29) : (tr.Bottom - 6);
        int stageH = stageBottom - stageTop;
        if (stageH <= 24)
            return;

        // Subtle oscilloscope backdrop grid inside stage
        for (int sy = stageTop + 6; sy < stageBottom; sy += 12)
        {
            Raylib.DrawLine(tr.X + 4, sy, tr.Right - 4, sy, new Color(18, 24, 30, 255));
        }

        // Pull latest External Speaker & Booth 04 lines (supporting active typewriter streaming)
        string extRaw = string.Empty;
        CommsTextTone extTone = CommsTextTone.AmberPrimary;
        bool extTyping = false;
        string offRaw = string.Empty;
        CommsTextTone offTone = CommsTextTone.ClearanceTeal;
        bool offTyping = false;

        if (_commsQueue.IsTypingActiveLine)
        {
            if (_commsQueue.ActiveSpeaker == CommsSpeakerKind.Captain)
            {
                extRaw = _commsQueue.ActiveVisibleText;
                extTone = _commsQueue.ActiveTone;
                extTyping = true;
            }
            else if (_commsQueue.ActiveSpeaker == CommsSpeakerKind.Officer)
            {
                offRaw = _commsQueue.ActiveVisibleText;
                offTone = _commsQueue.ActiveTone;
                offTyping = true;
            }
        }

        IReadOnlyList<CommsTranscriptLine> committed = _commsQueue.CommittedLines;
        for (int i = committed.Count - 1; i >= 0 && (extRaw.Length == 0 || offRaw.Length == 0); i--)
        {
            CommsTranscriptLine line = committed[i];
            if (extRaw.Length == 0 && line.Speaker == CommsSpeakerKind.Captain)
            {
                extRaw = line.Text;
                extTone = line.Tone;
            }
            else if (offRaw.Length == 0 && line.Speaker == CommsSpeakerKind.Officer)
            {
                offRaw = line.Text;
                offTone = line.Tone;
            }
        }

        if (extRaw.Length == 0 && offRaw.Length == 0)
        {
            // Fallback to latest 1-2 System cues when no spoken dialogue is active yet
            List<CommsTranscriptLine> sysLines = [];
            for (int i = committed.Count - 1; i >= 0 && sysLines.Count < 2; i--)
            {
                if (committed[i].Speaker == CommsSpeakerKind.System)
                {
                    sysLines.Add(committed[i]);
                }
            }
            sysLines.Reverse();

            int cy = stageTop + Math.Max(8, stageH / 2 - sysLines.Count * 14);
            foreach (CommsTranscriptLine sl in sysLines)
            {
                List<string> wrapped = WrapTextByPixelWidth(sl.Text, 10, tr.W - 24, maxLines: 2, denseRow: true);
                foreach (string wl in wrapped)
                {
                    if (cy + 12 > stageBottom) break;
                    int lw = UiText.MeasureWidth(wl, 10, denseRow: true);
                    UiText.Draw(wl, tr.X + Math.Max(8, (tr.W - lw) / 2), cy, 10, ToneToColor(sl.Tone), denseRow: true);
                    cy += 13;
                }
                cy += 4;
            }
            return;
        }

        bool showBoth = extRaw.Length > 0 && offRaw.Length > 0;
        int extMaxLines = bribeBarVisible ? 2 : (showBoth ? 3 : 4);
        int offMaxLines = bribeBarVisible ? 1 : 2;
        int extBottom = stageTop + 2;

        if (extRaw.Length > 0)
        {
            StripCommsConsolePrefix(extRaw, CommsSpeakerKind.Captain, out string extTag, out string extBody);
            if (extTyping && string.IsNullOrEmpty(extBody))
                extBody = "...";

            int maxBubbleW = tr.W - 36;
            int innerMaxW = maxBubbleW - 14;
            List<string> extLines = WrapTextByPixelWidth(extBody, 10, innerMaxW, extMaxLines, denseRow: true);
            if (extLines.Count == 0 && extBody.Length > 0)
            {
                extLines.Add(TruncateByPixelWidth(extBody, 10, innerMaxW, denseRow: true));
            }

            int contentW = UiText.MeasureWidth(extTag, 10, denseRow: true);
            foreach (string l in extLines)
            {
                contentW = Math.Max(contentW, UiText.MeasureWidth(l, 10, denseRow: true));
            }

            int bW = Math.Clamp(contentW + 16, 112, maxBubbleW);
            int bH = 16 + Math.Max(1, extLines.Count) * 13;
            if (showBoth && stageTop + bH + 34 > stageBottom && extLines.Count > 1)
            {
                extLines = extLines.Take(1).ToList();
                bH = 16 + 13;
            }

            int bX = tr.Right - 14 - bW;
            int bY = stageTop + 2;
            Color rimCol = ToneToColor(extTone);
            Color fillCol = extTone == CommsTextTone.AlertCrimson ? new Color(36, 14, 16, 250) : new Color(30, 22, 12, 250);

            Raylib.DrawRectangle(bX, bY, bW, bH, fillCol);
            Raylib.DrawRectangleLines(bX, bY, bW, bH, rimCol);
            // Right-pointing pixel pointer tail aimed toward Hailing Viewscreen
            int tailY = bY + Math.Min(16, bH - 8);
            Raylib.DrawRectangle(bX + bW, tailY, 4, 4, fillCol);
            Raylib.DrawLine(bX + bW, tailY - 1, bX + bW + 5, tailY + 2, rimCol);
            Raylib.DrawLine(bX + bW, tailY + 4, bX + bW + 5, tailY + 2, rimCol);

            UiText.Draw(UiText.TruncateToWidth(extTag, 10, bW - 14, denseRow: true), bX + 7, bY + 3, 10, rimCol, denseRow: true);
            for (int r = 0; r < extLines.Count; r++)
            {
                UiText.Draw(extLines[r], bX + 7, bY + 15 + r * 13, 10, Palette.CrtAmberPrimary, denseRow: true);
            }
            extBottom = bY + bH;
        }

        if (offRaw.Length > 0 && extBottom + 32 <= stageBottom)
        {
            StripCommsConsolePrefix(offRaw, CommsSpeakerKind.Officer, out string offTag, out string offBody);
            if (offTyping && string.IsNullOrEmpty(offBody))
                offBody = "...";

            int maxBubbleW = tr.W - 44;
            int innerMaxW = maxBubbleW - 14;
            List<string> offLines = WrapTextByPixelWidth(offBody, 10, innerMaxW, offMaxLines, denseRow: true);
            if (offLines.Count == 0 && offBody.Length > 0)
            {
                offLines.Add(TruncateByPixelWidth(offBody, 10, innerMaxW, denseRow: true));
            }

            int contentW = UiText.MeasureWidth(offTag, 10, denseRow: true);
            foreach (string l in offLines)
            {
                contentW = Math.Max(contentW, UiText.MeasureWidth(l, 10, denseRow: true));
            }

            int bW = Math.Clamp(contentW + 16, 106, maxBubbleW);
            int bH = 16 + Math.Max(1, offLines.Count) * 13;
            while (extBottom + 4 + bH > stageBottom && offLines.Count > 1)
            {
                offLines.RemoveAt(offLines.Count - 1);
                bH = 16 + offLines.Count * 13;
            }

            if (extBottom + 4 + bH <= stageBottom)
            {
                int bX = tr.X + 12;
                int bY = Math.Max(extBottom + 4, stageBottom - bH - 2);
                Color rimCol = Palette.ClearanceTeal;
                Color fillCol = new(12, 26, 28, 250);

                Raylib.DrawRectangle(bX, bY, bW, bH, fillCol);
                Raylib.DrawRectangleLines(bX, bY, bW, bH, rimCol);
                // Left-pointing lower pixel pointer tail above Slate Bus
                int tailY = bY + bH - 9;
                Raylib.DrawRectangle(bX - 4, tailY, 4, 4, fillCol);
                Raylib.DrawLine(bX - 5, tailY + 2, bX, tailY - 1, rimCol);
                Raylib.DrawLine(bX - 5, tailY + 2, bX, tailY + 4, rimCol);

                UiText.Draw(UiText.TruncateToWidth(offTag, 10, bW - 14, denseRow: true), bX + 7, bY + 3, 10, rimCol, denseRow: true);
                for (int r = 0; r < offLines.Count; r++)
                {
                    UiText.Draw(offLines[r], bX + 7, bY + 15 + r * 13, 10, Palette.ClearanceTeal, denseRow: true);
                }
            }
        }
    }

    private void DrawLayoutCSeamSpeechBubbles()
    {
        if (_layout.Mode != DeskLayoutMode.LayoutC_VerticalSpine ||
            _protocolReviewModeActive ||
            ClockOutPowerDownProgress > 0.01f)
        {
            return;
        }

        bool isTypingSpoken = _commsQueue.IsTypingActiveLine &&
                              _commsQueue.ActiveSpeaker is CommsSpeakerKind.Captain or CommsSpeakerKind.Officer;
        if (!isTypingSpoken && _layoutCSeamBubbleHoldTimer <= 0.02f)
            return;

        CommsSpeakerKind speaker = CommsSpeakerKind.System;
        CommsTextTone tone = CommsTextTone.AmberPrimary;
        string raw = string.Empty;

        if (isTypingSpoken)
        {
            speaker = _commsQueue.ActiveSpeaker;
            tone = _commsQueue.ActiveTone;
            raw = _commsQueue.ActiveVisibleText;
        }
        else if (_layoutCSeamBubbleSawTyping)
        {
            IReadOnlyList<CommsTranscriptLine> lines = _commsQueue.CommittedLines;
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                if (lines[i].Speaker is CommsSpeakerKind.Captain or CommsSpeakerKind.Officer)
                {
                    speaker = lines[i].Speaker;
                    tone = lines[i].Tone;
                    raw = lines[i].Text;
                    break;
                }
            }
        }

        if (speaker == CommsSpeakerKind.System || string.IsNullOrWhiteSpace(raw))
            return;

        StripCommsConsolePrefix(raw, speaker, out string speakerTag, out string cleanBody);
        if (string.IsNullOrEmpty(cleanBody))
            return;

        float fadeAlpha = isTypingSpoken ? 1.0f : Math.Clamp(_layoutCSeamBubbleHoldTimer / 0.45f, 0f, 1f);
        byte a = (byte)Math.Clamp((int)MathF.Round(fadeAlpha * 246f), 0, 246);
        if (a < 18)
            return;

        bool isOfficer = speaker == CommsSpeakerKind.Officer;
        int maxLines = HasActiveEncryptedBribePromptBar ? 2 : 3;
        int maxBubbleW = isOfficer ? 236 : 244;
        List<string> wrapped = WrapTextByPixelWidth(cleanBody, 10, maxBubbleW - 14, maxLines, denseRow: true);
        if (wrapped.Count == 0)
            return;

        int contentW = UiText.MeasureWidth(speakerTag, 10, denseRow: true);
        foreach (string line in wrapped)
        {
            contentW = Math.Max(contentW, UiText.MeasureWidth(line, 10, denseRow: true));
        }

        int bW = Math.Clamp(contentW + 16, 104, maxBubbleW);
        int bH = 16 + wrapped.Count * 13;
        int bX = isOfficer ? (_layout.SlateBus.Right - 8) : (_layout.Viewscreen.Right - 8);
        int bY = isOfficer ? (_layout.SlateBus.Y + 4) : (_layout.Viewscreen.Y + 16);

        Color baseRim = isOfficer ? Palette.ClearanceTeal : ToneToColor(tone);
        Color rimCol = new(baseRim.R, baseRim.G, baseRim.B, a);
        Color fillCol = isOfficer
            ? new Color((byte)12, (byte)26, (byte)28, a)
            : (tone == CommsTextTone.AlertCrimson
                ? new Color((byte)36, (byte)14, (byte)16, a)
                : new Color((byte)30, (byte)22, (byte)12, a));
        Color textCol = isOfficer
            ? new Color(Palette.ClearanceTeal.R, Palette.ClearanceTeal.G, Palette.ClearanceTeal.B, a)
            : new Color(Palette.CrtAmberPrimary.R, Palette.CrtAmberPrimary.G, Palette.CrtAmberPrimary.B, a);

        Raylib.DrawRectangle(bX, bY, bW, bH, fillCol);
        Raylib.DrawRectangleLines(bX, bY, bW, bH, rimCol);

        // Left-pointing tail aiming into Viewscreen portrait or Slate Bus without intercepting mouse clicks
        int tailY = bY + 10;
        Raylib.DrawRectangle(bX - 4, tailY, 4, 4, fillCol);
        Raylib.DrawLine(bX - 6, tailY + 2, bX, tailY - 1, rimCol);
        Raylib.DrawLine(bX - 6, tailY + 2, bX, tailY + 4, rimCol);

        UiText.Draw(UiText.TruncateToWidth(speakerTag, 10, bW - 14, denseRow: true), bX + 7, bY + 3, 10, rimCol, denseRow: true);
        for (int r = 0; r < wrapped.Count; r++)
        {
            UiText.Draw(wrapped[r], bX + 7, bY + 15 + r * 13, 10, textCol, denseRow: true);
        }
    }

    private void DrawEncryptedBribePromptBar(VirtualMouseState mouse)
    {
        if (_activeShip == null)
            return;

        GetEncryptedBribeBarRects(out Rectangle barRect, out Rectangle acceptBtn, out Rectangle rejectBtn);
        int bx = (int)barRect.X;
        int by = (int)barRect.Y;
        int bw = (int)barRect.Width;
        int bh = (int)barRect.Height;
        bool armed = _bribeState == EncounterBribeState.Accepted;

        Raylib.DrawRectangle(bx, by, bw, bh, armed ? new Color(36, 26, 12, 245) : Palette.OutlineVoid);
        Raylib.DrawRectangleLines(bx, by, bw, bh, armed ? Palette.CrtAmberPrimary : Palette.OxidizedBronzeWorn);

        int textMaxW = (int)acceptBtn.X - bx - 8;
        string bribeLabel = armed
            ? $"BRIBE ARMED (+{_activeShip.Slate.BribeOfferScrip} SC)"
            : $"ENC BRIBE: +{_activeShip.Slate.BribeOfferScrip} SC";
        UiText.Draw(
            UiText.TruncateToWidth(bribeLabel, 10, Math.Max(40, textMaxW), denseRow: true),
            bx + 6, by + 6, 10, Palette.CrtAmberPrimary, denseRow: true);

        if (!armed)
        {
            bool accHov = !_protocolReviewModeActive && _bribeArmDelayTimer <= 0f && mouse.IsHit(acceptBtn);
            Raylib.DrawRectangle((int)acceptBtn.X, (int)acceptBtn.Y, (int)acceptBtn.Width, (int)acceptBtn.Height,
                accHov ? Palette.OxidizedBronzeShadow : Palette.WeatheredGunmetalMid);
            Raylib.DrawRectangleLines((int)acceptBtn.X, (int)acceptBtn.Y, (int)acceptBtn.Width, (int)acceptBtn.Height,
                accHov ? Palette.CrtAmberPrimary : Palette.ClearanceTeal);
            const string accTxt = "[ACCEPT]";
            int aw = UiText.MeasureWidth(accTxt, 10, denseRow: true);
            UiText.Draw(accTxt, (int)acceptBtn.X + ((int)acceptBtn.Width - aw) / 2, (int)acceptBtn.Y + 3, 10,
                accHov ? Palette.CrtAmberPrimary : Palette.ClearanceTeal, denseRow: true);

            bool rejHov = !_protocolReviewModeActive && _bribeArmDelayTimer <= 0f && mouse.IsHit(rejectBtn);
            Raylib.DrawRectangle((int)rejectBtn.X, (int)rejectBtn.Y, (int)rejectBtn.Width, (int)rejectBtn.Height,
                rejHov ? Palette.BrownDwarfGlowDeep : Palette.WeatheredGunmetalMid);
            Raylib.DrawRectangleLines((int)rejectBtn.X, (int)rejectBtn.Y, (int)rejectBtn.Width, (int)rejectBtn.Height,
                rejHov ? Palette.AlertCrimson : Palette.WeatheredGunmetalEdge);
            const string rejTxt = "[REJECT]";
            int rw = UiText.MeasureWidth(rejTxt, 10, denseRow: true);
            UiText.Draw(rejTxt, (int)rejectBtn.X + ((int)rejectBtn.Width - rw) / 2, (int)rejectBtn.Y + 3, 10,
                rejHov ? Palette.AlertCrimson : Palette.CrtAmberDimmed, denseRow: true);
        }
        else
        {
            bool canHov = !_protocolReviewModeActive && mouse.IsHit(rejectBtn);
            Raylib.DrawRectangle((int)rejectBtn.X, (int)rejectBtn.Y, (int)rejectBtn.Width, (int)rejectBtn.Height,
                canHov ? Palette.BrownDwarfGlowDeep : Palette.WeatheredGunmetalMid);
            Raylib.DrawRectangleLines((int)rejectBtn.X, (int)rejectBtn.Y, (int)rejectBtn.Width, (int)rejectBtn.Height,
                canHov ? Palette.AlertCrimson : Palette.CrtAmberPrimary);
            const string canTxt = "[CANCEL]";
            int cw = UiText.MeasureWidth(canTxt, 10, denseRow: true);
            UiText.Draw(canTxt, (int)rejectBtn.X + ((int)rejectBtn.Width - cw) / 2, (int)rejectBtn.Y + 3, 10,
                canHov ? Palette.AlertCrimson : Palette.CrtAmberPrimary, denseRow: true);
        }
    }

    private void DrawThematicCrtScrollbar(VirtualMouseState mouse, int totalLines, int maxTop, int visibleRows)
    {
        DeskRect tr = _layout.Transcript;
        int barX = tr.Right - ScrollbarW - 2;
        int upY = tr.Y + 18;
        int downY = tr.Bottom - 18;
        int trackTopY = upY + 18;
        int trackH = (downY - 2) - trackTopY;

        // Top Up-Arrow pixel-art amber button (w = 16)
        bool upHover = mouse.IsHit(barX, upY, ScrollbarW, 16);
        Raylib.DrawRectangle(barX, upY, ScrollbarW, 16, upHover ? Palette.OxidizedBronzeShadow : Palette.OutlineVoid);
        Raylib.DrawRectangleLines(barX, upY, ScrollbarW, 16, upHover ? Palette.CrtAmberPrimary : Palette.CrtAmberDimmed);
        Color upCol = _transcriptScrollTopLine > 0 ? Palette.CrtAmberPrimary : Palette.WeatheredGunmetalEdge;
        Raylib.DrawPixel(barX + 8, upY + 5, upCol);
        Raylib.DrawLine(barX + 7, upY + 6, barX + 9, upY + 6, upCol);
        Raylib.DrawLine(barX + 6, upY + 7, barX + 10, upY + 7, upCol);
        Raylib.DrawLine(barX + 5, upY + 8, barX + 11, upY + 8, upCol);
        Raylib.DrawLine(barX + 4, upY + 9, barX + 12, upY + 9, upCol);

        // Segmented CRT phosphor track
        Raylib.DrawRectangle(barX + 2, trackTopY, ScrollbarW - 4, trackH, Palette.OutlineVoid);
        for (int sy = trackTopY + 2; sy < trackTopY + trackH - 2; sy += 4)
        {
            Raylib.DrawLine(barX + 4, sy, barX + ScrollbarW - 5, sy, Palette.OxidizedBronzeShadow);
        }

        if (totalLines > visibleRows && maxTop > 0)
        {
            float ratio = (float)visibleRows / totalLines;
            int thumbH = Math.Clamp((int)MathF.Round(trackH * ratio), 14, trackH - 4);
            float scrollFraction = (float)_transcriptScrollTopLine / maxTop;
            int thumbY = trackTopY + 2 + (int)MathF.Round(scrollFraction * (trackH - thumbH - 4));
            Raylib.DrawRectangle(barX + 3, thumbY, ScrollbarW - 6, thumbH, Palette.CrtAmberPrimary);
        }
        else
        {
            Raylib.DrawRectangle(barX + 4, trackTopY + 2, ScrollbarW - 8, trackH - 4, Palette.CrtAmberDimmed);
        }

        // Bottom Down-Arrow pixel-art amber button (w = 16)
        bool downHover = mouse.IsHit(barX, downY, ScrollbarW, 16);
        Raylib.DrawRectangle(barX, downY, ScrollbarW, 16, downHover ? Palette.OxidizedBronzeShadow : Palette.OutlineVoid);
        Raylib.DrawRectangleLines(barX, downY, ScrollbarW, 16, downHover ? Palette.CrtAmberPrimary : Palette.CrtAmberDimmed);
        Color downCol = _transcriptScrollTopLine < maxTop ? Palette.CrtAmberPrimary : Palette.WeatheredGunmetalEdge;
        Raylib.DrawLine(barX + 4, downY + 6, barX + 12, downY + 6, downCol);
        Raylib.DrawLine(barX + 5, downY + 7, barX + 11, downY + 7, downCol);
        Raylib.DrawLine(barX + 6, downY + 8, barX + 10, downY + 8, downCol);
        Raylib.DrawLine(barX + 7, downY + 9, barX + 9, downY + 9, downCol);
        Raylib.DrawPixel(barX + 8, downY + 10, downCol);
    }

    // =========================================================================
    // Protocol Review Circuit Trace Overlay
    // =========================================================================
    private bool IsTargetFaultHighlighted(ReviewTarget target) =>
        target != ReviewTarget.None &&
        HasActiveProtocolFaultTrace &&
        (_faultHighlightA == target || _faultHighlightB == target);

    // Calm steady crimson border (no aggressive strobing/flashing)
    private Color GetFaultPulseColor() => Palette.AlertCrimson;

    private void DrawCircuitTraceOverlay(ReviewTarget targetA, ReviewTarget targetB, Color traceCol)
    {
        if (!TryGetReviewTargetScreenRect(targetA, out Rectangle rectA) ||
            !TryGetReviewTargetScreenRect(targetB, out Rectangle rectB))
        {
            return;
        }

        // Highlight both linked hitboxes with a crisp steady outline (teal on match, crimson on fault)
        int ax = (int)MathF.Round(rectA.X);
        int ay = (int)MathF.Round(rectA.Y);
        int aw = (int)MathF.Round(rectA.Width);
        int ah = (int)MathF.Round(rectA.Height);
        int bx = (int)MathF.Round(rectB.X);
        int by = (int)MathF.Round(rectB.Y);
        int bw = (int)MathF.Round(rectB.Width);
        int bh = (int)MathF.Round(rectB.Height);

        Raylib.DrawRectangleLines(ax, ay, aw, ah, traceCol);
        Raylib.DrawRectangleLines(bx, by, bw, bh, traceCol);

        int cxA = ax + aw / 2;
        int cyA = ay + ah / 2;
        int cxB = bx + bw / 2;
        int cyB = by + bh / 2;
        int elbowX = (cxA + cxB) / 2;

        // Crisp thin right-angle circuit/trace line connecting the two hitboxes (zero flashing, zero comms-blocking banner)
        Raylib.DrawLine(cxA, cyA, elbowX, cyA, traceCol);
        Raylib.DrawLine(elbowX, cyA, elbowX, cyB, traceCol);
        Raylib.DrawLine(elbowX, cyB, cxB, cyB, traceCol);

        // Square terminal endpoint nodes and elbow pads
        Raylib.DrawRectangle(cxA - 2, cyA - 2, 5, 5, traceCol);
        Raylib.DrawRectangle(elbowX - 1, cyA - 1, 3, 3, traceCol);
        Raylib.DrawRectangle(elbowX - 1, cyB - 1, 3, 3, traceCol);
        Raylib.DrawRectangle(cxB - 2, cyB - 2, 5, 5, traceCol);
    }

    private bool TryGetReviewTargetScreenRect(ReviewTarget target, out Rectangle rect)
    {
        rect = default;
        if (target == ReviewTarget.None)
            return false;

        DraggableDeskItem slate = _deskItems[DeskItemId.DataSlate];
        int sx = slate.X;
        int sy = slate.Y + GetDataSlateVisualOffsetY();
        int sw = slate.Width;
        int rightHotW = sw - 78;
        int rowW = sw - 8;

        switch (target)
        {
            case ReviewTarget.VisualSignalTransponderId:
                rect = _layout.FeedBox.ToRaylib();
                return true;
            case ReviewTarget.TopHeaderCycle:
                rect = new Rectangle(TopCycleX, TopCycleY, TopCycleW, TopCycleH);
                return true;
            case ReviewTarget.ViewportShipHull:
                rect = GetActiveShipHullScreenRect();
                return true;
            case ReviewTarget.SpsLensConduit:
                rect = (_spsEnabled && _lastSpsLensRect.Width > 0 && _lastSpsLensRect.Height > 0)
                    ? _lastSpsLensRect
                    : GetActiveShipHullScreenRect();
                return true;
            case ReviewTarget.WarpStripPaper:
                if (_warpPhase == WarpPrinterPhase.AnchoredReadyToTear)
                {
                    rect = new Rectangle(StripAnchorX, StripAnchorY, StripWidth, StripFullHeight);
                    return true;
                }
                DraggableDeskItem strip = _deskItems[DeskItemId.WarpStrip];
                rect = new Rectangle(strip.X, strip.Y, strip.Width, strip.Height);
                return strip.IsVisible;
            case ReviewTarget.SpsMiniScreenHotWeapons:
            case ReviewTarget.SpsMiniScreenCargoPower:
            case ReviewTarget.SpsMiniScreenCommsSpoof:
            case ReviewTarget.SpsMiniScreenBioAnomaly:
            {
                SpsAnomalyKind kind = target switch
                {
                    ReviewTarget.SpsMiniScreenHotWeapons => SpsAnomalyKind.HotWeaponMount,
                    ReviewTarget.SpsMiniScreenCommsSpoof => SpsAnomalyKind.SpoofedComms,
                    ReviewTarget.SpsMiniScreenBioAnomaly => SpsAnomalyKind.BioContamination,
                    _ => SpsAnomalyKind.VioletCargoPower
                };
                int totalRows = Math.Min(4, _spsLoggedAnomalies.Count);
                int rowIdx = Math.Max(0, _spsLoggedAnomalies.FindIndex(e => e.Kind == kind && !e.IsCooled));
                rect = GetSpsMiniAnomalyRowRect(rowIdx, totalRows);
                return true;
            }
            case ReviewTarget.ViewscreenPortrait:
                rect = GetLivePortraitDestRect();
                return true;
            case ReviewTarget.DataSlateHoloPortrait:
                rect = GetDataSlateHoloPortraitRect();
                return true;
            case ReviewTarget.DataSlatePrefix:
                rect = _gameState.Day == 1
                    ? new Rectangle(sx + 73, sy + 22, rightHotW, 30)
                    : (_gameState.Day < _config.DayUnlockWarpScanner
                        ? new Rectangle(sx + 73, sy + 21, rightHotW, 26)
                        : new Rectangle(sx + 73, sy + 21, rightHotW, 22));
                return true;
            case ReviewTarget.DataSlateClass:
                rect = new Rectangle(sx + 73, sy + 44, rightHotW, 13);
                return true;
            case ReviewTarget.DataSlateWeapons:
                rect = _gameState.Day < _config.DayUnlockWarpScanner
                    ? new Rectangle(sx + 73, sy + 50, rightHotW, 15)
                    : new Rectangle(sx + 73, sy + 58, rightHotW, 13);
                return true;
            case ReviewTarget.DataSlateMass:
                rect = new Rectangle(sx + 73, sy + 72, rightHotW, 13);
                return IsStokerOperational;
            case ReviewTarget.StokerMeasuredMassLed:
                rect = new Rectangle(StokerLedX, StokerLedY, StokerLedW, StokerLedH);
                return IsStokerOperational && _stokerMassAnchoredForShip;
            case ReviewTarget.DataSlateOrg:
                rect = new Rectangle(sx + 4, sy + 103, rowW, 12);
                return true;
            case ReviewTarget.DataSlateExpiry:
                rect = new Rectangle(sx + 4, sy + 115, rowW, 12);
                return true;
            case ReviewTarget.DataSlateSpecies:
                rect = new Rectangle(sx + 4, sy + 139, rowW, 12);
                return true;
            case ReviewTarget.DataSlateOrigin:
                rect = new Rectangle(sx + 4, sy + 151, rowW, 12);
                return true;
            case ReviewTarget.DataSlateCargo:
                rect = new Rectangle(sx + 4, sy + 175, rowW, 24);
                return true;
            case ReviewTarget.ReferenceManualPrefixEntry:
            {
                DraggableDeskItem manual = _deskItems[DeskItemId.ReferenceManual];
                rect = new Rectangle(manual.X + 6, manual.Y + 39, manual.Width - 12, ManualPrefixDirectory.Length * 12);
                return manual.IsVisible;
            }
            case ReviewTarget.ReferenceManualSpeciesEntry:
            {
                DraggableDeskItem manual = _deskItems[DeskItemId.ReferenceManual];
                rect = new Rectangle(manual.X + 6, manual.Y + 60, manual.Width - 12, manual.Height - 66);
                return manual.IsVisible;
            }
            case ReviewTarget.ReferenceManualHullEntry:
            {
                DraggableDeskItem manual = _deskItems[DeskItemId.ReferenceManual];
                rect = new Rectangle(manual.X + 6, manual.Y + 60, manual.Width - 12, 88);
                return manual.IsVisible;
            }
            case ReviewTarget.ReferenceManualCargoBannedEntry:
            {
                DraggableDeskItem manual = _deskItems[DeskItemId.ReferenceManual];
                int bannedH = CargoCatalog.Load().BannedCargoList.Count * 18 + 4;
                rect = new Rectangle(manual.X + 6, manual.Y + 50, manual.Width - 12, bannedH);
                return manual.IsVisible;
            }
            case ReviewTarget.CommsTranscriptStatement:
            {
                if (TryGetVisibleTranscriptStatementRect(out Rectangle stmtRect))
                {
                    rect = stmtRect;
                    return true;
                }
                DeskRect tr = _layout.Transcript;
                rect = new Rectangle(tr.X + 4, tr.Bottom - 20, tr.W - ScrollbarW - 8, 14);
                return true;
            }
            case ReviewTarget.CargoManifestWafer:
            {
                for (int i = _deskWafers.Count - 1; i >= 0; i--)
                {
                    CertWaferCard wCard = _deskWafers[i];
                    if (_activeShip != null &&
                        wCard.WaferType == CertWaferType.CargoManifest &&
                        string.Equals(wCard.ShipRegistration, _activeShip.Slate.RegistrationCode, StringComparison.OrdinalIgnoreCase))
                    {
                        rect = new Rectangle(wCard.X, wCard.Y, WaferCardW, WaferCardH);
                        return true;
                    }
                }
                return false;
            }
            case ReviewTarget.BioClearanceWafer:
            case ReviewTarget.BioClearanceWaferReg:
            case ReviewTarget.BioClearanceWaferExpiry:
            case ReviewTarget.BioClearanceWaferSeal:
            {
                for (int i = _deskWafers.Count - 1; i >= 0; i--)
                {
                    CertWaferCard wCard = _deskWafers[i];
                    if (wCard.WaferType != CertWaferType.BioClearance)
                        continue;

                    int ex = wCard.X + 6;
                    int ey = wCard.Y + 26;
                    int ew = WaferCardW - 12;
                    rect = target switch
                    {
                        ReviewTarget.BioClearanceWaferReg => new Rectangle(ex + 2, ey + 2, ew - 4, 17),
                        ReviewTarget.BioClearanceWaferExpiry => new Rectangle(ex + 2, ey + 69, ew - 4, 18),
                        ReviewTarget.BioClearanceWaferSeal => new Rectangle(ex + 2, ey + 88, ew - 4, 16),
                        _ => new Rectangle(wCard.X, wCard.Y, WaferCardW, WaferCardH)
                    };
                    return true;
                }
                return false;
            }
            case ReviewTarget.TransitPassWafer:
            case ReviewTarget.TransitPassWaferReg:
            case ReviewTarget.TransitPassWaferExpiry:
            case ReviewTarget.TransitPassWaferSeal:
            {
                for (int i = _deskWafers.Count - 1; i >= 0; i--)
                {
                    CertWaferCard wCard = _deskWafers[i];
                    if (wCard.WaferType != CertWaferType.TransitPass)
                        continue;

                    int ex = wCard.X + 6;
                    int ey = wCard.Y + 26;
                    int ew = WaferCardW - 12;
                    rect = target switch
                    {
                        ReviewTarget.TransitPassWaferReg => new Rectangle(ex + 2, ey + 2, ew - 4, 17),
                        ReviewTarget.TransitPassWaferExpiry => new Rectangle(ex + 2, ey + 69, ew - 4, 18),
                        ReviewTarget.TransitPassWaferSeal => new Rectangle(ex + 2, ey + 88, ew - 4, 16),
                        _ => new Rectangle(wCard.X, wCard.Y, WaferCardW, WaferCardH)
                    };
                    return true;
                }
                return false;
            }
            case ReviewTarget.WaferWriterModule:
                rect = _layout.WaferWriter.ToRaylib();
                return IsWaferWriterOperational;
            default:
                return false;
        }
    }

    private static void DrawReviewHotspotOutline(VirtualMouseState mouse, int x, int y, int w, int h, bool selected)
    {
        bool hovered = mouse.IsHit(x, y, w, h);
        Color col = selected ? Palette.ClearanceTeal : (hovered ? Palette.CrtAmberPrimary : Palette.OxidizedBronzeWorn);
        Raylib.DrawRectangleLines(x, y, w, h, col);
        if (selected || hovered)
        {
            Raylib.DrawRectangleLines(x - 1, y - 1, w + 2, h + 2, col);
        }
    }

    // =========================================================================
    // CommsTypewriterQueue Helpers & Transcript Wrapping
    // =========================================================================
    private readonly record struct WrappedTranscriptRow(
        string Line,
        Color Col,
        CommsSpeakerKind Speaker = CommsSpeakerKind.System,
        bool ShowTypingCursor = false,
        bool IsStatementEvidence = false);

    internal bool TryGetVisibleTranscriptStatementRect(out Rectangle rect)
    {
        rect = default;
        if (IsLayoutBBubbleViewActive)
            return false;

        DeskRect tr = _layout.Transcript;
        int visibleRows = GetEffectiveTranscriptVisibleRows(_layout);
        List<WrappedTranscriptRow> wrapped = WrapTranscriptForDisplay(_layout.TranscriptTextMaxPx);
        int maxTop = Math.Max(0, wrapped.Count - visibleRows);
        int topLine = _transcriptAutoFollowBottom ? maxTop : Math.Clamp(_transcriptScrollTopLine, 0, maxTop);
        int endIdx = Math.Min(wrapped.Count, topLine + visibleRows);

        int firstVis = -1;
        int lastVis = -1;
        for (int i = topLine; i < endIdx; i++)
        {
            if (wrapped[i].IsStatementEvidence)
            {
                int visRow = i - topLine;
                if (firstVis < 0) firstVis = visRow;
                lastVis = visRow;
            }
        }

        if (firstVis < 0)
            return false;

        int stmtW = _layout.Mode == DeskLayoutMode.LayoutD_B1SplitComms
            ? Math.Min(tr.W - ScrollbarW - 8, (int)MathF.Floor(_layout.TranscriptTextMaxPx * 0.78f) + 12)
            : tr.W - ScrollbarW - 8;

        rect = new Rectangle(
            tr.X + 4,
            tr.Y + 21 + firstVis * 13,
            stmtW,
            (lastVis - firstVis + 1) * 13 + 1);
        return true;
    }

    private static Color ToneToColor(CommsTextTone tone) =>
        tone switch
        {
            CommsTextTone.AmberDimmed => Palette.CrtAmberDimmed,
            CommsTextTone.ClearanceTeal => Palette.ClearanceTeal,
            CommsTextTone.AlertCrimson => Palette.AlertCrimson,
            _ => Palette.CrtAmberPrimary
        };

    private void AddSystemLogLine(
        string text,
        CommsTextTone tone,
        float preDelaySeconds = 0f,
        Action? onStart = null,
        Action? onComplete = null)
    {
        if (string.IsNullOrWhiteSpace(text))
            return;

        _commsQueue.EnqueueInstantLine(text, tone, preDelaySeconds, onStart, onComplete);
    }

    private void EnqueueOfficerLine(
        string quotedMessage,
        CommsTextTone tone = CommsTextTone.ClearanceTeal,
        float preDelaySeconds = 0f,
        Action? onStart = null,
        Action? onComplete = null)
    {
        if (string.IsNullOrWhiteSpace(quotedMessage))
            return;

        const string prefix = "> BOOTH 04: ";
        string formatted = $"{prefix}\"{quotedMessage}\"";
        _commsQueue.EnqueueSpokenLine(
            formatted,
            CommsSpeakerKind.Officer,
            tone,
            instantPrefixLength: prefix.Length,
            preDelaySeconds: preDelaySeconds,
            showReceivingIndicatorDuringPreDelay: false,
            suppressAutoReceivingLag: true,
            onStart: onStart,
            onComplete: onComplete);
    }

    private void EnqueueTalkingHeadLine(
        string fullFormattedLine,
        CommsTextTone tone = CommsTextTone.AmberPrimary,
        float preDelaySeconds = 0f,
        Action? onStart = null,
        Action? onComplete = null)
    {
        if (string.IsNullOrWhiteSpace(fullFormattedLine))
            return;

        int prefixLen = CommsTypewriterQueue.DetectSpeakerPrefixLength(fullFormattedLine);
        _commsQueue.EnqueueSpokenLine(
            fullFormattedLine,
            CommsSpeakerKind.Captain,
            tone,
            instantPrefixLength: prefixLen,
            preDelaySeconds: preDelaySeconds,
            showReceivingIndicatorDuringPreDelay: false,
            suppressAutoReceivingLag: true,
            isTalkingHeadLine: true,
            onStart: onStart,
            onComplete: onComplete);
    }

    private void EnqueueCaptainLine(
        string fullFormattedLine,
        CommsTextTone tone = CommsTextTone.AmberPrimary,
        float preDelaySeconds = 0f,
        bool showReceivingIndicatorDuringPreDelay = false,
        bool suppressAutoReceivingLag = false,
        bool isCaptainStatementEvidence = false,
        Action? onStart = null,
        Action? onComplete = null)
    {
        if (string.IsNullOrWhiteSpace(fullFormattedLine))
            return;

        int prefixLen = CommsTypewriterQueue.DetectSpeakerPrefixLength(fullFormattedLine);
        _commsQueue.EnqueueSpokenLine(
            fullFormattedLine,
            CommsSpeakerKind.Captain,
            tone,
            instantPrefixLength: prefixLen,
            preDelaySeconds: preDelaySeconds,
            showReceivingIndicatorDuringPreDelay: showReceivingIndicatorDuringPreDelay,
            suppressAutoReceivingLag: suppressAutoReceivingLag,
            isCaptainStatementEvidence: isCaptainStatementEvidence,
            onStart: onStart,
            onComplete: onComplete);
    }

    private List<WrappedTranscriptRow> WrapTranscriptForDisplay(int maxPixelWidth)
    {
        bool isSplitD = _layout.Mode == DeskLayoutMode.LayoutD_B1SplitComms;
        int splitMaxPx = Math.Max(96, (int)MathF.Floor(maxPixelWidth * 0.78f));

        List<WrappedTranscriptRow> output = [];
        foreach (CommsTranscriptLine entry in _commsQueue.CommittedLines)
        {
            Color col = ToneToColor(entry.Tone);
            int entryMaxPx = (isSplitD && entry.Speaker != CommsSpeakerKind.System) ? splitMaxPx : maxPixelWidth;
            foreach (string line in WrapTextByPixelWidth(entry.Text, fontSize: 10, entryMaxPx, maxLines: 64))
            {
                output.Add(new WrappedTranscriptRow(
                    line,
                    col,
                    Speaker: entry.Speaker,
                    IsStatementEvidence: entry.IsCaptainStatementEvidence));
            }
        }

        if (_commsQueue.IsTypingActiveLine)
        {
            // Pre-wrap the FULL line once so words never jump lines mid-word while characters stream in
            string fullText = _commsQueue.ActiveFullText;
            int visibleCount = _commsQueue.ActiveVisibleCharCount;
            Color activeCol = ToneToColor(_commsQueue.ActiveTone);
            CommsSpeakerKind activeSpeaker = _commsQueue.ActiveSpeaker;
            bool activeStmt = _commsQueue.ActiveIsCaptainStatementEvidence;
            int activeMaxPx = (isSplitD && activeSpeaker != CommsSpeakerKind.System) ? splitMaxPx : maxPixelWidth;

            List<string> fullWrapped = WrapTextByPixelWidth(fullText, fontSize: 10, activeMaxPx, maxLines: 64);
            int remaining = visibleCount;
            int lastAddedIdx = -1;

            for (int r = 0; r < fullWrapped.Count; r++)
            {
                string rowText = fullWrapped[r];
                if (remaining <= 0)
                    break;

                if (remaining >= rowText.Length)
                {
                    output.Add(new WrappedTranscriptRow(
                        rowText,
                        activeCol,
                        Speaker: activeSpeaker,
                        IsStatementEvidence: activeStmt));
                    lastAddedIdx = output.Count - 1;
                    // Account for the space separator between wrapped lines
                    remaining -= rowText.Length + 1;
                }
                else
                {
                    output.Add(new WrappedTranscriptRow(
                        rowText[..remaining],
                        activeCol,
                        Speaker: activeSpeaker,
                        ShowTypingCursor: true,
                        IsStatementEvidence: activeStmt));
                    lastAddedIdx = output.Count - 1;
                    remaining = 0;
                    break;
                }
            }

            if (lastAddedIdx >= 0 && !output[lastAddedIdx].ShowTypingCursor)
            {
                WrappedTranscriptRow tail = output[lastAddedIdx];
                output[lastAddedIdx] = tail with { ShowTypingCursor = true };
            }
        }
        else if (_commsQueue.IsWaitingReceiving)
        {
            float pulseT = 0.35f + 0.65f * (0.5f + 0.5f * MathF.Sin(_elapsedVisualTime * 8.0f));
            Color pulseCol = BlendRgb(Palette.WeatheredGunmetalEdge, Palette.CrtAmberPrimary, pulseT);
            output.Add(new WrappedTranscriptRow("[RECEIVING...]", pulseCol, Speaker: CommsSpeakerKind.System));
        }
        else if (_commsQueue.IsWaitingTalkingHeadClickAdvance)
        {
            float pulseT = 0.35f + 0.65f * (0.5f + 0.5f * MathF.Sin(_elapsedVisualTime * 6.5f));
            Color pulseCol = BlendRgb(Palette.CrtAmberDimmed, Palette.CrtAmberPrimary, pulseT);
            output.Add(new WrappedTranscriptRow("[CLICK / SPACE]", pulseCol, Speaker: CommsSpeakerKind.System));
        }

        return output;
    }
}
