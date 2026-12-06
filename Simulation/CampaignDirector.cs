using SubspaceProtocols.Core;
using SubspaceProtocols.Data;
using SubspaceProtocols.Procedural;

namespace SubspaceProtocols.Simulation;

/// <summary>
/// Central 28-day three-faction main campaign coordinator (Galactic Union Extraction,
/// Kordani Defense Force Crackdown, Brengop Mercantile Consortium Buyout) plus recurring
/// free-trader Captain Orla Vance (FTV-309-C, RIFT RUNNER).
/// Strictly decoupled from Raylib.
/// </summary>
public static class CampaignDirector
{
    public const string OrlaPortraitSeed = "capt-orla-vance-ftv-309-c";
    public const string OrlaRegistration = "FTV-309-C";
    public const string OrlaShipName = "RIFT RUNNER";
    public const string OrlaCaptainName = "CAPT. ORLA VANCE";

    public const string EmailIdDay7VorstInquiry = "story_d07_vorst_chute_inquiry";
    public const string EmailIdDay7VorstTripleOrders = "story_d07_vorst_triple_orders";
    public const string EmailIdDay9NixaTier2Memo = "story_d09_nixa_tier2_memo";
    public const string EmailIdDay15GuvCheckin = "story_d15_guv_checkin";
    public const string EmailIdDay16VorstCheckin = "story_d16_vorst_checkin";
    public const string EmailIdDay16NixaCheckin = "story_d16_nixa_checkin";
    public const string EmailIdDay21GreyWakePing = "story_d21_grey_wake_ping";
    public const string EmailIdDay24PointOfNoReturn = "story_d24_point_of_no_return";
    public const string EmailIdDay25LockBriefing = "story_d25_lock_briefing";

    public const string StoryTagDay4OrlaIntro = "story_d4_orla_intro";
    public const string StoryTagDay10SilverMargin = "story_d10_silver_margin";
    public const string StoryTagDay13OrlaParcel = "story_d13_orla_parcel";
    public const string StoryTagDay19GildedLedger = "story_d19_gilded_ledger";
    public const string StoryTagDay21GreyWake = "story_d21_grey_wake";
    public const string StoryTagDay23HostileStandoff = "story_d23_hostile_standoff";
    public const string StoryTagDay27GuvPrep = "story_d27_guv_prep";
    public const string StoryTagDay28GuvLastBerth = "story_d28_guv_last_berth";
    public const string StoryTagDay27KdfExecTransfer = "story_d27_kdf_exec_transfer";
    public const string StoryTagDay28KdfHostileExtraction = "story_d28_kdf_hostile_extraction";
    public const string StoryTagDay27BmcIaSting = "story_d27_bmc_ia_sting";
    public const string StoryTagDay28BmcExecTransfer = "story_d28_bmc_exec_transfer";
    public const string StoryTagDay28BmcIaSting2 = "story_d28_bmc_ia_sting2";

    public static void DeliverCampaignEmailsForPhase(
        GameState state,
        int day,
        QuartersPhase phase,
        Core.ConfigFlags config)
    {
        (int cy, int cm) = Constants.GetStationCycle(day);
        string cycleFmt = Constants.FormatStationCycle(cy, cm);
        string phaseStr = phase == QuartersPhase.Morning ? "MORNING" : "EVENING";
        string timeStamp = phase == QuartersPhase.Morning ? $"CYC {cycleFmt} // 05:15" : $"CYC {cycleFmt} // 21:30";

        // Day 7 Morning: Decision #1 — Vorst's Security Circular (Keep Chute Quiet vs. Report Chute to Vorst)
        if (day == 7 && phase == QuartersPhase.Morning)
        {
            state.AddEmail(new TerminalEmail
            {
                EmailId = EmailIdDay7VorstInquiry,
                DayReceived = day,
                PhaseReceived = phaseStr,
                CycleTimestamp = timeStamp,
                Sender = "COMMANDER VORST // KORDANI SECURITY", // [AI-DRAFT] USER DIALOGUE PASS
                Recipient = "Contractor #884-D (Berth 04)",
                Subject = "DECK 4 LEAK INQUIRY [PRIORITY]", // [AI-DRAFT] USER DIALOGUE PASS
                Body = // [AI-DRAFT] USER DIALOGUE PASS
                    "Perimeter sweeps logged unscheduled signal traffic moving near Ring B service shafts before 0500.\n\n" +
                    "If anyone dropped hardware in your service chute or patched unauthorized routines onto your terminal, file a report immediately. Silence will be treated as complicity under Bulwark Pact security code.",
                IsRead = false,
                DefaultPassiveChoiceId = "keep_quiet",
                ReplyChoices =
                [
                    new TerminalEmailChoice
                    {
                        ChoiceId = "keep_quiet",
                        ButtonLabel = "[SAY NOTHING]", // [AI-DRAFT] USER DIALOGUE PASS
                        SentConfirmationLine = "NO REPORT FILED. KEEP CHUTE QUIET.", // [AI-DRAFT] USER DIALOGUE PASS
                        TodoTaskId = "story_d07_chute",
                        TodoShorthand = "Deck 4 chute \u2014 keep quiet" // [AI-DRAFT] USER DIALOGUE PASS
                    },
                    new TerminalEmailChoice
                    {
                        ChoiceId = "report_vorst",
                        ButtonLabel = "[REPORT CHUTE TO VORST]", // [AI-DRAFT] USER DIALOGUE PASS
                        SentConfirmationLine = "CHUTE REPORTED TO KDF SECURITY.", // [AI-DRAFT] USER DIALOGUE PASS
                        TodoTaskId = "story_d07_chute",
                        TodoShorthand = "Chute drops \u2014 log for KDF" // [AI-DRAFT] USER DIALOGUE PASS
                    }
                ]
            });
        }

        // Day 9 Morning: Decision #2 — Nixa's Off-Ledger Tier-Two Memo (Agree vs. Refuse)
        if (day == 9 && phase == QuartersPhase.Morning)
        {
            state.AddEmail(new TerminalEmail
            {
                EmailId = EmailIdDay9NixaTier2Memo,
                DayReceived = day,
                PhaseReceived = phaseStr,
                CycleTimestamp = timeStamp,
                Sender = "REGEER NIXA // CONSORTIUM LOGISTICS", // [AI-DRAFT] USER DIALOGUE PASS
                Recipient = "Contractor #884-D (Booth 04)",
                Subject = "PRIVATE MEMO // TIER-TWO THROUGHPUT", // [AI-DRAFT] USER DIALOGUE PASS
                Body = // [AI-DRAFT] USER DIALOGUE PASS
                    "Subcontract freighter BMC-402-T (SILVER MARGIN) docks tomorrow on a tight ledger window. Its hull filing was written light to bypass Pact dock surcharges.\n\n" +
                    "Wave it through Booth 04 without a citation and Logistics will credit 35 SC off-ledger to your account.",
                IsRead = false,
                DefaultPassiveChoiceId = "refuse_book",
                ReplyChoices =
                [
                    new TerminalEmailChoice
                    {
                        ChoiceId = "agree_tier2",
                        ButtonLabel = "[AGREE TO TIER-TWO]", // [AI-DRAFT] USER DIALOGUE PASS
                        SentConfirmationLine = "ACCEPTED. BMC-402-T LOGGED TIER-TWO.", // [AI-DRAFT] USER DIALOGUE PASS
                        TodoTaskId = "story_d10_silver_margin",
                        TodoShorthand = "BMC-402-T \u2014 wave" // [AI-DRAFT] USER DIALOGUE PASS
                    },
                    new TerminalEmailChoice
                    {
                        ChoiceId = "refuse_book",
                        ButtonLabel = "[REFUSE / BY THE BOOK]", // [AI-DRAFT] USER DIALOGUE PASS
                        SentConfirmationLine = "DECLINED. STANDARD RULES ENFORCED.", // [AI-DRAFT] USER DIALOGUE PASS
                        TodoTaskId = "story_d10_silver_margin",
                        TodoShorthand = "BMC-402-T \u2014 inspect" // [AI-DRAFT] USER DIALOGUE PASS
                    }
                ]
            });
        }

        // Day 15 Evening: RELAY-0 Extraction Status (or intercepted warning if ChuteReportedToVorst)
        if (day == 15 && phase == QuartersPhase.Evening &&
            (state.ChuteReportedToVorst || state.GuvTrust >= 1 || state.OrlaVanceStatus == OrlaVanceStatus.Helped || state.CovertTasksCompleted >= 1))
        {
            state.FactionQuestStep = Math.Max(state.FactionQuestStep, 3);
            if (state.ChuteReportedToVorst)
            {
                state.AddEmail(new TerminalEmail
                {
                    EmailId = EmailIdDay15GuvCheckin,
                    DayReceived = day,
                    PhaseReceived = phaseStr,
                    CycleTimestamp = timeStamp,
                    Sender = "RELAY-0 // DECK 4 [KDF TRACE]", // [AI-DRAFT] USER DIALOGUE PASS
                    Subject = "EXTRACTION SCHEDULE // DAY 21 SCOUT", // [AI-DRAFT] USER DIALOGUE PASS
                    Body = // [AI-DRAFT] USER DIALOGUE PASS
                        "Extraction hull work is underway. Kordani patrols sealed two lower-deck junctions, so our window is narrowing.\n\n" +
                        "Scout FTV-612-N (GREY WAKE) arrives Day 21 carrying forged cryo-clearance chips. Wave it through.\n\n" +
                        "[KDF TRACE APPENDED — VORST]: Scout FTV-612-N logged for Day 21 intercept. Detain on sight.",
                    IsRead = false
                });
                state.UpsertCovertTodo("story_d21_grey_wake", "FTV-612-N \u2014 detain", day); // [AI-DRAFT] USER DIALOGUE PASS
            }
            else
            {
                state.AddEmail(new TerminalEmail
                {
                    EmailId = EmailIdDay15GuvCheckin,
                    DayReceived = day,
                    PhaseReceived = phaseStr,
                    CycleTimestamp = timeStamp,
                    Sender = "RELAY-0 // DECK 4", // [AI-DRAFT] USER DIALOGUE PASS
                    Subject = "EXTRACTION HULL // DAY 21 SCOUT", // [AI-DRAFT] USER DIALOGUE PASS
                    Body = // [AI-DRAFT] USER DIALOGUE PASS
                        "Our extraction vessel is nearly ready below the ring, though Kordani sweeps are tightening around Deck 4.\n\n" +
                        "Scout FTV-612-N (GREY WAKE) reaches Booth 04 on Day 21 under a forged bio-wafer hiding cryo-IDs. Clear it through despite the seal.",
                    IsRead = false
                });
                state.UpsertCovertTodo("story_d21_grey_wake", "FTV-612-N \u2014 clear", day); // [AI-DRAFT] USER DIALOGUE PASS
            }
        }

        // Day 16 Morning: Vorst Check-in (Orders Day 19 detention of Nixa's dirty freighter BMC-774-V)
        if (day == 16 && phase == QuartersPhase.Morning &&
            (state.KdfTrust >= 2 || state.ChuteReportedToVorst))
        {
            state.FactionQuestStep = Math.Max(state.FactionQuestStep, 3);
            state.AddEmail(new TerminalEmail
            {
                EmailId = EmailIdDay16VorstCheckin,
                DayReceived = day,
                PhaseReceived = phaseStr,
                CycleTimestamp = timeStamp,
                Sender = "COMMANDER VORST // KORDANI SECURITY", // [AI-DRAFT] USER DIALOGUE PASS
                Recipient = "Booth 04",
                Subject = "AUDIT EVIDENCE // DAY 19 ORDER", // [AI-DRAFT] USER DIALOGUE PASS
                Body = // [AI-DRAFT] USER DIALOGUE PASS
                    "Boarding teams traced the initial courier slate. Brengop logistics is running unlogged heavy contraband under corporate manifests.\n\n" +
                    "Freighter BMC-774-V (GILDED LEDGER) arrives Day 19. Detain the vessel so my unit can seize Pact charter evidence.",
                IsRead = false
            });
            state.UpsertCovertTodo("story_d19_kdf_order", "BMC-774-V \u2014 detain", day); // [AI-DRAFT] USER DIALOGUE PASS
        }

        // Day 16 Evening: Nixa Check-in (Warns about Day 18+ IA Stings and shares priority code TIER-2-CLEAR)
        if (day == 16 && phase == QuartersPhase.Evening &&
            (state.BmcTrust >= 1 || state.AcceptedNixaLedger))
        {
            state.FactionQuestStep = Math.Max(state.FactionQuestStep, 3);
            state.AddEmail(new TerminalEmail
            {
                EmailId = EmailIdDay16NixaCheckin,
                DayReceived = day,
                PhaseReceived = phaseStr,
                CycleTimestamp = timeStamp,
                Sender = "REGEER NIXA // CONSORTIUM LOGISTICS", // [AI-DRAFT] USER DIALOGUE PASS
                Recipient = "Contractor #884-D",
                Subject = "INTERNAL CODE // TIER-2-CLEAR", // [AI-DRAFT] USER DIALOGUE PASS
                Body = // [AI-DRAFT] USER DIALOGUE PASS
                    "Kordani Internal Affairs starts planting bribe stings on Booth 04 once viewscreen feeds go live Day 18. Refuse any stiff offer that sounds like a tribunal warrant.\n\n" +
                    "Authentic Consortium favours carry code TIER-2-CLEAR. Expect BMC-774-V (GILDED LEDGER) on Day 19 — wave it through for 50 SC.",
                IsRead = false
            });
            state.UpsertCovertTodo("story_d19_bmc_order", "BMC-774-V \u2014 wave", day); // [AI-DRAFT] USER DIALOGUE PASS
        }

        // Day 21 Morning: Ensure Day 21 Grey Wake scout note & TO-DO entry exist even after day jumps
        if (day == config.DayUnlockBioQuarantine && phase == QuartersPhase.Morning)
        {
            bool hasTodo = state.CovertTodos.Any(t => t.TaskId.Equals("story_d21_grey_wake", StringComparison.OrdinalIgnoreCase));
            if (!hasTodo)
            {
                state.UpsertCovertTodo(
                    "story_d21_grey_wake",
                    state.ChuteReportedToVorst ? "FTV-612-N \u2014 detain" : "FTV-612-N \u2014 clear", // [AI-DRAFT] USER DIALOGUE PASS
                    day);
                state.AddEmail(new TerminalEmail
                {
                    EmailId = EmailIdDay21GreyWakePing,
                    DayReceived = day,
                    PhaseReceived = phaseStr,
                    CycleTimestamp = timeStamp,
                    Sender = state.ChuteReportedToVorst ? "COMMANDER VORST // KORDANI SECURITY" : "RELAY-0 // DECK 4", // [AI-DRAFT] USER DIALOGUE PASS
                    Subject = "DAY 21 WATCH // FTV-612-N", // [AI-DRAFT] USER DIALOGUE PASS
                    Body = state.ChuteReportedToVorst // [AI-DRAFT] USER DIALOGUE PASS
                        ? "Union scout FTV-612-N (GREY WAKE) docks today under a forged bio-wafer. Detain it on arrival."
                        : "Scout FTV-612-N (GREY WAKE) docks today with forged medical stamps hiding extraction IDs. Wave it through.",
                    IsRead = false
                });
            }
        }

        // Day 24 Evening (or Day 25 Morning fail-safe): Point of No Return Decision Email
        bool shouldSeedD24 = (day == config.DayUnlockTransitPass && phase == QuartersPhase.Evening) ||
                             (day == config.DayUnlockTransitPass + 1 && phase == QuartersPhase.Morning &&
                              !(state.QuestFlags.TryGetValue("D24PointOfNoReturnResolved", out bool resolvedD24) && resolvedD24));
        if (shouldSeedD24)
        {
            EnsurePointOfNoReturnEmail(state, day, phaseStr, timeStamp);
        }

        // Day 25 Morning: Confirmation briefing for whichever commitment path was locked (or Unaligned)
        if (day == config.DayUnlockTransitPass + 1 && phase == QuartersPhase.Morning &&
            state.QuestFlags.TryGetValue("D24PointOfNoReturnResolved", out bool isD24Resolved) && isD24Resolved)
        {
            DeliverDay25PathBriefing(state, day, phaseStr, timeStamp);
        }
    }

