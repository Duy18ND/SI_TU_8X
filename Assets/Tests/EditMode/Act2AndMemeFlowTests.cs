using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>
    /// M3.3 (T21–T24) + Dynamic Situational Meme Skits:
    /// Validates all new CSV rows (0 errors, <=90 char lines, 1 meme/scene), all 5 surprise meme skits,
    /// Room 405 deposit trap + 3 mandatory + 2 optional flaws + 280k/300k negotiation,
    /// Room 404 8-trash cleanup (incl. 3-try cockroach) + 3 relics + 3 usables,
    /// and First Night (thermos, noodle, Mom's 50k jar, bed blocking without fan/letter, NIGHT + END_DEMO_OR_CONTINUE).
    /// </summary>
    public sealed class Act2AndMemeFlowTests
    {
        private static NarrativeDatabase LoadRealDb()
        {
            string dir = Path.Combine(Application.streamingAssetsPath, "Narrative");
            return NarrativeDatabase.LoadFromDirectory(dir);
        }

        [Test]
        public void All_Meme_Skits_Validate_Cleanly_And_Grant_Album_And_Spirit_Without_Touching_Money()
        {
            NarrativeDatabase db = LoadRealDb();
            NarrativeValidationReport report = NarrativeValidator.Validate(db);
            Assert.IsTrue(report.IsValid, report.ToString());

            // Ensure none of our new D_MEME_* scenes produced any length or duplicate meme_tag warning
            foreach (string w in report.Warnings)
            {
                Assert.IsFalse(w.Contains("D_MEME_"), $"Unexpected warning on meme skit: {w}");
            }

            var state = new GameState(db);
            var triggers = new TriggerTable(db, state);
            var runner = new DialogueRunner(db, state);

            state.SetInt(GameState.Day, 1);
            state.SetInt(GameState.Money, 448000);
            state.SetFlag("insp_done", true);
            state.SetInt("clean_count", 4);
            state.CompleteQuest("Q02_C_CLEAN_404");

            string[] skitTriggers =
            {
                "TRG_MEME_GIANGHO",
                "TRG_MEME_REVIEWER",
                "TRG_MEME_LIVESTREAM",
                "TRG_MEME_DACAP",
                "TRG_MEME_WIBU"
            };

            string[] expectedMemes =
            {
                "MEME_HUAN_DAO_LY",
                "MEME_CHIEN_THAN_REVIEW",
                "MEME_IDOL_MUA_QUAT",
                "MEME_CHU_TICH_LUA_GA",
                "MEME_PHAP_SU_WIBU"
            };

            for (int i = 0; i < skitTriggers.Length; i++)
            {
                if (skitTriggers[i] == "TRG_MEME_WIBU")
                {
                    // F1: Anh 402 belongs to Thursday evening, never to the first night
                    Assert.IsFalse(triggers.CanTrigger(skitTriggers[i], TriggerInput.EnterZone));
                    state.SetInt(GameState.Day, 4);
                    state.SetInt(GameState.Clock, 18 * 60 + 44);
                    Assert.IsFalse(triggers.CanTrigger(skitTriggers[i], TriggerInput.EnterZone));
                    state.SetInt(GameState.Clock, 18 * 60 + 45);
                }

                int beforeSpirit = state.GetInt(GameState.Spirit);
                Assert.IsTrue(triggers.TryExecute(skitTriggers[i], TriggerInput.EnterZone, runner, out _), skitTriggers[i]);
                while (runner.IsRunning)
                {
                    if (runner.CurrentKind == DialogueStepKind.Choices) runner.Choose(0);
                    else runner.Advance();
                }

                CollectionAssert.Contains(state.Album, expectedMemes[i]);
                Assert.GreaterOrEqual(state.GetInt(GameState.Spirit), beforeSpirit);
                // Once=1 prevents re-firing
                Assert.IsFalse(triggers.CanTrigger(skitTriggers[i], TriggerInput.EnterZone));
            }

            // Money curve untouched
            Assert.AreEqual(448000, state.GetInt(GameState.Money));

            // Anti-goal: Once Mom's 50k jar is opened (found_mom_money), no meme trigger can ever fire
            triggers.Reset();
            state.SetInt(GameState.Day, 1);
            state.SetFlag("found_mom_money", true);
            foreach (string trg in skitTriggers)
            {
                Assert.IsFalse(triggers.CanTrigger(trg, TriggerInput.EnterZone), $"Must block {trg} after found_mom_money");
            }
        }

        [Test]
        public void T21_T22_Room405_DepositTrap_FiveFlaws_And_Bargain_280k_Vs_300k()
        {
            NarrativeDatabase db = LoadRealDb();

            // Branch A: Careful player (no deposit trap, has got_baba_tip & !late_after_17h -> pays 280.000đ)
            {
                var state = new GameState(db);
                using var questLog = new QuestLog(db, state);
                var triggers = new TriggerTable(db, state);
                var runner = new DialogueRunner(db, state);

                state.SetInt(GameState.Money, 448000);
                state.SetFlag("reached_xomtro", true);
                state.SetFlag("got_baba_tip", true);
                state.StartQuest("Q02_A_INSPECT_ROOM");

                // Decline 50k deposit trap in D02_BASAU_GREET (Choice 1)
                runner.StartScene("D02_BASAU_GREET");
                while (runner.IsRunning)
                {
                    if (runner.CurrentKind == DialogueStepKind.Choices) runner.Choose(1);
                    else runner.Advance();
                }
                Assert.IsFalse(state.GetFlag("took_deposit_trap"));
                Assert.AreEqual(448000, state.GetInt(GameState.Money));

                // T22: 2 optional flaws grant +3 spirit once each and cannot re-trigger
                int s0 = state.GetInt(GameState.Spirit);
                Assert.IsTrue(triggers.TryExecute("TRG_405_FAN", TriggerInput.InspectF, runner, out _));
                while (runner.IsRunning) runner.Advance();
                Assert.IsFalse(triggers.CanTrigger("TRG_405_FAN", TriggerInput.InspectF));

                Assert.IsTrue(triggers.TryExecute("TRG_405_ROOF", TriggerInput.InspectF, runner, out _));
                while (runner.IsRunning) runner.Advance();
                Assert.IsFalse(triggers.CanTrigger("TRG_405_ROOF", TriggerInput.InspectF));
                Assert.Greater(state.GetInt(GameState.Spirit), s0);

                // T21: 3 mandatory flaws -> 3rd one auto-chains into D02_INSPECT_DONE -> D02_NEGOTIATE
                Assert.IsTrue(triggers.TryExecute("TRG_405_WINDOW", TriggerInput.InspectF, runner, out _));
                while (runner.IsRunning) runner.Advance();
                Assert.IsTrue(triggers.TryExecute("TRG_405_PAINTING", TriggerInput.InspectF, runner, out _));
                while (runner.IsRunning) runner.Advance();

                Assert.IsTrue(triggers.TryExecute("TRG_405_METER", TriggerInput.InspectF, runner, out _));
                while (runner.IsRunning)
                {
                    if (runner.CurrentKind == DialogueStepKind.Choices)
                    {
                        // Both 300k and 280k bargain choices available; pick Choice 1 (280k tip!)
                        Assert.AreEqual(2, runner.CurrentChoices.Count);
                        runner.Choose(1);
                    }
                    else
                    {
                        runner.Advance();
                    }
                }

                Assert.IsTrue(state.GetFlag("insp_done"));
                Assert.IsTrue(state.GetFlag("used_baba_tip"));
                Assert.IsTrue(state.GetFlag("rented_404"));
                Assert.IsTrue(state.HasItem("item_key_404"));
                Assert.AreEqual(448000 - 280000, state.GetInt(GameState.Money));
                Assert.AreEqual(QuestStatus.Active, state.GetQuestStatus("Q02_C_CLEAN_404"));
            }

            // Branch B: Deposit trap (-50k -> MEME_CAI_NIT) + late_after_17h (hides 280k tip -> pays 300k)
            {
                var state = new GameState(db);
                var runner = new DialogueRunner(db, state);
                state.SetInt(GameState.Money, 448000);
                state.SetFlag("reached_xomtro", true);
                state.SetFlag("got_baba_tip", true);
                state.SetFlag("late_after_17h", true);

                runner.StartScene("D02_BASAU_GREET");
                while (runner.IsRunning)
                {
                    if (runner.CurrentKind == DialogueStepKind.Choices) runner.Choose(0); // 50k trap!
                    else runner.Advance();
                }
                Assert.IsTrue(state.GetFlag("took_deposit_trap"));
                Assert.AreEqual(398000, state.GetInt(GameState.Money));

                runner.StartScene("D02_NEGOTIATE");
                while (runner.IsRunning)
                {
                    if (runner.CurrentKind == DialogueStepKind.Choices)
                    {
                        // 280k tip hidden because late_after_17h == true!
                        Assert.AreEqual(1, runner.CurrentChoices.Count);
                        runner.Choose(0);
                    }
                    else
                    {
                        runner.Advance();
                    }
                }
                CollectionAssert.Contains(state.Album, "MEME_CAI_NIT");
                Assert.AreEqual(98000, state.GetInt(GameState.Money));
                Assert.IsTrue(state.GetFlag("rented_404"));
            }
        }

        [Test]
        public void T23_T24_Room404_Clean8_Relics_Usables_BedBlocking_And_FirstNight_DemoEnd()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            using var questLog = new QuestLog(db, state);
            var triggers = new TriggerTable(db, state);
            var runner = new DialogueRunner(db, state);
            using var router = new NarrativeEventRouter(runner, state);

            bool demoEndedFired = false;
            router.OnDemoEnded += () => demoEndedFired = true;

            state.SetInt(GameState.Money, 168000);
            state.AddItem("item_noodle_pack");
            state.AddItem("item_muoi_vung_jar");
            state.SetFlag("rented_404", true);
            state.StartQuest("Q02_C_CLEAN_404");

            // 1. Clean 7 one-shot trash items -> clean_count == 7
            string[] trashTriggers =
            {
                "TRG_CLEAN_NOODLE", "TRG_CLEAN_SOCKS", "TRG_CLEAN_OUTLINE",
                "TRG_CLEAN_WEB", "TRG_CLEAN_BOTTLE", "TRG_CLEAN_CANDY", "TRG_CLEAN_BOWL"
            };
            foreach (string t in trashTriggers)
            {
                Assert.IsTrue(triggers.TryExecute(t, TriggerInput.InteractE, runner, out _));
                while (runner.IsRunning) runner.Advance();
            }
            Assert.AreEqual(7, state.GetInt("clean_count"));

            // 2. Cockroach requires 3 tries; 3rd try hits clean_count == 8 -> chains D02_CLEAN_DONE (clock=21:00, Q02_D_FIRST_NIGHT)
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                Assert.IsTrue(triggers.TryExecute("TRG_CLEAN_ROACH", TriggerInput.InteractE, runner, out _));
                while (runner.IsRunning) runner.Advance();
            }
            Assert.AreEqual(3, state.GetInt("roach_tries"));
            Assert.AreEqual(8, state.GetInt("clean_count"));
            Assert.IsFalse(triggers.CanTrigger("TRG_CLEAN_ROACH", TriggerInput.InteractE));
            Assert.AreEqual(QuestStatus.Done, state.GetQuestStatus("Q02_C_CLEAN_404"));
            Assert.AreEqual(QuestStatus.Active, state.GetQuestStatus("Q02_D_FIRST_NIGHT"));
            Assert.AreEqual(21 * 60, state.GetInt(GameState.Clock));

            // 3. Collect +10k under bed, coil stove, breaker note, and 3-point math test (leaving fan & letter NOT picked up yet!)
            Assert.IsTrue(triggers.TryExecute("TRG_USE_MONEY", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning) runner.Advance();
            Assert.IsTrue(triggers.TryExecute("TRG_USE_STOVE", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning) runner.Advance();
            Assert.IsTrue(triggers.TryExecute("TRG_RELIC_NOTE", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning)
            {
                if (runner.CurrentKind == DialogueStepKind.Choices) runner.Choose(0);
                else runner.Advance();
            }
            Assert.IsTrue(triggers.TryExecute("TRG_RELIC_TEST", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning) runner.Advance();

            Assert.AreEqual(178000, state.GetInt(GameState.Money));
            Assert.IsTrue(state.GetFlag("read_breaker_note"));
            Assert.IsTrue(state.GetFlag("found_math_test"));

            // 3b. Roadmap 5.1 case 6: pressing the bed right after cleaning (no noodle/jar yet) must still answer, never stay silent
            Assert.IsTrue(triggers.CanTrigger("TRG_NIGHT_BED", TriggerInput.InteractE));
            Assert.IsTrue(triggers.TryExecute("TRG_NIGHT_BED", TriggerInput.InteractE, runner, out _));
            Assert.AreEqual("D02_NIGHT_BED_005", runner.CurrentLine.LineId);
            while (runner.IsRunning) runner.Advance();
            Assert.IsFalse(demoEndedFired);

            // 4. First Night: get hot water -> cook noodle -> open Mom's jar (+50.000đ!)
            Assert.IsTrue(triggers.TryExecute("TRG_THERMOS", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning) runner.Advance();
            Assert.IsTrue(triggers.TryExecute("TRG_NIGHT_NOODLE", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning) runner.Advance();
            Assert.IsTrue(triggers.TryExecute("TRG_NIGHT_JAR", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning) runner.Advance();

            Assert.AreEqual(228000, state.GetInt(GameState.Money));
            Assert.AreEqual(1, state.GetInt("noodle_count"));
            Assert.IsTrue(state.GetFlag("found_mom_money"));

            // 5. Bed blocks when missing item_fan (D02_NIGHT_BED_005)
            Assert.IsTrue(triggers.TryExecute("TRG_NIGHT_BED", TriggerInput.InteractE, runner, out _));
            Assert.AreEqual("D02_NIGHT_BED_005", runner.CurrentLine.LineId);
            while (runner.IsRunning) runner.Advance();
            Assert.IsFalse(demoEndedFired);

            // 6. Pick up fan, still missing read_letter -> Bed blocks with D02_NIGHT_BED_006
            Assert.IsTrue(triggers.TryExecute("TRG_USE_FAN", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning) runner.Advance();
            Assert.IsTrue(triggers.TryExecute("TRG_NIGHT_BED", TriggerInput.InteractE, runner, out _));
            Assert.AreEqual("D02_NIGHT_BED_006", runner.CurrentLine.LineId);
            while (runner.IsRunning) runner.Advance();
            Assert.IsFalse(demoEndedFired);

            // 7. Read & keep Tí's unfinished letter -> Now Bed succeeds, applies NIGHT (-10 hunger, +15 spirit) and fires OnDemoEnded!
            Assert.IsTrue(triggers.TryExecute("TRG_RELIC_LETTER", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning)
            {
                if (runner.CurrentKind == DialogueStepKind.Choices) runner.Choose(0); // Keep letter
                else runner.Advance();
            }
            Assert.IsTrue(state.GetFlag("read_letter"));
            Assert.IsTrue(state.GetFlag("kept_letter"));

            int hungerBeforeSleep = state.GetInt(GameState.Hunger);
            int spiritBeforeSleep = state.GetInt(GameState.Spirit);

            Assert.IsTrue(triggers.TryExecute("TRG_NIGHT_BED", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning) runner.Advance();

            Assert.IsTrue(demoEndedFired);
            Assert.AreEqual(QuestStatus.Done, state.GetQuestStatus("Q02_D_FIRST_NIGHT"));
            Assert.AreEqual(Mathf.Max(0, hungerBeforeSleep - 10), state.GetInt(GameState.Hunger));
            Assert.AreEqual(Mathf.Min(100, spiritBeforeSleep + 15), state.GetInt(GameState.Spirit));
        }

        [Test]
        public void Bed_Hints_Name_The_Missing_Item_In_Order_Fan_Letter_Noodle_Jar_Before_Sleeping()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            var triggers = new TriggerTable(db, state);
            var runner = new DialogueRunner(db, state);
            using var router = new NarrativeEventRouter(runner, state);
            bool demoEndedFired = false;
            router.OnDemoEnded += () => demoEndedFired = true;

            // Before renting 404 the bed is not interactable at all
            Assert.IsFalse(triggers.CanTrigger("TRG_NIGHT_BED", TriggerInput.InteractE));

            state.SetFlag("rented_404", true);
            state.SetInt(GameState.Day, 1);

            string[] expectedHint = { "D02_NIGHT_BED_005", "D02_NIGHT_BED_006", "D02_NIGHT_BED_009", "D02_NIGHT_BED_010" };
            for (int step = 0; step < expectedHint.Length; step++)
            {
                Assert.IsTrue(triggers.TryExecute("TRG_NIGHT_BED", TriggerInput.InteractE, runner, out _), $"step {step}");
                Assert.AreEqual(expectedHint[step], runner.CurrentLine.LineId, $"step {step}");
                while (runner.IsRunning) runner.Advance();
                Assert.IsFalse(demoEndedFired, $"step {step} must not end the demo");

                if (step == 0) state.AddItem("item_fan");
                else if (step == 1) state.SetFlag("read_letter", true);
                else if (step == 2) state.SetInt("noodle_count", 1);
            }

            state.SetFlag("found_mom_money", true);
            Assert.IsTrue(triggers.TryExecute("TRG_NIGHT_BED", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning) runner.Advance();
            Assert.IsTrue(demoEndedFired);
            Assert.AreEqual(QuestStatus.Done, state.GetQuestStatus("Q02_D_FIRST_NIGHT"));
        }
    }
}
