using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>
    /// T08 + T11 against the real data in StreamingAssets/Narrative: full load, schema validation,
    /// and D01_BABA played through all three opening choices (M2 done criterion).
    /// </summary>
    public sealed class DialogueRunnerRealDataTests
    {
        private static NarrativeDatabase _db;

        private static NarrativeDatabase Db
        {
            get
            {
                if (_db == null)
                {
                    string dir = Path.Combine(Application.streamingAssetsPath, "Narrative");
                    _db = NarrativeDatabase.LoadFromDirectory(dir);
                }
                return _db;
            }
        }

        [Test]
        public void Loads_All_537_Dialogue_Rows_Including_Multiline_Cells()
        {
            Assert.AreEqual(537, Db.Lines.Count);
            CollectionAssert.IsEmpty(Db.LoadErrors);

            DialogueLine multiline = Db.GetLine("T_CAL_TUE_002");
            Assert.IsNotNull(multiline);
            StringAssert.Contains("\n", multiline.TextVi);
        }

        [Test]
        public void Loads_Variables_Items_Speakers_Quests()
        {
            Assert.AreEqual(70, Db.Variables.Count);
            Assert.IsTrue(Db.IsIntVariable("money"));
            Assert.IsTrue(Db.IsFlag("heard_tien404"));
            Assert.IsTrue(Db.HasItem("item_fan"));
            Assert.AreEqual("Bà Ba", Db.GetSpeakerDisplayName("BA_BA"));
            Assert.AreEqual(string.Empty, Db.GetSpeakerDisplayName("TUNG_THOUGHT"));
            Assert.IsTrue(Db.HasQuest("Q01_A_ASK_BABA"));
        }

        [Test]
        public void Real_Data_Passes_Schema_Validation()
        {
            NarrativeValidationReport report = NarrativeValidator.Validate(Db);
            Assert.IsTrue(report.IsValid, report.ToString());
            if (report.Warnings.Count > 0)
            {
                TestContext.WriteLine(report.ToString());
            }
        }

        [Test]
        public void Default_State_Matches_Variables_Csv()
        {
            var state = new GameState(Db);
            Assert.AreEqual(450000, state.GetInt("money"));
            Assert.AreEqual(60, state.GetInt("hunger"));
            Assert.AreEqual(70, state.GetInt("spirit"));
            Assert.AreEqual(930, state.GetInt("clock"));
            Assert.AreEqual(1, state.GetInt("day"));
            Assert.IsFalse(state.GetFlag("heard_tien404"));
        }

        [Test]
        public void D01_Baba_Path_Ask_Directions_Gets_Lost_Then_Buys_Tea()
        {
            var state = new GameState(Db);
            var runner = new DialogueRunner(Db, state);
            var shown = new List<string>();
            runner.OnLineShown += (line, text) => shown.Add(line.LineId);

            runner.StartScene("D01_BABA");
            AdvanceUntilChoices(runner);
            Assert.AreEqual(3, runner.CurrentChoices.Count);
            Assert.AreEqual("D01_BABA_002", runner.CurrentChoices[0].Line.LineId);

            runner.Choose(0); // "Dạ, cháu chỉ hỏi đường thôi ạ."
            AdvanceUntilChoices(runner);

            Assert.IsTrue(state.GetFlag("got_lost_nhon"));
            Assert.AreEqual(-1, state.GetInt("rel_baba"));
            Assert.AreEqual(990, state.GetInt("clock"));
            Assert.AreEqual(39, state.GetInt("hunger")); // 60 - 15 - 6 (60 min decay)
            Assert.AreEqual(57, state.GetInt("spirit")); // 70 - 10 - 3 (60 min decay)

            // Back at the group: "only asking" is now hidden (condition !flag:got_lost_nhon).
            Assert.AreEqual(2, runner.CurrentChoices.Count);
            Assert.AreEqual("D01_BABA_003", runner.CurrentChoices[0].Line.LineId);

            runner.Choose(0); // tea 1.000đ
            AdvanceUntilEnd(runner);

            CollectionAssert.AreEqual(new[]
            {
                "D01_BABA_001", "D01_BABA_005", "D01_BABA_006", "D01_BABA_007", "D01_BABA_008",
                "D01_BABA_009", "D01_BABA_010", "D01_BABA_011", "D01_BABA_012", "D01_BABA_013",
                "D01_BABA_014", "D01_BABA_015", "D01_BABA_016", "D01_BABA_017", "D01_BABA_018",
                "D01_BABA_021"
            }, shown);

            Assert.AreEqual(449000, state.GetInt("money"));
            Assert.AreEqual(0, state.GetInt("rel_baba"));
            Assert.AreEqual(1005, state.GetInt("clock"));
            Assert.IsTrue(state.GetFlag("heard_tien404"));
            Assert.IsFalse(state.GetFlag("got_baba_tip"));
            Assert.AreEqual(QuestStatus.Done, state.GetQuestStatus("Q01_A_ASK_BABA"));
            Assert.AreEqual(DialogueStepKind.Ended, runner.CurrentKind);
        }

        [Test]
        public void D01_Baba_Path_Tea_Only_Skips_The_Tip()
        {
            var state = new GameState(Db);
            var runner = new DialogueRunner(Db, state);
            var shown = new List<string>();
            runner.OnLineShown += (line, text) => shown.Add(line.LineId);

            runner.StartScene("D01_BABA");
            AdvanceUntilChoices(runner);
            runner.Choose(1); // tea 1.000đ
            AdvanceUntilEnd(runner);

            CollectionAssert.AreEqual(new[]
            {
                "D01_BABA_001", "D01_BABA_011", "D01_BABA_012", "D01_BABA_013", "D01_BABA_014",
                "D01_BABA_015", "D01_BABA_016", "D01_BABA_017", "D01_BABA_018", "D01_BABA_021"
            }, shown);

            Assert.AreEqual(449000, state.GetInt("money"));
            Assert.AreEqual(1, state.GetInt("rel_baba"));
            Assert.AreEqual(945, state.GetInt("clock"));
            Assert.AreEqual(59, state.GetInt("hunger"));
            Assert.AreEqual(70, state.GetInt("spirit"));
            Assert.IsTrue(state.GetFlag("heard_tien404"));
            Assert.IsFalse(state.GetFlag("got_lost_nhon"));
            Assert.AreEqual(QuestStatus.Done, state.GetQuestStatus("Q01_A_ASK_BABA"));
        }

        [Test]
        public void D01_Baba_Path_Tea_And_Sunflower_Seeds_Gets_The_Tip()
        {
            var state = new GameState(Db);
            var runner = new DialogueRunner(Db, state);
            var shown = new List<string>();
            runner.OnLineShown += (line, text) => shown.Add(line.LineId);

            runner.StartScene("D01_BABA");
            AdvanceUntilChoices(runner);
            runner.Choose(2); // tea + sunflower seeds 2.000đ
            AdvanceUntilEnd(runner);

            CollectionAssert.AreEqual(new[]
            {
                "D01_BABA_001", "D01_BABA_011", "D01_BABA_012", "D01_BABA_013", "D01_BABA_014",
                "D01_BABA_015", "D01_BABA_016", "D01_BABA_017", "D01_BABA_018", "D01_BABA_019",
                "D01_BABA_020", "D01_BABA_021"
            }, shown);

            Assert.AreEqual(448000, state.GetInt("money"));
            Assert.AreEqual(2, state.GetInt("rel_baba"));
            Assert.IsTrue(state.GetFlag("got_baba_tip"));
            Assert.IsTrue(state.GetFlag("heard_tien404"));
            Assert.AreEqual(QuestStatus.Done, state.GetQuestStatus("Q01_A_ASK_BABA"));
        }

        [Test]
        public void Shown_Text_And_Speaker_Resolve()
        {
            var state = new GameState(Db);
            var runner = new DialogueRunner(Db, state);
            runner.StartScene("D01_BABA");

            Assert.AreEqual(DialogueStepKind.Line, runner.CurrentKind);
            Assert.AreEqual("Hỏi đường thì phải ngồi.", runner.CurrentText);
            Assert.AreEqual("Bà Ba", Db.GetSpeakerDisplayName(runner.CurrentLine.SpeakerId));
        }

        [Test]
        public void Every_Scene_Starts_Without_Throwing()
        {
            foreach (string sceneId in Db.SceneIds)
            {
                var runner = new DialogueRunner(Db, new GameState(Db));
                Assert.DoesNotThrow(() => runner.StartScene(sceneId), sceneId);
            }
        }

        private static void AdvanceUntilChoices(DialogueRunner runner)
        {
            for (int i = 0; i < 100 && runner.CurrentKind == DialogueStepKind.Line; i++)
            {
                runner.Advance();
            }
            Assert.AreEqual(DialogueStepKind.Choices, runner.CurrentKind);
        }

        private static void AdvanceUntilEnd(DialogueRunner runner)
        {
            for (int i = 0; i < 200 && runner.CurrentKind == DialogueStepKind.Line; i++)
            {
                runner.Advance();
            }
            Assert.AreEqual(DialogueStepKind.Ended, runner.CurrentKind);
        }
    }
}