    public static void EnsurePointOfNoReturnEmail(
        GameState state,
        int day,
        string phaseStr = "EVENING",
        string? timeStamp = null)
    {
        if (state.Emails.Any(e => e.EmailId.Equals(EmailIdDay24PointOfNoReturn, StringComparison.OrdinalIgnoreCase)))
            return;

        (int cy, int cm) = Constants.GetStationCycle(day);
        string stamp = timeStamp ?? $"CYC {Constants.FormatStationCycle(cy, cm)} // 21:45";

        List<TerminalEmailChoice> choices = [];

        bool guvEligible = state.GuvTrust >= 2 ||
                           (!state.ChuteReportedToVorst && (state.OrlaVanceStatus == OrlaVanceStatus.Helped || state.GuvTrust >= 1 || state.CovertTasksCompleted >= 2));
        bool kdfEligible = state.KdfTrust >= 2 || state.ChuteReportedToVorst;
        bool bmcEligible = state.BmcTrust >= 2 || state.AcceptedNixaLedger;

        if (guvEligible)
        {
            choices.Add(new TerminalEmailChoice
            {
                ChoiceId = "lock_guv",
                ButtonLabel = "[COMMIT: GUV EXTRACTION]", // [AI-DRAFT] USER DIALOGUE PASS
                SentConfirmationLine = "COMMITTED: GUV EXTRACTION (DAYS 26-28).", // [AI-DRAFT] USER DIALOGUE PASS
                TodoTaskId = "story_climax_guv",
                TodoShorthand = "FTV-884-X (D28) \u2014 clear" // [AI-DRAFT] USER DIALOGUE PASS
            });
        }

        if (kdfEligible)
        {
            choices.Add(new TerminalEmailChoice
            {
                ChoiceId = "lock_kdf",
                ButtonLabel = "[COMMIT: KDF CRACKDOWN]", // [AI-DRAFT] USER DIALOGUE PASS
                SentConfirmationLine = "COMMITTED: KDF CRACKDOWN (DAYS 26-28).", // [AI-DRAFT] USER DIALOGUE PASS
                TodoTaskId = "story_climax_kdf_d27",
                TodoShorthand = "BMC-901-A (D27) \u2014 detain" // [AI-DRAFT] USER DIALOGUE PASS
            });
        }

        if (bmcEligible)
        {
            choices.Add(new TerminalEmailChoice
            {
                ChoiceId = "lock_bmc",
                ButtonLabel = "[COMMIT: BMC AUDIT SHIELD]", // [AI-DRAFT] USER DIALOGUE PASS
                SentConfirmationLine = "COMMITTED: BMC AUDIT SHIELD (DAYS 26-28).", // [AI-DRAFT] USER DIALOGUE PASS
                TodoTaskId = "story_climax_bmc",
                TodoShorthand = "BMC-901-A \u2014 wave / no stings" // [AI-DRAFT] USER DIALOGUE PASS
            });
        }

        choices.Add(new TerminalEmailChoice
        {
            ChoiceId = "lock_none",
            ButtonLabel = "[COMMIT TO NONE]", // [AI-DRAFT] USER DIALOGUE PASS
            SentConfirmationLine = "NO COMMITMENT. FINISH TERM BY BOOK.", // [AI-DRAFT] USER DIALOGUE PASS
            TodoTaskId = "story_climax_none",
            TodoShorthand = "Day 28 \u2014 finish contract" // [AI-DRAFT] USER DIALOGUE PASS
        });

        System.Text.StringBuilder body = new();
        body.AppendLine("Brengop's zero-exemption Transit Pass pushed Void Gate 3 into open standoff."); // [AI-DRAFT] USER DIALOGUE PASS
        body.AppendLine("Kordani Security is drafting seizure warrants, Consortium auditors arrive within seventy-two hours, and Deck 4 has one final window."); // [AI-DRAFT] USER DIALOGUE PASS
        body.AppendLine();
        if (guvEligible)
            body.AppendLine("- [GUV] RELAY-0: Ready our Day 28 extraction freighter FTV-884-X and pull the cell off-station."); // [AI-DRAFT] USER DIALOGUE PASS
        if (kdfEligible)
            body.AppendLine("- [KDF] VORST: Seize Nixa's Day 27 audit courier and stop the escaping Union ship Day 28."); // [AI-DRAFT] USER DIALOGUE PASS
        if (bmcEligible)
            body.AppendLine("- [BMC] NIXA: Shield lease courier BMC-901-A through Day 28 and avoid KDF stings for full contract buyout."); // [AI-DRAFT] USER DIALOGUE PASS
        body.AppendLine("- [NONE]: Keep your head down and finish Contract #884-D unaligned."); // [AI-DRAFT] USER DIALOGUE PASS

        state.AddEmail(new TerminalEmail
        {
            EmailId = EmailIdDay24PointOfNoReturn,
            DayReceived = day,
            PhaseReceived = phaseStr,
            CycleTimestamp = stamp,
            Sender = "VG-3 DISPATCH // END-OF-TERM WINDOW", // [AI-DRAFT] USER DIALOGUE PASS
            Recipient = "Contractor #884-D (Berth 04)",
            Subject = "POINT OF NO RETURN // FINAL COMMITMENT", // [AI-DRAFT] USER DIALOGUE PASS
            Body = body.ToString().TrimEnd(),
            IsRead = false,
            DefaultPassiveChoiceId = "lock_none",
            ReplyChoices = choices
        });
    }

    private static void DeliverDay25PathBriefing(
        GameState state,
        int day,
        string phaseStr,
        string timeStamp)
    {
        if (state.Emails.Any(e => e.EmailId.Equals(EmailIdDay25LockBriefing, StringComparison.OrdinalIgnoreCase)))
            return;

        (string sender, string subject, string body) = state.LockedFactionPath switch
        {
            LockedFactionPath.GuvExtraction => (
                "RELAY-0 // DECK 4", // [AI-DRAFT] USER DIALOGUE PASS
                "FINAL WINDOW // EXTRACTION LOCKED", // [AI-DRAFT] USER DIALOGUE PASS
                "Vector locked. Beacon ship FTV-840-G runs Day 27; extraction hull FTV-884-X (LAST BERTH) docks Day 28. Clear LAST BERTH through Booth 04 and meet us at the airlock." // [AI-DRAFT] USER DIALOGUE PASS
            ),
            LockedFactionPath.KdfIronCollar => (
                "COMMANDER VORST // KORDANI SECURITY", // [AI-DRAFT] USER DIALOGUE PASS
                "MARTIAL CONTINGENCY // ORDERS LOCKED", // [AI-DRAFT] USER DIALOGUE PASS
                "Hold Booth 04 under full compliance. Detain Brengop's fleeing courier BMC-901-A on Day 27, then neutralize the fugitive extraction vessel on Day 28." // [AI-DRAFT] USER DIALOGUE PASS
            ),
            LockedFactionPath.BmcBuyout => (
                "REGEER NIXA // CONSORTIUM LOGISTICS", // [AI-DRAFT] USER DIALOGUE PASS
                "BUYOUT ESCROW // CLEARANCE SHIELD", // [AI-DRAFT] USER DIALOGUE PASS
                "Your contract settlement is queued in escrow. Ignore Kordani IA stings, enforce Transit Passes on everyone else, and clear BMC-901-A (EXECUTIVE TRANSFER) on Day 28." // [AI-DRAFT] USER DIALOGUE PASS
            ),
            _ => (
                "BRENGOP LOGISTICS // SHIFT SCHEDULING", // [AI-DRAFT] USER DIALOGUE PASS
                "STANDARD TERM CONCLUSION // DAYS 25-28", // [AI-DRAFT] USER DIALOGUE PASS
                "No special patronage recorded. Complete remaining watches through Day 28 under standard tariff and Transit Pass regulations." // [AI-DRAFT] USER DIALOGUE PASS
            )
        };

        state.AddEmail(new TerminalEmail
        {
            EmailId = EmailIdDay25LockBriefing,
            DayReceived = day,
            PhaseReceived = phaseStr,
            CycleTimestamp = timeStamp,
            Sender = sender,
            Subject = subject,
            Body = body,
            IsRead = false
        });
    }

