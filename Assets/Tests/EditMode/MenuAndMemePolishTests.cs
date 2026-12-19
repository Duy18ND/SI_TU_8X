using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>
    /// M3.4 + 2004 Meme Realism & Night "Hải! Quay xe!" verification:
    /// - Verifies all 6 updated meme scenes pass NarrativeValidator with 0 errors and 0 warnings,
    ///   contain zero anachronistic 2023 TikTok/Gen-Z buzzwords, and enforce night-time gating for "Hải! Quay xe!".
    /// - Verifies S01_DRAMA_HAI belongs to Q02_D_FIRST_NIGHT and stays blocked during daytime and after Mom's 50k jar.
    /// </summary>
    public sealed class MenuAndMemePolishTests
    {
        private static NarrativeDatabase LoadRealDb()
        {
            string dir = Path.Combine(Application.streamingAssetsPath, "Narrative");
            return NarrativeDatabase.LoadFromDirectory(dir);
        }

        [Test]
        public void Refined_2004_Memes_Have_Zero_Warnings_And_Zero_Modern_Anachronisms()
        {
            NarrativeDatabase db = LoadRealDb();
            NarrativeValidationReport report = NarrativeValidator.Validate(db);
            Assert.IsTrue(report.IsValid, report.ToString());

            foreach (string w in report.Warnings)
            {
                Assert.IsFalse(w.Contains("D_MEME_") || w.Contains("D01_DRAMA"), $"Unexpected warning: {w}");
            }

            string[] forbiddenModernBuzzwords =
            {
                "năm trăm anh em",
                "chấm một sao",
                "chia sẻ mạnh tay",
                "tương tác",
                "livestream",
                "Wibu",
                "hào quang nhân vật chính",
                "tập đoàn xuyên lục địa",
                "lên mạng giảng đạo lý"
            };

            string[] auditedScenes =
            {
                "D01_DRAMA",
                "D_MEME_GIANGHO",
                "D_MEME_REVIEWER",
                "D_MEME_LIVESTREAM",
                "D_MEME_DACAP",
                "D_MEME_WIBU"
            };

            foreach (string sceneId in auditedScenes)
            {
                Assert.IsTrue(db.HasScene(sceneId), $"Missing scene {sceneId}");
            }

            var auditedSet = new System.Collections.Generic.HashSet<string>(auditedScenes);
            foreach (DialogueLine line in db.Lines)
            {
                if (!auditedSet.Contains(line.SceneId)) continue;
                foreach (string bad in forbiddenModernBuzzwords)
                {
                    Assert.IsFalse(
                        line.TextVi.IndexOf(bad, System.StringComparison.OrdinalIgnoreCase) >= 0,
                        $"Anachronistic phrase '{bad}' found in {line.LineId}: {line.TextVi}");
                }
            }
        }

        [Test]
        public void HaiQuayXe_NightDrama_Blocked_In_Daytime_And_After_MomJar_And_Unlocks_At_FirstNight()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            using var questLog = new QuestLog(db, state);
            var triggers = new TriggerTable(db, state);
            var runner = new DialogueRunner(db, state);

            state.SetInt(GameState.Day, 1);
            state.StartQuest("Q01_MAIN_FIND_ROOM");

            // Blocked during sunlit Act 1 daytime
            Assert.IsFalse(triggers.CanTrigger("TRG_DRAMA", TriggerInput.InteractE));

            // Unlocks at Night (Đêm đầu tiên) once Q02_C_CLEAN_404 is completed
            state.CompleteQuest("Q02_C_CLEAN_404");
            state.StartQuest("Q02_D_FIRST_NIGHT");
            Assert.IsTrue(triggers.CanTrigger("TRG_DRAMA", TriggerInput.InteractE));

            // Blocked if Mom's 50k jar was already opened (emotional purity)
            state.SetFlag("found_mom_money", true);
            Assert.IsFalse(triggers.CanTrigger("TRG_DRAMA", TriggerInput.InteractE));
            state.SetFlag("found_mom_money", false);

            // Plays cleanly with night camera & streetlamp dialogue
            Assert.IsTrue(triggers.TryExecute("TRG_DRAMA", TriggerInput.InteractE, runner, out _));
            bool sawNightCameraLine = false;
            while (runner.IsRunning)
            {
                if (runner.CurrentLine != null && runner.CurrentLine.TextVi.Contains("quay"))
                {
                    sawNightCameraLine = true;
                }
                runner.Advance();
            }

            Assert.IsTrue(sawNightCameraLine);
            Assert.IsTrue(state.GetFlag("watched_drama"));
            CollectionAssert.Contains(state.Album, "MEME_QUAY_XE");
        }

        [Test]
        public void T27_BaBa_Never_SoftLocks_When_Player_Has_Under_1000d_After_Nhon()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            var triggers = new TriggerTable(db, state);
            var runner = new DialogueRunner(db, state);

            state.SetInt(GameState.Money, 0);
            state.SetFlag("got_lost_nhon", true);

            Assert.IsTrue(triggers.TryExecute("TRG_BABA", TriggerInput.InteractE, runner, out _));
            while (runner.IsRunning)
            {
                if (runner.CurrentKind == DialogueStepKind.Choices)
                {
                    Assert.AreEqual(1, runner.CurrentChoices.Count, "Rescue choice D01_BABA_004b must prevent 0-choice crash");
                    Assert.AreEqual("D01_BABA_004b", runner.CurrentChoices[0].Line.LineId);
                    runner.Choose(0);
                }
                else
                {
                    runner.Advance();
                }
            }

            Assert.IsTrue(state.GetFlag("heard_tien404"));
        }

        [Test]
        public void T27_CoTu_Blocks_Paid_Meals_When_Full_And_Room405_Accepts_E_Or_F()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            var triggers = new TriggerTable(db, state);
            var runner = new DialogueRunner(db, state);

            // When hunger >= 95, paid meal choices (D_COTU_002 / D_COTU_003) are hidden to prevent draining rent money
            state.SetInt(GameState.Hunger, 98);
            state.SetInt(GameState.Money, 450000);
            runner.StartScene("D_COTU");
            runner.Advance();
            Assert.AreEqual(DialogueStepKind.Choices, runner.CurrentKind);
            foreach (DialogueChoiceOption opt in runner.CurrentChoices)
            {
                Assert.AreNotEqual("D_COTU_002", opt.Line.LineId);
                Assert.AreNotEqual("D_COTU_003", opt.Line.LineId);
            }

            // All 5 Room 405 inspect points accept both F and E so players never think interaction is broken
            state.SetFlag("reached_xomtro", true);
            string[] r405 = { "TRG_405_WINDOW", "TRG_405_PAINTING", "TRG_405_METER", "TRG_405_FAN", "TRG_405_ROOF" };
            foreach (string id in r405)
            {
                Assert.IsTrue(triggers.CanTrigger(id, TriggerInput.InspectF), $"{id} must support F");
                Assert.IsTrue(triggers.CanTrigger(id, TriggerInput.InteractE), $"{id} must support E fallback");
            }
        }
    }
}
