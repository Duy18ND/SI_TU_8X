using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>T13 + T14: objectives_8x.csv validation, QuestLog auto-open, HUD summary, and irreversibility.</summary>
    public sealed class QuestLogTests
    {
        private static NarrativeDatabase LoadRealDb()
        {
            string dir = Path.Combine(Application.streamingAssetsPath, "Narrative");
            return NarrativeDatabase.LoadFromDirectory(dir);
        }

        [Test]
        public void Real_Objectives_Csv_Loads_And_Validates_With_Zero_Errors()
        {
            NarrativeDatabase db = LoadRealDb();
            Assert.GreaterOrEqual(db.Objectives.Count, 20);
            CollectionAssert.IsEmpty(db.LoadErrors);

            NarrativeValidationReport report = NarrativeValidator.Validate(db);
            Assert.IsTrue(report.IsValid, report.ToString());
        }

        [Test]
        public void Starting_Act1_AutoOpens_AskBaBa_And_Updates_After_D01_BABA()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            using var log = new QuestLog(db, state);

            // Simulate end of opening -> Act 1
            state.CompleteQuest("Q00_OPENING");
            state.StartQuest("Q01_MAIN_FIND_ROOM");

            Assert.AreEqual(QuestStatus.Active, state.GetQuestStatus("Q01_A_ASK_BABA"));
            Assert.AreEqual(QuestStatus.NotStarted, state.GetQuestStatus("Q01_B_FLYER"));
            Assert.AreEqual("Hỏi đường Bà Ba Trà Đá", log.GetHudObjectiveSummary());

            // Play D01_BABA (tea + sunflower seeds)
            var runner = new DialogueRunner(db, state);
            runner.StartScene("D01_BABA");
            int guard = 0;
            while (runner.IsRunning && guard++ < 100)
            {
                if (runner.CurrentKind == DialogueStepKind.Choices) runner.Choose(2);
                else runner.Advance();
            }

            Assert.IsTrue(state.IsObjectiveDone("OBJ_ASK_BABA"));
            Assert.AreEqual(QuestStatus.Done, state.GetQuestStatus("Q01_A_ASK_BABA"));
            Assert.AreEqual(QuestStatus.Active, state.GetQuestStatus("Q01_B_FLYER"));
            Assert.AreEqual("Soi cột điện và xé tờ rơi phòng 300.000đ", log.GetHudObjectiveSummary());

            // Complete flyer quest -> falls back to parent objective (reach xom tro)
            state.SetFlag("took_flyer_room", true);
            state.CompleteQuest("Q01_B_FLYER");
            Assert.IsTrue(state.IsObjectiveDone("OBJ_FLYER_ROOM"));
            Assert.AreEqual("Tới cổng xóm trọ cuối Ngõ 199 trước 17:00", log.GetHudObjectiveSummary());
        }

        [Test]
        public void Completed_Objective_Never_Reverts_Even_If_Condition_Flips()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            using var log = new QuestLog(db, state);

            state.StartQuest("Q02_C_CLEAN_404");
            Assert.IsFalse(state.IsObjectiveDone("OBJ_CLEAN_ROOM"));

            state.SetInt("clean_count", 8);
            Assert.IsTrue(state.IsObjectiveDone("OBJ_CLEAN_ROOM"));

            // Condition becomes false again, but objective stays done (schema §4.2)
            state.SetInt("clean_count", 3);
            Assert.IsTrue(state.IsObjectiveDone("OBJ_CLEAN_ROOM"));
        }

        [Test]
        public void Hidden_Objective_Appears_Only_After_Completion()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            using var log = new QuestLog(db, state);

            state.StartQuest("Q02_A_INSPECT_ROOM");
            ObjectiveDef fanObj = null;
            foreach (ObjectiveDef o in db.GetObjectivesForQuest("Q02_A_INSPECT_ROOM"))
            {
                if (o.Id == "OBJ_INSPECT_FAN") fanObj = o;
            }

            Assert.IsNotNull(fanObj);
            Assert.IsFalse(log.IsObjectiveVisible(fanObj));

            state.SetFlag("insp_fan", true);
            Assert.IsTrue(state.IsObjectiveDone("OBJ_INSPECT_FAN"));
            Assert.IsTrue(log.IsObjectiveVisible(fanObj));
        }
    }
}