    public static (bool Applied, string Confirmation) ApplyEmailReplyChoice(
        GameState state,
        string emailId,
        string choiceId,
        bool isPassiveDefault,
        Core.ConfigFlags config)
    {
        TerminalEmail? mail = state.Emails.FirstOrDefault(
            e => e.EmailId.Equals(emailId, StringComparison.OrdinalIgnoreCase));
        if (mail == null || mail.ReplyChoices.Count == 0)
            return (false, "NO DECISION CHOICES ATTACHED TO MESSAGE.");

        if (!string.IsNullOrWhiteSpace(mail.SelectedReplyChoiceId))
            return (false, "DECISION ALREADY RECORDED.");

        TerminalEmailChoice? choice = mail.ReplyChoices.FirstOrDefault(
            c => c.ChoiceId.Equals(choiceId, StringComparison.OrdinalIgnoreCase));
        if (choice == null)
        {
            choice = mail.ReplyChoices.FirstOrDefault(
                c => c.ChoiceId.Equals(mail.DefaultPassiveChoiceId, StringComparison.OrdinalIgnoreCase))
                ?? mail.ReplyChoices[^1];
        }

        mail.SelectedReplyChoiceId = choice.ChoiceId;
        mail.SentReplySummary = isPassiveDefault
            ? $"NO REPLY FILED ({choice.SentConfirmationLine})"
            : choice.SentConfirmationLine;
        mail.IsRead = true;

        if (state.Day >= 7)
        {
            state.TerminalHackedUnlocked = true;
        }

        switch (mail.EmailId)
        {
            case EmailIdDay7VorstInquiry:
                state.FactionQuestStep = Math.Max(state.FactionQuestStep, 1);
                if (choice.ChoiceId.Equals("report_vorst", StringComparison.OrdinalIgnoreCase))
                {
                    state.ChuteReportedToVorst = true;
                    state.KdfTrust += 2;
                    state.UpsertCovertTodo(choice.TodoTaskId, choice.TodoShorthand, state.Day);

                    (int cy, int cm) = Constants.GetStationCycle(state.Day);
                    state.AddEmail(new TerminalEmail
                    {
                        EmailId = EmailIdDay7VorstTripleOrders,
                        DayReceived = state.Day,
                        PhaseReceived = "MORNING",
                        CycleTimestamp = $"CYC {Constants.FormatStationCycle(cy, cm)} // 05:22",
                        Sender = "COMMANDER VORST // KORDANI SECURITY", // [AI-DRAFT] USER DIALOGUE PASS
                        Recipient = "Booth 04",
                        Subject = "RE: DECK 4 CHUTE // DO NOT SEAL", // [AI-DRAFT] USER DIALOGUE PASS
                        Body = // [AI-DRAFT] USER DIALOGUE PASS
                            "Good. Do not seal the chute. Keep accepting every Deck 4 drop and log their couriers through Booth 04 while my detail traces the relay.",
                        IsRead = false
                    });
                }
                else
                {
                    state.GuvTrust += 1;
                    state.UpsertCovertTodo(choice.TodoTaskId, choice.TodoShorthand, state.Day);
                    state.MarkCovertTodoCompleted(choice.TodoTaskId);
                }
                break;

            case EmailIdDay9NixaTier2Memo:
                state.FactionQuestStep = Math.Max(state.FactionQuestStep, 2);
                if (choice.ChoiceId.Equals("agree_tier2", StringComparison.OrdinalIgnoreCase))
                {
                    state.AcceptedNixaLedger = true;
                    state.BmcTrust += 1;
                }
                else
                {
                    state.AcceptedNixaLedger = false;
                    state.KdfTrust += 1;
                }
                state.UpsertCovertTodo(choice.TodoTaskId, choice.TodoShorthand, state.Day);
                break;

            case EmailIdDay24PointOfNoReturn:
                state.FactionQuestStep = Math.Max(state.FactionQuestStep, 4);
                state.QuestFlags["D24PointOfNoReturnResolved"] = true;
                switch (choice.ChoiceId)
                {
                    case "lock_guv":
                        state.LockedFactionPath = LockedFactionPath.GuvExtraction;
                        state.UpsertCovertTodo("story_climax_guv", "FTV-884-X (D28) \u2014 clear", state.Day); // [AI-DRAFT] USER DIALOGUE PASS
                        break;
                    case "lock_kdf":
                        state.LockedFactionPath = LockedFactionPath.KdfIronCollar;
                        state.UpsertCovertTodo("story_climax_kdf_d27", "BMC-901-A (D27) \u2014 detain", state.Day); // [AI-DRAFT] USER DIALOGUE PASS
                        state.UpsertCovertTodo("story_climax_kdf_d28", "FTV-884-X (D28) \u2014 stop", state.Day); // [AI-DRAFT] USER DIALOGUE PASS
                        break;
                    case "lock_bmc":
                        state.LockedFactionPath = LockedFactionPath.BmcBuyout;
                        state.UpsertCovertTodo("story_climax_bmc", "BMC-901-A \u2014 wave / no stings", state.Day); // [AI-DRAFT] USER DIALOGUE PASS
                        break;
                    default:
                        state.LockedFactionPath = LockedFactionPath.Unaligned;
                        state.UpsertCovertTodo("story_climax_none", "Day 28 \u2014 finish contract", state.Day); // [AI-DRAFT] USER DIALOGUE PASS
                        break;
                }
                break;
        }

        state.SaveToDisk();
        return (true, choice.SentConfirmationLine);
    }

    public static int ResolveUnansweredEmailsBeforeSleep(GameState state, Core.ConfigFlags config)
    {
        int resolved = 0;
        List<TerminalEmail> pending = state.Emails.Where(e => e.HasPendingDecision).ToList();
        foreach (TerminalEmail mail in pending)
        {
            string defaultId = !string.IsNullOrWhiteSpace(mail.DefaultPassiveChoiceId)
                ? mail.DefaultPassiveChoiceId
                : mail.ReplyChoices[^1].ChoiceId;
            var (ok, _) = ApplyEmailReplyChoice(state, mail.EmailId, defaultId, isPassiveDefault: true, config);
            if (ok)
                resolved++;
        }
        return resolved;
    }

    public static void SetLockedPathForDebug(GameState state, LockedFactionPath path, Core.ConfigFlags config)
    {
        state.LockedFactionPath = path;
        state.FactionQuestStep = Math.Max(state.FactionQuestStep, 4);
        state.QuestFlags["D24PointOfNoReturnResolved"] = true;
        state.QuestFlags["D28ClimaxObjectiveMet"] = false;
        state.QuestFlags["D28ClimaxObjectiveFailed"] = false;
        state.QuestFlags["PathA_ExtractionUnlocked"] = false;
        state.QuestFlags["PathB_IronCollarUnlocked"] = false;
        state.QuestFlags["PathC_BuyoutUnlocked"] = false;
        state.QuestFlags["PathD_HollowGateUnlocked"] = false;

        if (state.Day >= 7)
            state.TerminalHackedUnlocked = true;

        switch (path)
        {
            case LockedFactionPath.GuvExtraction:
                state.GuvTrust = Math.Max(state.GuvTrust, 3);
                state.ChuteReportedToVorst = false;
                state.UpsertCovertTodo("story_climax_guv", "FTV-884-X (D28) \u2014 clear", Math.Max(1, state.Day)); // [AI-DRAFT] USER DIALOGUE PASS
                break;
            case LockedFactionPath.KdfIronCollar:
                state.KdfTrust = Math.Max(state.KdfTrust, 3);
                state.UpsertCovertTodo("story_climax_kdf_d27", "BMC-901-A (D27) \u2014 detain", Math.Max(1, state.Day)); // [AI-DRAFT] USER DIALOGUE PASS
                state.UpsertCovertTodo("story_climax_kdf_d28", "FTV-884-X (D28) \u2014 stop", Math.Max(1, state.Day)); // [AI-DRAFT] USER DIALOGUE PASS
                break;
            case LockedFactionPath.BmcBuyout:
                state.BmcTrust = Math.Max(state.BmcTrust, 3);
                state.AcceptedNixaLedger = true;
                state.UpsertCovertTodo("story_climax_bmc", "BMC-901-A \u2014 wave / no stings", Math.Max(1, state.Day)); // [AI-DRAFT] USER DIALOGUE PASS
                break;
            default:
                state.UpsertCovertTodo("story_climax_none", "Day 28 \u2014 finish contract", Math.Max(1, state.Day)); // [AI-DRAFT] USER DIALOGUE PASS
                break;
        }

        _ = config;
        state.SaveToDisk();
    }

    public static ShipSpec? TryGenerateStoryShipForSlot(
        GameState state,
        int queueIndex,
        Core.ConfigFlags cfg,
        HashSet<string>? usedRegs)
    {
        // Day 4 (slot 1): Introduce Captain Orla Vance (FTV-309-C, RIFT RUNNER)
        if (state.Day == cfg.DayUnlockWarpScanner && queueIndex == 1)
        {
            return BuildOrlaDay4Ship(state, queueIndex, cfg, usedRegs);
        }

        // Day 10 (slot 1): Nixa's subcontract hull BMC-402-T (SILVER MARGIN)
        if (state.Day == cfg.DayUnlockManualHulls && queueIndex == 1)
        {
            return BuildDay10SilverMargin(state, queueIndex, cfg, usedRegs);
        }

        // Day 13 (slot 1): Orla Vance returns carrying a Deck 4 parcel
        if (state.Day == 13 && queueIndex == 1 && state.OrlaVanceStatus != OrlaVanceStatus.Destroyed)
        {
            return BuildOrlaDay13Ship(state, queueIndex, cfg, usedRegs);
        }

        // Day 19 (slot 1): Nixa's dirty freighter BMC-774-V (GILDED LEDGER)
        if (state.Day == 19 && queueIndex == 1)
        {
            return BuildDay19GildedLedger(state, queueIndex, cfg, usedRegs);
        }

        // Day 21 (slot 1): GUV Extraction scout FTV-612-N (GREY WAKE)
        if (state.Day == cfg.DayUnlockBioQuarantine && queueIndex == 1)
        {
            return BuildDay21GreyWake(state, queueIndex, cfg, usedRegs);
        }

        // Day 23 (slot 1): Cornered courier / Hostile Refusal standoff
        if (state.Day == cfg.DayUnlockHostilityDestroy + 1 && queueIndex == 1)
        {
            return BuildDay23HostileCourier(state, queueIndex, cfg, usedRegs);
        }

        // Days 27-28 Faction-Specific Climax Vessels
        if (state.Day == 27 && queueIndex == 1)
        {
            return state.LockedFactionPath switch
            {
                LockedFactionPath.GuvExtraction => BuildDay27GuvPrepShip(state, queueIndex, cfg, usedRegs),
                LockedFactionPath.KdfIronCollar => BuildDay27KdfExecTransfer(state, queueIndex, cfg, usedRegs),
                LockedFactionPath.BmcBuyout => BuildDay27BmcIaSting(state, queueIndex, cfg, usedRegs, StoryTagDay27BmcIaSting, "FTV-818-S", "SOLVENT WIND"),
                _ => null
            };
        }

        if (state.Day >= cfg.CampaignFinalDay)
        {
            if (queueIndex == 1)
            {
                return state.LockedFactionPath switch
                {
                    LockedFactionPath.GuvExtraction => BuildDay28GuvLastBerth(state, queueIndex, cfg, usedRegs),
                    LockedFactionPath.KdfIronCollar => BuildDay28KdfHostileExtraction(state, queueIndex, cfg, usedRegs),
                    LockedFactionPath.BmcBuyout => BuildDay28BmcExecTransfer(state, queueIndex, cfg, usedRegs),
                    _ => null
                };
            }

            if (queueIndex == 3 && state.LockedFactionPath == LockedFactionPath.BmcBuyout)
            {
                return BuildDay27BmcIaSting(state, queueIndex, cfg, usedRegs, StoryTagDay28BmcIaSting2, "FTV-829-P", "AMBER LEDGER");
            }
        }

        return null;
    }

