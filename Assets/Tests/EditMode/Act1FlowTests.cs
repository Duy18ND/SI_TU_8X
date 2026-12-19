using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>
    /// M3.2 (T19 + T20): End-to-end EditMode verification of Act 1 main quest flow (Balo/Note, Bà Ba 3 paths,
    /// Pole flyers before/after Bà Ba, Gate block vs on-time/late unlock into Act 2) and optional Act 1 encounters
    /// (Drama "Hải! Quay xe!", V-NÉT booth, Chú Tám closed pawnshop).
    /// </summary>
    public sealed class Act1FlowTests
    {
        private static NarrativeDatabase LoadRealDb()
        {
            string dir = Path.Combine(Application.streamingAssetsPath, "Narrative");
            return NarrativeDatabase.LoadFromDirectory(dir);
        }

        private static void SetupAct1Start(NarrativeDatabase db, GameState state)
        {
            state.SetInt(GameState.Money, 450000);
            state.SetInt(GameState.Day, 1);
            state.SetInt(GameState.Clock, 930); // 15:30
            state.AddItem("item_noodle_pack");
            state.AddItem("item_muoi_vung_jar");
            state.AddItem("item_address_note");
            state.CompleteQuest("Q00_OPENING");
            state.StartQuest("Q01_MAIN_FIND_ROOM");
        }

        [Test]
        public void T19_Act1_Gate_Blocks_Partial_Flags_And_Unlocks_OnTime_Into_Act2()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            using var questLog = new QuestLog(db, state);
            var triggers = new TriggerTable(db, state);
            var runner = new DialogueRunner(db, state);

            SetupAct1Start(db, state);

            // 1. Intro fires once at Ngõ 199 entrance
            Assert.IsTrue(triggers.TryExecute("TRG_INTRO", TriggerInput.EnterZone, runner, out _));
            Assert.AreEqual("D01_INTRO", runner.CurrentSceneId);
            while (runner.IsRunning) runner.Advance();
            Assert.IsFalse(triggers.CanTrigger("TRG_INTRO", TriggerInput.EnterZone));

            // 2. Inspecting pole BEFORE Bà Ba gives illegible thought and does NOT grant took_flyer_room
            Assert.IsTrue(triggers.TryExecute("TRG_POLE", TriggerInput.InspectF, runner, out _));
            Assert.AreEqual("D01_FLYER_001", runner.CurrentLine.LineId);
            while (runner.IsRunning) runner.Advance();
            Assert.IsFalse(state.GetFlag("took_flyer_room"));

            // 3. Gate blocks with neither flag
            Assert.IsTrue(triggers.TryExecute("TRG_GATE", TriggerInput.EnterZone, runner, out _));
            Assert.AreEqual("D01_REACH_004", runner.CurrentLine.LineId);
            while (runner.IsRunning) runner.Advance();
            Assert.IsFalse(state.GetFlag("reached_xomtro"));

            // 4. Ask Bà Ba with Choice 3 (tea + sunflower seeds, 2.000đ) -> heard_tien404 + got_baba_tip
            Assert.IsTrue(triggers.TryExecute("TRG_BABA", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning)
            {
                if (runner.CurrentKind == DialogueStepKind.Choices) runner.Choose(2);
                else runner.Advance();
            }
            Assert.AreEqual(448000, state.GetInt(GameState.Money));
            Assert.IsTrue(state.GetFlag("heard_tien404"));
            Assert.IsTrue(state.GetFlag("got_baba_tip"));
            Assert.AreEqual(QuestStatus.Done, state.GetQuestStatus("Q01_A_ASK_BABA"));
            Assert.AreEqual(QuestStatus.Active, state.GetQuestStatus("Q01_B_FLYER"));

            // 5. Gate STILL blocks when heard_tien404 is true but took_flyer_room is false!
            Assert.IsTrue(triggers.TryExecute("TRG_GATE", TriggerInput.InteractE, runner, out _));
            Assert.AreEqual("D01_REACH_004", runner.CurrentLine.LineId);
            while (runner.IsRunning) runner.Advance();
            Assert.IsFalse(state.GetFlag("reached_xomtro"));

            // 6. Inspect pole AFTER Bà Ba -> tears 300k room flyer (+5m -> 15:50 <= 17:00)
            Assert.IsTrue(triggers.TryExecute("TRG_POLE", TriggerInput.InspectF, runner, out _));
            while (runner.IsRunning) runner.Advance();
            Assert.IsTrue(state.GetFlag("took_flyer_room"));
            Assert.IsTrue(state.HasItem("item_flyer_room"));
            Assert.AreEqual(950, state.GetInt(GameState.Clock)); // 15:50
            Assert.AreEqual(QuestStatus.Done, state.GetQuestStatus("Q01_B_FLYER"));

            // 7. Gate now unlocks on time (!late_after_17h) and chains directly into D02_BASAU_GREET_002
            Assert.IsTrue(triggers.TryExecute("TRG_GATE", TriggerInput.EnterZone, runner, out _));
            Assert.IsTrue(state.GetFlag("reached_xomtro"));
            Assert.IsFalse(state.GetFlag("late_after_17h"));
            Assert.AreEqual(QuestStatus.Done, state.GetQuestStatus("Q01_MAIN_FIND_ROOM"));
            Assert.AreEqual(QuestStatus.Active, state.GetQuestStatus("Q02_A_INSPECT_ROOM"));
            runner.Advance(); // D01_REACH_003
            runner.Advance(); // D02_BASAU_GREET_002 (on-time greeting)
            Assert.AreEqual("D02_BASAU_GREET_002", runner.CurrentLine.LineId);
        }

        [Test]
        public void T19_Act1_Nhon_Detour_Plus_CoTu_Meal_Triggers_LateAfter17h_Greeting()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            using var questLog = new QuestLog(db, state);
            var triggers = new TriggerTable(db, state);
            var runner = new DialogueRunner(db, state);

            SetupAct1Start(db, state);

            // 1. Bà Ba: pick Choice 0 ("chỉ hỏi đường") -> gets lost in Nhổn (+60m), returns with Choice 0 hidden, buys tea (+15m)
            Assert.IsTrue(triggers.TryExecute("TRG_BABA", TriggerInput.InteractE, runner, out _));
            bool pickedFreeAsk = false;
            while (runner.IsRunning)
            {
                if (runner.CurrentKind == DialogueStepKind.Choices)
                {
                    if (!pickedFreeAsk)
                    {
                        Assert.AreEqual(3, runner.CurrentChoices.Count);
                        pickedFreeAsk = true;
                        runner.Choose(0);
                    }
                    else
                    {
                        // Choice 0 (!flag:got_lost_nhon) is now hidden! Only 2 paid options remain.
                        Assert.AreEqual(2, runner.CurrentChoices.Count);
                        runner.Choose(0); // 1.000đ tea
                    }
                }
                else
                {
                    runner.Advance();
                }
            }

            Assert.IsTrue(state.GetFlag("got_lost_nhon"));
            Assert.IsTrue(state.GetFlag("heard_tien404"));
            Assert.AreEqual(1005, state.GetInt(GameState.Clock)); // 15:30 + 75m = 16:45

            // 2. Eat tofu rice at Cô Tư (+20m -> 17:05) + tear flyer (+5m -> 17:10 > 17:00)
            Assert.IsTrue(triggers.TryExecute("TRG_COTU", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning)
            {
                if (runner.CurrentKind == DialogueStepKind.Choices) runner.Choose(0);
                else runner.Advance();
            }
            Assert.IsTrue(triggers.TryExecute("TRG_POLE", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning) runner.Advance();
            Assert.AreEqual(1030, state.GetInt(GameState.Clock)); // 17:10

            // 3. Entering Xóm Trọ gate after 17:00 sets late_after_17h and triggers Bà Sáu's late greeting (001 -> 003)
            Assert.IsTrue(triggers.TryExecute("TRG_GATE", TriggerInput.EnterZone, runner, out _));
            Assert.IsTrue(state.GetFlag("reached_xomtro"));
            Assert.IsTrue(state.GetFlag("late_after_17h"));
            runner.Advance(); // D01_REACH_003
            runner.Advance(); // D02_BASAU_GREET_001 (late greeting!)
            Assert.AreEqual("D02_BASAU_GREET_001", runner.CurrentLine.LineId);
        }

        [Test]
        public void T20_Act1_Optional_Encounters_Drama_VNet_ChuTam_And_Lo99_Work_Correctly()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            using var questLog = new QuestLog(db, state);
            var triggers = new TriggerTable(db, state);
            var runner = new DialogueRunner(db, state);

            SetupAct1Start(db, state);

            // 1. Drama "Hải! Quay xe!" is a NIGHT encounter (blocked during daytime Act 1, unlocks after Q02_C_CLEAN_404)
            Assert.IsFalse(triggers.CanTrigger("TRG_DRAMA", TriggerInput.InteractE));
            state.CompleteQuest("Q02_C_CLEAN_404");
            state.StartQuest("Q02_D_FIRST_NIGHT");
            Assert.IsTrue(triggers.TryExecute("TRG_DRAMA", TriggerInput.InteractE, runner, out _));
            Assert.AreEqual("D01_DRAMA", runner.CurrentSceneId);
            while (runner.IsRunning) runner.Advance();
            Assert.IsTrue(state.GetFlag("watched_drama"));
            CollectionAssert.Contains(state.Notebook, "PAGE_HONG_CHUYEN");
            Assert.AreEqual(QuestStatus.Done, state.GetQuestStatus("S01_DRAMA_HAI"));
            Assert.IsTrue(state.IsObjectiveDone("OBJ_WATCH_DRAMA"));
            Assert.IsFalse(triggers.CanTrigger("TRG_DRAMA", TriggerInput.InteractE));

            // 2. V-NÉT booth on Day 1 (once=1) -> seen_vnet_booth, NOTE_SUNDAY_CALL, S03_VNET_BOOTH Done
            Assert.IsTrue(triggers.TryExecute("TRG_BOOTH", TriggerInput.InteractE, runner, out _));
            Assert.AreEqual("D01_VNET", runner.CurrentSceneId);
            while (runner.IsRunning) runner.Advance();
            Assert.IsTrue(state.GetFlag("seen_vnet_booth"));
            CollectionAssert.Contains(state.Notebook, "NOTE_SUNDAY_CALL");
            Assert.AreEqual(QuestStatus.Done, state.GetQuestStatus("S03_VNET_BOOTH"));
            Assert.IsTrue(state.IsObjectiveDone("OBJ_SEE_VNET"));
            Assert.IsFalse(triggers.CanTrigger("TRG_BOOTH", TriggerInput.InteractE));

            // Day 7 with phone card still resolves D04_CALL on TRG_BOOTH (separate row, priority 20)
            state.SetInt(GameState.Day, 7);
            state.SetFlag("has_phone_card", true);
            Assert.AreEqual("D04_CALL", triggers.Resolve("TRG_BOOTH", TriggerInput.InteractE)?.SceneId);
            state.SetInt(GameState.Day, 1);

            // 3. Chú Tám pawnshop on Day 1 -> D01_CHUTAM_CLOSED (repeatable), switches to D_CHUTAM on Day 4
            Assert.IsTrue(triggers.TryExecute("TRG_CHUTAM", TriggerInput.InteractE, runner, out _));
            Assert.AreEqual("D01_CHUTAM_CLOSED", runner.CurrentSceneId);
            while (runner.IsRunning) runner.Advance();
            Assert.IsTrue(triggers.CanTrigger("TRG_CHUTAM", TriggerInput.InteractE));

            state.SetInt(GameState.Day, 4);
            Assert.AreEqual("D_CHUTAM", triggers.Resolve("TRG_CHUTAM", TriggerInput.InteractE)?.SceneId);
            state.SetInt(GameState.Day, 1);

            // 4. Optional Lò Thầy Chín 99% flyer on pole (once=1)
            Assert.IsTrue(triggers.TryExecute("TRG_POLE_LO99", TriggerInput.InspectF, runner, out _));
            Assert.AreEqual("D01_FLYER_LO99", runner.CurrentSceneId);
            while (runner.IsRunning) runner.Advance();
            Assert.IsTrue(state.GetFlag("took_flyer_lo99"));
            Assert.IsTrue(state.HasItem("item_flyer_lo99"));
            Assert.IsFalse(triggers.CanTrigger("TRG_POLE_LO99", TriggerInput.InspectF));
        }
    }
}
