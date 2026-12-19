using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>
    /// M4a (T26): Explicit end-to-end verification of all 6 mandatory v0.1 acceptance cases
    /// defined in NARRATIVE_PRODUCTION_ROADMAP.md §5.1.
    /// </summary>
    public sealed class Roadmap51VerificationTests
    {
        private static NarrativeDatabase LoadRealDb()
        {
            string dir = Path.Combine(Application.streamingAssetsPath, "Narrative");
            return NarrativeDatabase.LoadFromDirectory(dir);
        }

        private static GameState CreateAct1State(NarrativeDatabase db)
        {
            var state = new GameState(db);
            state.SetInt(GameState.Money, 450000);
            state.SetInt(GameState.Day, 1);
            state.SetInt(GameState.Clock, 930); // 15:30
            state.AddItem("item_noodle_pack");
            state.AddItem("item_muoi_vung_jar");
            state.AddItem("item_address_note");
            state.CompleteQuest("Q00_OPENING");
            state.StartQuest("Q01_MAIN_FIND_ROOM");
            return state;
        }

        [Test]
        public void Case1_Ask_BaBa_Without_Buying_Gets_Lost_In_Nhon_Drops_Stats_And_Still_Must_Buy()
        {
            NarrativeDatabase db = LoadRealDb();
            GameState state = CreateAct1State(db);
            var triggers = new TriggerTable(db, state);
            var runner = new DialogueRunner(db, state);

            int startHunger = state.GetInt(GameState.Hunger);
            int startSpirit = state.GetInt(GameState.Spirit);
            int startMoney = state.GetInt(GameState.Money);

            Assert.IsTrue(triggers.TryExecute("TRG_BABA", TriggerInput.InteractE, runner, out _));
            bool choseFreeOnce = false;
            int paidChoiceCountAfterReturn = -1;

            while (runner.IsRunning)
            {
                if (runner.CurrentKind == DialogueStepKind.Choices)
                {
                    if (!choseFreeOnce)
                    {
                        choseFreeOnce = true;
                        runner.Choose(0); // Ask without buying
                    }
                    else
                    {
                        paidChoiceCountAfterReturn = runner.CurrentChoices.Count;
                        runner.Choose(0); // Must now buy tea (1.000đ)
                    }
                }
                else
                {
                    runner.Advance();
                }
            }

            Assert.IsTrue(state.GetFlag("got_lost_nhon"), "Must flag getting lost in Nhổn");
            Assert.AreEqual(2, paidChoiceCountAfterReturn, "Free-ask option must disappear on return");
            Assert.Less(state.GetInt(GameState.Hunger), startHunger, "Hunger must drop after Nhổn detour");
            Assert.Less(state.GetInt(GameState.Spirit), startSpirit, "Spirit must drop after Nhổn detour");
            Assert.Less(state.GetInt(GameState.Money), startMoney, "Player must still spend money to get directions");
            Assert.IsTrue(state.GetFlag("heard_tien404"));
        }

        [Test]
        public void Case2_Tea_And_Sunflower_No_Trap_And_Tip_Bargain_Pays_280k_Instead_Of_300k()
        {
            NarrativeDatabase db = LoadRealDb();
            GameState state = CreateAct1State(db);
            using var questLog = new QuestLog(db, state);
            var triggers = new TriggerTable(db, state);
            var runner = new DialogueRunner(db, state);

            // Buy tea + sunflower seeds (2.000đ -> 448.000đ, got_baba_tip = true)
            Assert.IsTrue(triggers.TryExecute("TRG_BABA", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning)
            {
                if (runner.CurrentKind == DialogueStepKind.Choices) runner.Choose(2);
                else runner.Advance();
            }
            Assert.IsTrue(state.GetFlag("got_baba_tip"));
            Assert.AreEqual(448000, state.GetInt(GameState.Money));

            // Tear 300k flyer + enter gate on time -> decline 50k trap -> inspect 3 mandatory flaws -> bargain 280k
            Assert.IsTrue(triggers.TryExecute("TRG_POLE", TriggerInput.InspectF, runner, out _));
            while (runner.IsRunning) runner.Advance();

            Assert.IsTrue(triggers.TryExecute("TRG_GATE", TriggerInput.EnterZone, runner, out _));
            while (runner.IsRunning)
            {
                if (runner.CurrentKind == DialogueStepKind.Choices) runner.Choose(1); // Decline 50k trap
                else runner.Advance();
            }
            Assert.IsFalse(state.GetFlag("late_after_17h"));
            Assert.IsFalse(state.GetFlag("took_deposit_trap"));

            Assert.IsTrue(triggers.TryExecute("TRG_405_WINDOW", TriggerInput.InspectF, runner, out _));
            while (runner.IsRunning) runner.Advance();
            Assert.IsTrue(triggers.TryExecute("TRG_405_PAINTING", TriggerInput.InspectF, runner, out _));
            while (runner.IsRunning) runner.Advance();
            Assert.IsTrue(triggers.TryExecute("TRG_405_METER", TriggerInput.InspectF, runner, out _));
            while (runner.IsRunning)
            {
                if (runner.CurrentKind == DialogueStepKind.Choices)
                {
                    Assert.AreEqual(2, runner.CurrentChoices.Count, "Bargain tip choice must be visible");
                    runner.Choose(1); // Use Bà Ba's electricity tip -> 280k
                }
                else
                {
                    runner.Advance();
                }
            }

            Assert.IsTrue(state.GetFlag("used_baba_tip"));
            Assert.IsTrue(state.GetFlag("rented_404"));
            Assert.AreEqual(448000 - 280000, state.GetInt(GameState.Money));
        }

        [Test]
        public void Case3_Paying_50k_Deposit_Trap_Loses_50k_And_Shows_ConDungCaiNit()
        {
            NarrativeDatabase db = LoadRealDb();
            GameState state = CreateAct1State(db);
            var runner = new DialogueRunner(db, state);
            state.SetFlag("reached_xomtro", true);

            // Fall for 50k deposit trap
            runner.StartScene("D02_BASAU_GREET");
            while (runner.IsRunning)
            {
                if (runner.CurrentKind == DialogueStepKind.Choices) runner.Choose(0);
                else runner.Advance();
            }
            Assert.IsTrue(state.GetFlag("took_deposit_trap"));
            Assert.AreEqual(400000, state.GetInt(GameState.Money));

            // Negotiate room -> must display "Còn đúng cái nịt!" and grant MEME_CAI_NIT without refunding 50k
            bool sawCaiNitLine = false;
            runner.StartScene("D02_NEGOTIATE");
            while (runner.IsRunning)
            {
                if (runner.CurrentLine != null && runner.CurrentLine.TextVi.Contains("cái nịt"))
                {
                    sawCaiNitLine = true;
                }
                if (runner.CurrentKind == DialogueStepKind.Choices) runner.Choose(0);
                else runner.Advance();
            }

            Assert.IsTrue(sawCaiNitLine, "Must display 'Còn đúng cái nịt!' line");
            CollectionAssert.Contains(state.Album, "MEME_CAI_NIT");
            Assert.AreEqual(100000, state.GetInt(GameState.Money), "Total spent must be 50k trap + 300k room");
        }

        [Test]
        public void Case4_Nhon_Detour_Plus_CoTu_Meal_Arrives_After_17h_Changes_Greeting_And_Hides_Tip()
        {
            NarrativeDatabase db = LoadRealDb();
            GameState state = CreateAct1State(db);
            var triggers = new TriggerTable(db, state);
            var runner = new DialogueRunner(db, state);

            // Nhổn detour (+60m) + return & buy tea+sunflower (+15m -> 16:45, got_baba_tip = true)
            Assert.IsTrue(triggers.TryExecute("TRG_BABA", TriggerInput.InteractE, runner, out _));
            bool choseFree = false;
            while (runner.IsRunning)
            {
                if (runner.CurrentKind == DialogueStepKind.Choices)
                {
                    if (!choseFree) { choseFree = true; runner.Choose(0); }
                    else runner.Choose(1); // Tea + sunflower seeds (2.000đ)
                }
                else runner.Advance();
            }
            Assert.IsTrue(state.GetFlag("got_baba_tip"));

            // Eat at Cô Tư (+20m -> 17:05) + tear flyer (+5m -> 17:10)
            Assert.IsTrue(triggers.TryExecute("TRG_COTU", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning)
            {
                if (runner.CurrentKind == DialogueStepKind.Choices) runner.Choose(0);
                else runner.Advance();
            }
            Assert.IsTrue(triggers.TryExecute("TRG_POLE", TriggerInput.InspectF, runner, out _));
            while (runner.IsRunning) runner.Advance();
            Assert.Greater(state.GetInt(GameState.Clock), 17 * 60);

            // Enter gate after 17:00 -> late_after_17h = true + late greeting D02_BASAU_GREET_001
            bool sawLateGreeting = false;
            Assert.IsTrue(triggers.TryExecute("TRG_GATE", TriggerInput.EnterZone, runner, out _));
            while (runner.IsRunning)
            {
                if (runner.CurrentLine != null && runner.CurrentLine.LineId == "D02_BASAU_GREET_001")
                {
                    sawLateGreeting = true;
                }
                if (runner.CurrentKind == DialogueStepKind.Choices) runner.Choose(1);
                else runner.Advance();
            }
            Assert.IsTrue(state.GetFlag("late_after_17h"));
            Assert.IsTrue(sawLateGreeting, "Bà Sáu must show late-arrival greeting D02_BASAU_GREET_001");

            // Negotiate -> even with got_baba_tip == true, bargain option is hidden because late_after_17h == true!
            runner.StartScene("D02_NEGOTIATE");
            int choiceCount = -1;
            while (runner.IsRunning)
            {
                if (runner.CurrentKind == DialogueStepKind.Choices)
                {
                    choiceCount = runner.CurrentChoices.Count;
                    runner.Choose(0);
                }
                else runner.Advance();
            }
            Assert.AreEqual(1, choiceCount, "Tip bargain choice must be hidden when late_after_17h is true");
        }

        [Test]
        public void Case5_Walking_Straight_To_Gate_Without_Directions_And_Flyer_Blocks_With_Reminder()
        {
            NarrativeDatabase db = LoadRealDb();
            GameState state = CreateAct1State(db);
            var triggers = new TriggerTable(db, state);
            var runner = new DialogueRunner(db, state);

            // Neither flag -> blocked with reminder D01_REACH_004
            Assert.IsTrue(triggers.TryExecute("TRG_GATE", TriggerInput.EnterZone, runner, out _));
            Assert.AreEqual("D01_REACH_004", runner.CurrentLine.LineId);
            StringAssert.Contains("Hỏi đường", runner.CurrentLine.TextVi);
            while (runner.IsRunning) runner.Advance();
            Assert.IsFalse(state.GetFlag("reached_xomtro"));

            // Only heard_tien404 (no flyer yet) -> still blocked with reminder
            state.SetFlag("heard_tien404", true);
            Assert.IsTrue(triggers.TryExecute("TRG_GATE", TriggerInput.EnterZone, runner, out _));
            Assert.AreEqual("D01_REACH_004", runner.CurrentLine.LineId);
            while (runner.IsRunning) runner.Advance();
            Assert.IsFalse(state.GetFlag("reached_xomtro"));
        }

        [Test]
        public void Case6_Clicking_Bed_Without_Fan_Or_Letter_Blocks_Sleep_And_Names_Missing_Item()
        {
            NarrativeDatabase db = LoadRealDb();
            GameState state = CreateAct1State(db);
            var triggers = new TriggerTable(db, state);
            var runner = new DialogueRunner(db, state);
            using var router = new NarrativeEventRouter(runner, state);

            bool ended = false;
            router.OnDemoEnded += () => ended = true;

            state.SetFlag("rented_404", true);
            state.SetInt("noodle_count", 1);
            state.SetFlag("found_mom_money", true);

            // Missing fan -> names fan ("quạt") and blocks sleep
            Assert.IsTrue(triggers.TryExecute("TRG_NIGHT_BED", TriggerInput.InteractE, runner, out _));
            Assert.AreEqual("D02_NIGHT_BED_005", runner.CurrentLine.LineId);
            StringAssert.Contains("quạt", runner.CurrentLine.TextVi.ToLowerInvariant());
            while (runner.IsRunning) runner.Advance();
            Assert.IsFalse(ended);

            // Has fan, missing letter -> names the unfinished note on the desk ("tờ giấy viết dở") and blocks sleep
            state.AddItem("item_fan");
            Assert.IsTrue(triggers.TryExecute("TRG_NIGHT_BED", TriggerInput.InteractE, runner, out _));
            Assert.AreEqual("D02_NIGHT_BED_006", runner.CurrentLine.LineId);
            StringAssert.Contains("tờ giấy viết dở", runner.CurrentLine.TextVi.ToLowerInvariant());
            while (runner.IsRunning) runner.Advance();
            Assert.IsFalse(ended);

            // Has both fan & letter -> sleeps cleanly & fires END_DEMO_OR_CONTINUE
            state.SetFlag("read_letter", true);
            Assert.IsTrue(triggers.TryExecute("TRG_NIGHT_BED", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning) runner.Advance();
            Assert.IsTrue(ended);
            Assert.AreEqual(QuestStatus.Done, state.GetQuestStatus("Q02_D_FIRST_NIGHT"));
        }
    }
}
