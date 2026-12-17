using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>T17: triggers_8x.csv validation, priority routing, once-shots, and full v0.1 reachability.</summary>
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
            Assert.GreaterOrEqual(db.Triggers.Count, 30);
            CollectionAssert.IsEmpty(db.LoadErrors);

            NarrativeValidationReport report = NarrativeValidator.Validate(db);
            Assert.IsTrue(report.IsValid, report.ToString());
        }

        [Test]
        public void BaBa_Trigger_Routes_By_Priority_And_State()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            var table = new TriggerTable(db);

            // Day 1, before heard_tien404 -> D01_BABA (priority 20)
            Assert.IsTrue(table.TryResolve("TRG_BABA", TriggerInput.InteractE, state, out TriggerDef m1));
            Assert.AreEqual("D01_BABA", m1.SceneId);

            // Day 1, after heard_tien404 -> D01_BABA_IDLE (priority 10)
            state.SetFlag("heard_tien404", true);
            Assert.IsTrue(table.TryResolve("TRG_BABA", TriggerInput.InteractE, state, out TriggerDef m2));
            Assert.AreEqual("D01_BABA_IDLE", m2.SceneId);

            // Day 4 -> D_BABA (priority 30)
            state.SetInt("day", 4);
            Assert.IsTrue(table.TryResolve("TRG_BABA", TriggerInput.InteractE, state, out TriggerDef m3));
            Assert.AreEqual("D_BABA", m3.SceneId);
        }

        [Test]
        public void Once_Trigger_Fires_Only_Once_Even_Across_E_And_F()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            var runner = new DialogueRunner(db, state);
            var table = new TriggerTable(db);

            Assert.IsTrue(table.TryFire("TRG_POLE_LO99", TriggerInput.InspectF, state, runner, out TriggerDef fired));
            Assert.AreEqual("D01_FLYER_LO99", fired.SceneId);
            runner.Stop();

            // Neither F nor E should re-fire the same once trigger
            Assert.IsFalse(table.TryResolve("TRG_POLE_LO99", TriggerInput.InspectF, state, out _));
            Assert.IsFalse(table.TryResolve("TRG_POLE_LO99", TriggerInput.InteractE, state, out _));
        }

        [Test]
        public void Gate_Trigger_Blocks_Without_Flags_Then_Enters_XomTro_And_Chains_To_BaSau()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            var runner = new DialogueRunner(db, state);
            var table = new TriggerTable(db);

            // Without flags: D01_REACH runs reminder line and does NOT set reached_xomtro
            Assert.IsTrue(table.TryFire("TRG_GATE", TriggerInput.EnterZone, state, runner, out _));
            Assert.AreEqual("D01_REACH_004", runner.CurrentLine.LineId);
            runner.Advance();
            Assert.IsFalse(state.GetFlag("reached_xomtro"));

            // With both flags: D01_REACH enters Xóm Trọ and chains directly into D02_BASAU_GREET
            state.SetFlag("heard_tien404", true);
            state.SetFlag("took_flyer_room", true);
            Assert.IsTrue(table.TryFire("TRG_GATE", TriggerInput.EnterZone, state, runner, out _));
            Assert.AreEqual("D01_REACH_002", runner.CurrentLine.LineId);
            Assert.IsTrue(state.GetFlag("reached_xomtro"));

            runner.Advance(); // D01_REACH_003
            runner.Advance(); // D02_BASAU_GREET_002
            Assert.AreEqual("D02_BASAU_GREET", runner.CurrentSceneId);
        }

        [Test]
        public void Room405_Inspect_And_Room404_Clean_Triggers_Are_All_Wired()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            var table = new TriggerTable(db);

            // Before reached_xomtro -> Room 405 triggers inactive
            Assert.IsFalse(table.TryResolve("TRG_405_WINDOW", TriggerInput.InspectF, state, out _));

            // After reached_xomtro -> Room 405 triggers active
            state.SetFlag("reached_xomtro", true);
            Assert.IsTrue(table.TryResolve("TRG_405_WINDOW", TriggerInput.InspectF, state, out _));
            Assert.IsTrue(table.TryResolve("TRG_405_PAINTING", TriggerInput.InspectF, state, out _));
            Assert.IsTrue(table.TryResolve("TRG_405_METER", TriggerInput.InspectF, state, out _));
            Assert.IsTrue(table.TryResolve("TRG_405_FAN", TriggerInput.InspectF, state, out _));
            Assert.IsTrue(table.TryResolve("TRG_405_ROOF", TriggerInput.InspectF, state, out _));

            // After rented_404 -> Room 404 trash & relics active
            state.SetFlag("rented_404", true);
            Assert.IsTrue(table.TryResolve("TRG_404_NOODLE", TriggerInput.InteractE, state, out _));
            Assert.IsTrue(table.TryResolve("TRG_404_ROACH", TriggerInput.InteractE, state, out _));
            Assert.IsTrue(table.TryResolve("TRG_404_RELIC_LETTER", TriggerInput.InteractE, state, out _));
            Assert.IsTrue(table.TryResolve("TRG_404_USE_FAN", TriggerInput.InteractE, state, out _));
        }
    }
}
