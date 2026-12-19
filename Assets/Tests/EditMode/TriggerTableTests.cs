using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>T17: triggers_8x.csv validation, priority routing, once=1 behavior, and Act 1->2 trigger flow.</summary>
    public sealed class TriggerTableTests
    {
        private static NarrativeDatabase LoadRealDb()
        {
            string dir = Path.Combine(Application.streamingAssetsPath, "Narrative");
            return NarrativeDatabase.LoadFromDirectory(dir);
        }

        [Test]
        public void Real_Triggers_Csv_Loads_And_Validates_With_Zero_Errors()
        {
            NarrativeDatabase db = LoadRealDb();
            Assert.GreaterOrEqual(db.Triggers.Count, 35);
            CollectionAssert.IsEmpty(db.LoadErrors);

            NarrativeValidationReport report = NarrativeValidator.Validate(db);
            Assert.IsTrue(report.IsValid, report.ToString());
        }

        [Test]
        public void BaBa_Trigger_Respects_Priority_And_Conditions()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            var table = new TriggerTable(db, state);

            // Day 1, !heard_tien404 -> D01_BABA (priority 20)
            Assert.AreEqual("D01_BABA", table.Resolve("TRG_BABA", TriggerInput.InteractE)?.SceneId);

            // After heard_tien404 -> D01_BABA_IDLE (priority 10)
            state.SetFlag("heard_tien404", true);
            Assert.AreEqual("D01_BABA_IDLE", table.Resolve("TRG_BABA", TriggerInput.InteractE)?.SceneId);

            // Day 4 -> D_BABA (priority 30 wins over everything)
            state.SetInt("day", 4);
            Assert.AreEqual("D_BABA", table.Resolve("TRG_BABA", TriggerInput.InteractE)?.SceneId);
        }

        [Test]
        public void Once_Trigger_Fires_Only_Once()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            var runner = new DialogueRunner(db, state);
            var table = new TriggerTable(db, state);

            state.CompleteQuest("Q02_C_CLEAN_404");
            Assert.IsTrue(table.CanTrigger("TRG_DRAMA", TriggerInput.InteractE));
            Assert.IsTrue(table.TryExecute("TRG_DRAMA", TriggerInput.InteractE, runner, out TriggerDef fired));
            Assert.AreEqual("D01_DRAMA", fired.SceneId);

            while (runner.IsRunning) runner.Advance();
            Assert.IsTrue(state.GetFlag("watched_drama"));

            // Cannot fire a second time
            Assert.IsFalse(table.CanTrigger("TRG_DRAMA", TriggerInput.InteractE));
            Assert.IsFalse(table.TryExecute("TRG_DRAMA", TriggerInput.InteractE, runner, out _));
        }

        [Test]
        public void Gate_Blocks_Until_HeardTien404_And_TookFlyerRoom()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            var runner = new DialogueRunner(db, state);
            var table = new TriggerTable(db, state);

            // Without flags: D01_REACH runs line 004 ("Khoan. Hỏi đường với xem tờ rơi cho đủ đã.") and ends without reached_xomtro
            Assert.IsTrue(table.TryExecute("TRG_GATE", TriggerInput.EnterZone, runner, out _));
            Assert.AreEqual("D01_REACH_004", runner.CurrentLine.LineId);
            runner.Advance();
            Assert.IsFalse(state.GetFlag("reached_xomtro"));

            // With both flags: D01_REACH grants reached_xomtro and chains into D02_BASAU_GREET
            state.SetFlag("heard_tien404", true);
            state.SetFlag("took_flyer_room", true);
            Assert.IsTrue(table.TryExecute("TRG_GATE", TriggerInput.EnterZone, runner, out _));
            Assert.AreEqual("D01_REACH_002", runner.CurrentLine.LineId);
            Assert.IsTrue(state.GetFlag("reached_xomtro"));
            runner.Advance(); // 003
            runner.Advance(); // D02_BASAU_GREET_002
            Assert.AreEqual("D02_BASAU_GREET", runner.CurrentSceneId);
        }
    }
}