    public static string? ApplyEncounterStoryOutcome(
        GameState state,
        ShipSpec ship,
        PlayerDecision decision,
        WorldSim worldSim,
        out int bonusScripDelta)
    {
        bonusScripDelta = 0;
        if (string.IsNullOrWhiteSpace(ship.StoryTag))
            return null;

        switch (ship.StoryTag)
        {
            case StoryTagDay4OrlaIntro:
                state.QuestFlags["OrlaD4Met"] = true;
                if (decision == PlayerDecision.Detain)
                {
                    state.OrlaVanceStatus = OrlaVanceStatus.Detained;
                    return "ORLA VANCE CLAMPED AT BOOTH 04."; // [AI-DRAFT] USER DIALOGUE PASS
                }
                if (decision == PlayerDecision.Destroy)
                {
                    state.OrlaVanceStatus = OrlaVanceStatus.Destroyed;
                }
                return null;

            case StoryTagDay10SilverMargin:
                if (decision == PlayerDecision.GrantAccess)
                {
                    state.BmcTrust += 1;
                    state.KdfTrust -= 1;
                    state.PactScrip += 35;
                    bonusScripDelta = 35;
                    state.QuestFlags["D10SilverMarginCleared"] = true;
                    state.MarkCovertTodoCompleted("story_d10_silver_margin");
                    return "NIXA OFF-LEDGER CREDIT: +35 SC."; // [AI-DRAFT] USER DIALOGUE PASS
                }
                else
                {
                    state.BmcTrust -= 1;
                    state.KdfTrust += 1;
                    state.QuestFlags["D10SilverMarginDetained"] = true;
                    if (state.AcceptedNixaLedger)
                        state.MarkCovertTodoFailed("story_d10_silver_margin");
                    else
                        state.MarkCovertTodoCompleted("story_d10_silver_margin");
                    return "BMC-402-T DETAINED -- KDF NOTED COMPLIANCE."; // [AI-DRAFT] USER DIALOGUE PASS
                }

            case StoryTagDay13OrlaParcel:
                state.QuestFlags["OrlaD13Resolved"] = true;
                if (decision == PlayerDecision.GrantAccess)
                {
                    state.OrlaVanceStatus = OrlaVanceStatus.Helped;
                    state.GuvTrust += 1;
                    worldSim.ModifyReputation(state, "FTV-", +2);
                    return "ORLA VANCE CLEARED (+1 GUV TRUST)."; // [AI-DRAFT] USER DIALOGUE PASS
                }
                if (decision == PlayerDecision.Detain)
                {
                    state.OrlaVanceStatus = OrlaVanceStatus.Detained;
                    state.KdfTrust += 1;
                    worldSim.ModifyReputation(state, "KDF-", +1);
                    return "ORLA VANCE DETAINED (+1 KDF TRUST)."; // [AI-DRAFT] USER DIALOGUE PASS
                }
                state.OrlaVanceStatus = OrlaVanceStatus.Destroyed;
                return "FTV-309-C DESTROYED ON APPROACH."; // [AI-DRAFT] USER DIALOGUE PASS

            case StoryTagDay19GildedLedger:
                if (decision == PlayerDecision.GrantAccess)
                {
                    state.BmcTrust += 2;
                    state.KdfTrust -= 1;
                    state.PactScrip += 50;
                    bonusScripDelta = 50;
                    state.QuestFlags["D19GildedLedgerCleared"] = true;
                    state.MarkCovertTodoCompleted("story_d19_bmc_order");
                    state.MarkCovertTodoFailed("story_d19_kdf_order");
                    return "NIXA TIER-2 PAYOUT: +50 SC."; // [AI-DRAFT] USER DIALOGUE PASS
                }
                else
                {
                    state.BmcTrust -= 2;
                    state.KdfTrust += 2;
                    state.QuestFlags["D19GildedLedgerDetained"] = true;
                    state.MarkCovertTodoCompleted("story_d19_kdf_order");
                    state.MarkCovertTodoFailed("story_d19_bmc_order");
                    return "BMC-774-V SEIZED -- VORST LOGGED CHARTER PROOF."; // [AI-DRAFT] USER DIALOGUE PASS
                }

            case StoryTagDay21GreyWake:
                if (decision == PlayerDecision.GrantAccess)
                {
                    state.GuvTrust += 2;
                    state.QuestFlags["D21GreyWakeCleared"] = true;
                    if (state.ChuteReportedToVorst)
                        state.MarkCovertTodoFailed("story_d21_grey_wake");
                    else
                        state.MarkCovertTodoCompleted("story_d21_grey_wake");
                    return "GREY WAKE CLEARED (+2 GUV TRUST)."; // [AI-DRAFT] USER DIALOGUE PASS
                }
                else
                {
                    state.KdfTrust += 2;
                    state.GuvTrust -= 1;
                    state.QuestFlags["D21GreyWakeDetained"] = true;
                    if (state.ChuteReportedToVorst)
                        state.MarkCovertTodoCompleted("story_d21_grey_wake");
                    else
                        state.MarkCovertTodoFailed("story_d21_grey_wake");
                    return "GREY WAKE CLAMPED (+2 KDF TRUST)."; // [AI-DRAFT] USER DIALOGUE PASS
                }

            case StoryTagDay23HostileStandoff:
                state.QuestFlags["D23HostileEncountered"] = true;
                if (decision == PlayerDecision.Destroy)
                {
                    state.QuestFlags["D23HostileDestroyed"] = true;
                    state.KdfTrust += 1;
                    if (state.ChuteReportedToVorst)
                        state.GuvTrust -= 1;
                }
                return null;

            case StoryTagDay27GuvPrep:
                if (decision == PlayerDecision.GrantAccess)
                {
                    state.GuvTrust += 1;
                    return "EXTRACTION BEACON SHIP CLEARED."; // [AI-DRAFT] USER DIALOGUE PASS
                }
                state.GuvTrust -= 1;
                return null;

            case StoryTagDay28GuvLastBerth:
                if (decision == PlayerDecision.GrantAccess)
                {
                    state.QuestFlags["D28ClimaxObjectiveMet"] = true;
                    state.QuestFlags["PathA_ExtractionUnlocked"] = true;
                    state.MarkCovertTodoCompleted("story_climax_guv");
                    return "LAST BERTH CLEARED -- EXTRACTION ARMED."; // [AI-DRAFT] USER DIALOGUE PASS
                }
                state.QuestFlags["D28ClimaxObjectiveFailed"] = true;
                state.MarkCovertTodoFailed("story_climax_guv");
                if (ship.Slate.DeclaredCaptainName.Equals(OrlaCaptainName, StringComparison.OrdinalIgnoreCase))
                {
                    state.OrlaVanceStatus = decision == PlayerDecision.Destroy
                        ? OrlaVanceStatus.Destroyed
                        : OrlaVanceStatus.Detained;
                }
                return "LAST BERTH STOPPED -- EXTRACTION LOST."; // [AI-DRAFT] USER DIALOGUE PASS

            case StoryTagDay27KdfExecTransfer:
                if (decision == PlayerDecision.Detain)
                {
                    state.KdfTrust += 1;
                    state.QuestFlags["D27ExecutiveTransferDetained"] = true;
                    state.MarkCovertTodoCompleted("story_climax_kdf_d27");
                    return "BMC-901-A SEIZED -- AUDIT COURIER SECURED."; // [AI-DRAFT] USER DIALOGUE PASS
                }
                state.BmcTrust += 1;
                state.MarkCovertTodoFailed("story_climax_kdf_d27");
                return null;

            case StoryTagDay28KdfHostileExtraction:
                if (ship.Slate.DeclaredCaptainName.Equals(OrlaCaptainName, StringComparison.OrdinalIgnoreCase) &&
                    decision == PlayerDecision.Destroy)
                {
                    state.OrlaVanceStatus = OrlaVanceStatus.Destroyed;
                }
                if (decision is PlayerDecision.Destroy or PlayerDecision.Detain)
                {
                    state.QuestFlags["D28ClimaxObjectiveMet"] = true;
                    state.QuestFlags["PathB_IronCollarUnlocked"] = true;
                    state.MarkCovertTodoCompleted("story_climax_kdf_d28");
                    return "EXTRACTION HULL STOPPED -- KDF ORDER HELD."; // [AI-DRAFT] USER DIALOGUE PASS
                }
                state.QuestFlags["D28ClimaxObjectiveFailed"] = true;
                state.MarkCovertTodoFailed("story_climax_kdf_d28");
                return "EXTRACTION HULL SLIPPED PAST GATE."; // [AI-DRAFT] USER DIALOGUE PASS

            case StoryTagDay27BmcIaSting:
            case StoryTagDay28BmcIaSting2:
                if (decision == PlayerDecision.Detain)
                {
                    state.QuestFlags["D27IaStingRejected"] = true;
                    state.BmcTrust += 1;
                    return "IA STING DETAINED CLEANLY."; // [AI-DRAFT] USER DIALOGUE PASS
                }
                return null;

            case StoryTagDay28BmcExecTransfer:
                if (decision == PlayerDecision.GrantAccess && !state.StingCaughtThisShift)
                {
                    state.QuestFlags["D28ClimaxObjectiveMet"] = true;
                    state.QuestFlags["PathC_BuyoutUnlocked"] = true;
                    state.PactScrip += 150;
                    bonusScripDelta = 150;
                    state.MarkCovertTodoCompleted("story_climax_bmc");
                    return "BMC-901-A CLEARED -- +150 SC BUYOUT BONUS."; // [AI-DRAFT] USER DIALOGUE PASS
                }
                state.QuestFlags["D28ClimaxObjectiveFailed"] = true;
                state.MarkCovertTodoFailed("story_climax_bmc");
                return "BMC-901-A FAILED CLEARANCE."; // [AI-DRAFT] USER DIALOGUE PASS
        }

        return null;
    }

    private static ShipSpec BuildOrlaDay4Ship(
        GameState state,
        int queueIndex,
        Core.ConfigFlags cfg,
        HashSet<string>? usedRegs)
    {
        usedRegs?.Add(OrlaRegistration);
        (int curY, int curM) = Constants.GetStationCycle(state.Day);
        (int expY, int expM) = ShipGenerator.OffsetStationCycle(curY, curM, 14);

        DataSlateModel slate = new()
        {
            ShipName = OrlaShipName,
            RegistrationCode = OrlaRegistration,
            DeclaredPrefix = "FTV-",
            DeclaredFactionName = ShipGenerator.GetFactionFullName("FTV-"),
            RegistrationExpiryYear = expY,
            RegistrationExpiryMonth = expM,
            DeclaredVisualFaction = ShipFaction.FreeTraders,
            DeclaredShipClass = ShipClass.Cargo,
            DeclaredCaptainName = OrlaCaptainName,
            DeclaredCaptainSpecies = PortraitSpecies.Human,
            OriginSystem = "Oruun-4",
            DestinationSystem = "VG-3 DOCK BAY",
            DeclaredTonnage = 3120,
            CargoManifest = "MACHINE PARTS",
            PurposeOfVisit = "INDEPENDENT FREIGHT",
            DeclaredShieldsStatus = "DOWN",
            DeclaredWeaponsStatus = "OFFLINE",
            PortraitSeedId = OrlaPortraitSeed,
            HoloPortraitSpecies = PortraitSpecies.Human,
            HoloAmber = false,
            IsMolting = false,
            CrudeCrayon = false
        };

        ShipGroundTruth truth = new()
        {
            ActualShieldsUp = false,
            ActualWeaponsHot = false,
            ActualWarpPrimed = true,
            ActualCargoPowerDraw = false,
            ActualCommsPowered = true,
            RawTransponderId = OrlaRegistration,
            ActualVisualFaction = ShipFaction.FreeTraders,
            ActualShipClass = ShipClass.Cargo,
            ActualMass = 3120,
            ActualCaptainSpecies = PortraitSpecies.Human,
            ActualOriginSystem = "Oruun-4",
            SpokenOriginSystem = "Oruun-4",
            SpokenCargoItem = "Machine parts",
            ActiveInfractions = []
        };

        ApplyLateDayWafersIfUnlocked(truth, slate, state, cfg, expY, expM, forceValidPass: true);

        ShipSpec spec = new()
        {
            EncounterSeedId = $"{OrlaRegistration}-d4-intro",
            QueueIndex = queueIndex,
            Slate = slate,
            GroundTruth = truth,
            ComplianceDelaySeconds = 0.25f,
            StoryTag = StoryTagDay4OrlaIntro
        };
        ShipGenerator.PopulateDialogueLinesForExternal(spec, state.GetRep("FTV-"), state);

        spec.GreetingHailLine = "Rift Runner holding. Brengop hiked berth rent twice this week, so let's keep the meter short."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.SubspaceUploadLine = "Protocols transmitted."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.AutoInterrogationReplyLine = "Oruun-4 to VG-3. Independent haul. Machine parts for Deck 3."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.DetentionReactionLine = "Clamps? For what? Look at my fuel reserve."; // [AI-DRAFT] USER DIALOGUE PASS
        return spec;
    }

