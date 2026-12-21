using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>
    /// TM9: plays the real Sunday call to its ending. Order of checks is 4 -> 1 -> 3 -> 2 and lying to Dad
    /// closes Ending 1 (ENDING_DESIGN.md §1, §6).
    /// </summary>
    public sealed class EndingV02Tests
    {
        private const string LieToUncle = "D04_CALL_004";
        private const string TiIsThin = "D04_CALL_005";
        private const string TiWillCall = "D04_CALL_008";
        private const string FineMom = "D04_CALL_020";
        private const string FoundJar = "D04_CALL_021";
        private const string ManyNoodles = "D04_CALL_022";
        private const string FaintedOnce = "D04_CALL_022b";
        private const string LieToDad = "D04_CALL_032";
        private const string JustTrying = "D04_CALL_033";
        private const string AskLoan = "D04_CALL_034";

        private NarrativeDatabase _db;
        private GameState _state;
        private readonly List<string> _shown = new List<string>();

        [SetUp]
        public void SetUp()
        {
            _db = NarrativeDatabase.LoadFromDirectory(Path.Combine(Application.streamingAssetsPath, "Narrative"));
            _state = new GameState(_db);
            _state.SetInt(GameState.Day, 7);
            _state.SetInt(GameState.Clock, 17 * 60 + 30);
            _state.SetInt(GameState.Money, 50000);
            _state.SetFlag("has_phone_card", true);
            _state.SetFlag("knows_father_loan", true);
            _state.SetFlag("found_mom_money", true);
        }

        private void Call(params string[] picks)
        {
            _shown.Clear();
            var runner = new DialogueRunner(_db, _state);
            runner.OnLineShown += (line, _) => _shown.Add(line.LineId);
            runner.StartScene("D04_CALL");
            int next = 0;
            while (runner.IsRunning)
            {
                if (runner.CurrentKind != DialogueStepKind.Choices) { runner.Advance(); continue; }
                int index = -1;
                for (int i = 0; i < runner.CurrentChoices.Count; i++)
                {
                    if (runner.CurrentChoices[i].Line.LineId == picks[next]) index = i;
                }
                Assert.GreaterOrEqual(index, 0, $"Choice {picks[next]} is not offered");
                next++;
                runner.Choose(index);
            }
        }

        private void AssertEnding(int expected)
        {
            for (int i = 1; i <= 4; i++)
            {
                Assert.AreEqual(i == expected, _state.GetFlag("ending_" + i), $"ending_{i}");
            }
        }

        private void GiveTwoGoodRelations()
        {
            _state.SetInt("rel_baba", 2);
            _state.SetInt("rel_ti", 3);
        }

        [Test]
        public void Pawned_Id_Always_Leads_To_Ending_4()
        {
            GiveTwoGoodRelations();
            _state.SetFlag("pawn_cmt", true);
            _state.SetFlag("ti_will_call", true);
            Call(TiWillCall, FoundJar);
            AssertEnding(4);
            int loan = _shown.IndexOf("D05_E4_001a");
            Assert.Greater(loan, 0);
            Assert.AreEqual("D05_E4_002", _shown[loan + 1]);
            CollectionAssert.Contains(_shown, "D05_E4_005a");
            CollectionAssert.DoesNotContain(_shown, "D04_TI_CALL_001");
        }

        [Test]
        public void Honest_With_Dad_No_Debt_Two_Relations_Is_Ending_1()
        {
            GiveTwoGoodRelations();
            Call(LieToUncle, FineMom, JustTrying);
            AssertEnding(1);
            CollectionAssert.Contains(_shown, "D05_E1_001");
            CollectionAssert.Contains(_shown, "D05_E1_012");
            CollectionAssert.DoesNotContain(_shown, "D05_E1_012a");
        }

        [Test]
        public void Lying_To_Dad_Closes_Ending_1_Even_If_Everything_Else_Is_Perfect()
        {
            GiveTwoGoodRelations();
            _state.SetInt("rel_403", 2);
            Call(TiIsThin, FoundJar, LieToDad);
            AssertEnding(2);
            CollectionAssert.Contains(_shown, "D05_E2_005");
        }

        [Test]
        public void Kind_Broke_Player_Gets_Ending_1_Before_Ending_3()
        {
            _state.SetInt(GameState.Money, 7500);
            _state.SetInt("rel_baba", 6);
            _state.SetInt("rel_403", 2);
            Call(TiIsThin, FoundJar, JustTrying);
            AssertEnding(1);
        }

        [Test]
        public void Broke_With_Only_Baba_Is_Ending_3_And_She_Sees_Through_The_Lie()
        {
            _state.SetInt(GameState.Money, 0);
            _state.SetInt("rel_baba", 5);
            _state.SetFlag("baba_loan", true);
            Call(LieToUncle, FineMom, LieToDad);
            AssertEnding(3);
            CollectionAssert.Contains(_shown, "D05_E3_001a");
            CollectionAssert.Contains(_shown, "D05_E3_004");
        }

        [Test]
        public void Ending_2_Has_Four_Different_Last_Thoughts()
        {
            Call(LieToUncle, FineMom, LieToDad);
            AssertEnding(2);
            CollectionAssert.Contains(_shown, "D05_E2_004");

            SetUp();
            Call(TiIsThin, FineMom, LieToDad);
            AssertEnding(2);
            CollectionAssert.Contains(_shown, "D05_E2_005");

            SetUp();
            GiveTwoGoodRelations();
            _state.SetInt("debt_cotu_meals", 1);
            Call(TiIsThin, FoundJar, JustTrying);
            AssertEnding(2);
            CollectionAssert.Contains(_shown, "D05_E2_006");

            SetUp();
            _state.SetInt("rel_ti", 3);
            Call(TiIsThin, FoundJar, JustTrying);
            AssertEnding(2);
            CollectionAssert.Contains(_shown, "D05_E2_006a");
        }

        [Test]
        public void Ti_Calls_Home_Before_The_Ending_Splits()
        {
            GiveTwoGoodRelations();
            _state.SetFlag("ti_will_call", true);
            _state.SetFlag("seen_ti_bike", true);
            Call(TiWillCall, FoundJar, JustTrying);
            AssertEnding(1);
            CollectionAssert.Contains(_shown, "D04_TI_CALL_005");
            CollectionAssert.Contains(_shown, "D04_TI_CALL_007");
            CollectionAssert.DoesNotContain(_shown, "D04_TI_CALL_006");
            CollectionAssert.DoesNotContain(_shown, "D05_E1_001", "Tùng must not hang up twice");

            SetUp();
            _state.SetFlag("ti_will_call", true);
            Call(TiWillCall, FineMom, LieToDad);
            AssertEnding(2);
            CollectionAssert.Contains(_shown, "D04_TI_CALL_006");
            CollectionAssert.DoesNotContain(_shown, "D04_TI_CALL_005");
            CollectionAssert.DoesNotContain(_shown, "D04_TI_CALL_007");
        }

        [Test]
        public void Asking_About_The_Loan_Opens_Its_Own_Answer_And_Ending_1_Thought()
        {
            _state.SetInt("rel_baba", 4);
            _state.SetInt("rel_403", 2);
            _state.SetFlag("paid_ti_tea", true);
            Call(LieToUncle, FineMom, AskLoan);
            AssertEnding(1);
            Assert.IsTrue(_state.GetFlag("father_loan_admitted"));
            Assert.IsFalse(_state.GetFlag("father_85_revealed"));
            CollectionAssert.DoesNotContain(_shown, "D04_CALL_040");
            CollectionAssert.IsSubsetOf(
                new[] { "D04_CALL_039a", "D04_CALL_039b", "D05_E1_008a", "D05_E1_009a", "D05_E1_012a" }, _shown);
        }

        [Test]
        public void Fainting_Becomes_Something_To_Tell_Mom()
        {
            StringAssert.Contains("flag:fainted", _db.GetLine(FaintedOnce).Condition);
            _state.SetFlag("fainted", true);
            Call(LieToUncle, FaintedOnce, LieToDad);
            Assert.AreEqual(1, _state.GetInt("honesty"));
            int mom = _shown.IndexOf("D04_CALL_028b");
            Assert.AreEqual("D04_CALL_030", _shown[mom + 1]);
        }

        [Test]
        public void Many_Noodles_Choice_Opens_At_Five_Packs()
        {
            _state.SetInt("noodle_count", 5);
            Call(LieToUncle, ManyNoodles, LieToDad);
            Assert.AreEqual(1, _state.GetInt("honesty"));
        }

        [TestCase(18 * 60 + 59, false)]
        [TestCase(19 * 60, true)]
        [TestCase(19 * 60 + 45, true)]
        [TestCase(19 * 60 + 46, false)]
        public void Calling_During_The_News_Gets_Scolded(int clock, bool scolded)
        {
            _state.SetInt(GameState.Clock, clock);
            Call(LieToUncle, FineMom, LieToDad);
            Assert.AreEqual(scolded, _shown.Contains("D04_CALL_002b"));
        }

        [Test]
        public void Ending_Raises_Week_Report_With_Facts_But_No_Total_Score()
        {
            var runner = new DialogueRunner(_db, _state);
            using var router = new NarrativeEventRouter(runner, _state);
            int weekEnded = 0;
            router.OnWeekEnded += () => weekEnded++;
            _state.SetInt("debt_cotu_meals", 1);
            _state.SetInt("debt_cotu_amount", 3000);
            _state.SetFlag("pawn_fan", true);
            runner.StartScene("D05_E2");
            while (runner.IsRunning) runner.Advance();
            Assert.AreEqual(1, weekEnded);

            WeekReport report = WeekReport.Build(_state);
            Assert.AreEqual("Chiến Thần Mì 2 Tôm", report.Title);
            StringAssert.Contains("3.000₫", report.Facts);
            StringAssert.Contains("quạt", report.Facts);
            Assert.IsNotEmpty(report.Remark);
            Assert.IsFalse((report.Facts + report.Remark).IndexOf("điểm", StringComparison.OrdinalIgnoreCase) >= 0);
        }

        [Test]
        public void Meme_Totals_Match_The_Data()
        {
            var memes = new HashSet<string>();
            foreach (DialogueLine line in _db.Lines)
            {
                foreach (string effect in line.Effects.Split(';'))
                {
                    string e = effect.Trim();
                    if (e.StartsWith("album+=", StringComparison.Ordinal)) memes.Add(e.Substring(7));
                }
            }
            memes.Remove(MemeCatalog.RetiredMemeId);
            Assert.AreEqual(MemeCatalog.FullTotal, memes.Count);
        }
    }
}
