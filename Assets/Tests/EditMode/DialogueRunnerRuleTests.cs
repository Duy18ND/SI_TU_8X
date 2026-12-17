using System.Collections.Generic;
using NUnit.Framework;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>T11: §3.3 runner rules on small synthetic scenes.</summary>
    public sealed class DialogueRunnerRuleTests
    {
        [Test]
        public void Jump_Applies_Effects_Without_Showing()
        {
            var db = TestData.Db(
                "S_001,S,NARRATOR,JUMP,,,rel_baba+=1,S_002,,,,,,,\n" +
                "S_002,S,BA_BA,LINE,Xin chào.,,,END,,,,,,,\n");
            var state = new GameState(db);
            var runner = new DialogueRunner(db, state);
            var shown = new List<string>();
            runner.OnLineShown += (l, t) => shown.Add(l.LineId);

            runner.StartScene("S");
            CollectionAssert.AreEqual(new[] { "S_002" }, shown);
            Assert.AreEqual(1, state.GetInt("rel_baba"));
        }

        [Test]
        public void False_Condition_Goes_To_Else_Without_Effects()
        {
            var db = TestData.Db(
                "S_001,S,BA_BA,LINE,A,flag:got_baba_tip,money-=5,S_002,S_003,,,,,,\n" +
                "S_002,S,BA_BA,LINE,B,,,END,,,,,,,\n" +
                "S_003,S,BA_BA,LINE,C,,,END,,,,,,,\n");
            var state = new GameState(db);
            var runner = new DialogueRunner(db, state);
            runner.StartScene("S");
            Assert.AreEqual("S_003", runner.CurrentLine.LineId);
            Assert.AreEqual(450000, state.GetInt("money"));
        }

        [Test]
        public void False_Condition_Without_Else_Skips_To_Next()
        {
            var db = TestData.Db(
                "S_001,S,BA_BA,LINE,A,flag:got_baba_tip,money-=5,S_002,,,,,,,\n" +
                "S_002,S,BA_BA,LINE,B,,,END,,,,,,,\n");
            var state = new GameState(db);
            var runner = new DialogueRunner(db, state);
            runner.StartScene("S");
            Assert.AreEqual("S_002", runner.CurrentLine.LineId);
            Assert.AreEqual(450000, state.GetInt("money"));
        }

        [Test]
        public void Effects_Apply_When_Line_Is_Shown_Before_Advance()
        {
            var db = TestData.Db("S_001,S,BA_BA,LINE,A,,money-=5,END,,,,,,,\n");
            var state = new GameState(db);
            var runner = new DialogueRunner(db, state);
            runner.StartScene("S");
            Assert.AreEqual(DialogueStepKind.Line, runner.CurrentKind);
            Assert.AreEqual(449995, state.GetInt("money"));
        }

        [Test]
        public void Timed_Choice_Default_And_Time_Limit()
        {
            var db = TestData.Db(
                "S_001,S,BA_BA,LINE,Q,,,CG:G,,,,,,,\n" +
                "S_002,S,TUNG,CHOICE,A,,rel_ti+=1,S_004,,G,8,,,,\n" +
                "S_003,S,TUNG,CHOICE,B,,rel_ti-=1,S_004,,G,,1,,,\n" +
                "S_004,S,BA_BA,LINE,Done,,,END,,,,,,,\n");
            var state = new GameState(db);
            var runner = new DialogueRunner(db, state);
            runner.StartScene("S");
            runner.Advance();
            Assert.AreEqual(DialogueStepKind.Choices, runner.CurrentKind);
            Assert.AreEqual(8f, runner.CurrentChoiceTimeLimit);
            Assert.IsTrue(runner.ChooseDefault());
            Assert.AreEqual(-1, state.GetInt("rel_ti"));
            Assert.AreEqual("S_004", runner.CurrentLine.LineId);
        }

        [Test]
        public void Next_Id_Into_Another_Scene_Continues()
        {
            var db = TestData.Db(
                "A_001,A,BA_BA,LINE,One,,,B_001,,,,,,,\n" +
                "B_001,B,BA_BA,LINE,Two,,,END,,,,,,,\n");
            var runner = new DialogueRunner(db, new GameState(db));
            string ended = null;
            runner.OnSceneEnded += s => ended = s;

            runner.StartScene("A");
            runner.Advance();
            Assert.AreEqual("B_001", runner.CurrentLine.LineId);
            Assert.AreEqual("B", runner.CurrentSceneId);
            runner.Advance();
            Assert.AreEqual("B", ended);
        }

        [Test]
        public void Variables_In_Text_Use_Dot_Thousand_Separator()
        {
            var db = TestData.Db("S_001,S,BA_BA,LINE,Nợ {debt_cotu_amount}đ.,,,END,,,,,,,\n");
            var state = new GameState(db);
            state.SetInt("debt_cotu_amount", 12000);
            var runner = new DialogueRunner(db, state);
            runner.StartScene("S");
            Assert.AreEqual("Nợ 12.000đ.", runner.CurrentText);
        }

        [TestCase(0, "0")]
        [TestCase(999, "999")]
        [TestCase(1000, "1.000")]
        [TestCase(450000, "450.000")]
        [TestCase(1234567, "1.234.567")]
        [TestCase(-12000, "-12.000")]
        public void FormatNumber(int value, string expected)
        {
            Assert.AreEqual(expected, DialogueRunner.FormatNumber(value));
        }

        [Test]
        public void Events_Are_Forwarded_After_Line_Is_Ready_And_Builtins_Apply()
        {
            var db = TestData.Db(
                "S_001,S,BA_BA,LINE,A,,event:NIGHT; event:END_DEMO_OR_CONTINUE; goto:LOC_XOMTRO,END,,,,,,,\n");
            var state = new GameState(db);
            state.AddItem("item_fan");
            var runner = new DialogueRunner(db, state);
            var log = new List<string>();
            runner.OnNarrativeEvent += e => log.Add("event:" + e + "@" + runner.CurrentKind);
            runner.OnGoto += g => log.Add("goto:" + g);

            runner.StartScene("S");

            // NIGHT is builtin: hunger -10, spirit +15 with the fan; not forwarded.
            Assert.AreEqual(50, state.GetInt("hunger"));
            Assert.AreEqual(85, state.GetInt("spirit"));
            CollectionAssert.AreEqual(new[] { "event:END_DEMO_OR_CONTINUE@Line", "goto:LOC_XOMTRO" }, log);
        }

        [Test]
        public void Missing_Choice_Option_Throws()
        {
            var db = TestData.Db(
                "S_001,S,BA_BA,LINE,Q,,,CG:G,,,,,,,\n" +
                "S_002,S,TUNG,CHOICE,A,flag:pawn_fan,,END,,G,,,,,\n");
            var runner = new DialogueRunner(db, new GameState(db));
            runner.StartScene("S");
            Assert.Throws<NarrativeDataException>(() => runner.Advance());
        }

        [Test]
        public void Infinite_Jump_Loop_Is_Detected()
        {
            var db = TestData.Db(
                "S_001,S,NARRATOR,JUMP,,,,S_002,,,,,,,\n" +
                "S_002,S,NARRATOR,JUMP,,,,S_001,,,,,,,\n");
            var runner = new DialogueRunner(db, new GameState(db));
            Assert.Throws<NarrativeDataException>(() => runner.StartScene("S"));
        }

        [Test]
        public void Listener_May_Start_New_Scene_From_Scene_Ended()
        {
            var db = TestData.Db(
                "A_001,A,BA_BA,LINE,One,,,END,,,,,,,\n" +
                "B_001,B,BA_BA,LINE,Two,,,END,,,,,,,\n");
            var runner = new DialogueRunner(db, new GameState(db));
            var shown = new List<string>();
            runner.OnLineShown += (l, t) => shown.Add(l.LineId);
            runner.OnSceneEnded += s => { if (s == "A") runner.StartScene("B"); };

            runner.StartScene("A");
            runner.Advance();
            CollectionAssert.AreEqual(new[] { "A_001", "B_001" }, shown);
            Assert.AreEqual("B_001", runner.CurrentLine.LineId);
        }
    }
}