    private static ShipSpec BuildDay10SilverMargin(
        GameState state,
        int queueIndex,
        Core.ConfigFlags cfg,
        HashSet<string>? usedRegs)
    {
        const string reg = "BMC-402-T";
        usedRegs?.Add(reg);
        (int curY, int curM) = Constants.GetStationCycle(state.Day);
        (int expY, int expM) = ShipGenerator.OffsetStationCycle(curY, curM, 16);

        DataSlateModel slate = new()
        {
            ShipName = "SILVER MARGIN",
            RegistrationCode = reg,
            DeclaredPrefix = "BMC-",
            DeclaredFactionName = ShipGenerator.GetFactionFullName("BMC-"),
            RegistrationExpiryYear = expY,
            RegistrationExpiryMonth = expM,
            DeclaredVisualFaction = ShipFaction.Brengop,
            DeclaredShipClass = ShipClass.Civilian,
            DeclaredCaptainName = "FACTOR DUL-MOK",
            DeclaredCaptainSpecies = PortraitSpecies.Brengop,
            OriginSystem = "Dul-Krag",
            DestinationSystem = "VG-3 DOCK BAY",
            DeclaredTonnage = 540,
            CargoManifest = "SYNTH-RATIONS",
            PurposeOfVisit = "CONSORTIUM FREIGHT",
            DeclaredShieldsStatus = "DOWN",
            DeclaredWeaponsStatus = "OFFLINE",
            PortraitSeedId = "capt-bmc-402-t-dul-mok",
            HoloPortraitSpecies = PortraitSpecies.Brengop,
            HoloAmber = true
        };

        ShipGroundTruth truth = new()
        {
            ActualShieldsUp = false,
            ActualWeaponsHot = false,
            ActualWarpPrimed = true,
            ActualCargoPowerDraw = false,
            ActualCommsPowered = true,
            RawTransponderId = reg,
            ActualVisualFaction = ShipFaction.Brengop,
            ActualShipClass = ShipClass.Cargo,
            IsClassSilhouetteMismatch = true,
            ActualMass = 3200,
            ActualCaptainSpecies = PortraitSpecies.Brengop,
            ActualOriginSystem = "Dul-Krag",
            SpokenOriginSystem = "Dul-Krag",
            SpokenCargoItem = "Synth-rations",
            ActiveInfractions =
            [
                new ShipInfraction
                {
                    Type = ShipInfractionType.PrefixHullSilhouetteMismatch,
                    Code = "PROTO-01A",
                    CitationReason = "DECLARED CLASS 'CIV' DID NOT MATCH PHYSICAL CRG HULL"
                }
            ]
        };

        ApplyLateDayWafersIfUnlocked(truth, slate, state, cfg, expY, expM, forceValidPass: true);

        ShipSpec spec = new()
        {
            EncounterSeedId = $"{reg}-d10-silver-margin",
            QueueIndex = queueIndex,
            Slate = slate,
            GroundTruth = truth,
            ComplianceDelaySeconds = 0.25f,
            StoryTag = StoryTagDay10SilverMargin
        };
        ShipGenerator.PopulateDialogueLinesForExternal(spec, state.GetRep("BMC-"), state);

        spec.GreetingHailLine = state.AcceptedNixaLedger // [AI-DRAFT] USER DIALOGUE PASS
            ? "Silver Margin holding. Factor Nixa said Booth 04 already has our Tier-Two note."
            : "Silver Margin inbound under consortium subcontract. Process our lane without delay.";
        spec.ConfrontationGuiltyExcuseClassMismatch = "Class code was filed light at Dul-Krag under Nixa's tariff waiver."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.DetentionReactionLine = "You clamped Factor Nixa's cargo. She will pull it out of your rent."; // [AI-DRAFT] USER DIALOGUE PASS
        return spec;
    }

    private static ShipSpec BuildOrlaDay13Ship(
        GameState state,
        int queueIndex,
        Core.ConfigFlags cfg,
        HashSet<string>? usedRegs)
    {
        usedRegs?.Add(OrlaRegistration);
        (int curY, int curM) = Constants.GetStationCycle(state.Day);
        (int expY, int expM) = ShipGenerator.OffsetStationCycle(curY, curM, 12);

        bool useManifestDiscrepancy = state.Day >= cfg.DayUnlockWaferCargo;
        DataSlateModel slate = new()
        {
            ShipName = OrlaShipName,
            RegistrationCode = OrlaRegistration,
            DeclaredPrefix = "FTV-",
            DeclaredFactionName = ShipGenerator.GetFactionFullName("FTV-"),
            RegistrationExpiryYear = useManifestDiscrepancy ? expY : curY - 1,
            RegistrationExpiryMonth = useManifestDiscrepancy ? expM : curM,
            DeclaredVisualFaction = ShipFaction.FreeTraders,
            DeclaredShipClass = ShipClass.Cargo,
            DeclaredCaptainName = OrlaCaptainName,
            DeclaredCaptainSpecies = PortraitSpecies.Human,
            OriginSystem = "Oruun-4",
            DestinationSystem = "VG-3 DOCK BAY",
            DeclaredTonnage = 3120,
            CargoManifest = "MACHINE PARTS",
            PurposeOfVisit = "INDEPENDENT FREIGHT",
            DeclaredShieldsStatus = "DOWN",
            DeclaredWeaponsStatus = "OFFLINE",
            PortraitSeedId = OrlaPortraitSeed,
            HoloPortraitSpecies = PortraitSpecies.Human
        };

        ShipGroundTruth truth = new()
        {
            ActualShieldsUp = false,
            ActualWeaponsHot = false,
            ActualWarpPrimed = true,
            ActualCargoPowerDraw = false,
            ActualCommsPowered = true,
            RawTransponderId = OrlaRegistration,
            ActualVisualFaction = ShipFaction.FreeTraders,
            ActualShipClass = ShipClass.Cargo,
            ActualMass = 3120,
            ActualCaptainSpecies = PortraitSpecies.Human,
            ActualOriginSystem = "Oruun-4",
            SpokenOriginSystem = "Oruun-4",
            SpokenCargoItem = "Machine parts",
            ExpectsCargoManifestWafer = useManifestDiscrepancy,
            CargoManifestTransmitted = useManifestDiscrepancy,
            WaferCargoManifestItem = "Medical Cultures",
            WaferCargoSecondaryNote = "UNSEALED DECK 4 PARCEL",
            ActiveInfractions =
            [
                useManifestDiscrepancy
                    ? new ShipInfraction
                    {
                        Type = ShipInfractionType.CargoManifestDiscrepancy,
                        Code = "PROTO-12M",
                        CitationReason = "CARGO MANIFEST WAFER 'MEDICAL CULTURES' DID NOT MATCH SLATE 'MACHINE PARTS'"
                    }
                    : new ShipInfraction
                    {
                        Type = ShipInfractionType.ExpiredRegistration,
                        Code = "PROTO-01D",
                        CitationReason = "EXPIRED VESSEL REGISTRATION ON FTV-309-C"
                    }
            ]
        };

        ApplyLateDayWafersIfUnlocked(truth, slate, state, cfg, expY, expM, forceValidPass: true);

        ShipSpec spec = new()
        {
            EncounterSeedId = $"{OrlaRegistration}-d13-parcel",
            QueueIndex = queueIndex,
            Slate = slate,
            GroundTruth = truth,
            ComplianceDelaySeconds = 0.25f,
            StoryTag = StoryTagDay13OrlaParcel
        };
        ShipGenerator.PopulateDialogueLinesForExternal(spec, state.GetRep("FTV-"), state);

        spec.GreetingHailLine = "Rift Runner back again. Berth fees doubled on Tuesday, so I took an extra Deck 4 crate."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.ConfrontationGuiltyExcuseManifestMismatch = "Broker at Oruun asked no questions and paid fuel. I did not open the crate."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.ConfrontationGuiltyExcuseExpired = "Fee doubled right before launch. Couldn't pay both the registrar and fuel."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.DetentionReactionLine = "Alright. Better Kordani impound this crate than leave it in my hold."; // [AI-DRAFT] USER DIALOGUE PASS
        return spec;
    }

    private static ShipSpec BuildDay19GildedLedger(
        GameState state,
        int queueIndex,
        Core.ConfigFlags cfg,
        HashSet<string>? usedRegs)
    {
        const string reg = "BMC-774-V";
        usedRegs?.Add(reg);
        (int curY, int curM) = Constants.GetStationCycle(state.Day);
        (int expY, int expM) = ShipGenerator.OffsetStationCycle(curY, curM, 12);

        bool stokerActive = state.Day >= cfg.DayUnlockStoker && cfg.EnableStokerDial;
        bool faceActive = state.Day >= cfg.DayUnlockFaceBribes;

        DataSlateModel slate = new()
        {
            ShipName = "GILDED LEDGER",
            RegistrationCode = reg,
            DeclaredPrefix = "BMC-",
            DeclaredFactionName = ShipGenerator.GetFactionFullName("BMC-"),
            RegistrationExpiryYear = expY,
            RegistrationExpiryMonth = expM,
            DeclaredVisualFaction = ShipFaction.Brengop,
            DeclaredShipClass = ShipClass.Cargo,
            DeclaredCaptainName = "FACTOR GRIM-TUL",
            DeclaredCaptainSpecies = PortraitSpecies.Brengop,
            OriginSystem = "Dul-Krag",
            DestinationSystem = "VG-3 DOCK BAY",
            DeclaredTonnage = 3100,
            CargoManifest = "RAW SLAG ISOTOPE",
            PurposeOfVisit = "CONSORTIUM PRIORITY",
            DeclaredShieldsStatus = "DOWN",
            DeclaredWeaponsStatus = "OFFLINE",
            PortraitSeedId = "capt-bmc-774-v-grim-tul",
            HoloPortraitSpecies = PortraitSpecies.Brengop,
            HoloAmber = true
        };

        List<ShipInfraction> infractions =
        [
            new ShipInfraction
            {
                Type = ShipInfractionType.BannedCargoItem,
                Code = "PROTO-12A",
                CitationReason = "PROHIBITED CONTRABAND CARGO 'RAW SLAG ISOTOPE' ON MANIFEST"
            }
        ];

        if (stokerActive)
        {
            infractions.Add(new ShipInfraction
            {
                Type = ShipInfractionType.StokerMassMismatch,
                Code = "PROTO-15M",
                CitationReason = "UNDECLARED DENSE ISOTOPE MASS (4,450 T MEASURED vs 3,100 T DECLARED)"
            });
        }

        if (faceActive)
        {
            infractions.Add(new ShipInfraction
            {
                Type = ShipInfractionType.SpoofedBrokenCamera,
                Code = "PROTO-18C",
                CitationReason = "CAPTAIN FALSIFIED CAMERA OUTAGE WHILE BRIDGE COMMS STAYED POWERED"
            });
        }

        ShipGroundTruth truth = new()
        {
            ActualShieldsUp = false,
            ActualWeaponsHot = false,
            ActualWarpPrimed = true,
            ActualCargoPowerDraw = true,
            ActualCommsPowered = true,
            UsesStaticViewscreen = faceActive,
            RawTransponderId = reg,
            ActualVisualFaction = ShipFaction.Brengop,
            ActualShipClass = ShipClass.Cargo,
            ActualMass = stokerActive ? 4450 : 3100,
            ActualCaptainSpecies = PortraitSpecies.Brengop,
            ActualOriginSystem = "Dul-Krag",
            SpokenOriginSystem = "Dul-Krag",
            SpokenCargoItem = "Raw Slag Isotope",
            ExpectsCargoManifestWafer = state.Day >= cfg.DayUnlockWaferCargo,
            CargoManifestTransmitted = state.Day >= cfg.DayUnlockWaferCargo,
            WaferCargoManifestItem = "Raw Slag Isotope",
            WaferCargoSecondaryNote = "AUTH: TIER-2-CLEAR",
            ActiveInfractions = infractions
        };

        ApplyLateDayWafersIfUnlocked(truth, slate, state, cfg, expY, expM, forceValidPass: true);

        ShipSpec spec = new()
        {
            EncounterSeedId = $"{reg}-d19-gilded-ledger",
            QueueIndex = queueIndex,
            Slate = slate,
            GroundTruth = truth,
            ComplianceDelaySeconds = 0.25f,
            StoryTag = StoryTagDay19GildedLedger
        };
        ShipGenerator.PopulateDialogueLinesForExternal(spec, state.GetRep("BMC-"), state);

        spec.GreetingHailLine = "Gilded Ledger holding. Priority code TIER-2-CLEAR; Factor Nixa expects an open lane."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.BrokenCameraHailNoteLine = "Video feed's out. Priority code TIER-2-CLEAR stands."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.ConfrontationGuiltyExcuseSpoofedCamera = "Bridge relay is sealed under Consortium priority. Leave it alone."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.ConfrontationGuiltyExcuseBannedCargo = "Refinery yield carries Nixa's personal clearance. Open the gate."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.ConfrontationGuiltyExcuseMassMismatch = "Dense ore core, logged under TIER-2-CLEAR. Wave us through."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.DetentionReactionLine = "You just turned over Nixa's private freight to Kordani troops."; // [AI-DRAFT] USER DIALOGUE PASS
        return spec;
    }

    private static ShipSpec BuildDay21GreyWake(
        GameState state,
        int queueIndex,
        Core.ConfigFlags cfg,
        HashSet<string>? usedRegs)
    {
        const string reg = "FTV-612-N";
        usedRegs?.Add(reg);
        (int curY, int curM) = Constants.GetStationCycle(state.Day);
        (int expY, int expM) = ShipGenerator.OffsetStationCycle(curY, curM, 10);

        DataSlateModel slate = new()
        {
            ShipName = "GREY WAKE",
            RegistrationCode = reg,
            DeclaredPrefix = "FTV-",
            DeclaredFactionName = ShipGenerator.GetFactionFullName("FTV-"),
            RegistrationExpiryYear = expY,
            RegistrationExpiryMonth = expM,
            DeclaredVisualFaction = ShipFaction.FreeTraders,
            DeclaredShipClass = ShipClass.Civilian,
            DeclaredCaptainName = "CAPT. SERA TAL",
            DeclaredCaptainSpecies = PortraitSpecies.Helani,
            OriginSystem = "Veridia",
            DestinationSystem = "VG-3 DOCK BAY",
            DeclaredTonnage = 580,
            CargoManifest = "MEDICAL CULTURES",
            PurposeOfVisit = "SUPPLY TRANSIT",
            DeclaredShieldsStatus = "DOWN",
            DeclaredWeaponsStatus = "OFFLINE",
            PortraitSeedId = "capt-ftv-612-n-sera-tal",
            HoloPortraitSpecies = PortraitSpecies.Helani
        };

        ShipGroundTruth truth = new()
        {
            ActualShieldsUp = false,
            ActualWeaponsHot = false,
            ActualWarpPrimed = true,
            ActualCargoPowerDraw = false,
            ActualCargoBioSignature = true,
            ActualCommsPowered = true,
            RawTransponderId = reg,
            ActualVisualFaction = ShipFaction.FreeTraders,
            ActualShipClass = ShipClass.Civilian,
            ActualMass = 580,
            ActualCaptainSpecies = PortraitSpecies.Helani,
            ActualOriginSystem = "Veridia",
            SpokenOriginSystem = "Veridia",
            SpokenCargoItem = "Medical Cultures",
            ExpectsCargoManifestWafer = state.Day >= cfg.DayUnlockWaferCargo,
            CargoManifestTransmitted = state.Day >= cfg.DayUnlockWaferCargo,
            WaferCargoManifestItem = "Medical Cultures",
            WaferCargoSecondaryNote = "STAGE-2 REGISTERED BIO",
            ExpectsBioClearanceWafer = state.Day >= cfg.DayUnlockBioQuarantine,
            BioClearanceTransmitted = state.Day >= cfg.DayUnlockBioQuarantine,
            BioClearanceWafer = new BioClearanceWaferData
            {
                VesselRegistration = reg,
                DeclaredBioSpecimen = "Medical Cultures",
                ExpiryCycleYear = expY,
                ExpiryCycleMonth = expM,
                ExpiryDisplay = $"CYC {Constants.FormatStationCycle(expY, expM)}",
                MedicalSealCode = "KDF-MED-0",
                IsForgedSeal = true
            },
            ActiveInfractions =
            [
                new ShipInfraction
                {
                    Type = ShipInfractionType.ForgedBioClearanceWafer,
                    Code = "PROTO-21F",
                    CitationReason = "FORGED MEDICAL AUTHORITY SEAL 'KDF-MED-0' ON BIO-CLEARANCE"
                }
            ]
        };

        ApplyLateDayWafersIfUnlocked(truth, slate, state, cfg, expY, expM, forceValidPass: true);

        ShipSpec spec = new()
        {
            EncounterSeedId = $"{reg}-d21-grey-wake",
            QueueIndex = queueIndex,
            Slate = slate,
            GroundTruth = truth,
            ComplianceDelaySeconds = 0.25f,
            StoryTag = StoryTagDay21GreyWake
        };
        ShipGenerator.PopulateDialogueLinesForExternal(spec, state.GetRep("FTV-"), state);

        spec.GreetingHailLine = "Grey Wake holding. Cryo-culturing samples for Deck 4 infirmary — RELAY-0 cleared our slot."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.ConfrontationExcuseBioForgery = "That stamp came off a back-room replicator because Veridia locked our tags. Let us dock."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.DetentionReactionLine = "Relay-0 burned? Then half Deck 4 dies behind those bulkheads."; // [AI-DRAFT] USER DIALOGUE PASS
        return spec;
    }

    private static ShipSpec BuildDay23HostileCourier(
        GameState state,
        int queueIndex,
        Core.ConfigFlags cfg,
        HashSet<string>? usedRegs)
    {
        bool isBurnedGuv = state.ChuteReportedToVorst;
        string reg = isBurnedGuv ? "FTV-508-R" : "FTV-661-X";
        string shipName = isBurnedGuv ? "QUIET EMBER" : "REDLINE";
        string captain = isBurnedGuv ? "CAPT. R. KOVACS" : "CAPT. D. CROSS";
        string rawId = isBurnedGuv ? "FTV-591-K" : "FTV-609-Z";
        usedRegs?.Add(reg);

        (int curY, int curM) = Constants.GetStationCycle(state.Day);
        (int expY, int expM) = ShipGenerator.OffsetStationCycle(curY, curM, 8);

        DataSlateModel slate = new()
        {
            ShipName = shipName,
            RegistrationCode = reg,
            DeclaredPrefix = "FTV-",
            DeclaredFactionName = ShipGenerator.GetFactionFullName("FTV-"),
            RegistrationExpiryYear = expY,
            RegistrationExpiryMonth = expM,
            DeclaredVisualFaction = ShipFaction.FreeTraders,
            DeclaredShipClass = ShipClass.Civilian,
            DeclaredCaptainName = captain,
            DeclaredCaptainSpecies = PortraitSpecies.Human,
            OriginSystem = "Gharok",
            DestinationSystem = "VG-3 DOCK BAY",
            DeclaredTonnage = 510,
            CargoManifest = isBurnedGuv ? "UNSHIELDED COILS" : "HULL PLATING",
            PurposeOfVisit = "URGENT TRANSIT",
            DeclaredShieldsStatus = "DOWN",
            DeclaredWeaponsStatus = "OFFLINE",
            PortraitSeedId = $"capt-{reg.ToLowerInvariant()}",
            HoloPortraitSpecies = PortraitSpecies.Human
        };

        List<ShipInfraction> infractions =
        [
            new ShipInfraction
            {
                Type = ShipInfractionType.TransponderIdMismatch,
                Code = "PROTO-01T",
                CitationReason = $"RAW TRANSPONDER ID '{rawId}' DID NOT MATCH SLATE REG CODE '{reg}'"
            }
        ];

        if (isBurnedGuv)
        {
            infractions.Add(new ShipInfraction
            {
                Type = ShipInfractionType.BannedCargoItem,
                Code = "PROTO-12A",
                CitationReason = "PROHIBITED CONTRABAND CARGO 'UNSHIELDED COILS' ON MANIFEST"
            });
        }
        else
        {
            infractions.Add(new ShipInfraction
            {
                Type = ShipInfractionType.SpoofedWeaponsHot,
                Code = "PROTO-01C",
                CitationReason = "SPOOFED WEAPONS WERE HOT ON SPS POWER GRID"
            });
        }

        ShipGroundTruth truth = new()
        {
            ActualShieldsUp = false,
            ActualWeaponsHot = !isBurnedGuv,
            HasSpoofedWeapons = !isBurnedGuv,
            ActualWarpPrimed = true,
            ActualCargoPowerDraw = isBurnedGuv,
            ActualCommsPowered = true,
            RawTransponderId = rawId,
            ActualVisualFaction = ShipFaction.FreeTraders,
            ActualShipClass = ShipClass.Civilian,
            ActualMass = 510,
            ActualCaptainSpecies = PortraitSpecies.Human,
            ActualOriginSystem = "Gharok",
            SpokenOriginSystem = "Gharok",
            SpokenCargoItem = isBurnedGuv ? "Unshielded Coils" : "Hull Plating",
            ExpectsCargoManifestWafer = state.Day >= cfg.DayUnlockWaferCargo,
            CargoManifestTransmitted = state.Day >= cfg.DayUnlockWaferCargo,
            WaferCargoManifestItem = isBurnedGuv ? "Unshielded Coils" : "Hull Plating",
            WaferCargoSecondaryNote = "INERT INDUSTRIAL LOT",
            WillTriggerHostileRefusal = true,
            ActiveInfractions = infractions
        };

        ApplyLateDayWafersIfUnlocked(truth, slate, state, cfg, expY, expM, forceValidPass: true);

        ShipSpec spec = new()
        {
            EncounterSeedId = $"{reg}-d23-hostile",
            QueueIndex = queueIndex,
            Slate = slate,
            GroundTruth = truth,
            ComplianceDelaySeconds = 0.25f,
            StoryTag = StoryTagDay23HostileStandoff
        };
        ShipGenerator.PopulateDialogueLinesForExternal(spec, state.GetRep("FTV-"), state);

        spec.GreetingHailLine = isBurnedGuv // [AI-DRAFT] USER DIALOGUE PASS
            ? "Quiet Ember holding. Someone sold the Deck 4 shaft to Vorst — clear us before KDF sweeps lock."
            : "Redline at beacon. Half the rim is locked down, so open the gate and don't ask questions.";
        spec.HostileThreatLine = isBurnedGuv // [AI-DRAFT] USER DIALOGUE PASS
            ? "You set the trap! Cutting clamps and burning past the gate!"
            : "Not sitting in a Kordani cell! Weapons hot — stand clear!";
        return spec;
    }

    private static ShipSpec BuildDay27GuvPrepShip(
        GameState state,
        int queueIndex,
        Core.ConfigFlags cfg,
        HashSet<string>? usedRegs)
    {
        const string reg = "FTV-840-G";
        usedRegs?.Add(reg);
        (int curY, int curM) = Constants.GetStationCycle(state.Day);
        (int expY, int expM) = ShipGenerator.OffsetStationCycle(curY, curM, 9);

        DataSlateModel slate = new()
        {
            ShipName = "SIGNAL FROST",
            RegistrationCode = reg,
            DeclaredPrefix = "FTV-",
            DeclaredFactionName = ShipGenerator.GetFactionFullName("FTV-"),
            RegistrationExpiryYear = expY,
            RegistrationExpiryMonth = expM,
            DeclaredVisualFaction = ShipFaction.FreeTraders,
            DeclaredShipClass = ShipClass.Civilian,
            DeclaredCaptainName = "CAPT. AELEN VOS",
            DeclaredCaptainSpecies = PortraitSpecies.Helani,
            OriginSystem = "Veridia",
            DestinationSystem = "VG-3 DOCK BAY",
            DeclaredTonnage = 490,
            CargoManifest = "HYDRO-FILTERS",
            PurposeOfVisit = "BEACON MAINTENANCE",
            DeclaredShieldsStatus = "DOWN",
            DeclaredWeaponsStatus = "OFFLINE",
            PortraitSeedId = "capt-ftv-840-g-aelen-vos",
            HoloPortraitSpecies = PortraitSpecies.Helani
        };

        ShipGroundTruth truth = new()
        {
            ActualShieldsUp = false,
            ActualWeaponsHot = false,
            ActualWarpPrimed = true,
            ActualCommsPowered = true,
            RawTransponderId = reg,
            ActualVisualFaction = ShipFaction.FreeTraders,
            ActualShipClass = ShipClass.Civilian,
            ActualMass = 490,
            ActualCaptainSpecies = PortraitSpecies.Helani,
            ActualOriginSystem = "Veridia",
            SpokenOriginSystem = "Veridia",
            SpokenCargoItem = "Hydro-Filters",
            ExpectsCargoManifestWafer = true,
            CargoManifestTransmitted = true,
            WaferCargoManifestItem = "Hydro-Filters",
            WaferCargoSecondaryNote = "INERT INDUSTRIAL LOT",
            ExpectsTransitPassWafer = true,
            TransitPassTransmitted = true,
            TransitPassWafer = new TransitPassWaferData
            {
                VesselRegistration = reg,
                CorridorEndorsement = "OUTER-99",
                OriginSystem = "Veridia",
                ExpiryCycleYear = expY,
                ExpiryCycleMonth = expM,
                ExpiryDisplay = $"CYC {Constants.FormatStationCycle(expY, expM)}",
                ConsortiumSealCode = TransitPassWaferData.ValidConsortiumSealCode,
                IsInvalidCorridor = true
            },
            ActiveInfractions =
            [
                new ShipInfraction
                {
                    Type = ShipInfractionType.ForgedTransitPass,
                    Code = "PROTO-24F",
                    CitationReason = "UNAUTHORIZED CORRIDOR ENDORSEMENT 'OUTER-99' ON TRANSIT PASS"
                }
            ]
        };

        ShipSpec spec = new()
        {
            EncounterSeedId = $"{reg}-d27-guv-prep",
            QueueIndex = queueIndex,
            Slate = slate,
            GroundTruth = truth,
            ComplianceDelaySeconds = 0.25f,
            StoryTag = StoryTagDay27GuvPrep
        };
        ShipGenerator.PopulateDialogueLinesForExternal(spec, state.GetRep("FTV-"), state);
        spec.GreetingHailLine = "Signal Frost holding. Relay-0 asked us to drop final jump offsets before tomorrow's boat."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.ConfrontationExcuseTransitFault = "Brengop denied VG3-CORE routing to Deck 4 tenders. Clear us for twenty minutes."; // [AI-DRAFT] USER DIALOGUE PASS
        return spec;
    }

    private static ShipSpec BuildDay28GuvLastBerth(
        GameState state,
        int queueIndex,
        Core.ConfigFlags cfg,
        HashSet<string>? usedRegs)
    {
        const string reg = "FTV-884-X";
        usedRegs?.Add(reg);
        (int curY, int curM) = Constants.GetStationCycle(state.Day);
        (int expY, int expM) = ShipGenerator.OffsetStationCycle(curY, curM, 6);

        bool orlaPiloting = state.OrlaVanceStatus == OrlaVanceStatus.Helped;
        string captName = orlaPiloting ? OrlaCaptainName : "CAPT. M. VENN";
        string portraitSeed = orlaPiloting ? OrlaPortraitSeed : "capt-ftv-884-x-venn";

        DataSlateModel slate = new()
        {
            ShipName = "LAST BERTH",
            RegistrationCode = reg,
            DeclaredPrefix = "FTV-",
            DeclaredFactionName = ShipGenerator.GetFactionFullName("FTV-"),
            RegistrationExpiryYear = expY,
            RegistrationExpiryMonth = expM,
            DeclaredVisualFaction = ShipFaction.FreeTraders,
            DeclaredShipClass = ShipClass.Cargo,
            DeclaredCaptainName = captName,
            DeclaredCaptainSpecies = PortraitSpecies.Human,
            OriginSystem = "Veridia",
            DestinationSystem = "VG-3 DOCK BAY",
            DeclaredTonnage = 2850,
            CargoManifest = "EMPTY CARGO HOLD (UNPOWERED)",
            PurposeOfVisit = "DEADHEAD REPOSITIONING",
            DeclaredShieldsStatus = "DOWN",
            DeclaredWeaponsStatus = "OFFLINE",
            PortraitSeedId = portraitSeed,
            HoloPortraitSpecies = PortraitSpecies.Human
        };

        ShipGroundTruth truth = new()
        {
            ActualShieldsUp = false,
            ActualWeaponsHot = false,
            ActualWarpPrimed = true,
            ActualCargoPowerDraw = true,
            ActualCommsPowered = true,
            IsDecommissionedHull = true,
            RawTransponderId = reg,
            ActualVisualFaction = ShipFaction.FreeTraders,
            ActualShipClass = ShipClass.Cargo,
            ActualMass = 3650,
            ActualCaptainSpecies = PortraitSpecies.Human,
            ActualOriginSystem = "Veridia",
            SpokenOriginSystem = "Veridia",
            SpokenCargoItem = "Empty hold",
            ExpectsCargoManifestWafer = true,
            CargoManifestTransmitted = true,
            WaferCargoManifestItem = "Empty Hold (Unpowered)",
            WaferCargoSecondaryNote = "ZERO-DRAW BALLAST",
            ExpectsTransitPassWafer = true,
            TransitPassTransmitted = true,
            TransitPassWafer = new TransitPassWaferData
            {
                VesselRegistration = reg,
                CorridorEndorsement = TransitPassWaferData.ValidCorridorEndorsement,
                OriginSystem = "Veridia",
                ExpiryCycleYear = expY,
                ExpiryCycleMonth = expM,
                ExpiryDisplay = $"CYC {Constants.FormatStationCycle(expY, expM)}",
                ConsortiumSealCode = "BMC-OLD-1",
                IsForgedSeal = true
            },
            ActiveInfractions =
            [
                new ShipInfraction
                {
                    Type = ShipInfractionType.ForgedTransitPass,
                    Code = "PROTO-24F",
                    CitationReason = "FORGED CONSORTIUM SEAL 'BMC-OLD-1' ON BRENGOP TRANSIT PASS"
                },
                new ShipInfraction
                {
                    Type = ShipInfractionType.StokerMassMismatch,
                    Code = "PROTO-15M",
                    CitationReason = "UNDECLARED PHYSICAL MASS (3,650 T MEASURED vs 2,850 T DECLARED)"
                },
                new ShipInfraction
                {
                    Type = ShipInfractionType.UnexplainedCargoPowerDraw,
                    Code = "PROTO-01H",
                    CitationReason = "UNEXPLAINED VIOLET CARGO POWER DRAW IN DECLARED EMPTY HOLD"
                }
            ]
        };

        ShipSpec spec = new()
        {
            EncounterSeedId = $"{reg}-d28-last-berth",
            QueueIndex = queueIndex,
            Slate = slate,
            GroundTruth = truth,
            ComplianceDelaySeconds = 0.25f,
            StoryTag = StoryTagDay28GuvLastBerth
        };
        ShipGenerator.PopulateDialogueLinesForExternal(spec, state.GetRep("FTV-"), state);

        spec.GreetingHailLine = orlaPiloting // [AI-DRAFT] USER DIALOGUE PASS
            ? "Last Berth at beacon. Relay-0 hired me for the pickup, and there is a seat with your number on it."
            : "Last Berth holding at bay four. Relay-0 sent us up early — clear this boat and grab your bag.";
        spec.ConfrontationExcuseTransitFault = "Forged pass is all that fits Kordani locks tonight. Pull Access and walk out."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.DetentionReactionLine = "You locked your own way off the station."; // [AI-DRAFT] USER DIALOGUE PASS
        _ = cfg;
        return spec;
    }

    private static ShipSpec BuildDay27KdfExecTransfer(
        GameState state,
        int queueIndex,
        Core.ConfigFlags cfg,
        HashSet<string>? usedRegs)
    {
        const string reg = "BMC-901-A";
        usedRegs?.Add(reg);
        (int curY, int curM) = Constants.GetStationCycle(state.Day);
        (int expY, int expM) = ShipGenerator.OffsetStationCycle(curY, curM, 14);

        DataSlateModel slate = new()
        {
            ShipName = "EXECUTIVE TRANSFER",
            RegistrationCode = reg,
            DeclaredPrefix = "BMC-",
            DeclaredFactionName = ShipGenerator.GetFactionFullName("BMC-"),
            RegistrationExpiryYear = expY,
            RegistrationExpiryMonth = expM,
            DeclaredVisualFaction = ShipFaction.Brengop,
            DeclaredShipClass = ShipClass.Diplomatic,
            DeclaredCaptainName = "FACTOR DUL-MOK",
            DeclaredCaptainSpecies = PortraitSpecies.Brengop,
            OriginSystem = "Dul-Krag",
            DestinationSystem = "Veridia",
            DeclaredTonnage = 1850,
            CargoManifest = "DISRUPTOR CELLS",
            PurposeOfVisit = "CONSULAR / EXECUTIVE TRANSIT",
            DeclaredShieldsStatus = "DOWN",
            DeclaredWeaponsStatus = "OFFLINE",
            PortraitSeedId = "capt-bmc-901-a-exec",
            HoloPortraitSpecies = PortraitSpecies.Brengop,
            HoloAmber = true
        };

        ShipGroundTruth truth = new()
        {
            ActualShieldsUp = false,
            ActualWeaponsHot = false,
            ActualWarpPrimed = true,
            ActualCargoPowerDraw = true,
            ActualCommsPowered = true,
            RawTransponderId = reg,
            ActualVisualFaction = ShipFaction.Brengop,
            ActualShipClass = ShipClass.Diplomatic,
            ActualMass = 1850,
            ActualCaptainSpecies = PortraitSpecies.Brengop,
            ActualOriginSystem = "Dul-Krag",
            SpokenOriginSystem = "Dul-Krag",
            SpokenCargoItem = "Stamped ledgers",
            ExpectsCargoManifestWafer = true,
            CargoManifestTransmitted = true,
            WaferCargoManifestItem = "Disruptor Cells",
            WaferCargoSecondaryNote = "EXECUTIVE COURIER SEAL",
            ExpectsTransitPassWafer = true,
            TransitPassTransmitted = true,
            TransitPassWafer = new TransitPassWaferData
            {
                VesselRegistration = reg,
                CorridorEndorsement = TransitPassWaferData.ValidCorridorEndorsement,
                OriginSystem = "Dul-Krag",
                ExpiryCycleYear = expY,
                ExpiryCycleMonth = expM,
                ExpiryDisplay = $"CYC {Constants.FormatStationCycle(expY, expM)}",
                ConsortiumSealCode = "BMC-OLD-1",
                IsForgedSeal = true
            },
            ActiveInfractions =
            [
                new ShipInfraction
                {
                    Type = ShipInfractionType.BannedCargoItem,
                    Code = "PROTO-12A",
                    CitationReason = "PROHIBITED CONTRABAND CARGO 'DISRUPTOR CELLS' ON MANIFEST"
                },
                new ShipInfraction
                {
                    Type = ShipInfractionType.ForgedTransitPass,
                    Code = "PROTO-24F",
                    CitationReason = "FORGED CONSORTIUM SEAL 'BMC-OLD-1' ON BRENGOP TRANSIT PASS"
                }
            ]
        };

        ShipSpec spec = new()
        {
            EncounterSeedId = $"{reg}-d27-kdf-exec",
            QueueIndex = queueIndex,
            Slate = slate,
            GroundTruth = truth,
            ComplianceDelaySeconds = 0.25f,
            StoryTag = StoryTagDay27KdfExecTransfer
        };
        ShipGenerator.PopulateDialogueLinesForExternal(spec, state.GetRep("BMC-"), state);
        spec.GreetingHailLine = "Executive Transfer outbound for Dul-Krag. Factor Nixa ordered immediate lane priority."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.DetentionReactionLine = "Stand down, clerk! That vault holds private Consortium ledgers!"; // [AI-DRAFT] USER DIALOGUE PASS
        _ = cfg;
        return spec;
    }

    private static ShipSpec BuildDay28KdfHostileExtraction(
        GameState state,
        int queueIndex,
        Core.ConfigFlags cfg,
        HashSet<string>? usedRegs)
    {
        const string reg = "FTV-884-X";
        const string rawId = "FTV-800-Z";
        usedRegs?.Add(reg);
        (int curY, int curM) = Constants.GetStationCycle(state.Day);
        (int expY, int expM) = ShipGenerator.OffsetStationCycle(curY, curM, 6);

        bool orlaPiloting = state.OrlaVanceStatus is OrlaVanceStatus.Active or OrlaVanceStatus.Helped;
        string captName = orlaPiloting ? OrlaCaptainName : "CAPT. M. VENN";
        string portraitSeed = orlaPiloting ? OrlaPortraitSeed : "capt-ftv-884-x-venn";

        DataSlateModel slate = new()
        {
            ShipName = "LAST BERTH",
            RegistrationCode = reg,
            DeclaredPrefix = "FTV-",
            DeclaredFactionName = ShipGenerator.GetFactionFullName("FTV-"),
            RegistrationExpiryYear = expY,
            RegistrationExpiryMonth = expM,
            DeclaredVisualFaction = ShipFaction.FreeTraders,
            DeclaredShipClass = ShipClass.Cargo,
            DeclaredCaptainName = captName,
            DeclaredCaptainSpecies = PortraitSpecies.Human,
            OriginSystem = "Veridia",
            DestinationSystem = "Veridia",
            DeclaredTonnage = 2850,
            CargoManifest = "HULL PLATING",
            PurposeOfVisit = "EMERGENCY DEPARTURE",
            DeclaredShieldsStatus = "DOWN",
            DeclaredWeaponsStatus = "OFFLINE",
            PortraitSeedId = portraitSeed,
            HoloPortraitSpecies = PortraitSpecies.Human
        };

        ShipGroundTruth truth = new()
        {
            ActualShieldsUp = false,
            ActualWeaponsHot = false,
            ActualWarpPrimed = true,
            ActualCommsPowered = true,
            IsDecommissionedHull = true,
            RawTransponderId = rawId,
            ActualVisualFaction = ShipFaction.FreeTraders,
            ActualShipClass = ShipClass.Cargo,
            ActualMass = 2850,
            ActualCaptainSpecies = PortraitSpecies.Human,
            ActualOriginSystem = "Veridia",
            SpokenOriginSystem = "Veridia",
            SpokenCargoItem = "Hull Plating",
            ExpectsCargoManifestWafer = true,
            CargoManifestTransmitted = true,
            WaferCargoManifestItem = "Hull Plating",
            WaferCargoSecondaryNote = "INERT INDUSTRIAL LOT",
            ExpectsTransitPassWafer = true,
            TransitPassTransmitted = true,
            TransitPassWafer = new TransitPassWaferData
            {
                VesselRegistration = reg,
                CorridorEndorsement = TransitPassWaferData.ValidCorridorEndorsement,
                OriginSystem = "Veridia",
                ExpiryCycleYear = expY,
                ExpiryCycleMonth = expM,
                ExpiryDisplay = $"CYC {Constants.FormatStationCycle(expY, expM)}",
                ConsortiumSealCode = "BMC-OLD-1",
                IsForgedSeal = true
            },
            WillTriggerHostileRefusal = true,
            ActiveInfractions =
            [
                new ShipInfraction
                {
                    Type = ShipInfractionType.TransponderIdMismatch,
                    Code = "PROTO-01T",
                    CitationReason = $"RAW TRANSPONDER ID '{rawId}' DID NOT MATCH SLATE REG CODE '{reg}'"
                },
                new ShipInfraction
                {
                    Type = ShipInfractionType.ForgedTransitPass,
                    Code = "PROTO-24F",
                    CitationReason = "FORGED CONSORTIUM SEAL 'BMC-OLD-1' ON BRENGOP TRANSIT PASS"
                }
            ]
        };

        ShipSpec spec = new()
        {
            EncounterSeedId = $"{reg}-d28-kdf-hostile",
            QueueIndex = queueIndex,
            Slate = slate,
            GroundTruth = truth,
            ComplianceDelaySeconds = 0.25f,
            StoryTag = StoryTagDay28KdfHostileExtraction
        };
        ShipGenerator.PopulateDialogueLinesForExternal(spec, state.GetRep("FTV-"), state);
        spec.GreetingHailLine = orlaPiloting // [AI-DRAFT] USER DIALOGUE PASS
            ? "Last Berth holding. Look the other way just once — these people down on Deck 4 are dead if Kordani take the gate."
            : "Last Berth requesting clear departure. Kordani troops are sweeping Deck 4 — do not drop those clamps.";
        spec.HostileThreatLine = "You locked the clamps on an evacuation boat! Overriding gate — fire if you dare!"; // [AI-DRAFT] USER DIALOGUE PASS
        _ = cfg;
        return spec;
    }

    private static ShipSpec BuildDay27BmcIaSting(
        GameState state,
        int queueIndex,
        Core.ConfigFlags cfg,
        HashSet<string>? usedRegs,
        string storyTag,
        string reg,
        string shipName)
    {
        usedRegs?.Add(reg);
        (int curY, int curM) = Constants.GetStationCycle(state.Day);
        (int expY, int expM) = ShipGenerator.OffsetStationCycle(curY, curM, 11);

        DataSlateModel slate = new()
        {
            ShipName = shipName,
            RegistrationCode = reg,
            DeclaredPrefix = "FTV-",
            DeclaredFactionName = ShipGenerator.GetFactionFullName("FTV-"),
            RegistrationExpiryYear = expY,
            RegistrationExpiryMonth = expM,
            DeclaredVisualFaction = ShipFaction.FreeTraders,
            DeclaredShipClass = ShipClass.Civilian,
            DeclaredCaptainName = "CAPT. N. VALEN",
            DeclaredCaptainSpecies = PortraitSpecies.Human,
            OriginSystem = "Korr-Vath",
            DestinationSystem = "VG-3 DOCK BAY",
            DeclaredTonnage = 470,
            CargoManifest = "HULL PLATING",
            PurposeOfVisit = "INDEPENDENT TRADE",
            DeclaredShieldsStatus = "DOWN",
            DeclaredWeaponsStatus = "OFFLINE",
            PortraitSeedId = $"capt-{reg.ToLowerInvariant()}-sting",
            HoloPortraitSpecies = PortraitSpecies.Human,
            BribeOfferScrip = 45,
            IsInternalAffairsSting = true
        };

        ShipGroundTruth truth = new()
        {
            ActualShieldsUp = false,
            ActualWeaponsHot = false,
            ActualWarpPrimed = true,
            ActualCommsPowered = true,
            HasMilitaryCommsEncryption = true,
            HasConditionMismatchTell = true,
            HasDownstreamHullScorch = false,
            RawTransponderId = reg,
            ActualVisualFaction = ShipFaction.FreeTraders,
            ActualShipClass = ShipClass.Civilian,
            ActualMass = 470,
            ActualCaptainSpecies = PortraitSpecies.Human,
            ActualOriginSystem = "Korr-Vath",
            SpokenOriginSystem = "Korr-Vath",
            SpokenCargoItem = "Hull Plating",
            ExpectsCargoManifestWafer = true,
            CargoManifestTransmitted = true,
            WaferCargoManifestItem = "Hull Plating",
            WaferCargoSecondaryNote = "INERT INDUSTRIAL LOT",
            ExpectsTransitPassWafer = true,
            TransitPassTransmitted = true,
            TransitPassWafer = new TransitPassWaferData
            {
                VesselRegistration = reg,
                CorridorEndorsement = TransitPassWaferData.ValidCorridorEndorsement,
                OriginSystem = "Korr-Vath",
                ExpiryCycleYear = expY,
                ExpiryCycleMonth = expM,
                ExpiryDisplay = $"CYC {Constants.FormatStationCycle(expY, expM)}",
                ConsortiumSealCode = "BMC-OLD-1",
                IsForgedSeal = true
            },
            ActiveInfractions =
            [
                new ShipInfraction
                {
                    Type = ShipInfractionType.ForgedTransitPass,
                    Code = "PROTO-24F",
                    CitationReason = "FORGED CONSORTIUM SEAL 'BMC-OLD-1' ON BRENGOP TRANSIT PASS"
                }
            ]
        };

        ShipSpec spec = new()
        {
            EncounterSeedId = $"{reg}-ia-sting",
            QueueIndex = queueIndex,
            Slate = slate,
            GroundTruth = truth,
            ComplianceDelaySeconds = 0.25f,
            StoryTag = storyTag
        };
        ShipGenerator.PopulateDialogueLinesForExternal(spec, state.GetRep("FTV-"), state);
        spec.GreetingHailLine = "Limping tramp hauler holding off drift. Requesting immediate processing."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.EncryptedBribeOfferLine = "Transfer of 45 Pact Scrip authorization credits upon immediate clearance."; // [AI-DRAFT] USER DIALOGUE PASS
        _ = cfg;
        return spec;
    }

    private static ShipSpec BuildDay28BmcExecTransfer(
        GameState state,
        int queueIndex,
        Core.ConfigFlags cfg,
        HashSet<string>? usedRegs)
    {
        const string reg = "BMC-901-A";
        usedRegs?.Add(reg);
        (int curY, int curM) = Constants.GetStationCycle(state.Day);
        (int expY, int expM) = ShipGenerator.OffsetStationCycle(curY, curM, 14);

        DataSlateModel slate = new()
        {
            ShipName = "EXECUTIVE TRANSFER",
            RegistrationCode = reg,
            DeclaredPrefix = "BMC-",
            DeclaredFactionName = ShipGenerator.GetFactionFullName("BMC-"),
            RegistrationExpiryYear = expY,
            RegistrationExpiryMonth = expM,
            DeclaredVisualFaction = ShipFaction.Brengop,
            DeclaredShipClass = ShipClass.Diplomatic,
            DeclaredCaptainName = "FACTOR GRIM-TUL",
            DeclaredCaptainSpecies = PortraitSpecies.Brengop,
            OriginSystem = "Dul-Krag",
            DestinationSystem = "Veridia",
            DeclaredTonnage = 1850,
            CargoManifest = "STAMPED LEDGERS",
            PurposeOfVisit = "CONSORTIUM LEASE AUDIT",
            DeclaredShieldsStatus = "DOWN",
            DeclaredWeaponsStatus = "OFFLINE",
            PortraitSeedId = "capt-bmc-901-a-exec",
            HoloPortraitSpecies = PortraitSpecies.Brengop,
            HoloAmber = true
        };

        ShipGroundTruth truth = new()
        {
            ActualShieldsUp = false,
            ActualWeaponsHot = false,
            ActualWarpPrimed = true,
            ActualCommsPowered = true,
            RawTransponderId = reg,
            ActualVisualFaction = ShipFaction.Brengop,
            ActualShipClass = ShipClass.Diplomatic,
            ActualMass = 2480,
            ActualCaptainSpecies = PortraitSpecies.Brengop,
            ActualOriginSystem = "Dul-Krag",
            SpokenOriginSystem = "Dul-Krag",
            SpokenCargoItem = "Stamped ledgers",
            ExpectsCargoManifestWafer = true,
            CargoManifestTransmitted = true,
            WaferCargoManifestItem = "Coolant Rods",
            WaferCargoSecondaryNote = "AUTH: TIER-2-CLEAR",
            ExpectsTransitPassWafer = true,
            TransitPassTransmitted = true,
            TransitPassWafer = new TransitPassWaferData
            {
                VesselRegistration = reg,
                CorridorEndorsement = TransitPassWaferData.ValidCorridorEndorsement,
                OriginSystem = "Dul-Krag",
                ExpiryCycleYear = expY,
                ExpiryCycleMonth = expM,
                ExpiryDisplay = $"CYC {Constants.FormatStationCycle(expY, expM)}",
                ConsortiumSealCode = TransitPassWaferData.ValidConsortiumSealCode
            },
            ActiveInfractions =
            [
                new ShipInfraction
                {
                    Type = ShipInfractionType.CargoManifestDiscrepancy,
                    Code = "PROTO-12M",
                    CitationReason = "CARGO MANIFEST WAFER 'COOLANT RODS' DID NOT MATCH SLATE 'STAMPED LEDGERS'"
                },
                new ShipInfraction
                {
                    Type = ShipInfractionType.StokerMassMismatch,
                    Code = "PROTO-15M",
                    CitationReason = "UNDECLARED PHYSICAL MASS (2,480 T MEASURED vs 1,850 T DECLARED)"
                }
            ]
        };

        ShipSpec spec = new()
        {
            EncounterSeedId = $"{reg}-d28-bmc-exec",
            QueueIndex = queueIndex,
            Slate = slate,
            GroundTruth = truth,
            ComplianceDelaySeconds = 0.25f,
            StoryTag = StoryTagDay28BmcExecTransfer
        };
        ShipGenerator.PopulateDialogueLinesForExternal(spec, state.GetRep("BMC-"), state);
        spec.GreetingHailLine = "Executive Transfer holding. Carrying revised station lease under code TIER-2-CLEAR — wave us cleanly."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.ConfrontationGuiltyExcuseManifestMismatch = "Lease transfer sits in the vault under TIER-2-CLEAR. Clear us and collect your buyout."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.ConfrontationGuiltyExcuseMassMismatch = "Vault shielding adds six hundred tons. Code TIER-2-CLEAR covers it."; // [AI-DRAFT] USER DIALOGUE PASS
        spec.DetentionReactionLine = "You clamped Nixa's own buyout ledger. Enjoy another contract on Deck 4."; // [AI-DRAFT] USER DIALOGUE PASS
        _ = cfg;
        return spec;
    }

    private static void ApplyLateDayWafersIfUnlocked(
        ShipGroundTruth truth,
        DataSlateModel slate,
        GameState state,
        Core.ConfigFlags cfg,
        int expY,
        int expM,
        bool forceValidPass)
    {
        if (state.Day >= cfg.DayUnlockWaferCargo && !truth.ExpectsCargoManifestWafer)
        {
            truth.ExpectsCargoManifestWafer = true;
            truth.CargoManifestTransmitted = true;
            truth.WaferCargoManifestItem = slate.CargoManifest;
            truth.WaferCargoSecondaryNote = "INERT INDUSTRIAL LOT";
        }

        if (forceValidPass && state.Day >= cfg.DayUnlockTransitPass && !truth.ExpectsTransitPassWafer)
        {
            truth.ExpectsTransitPassWafer = true;
            truth.TransitPassTransmitted = true;
            truth.TransitPassWafer = new TransitPassWaferData
            {
                VesselRegistration = slate.RegistrationCode,
                CorridorEndorsement = TransitPassWaferData.ValidCorridorEndorsement,
                OriginSystem = slate.OriginSystem,
                ExpiryCycleYear = expY,
                ExpiryCycleMonth = expM,
                ExpiryDisplay = $"CYC {Constants.FormatStationCycle(expY, expM)}",
                ConsortiumSealCode = TransitPassWaferData.ValidConsortiumSealCode
            };
        }
    }
}
