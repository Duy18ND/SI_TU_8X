using NUnit.Framework;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>T10: every example from NARRATIVE_DATA_SCHEMA.md §6 plus edge cases.</summary>
    public sealed class ConditionEvaluatorTests
    {
        [Test]
        public void Empty_Condition_Is_True()
        {
            var s = TestData.State();
            Assert.IsTrue(ConditionEvaluator.Evaluate("", s));
            Assert.IsTrue(ConditionEvaluator.Evaluate("   ", s));
            Assert.IsTrue(ConditionEvaluator.Evaluate("true", s));
        }

        [Test]
        public void Money_Comparison()
        {
            var s = TestData.State();
            Assert.IsTrue(ConditionEvaluator.Evaluate("money>=1000", s));
            s.SetInt("money", 999);
            Assert.IsFalse(ConditionEvaluator.Evaluate("money>=1000", s));
        }

        [Test]
        public void Flag_And_Negated_Flag()
        {
            var s = TestData.State();
            const string cond = "flag:got_baba_tip && !flag:late_after_17h";
            Assert.IsFalse(ConditionEvaluator.Evaluate(cond, s));
            s.SetFlag("got_baba_tip", true);
            Assert.IsTrue(ConditionEvaluator.Evaluate(cond, s));
            s.SetFlag("late_after_17h", true);
            Assert.IsFalse(ConditionEvaluator.Evaluate(cond, s));
        }

        [Test]
        public void Variable_On_Right_Hand_Side()
        {
            var s = TestData.State();
            const string cond = "debt_cotu_meals>0 && money>=debt_cotu_amount";
            Assert.IsFalse(ConditionEvaluator.Evaluate(cond, s));
            s.SetInt("debt_cotu_meals", 2);
            s.SetInt("debt_cotu_amount", 6000);
            Assert.IsTrue(ConditionEvaluator.Evaluate(cond, s));
            s.SetInt("money", 5999);
            Assert.IsFalse(ConditionEvaluator.Evaluate(cond, s));
        }

        [Test]
        public void Item_Check()
        {
            var s = TestData.State();
            const string cond = "item:item_fan && !flag:pawn_fan";
            Assert.IsFalse(ConditionEvaluator.Evaluate(cond, s));
            s.AddItem("item_fan");
            Assert.IsTrue(ConditionEvaluator.Evaluate(cond, s));
        }

        [Test]
        public void Clock_Literal_Hh_Mm()
        {
            var s = TestData.State();
            Assert.IsFalse(ConditionEvaluator.Evaluate("clock>17:00", s));
            s.SetInt("clock", 1021);
            Assert.IsTrue(ConditionEvaluator.Evaluate("clock>17:00", s));
            s.SetInt("clock", 1020);
            Assert.IsFalse(ConditionEvaluator.Evaluate("clock>17:00", s));
            Assert.IsTrue(ConditionEvaluator.Evaluate("clock==17:00", s));
        }

        [Test]
        public void Ending3_Condition()
        {
            var s = TestData.State();
            const string cond = "money<=10000 && rel_baba>=5";
            s.SetInt("money", 10000);
            s.SetInt("rel_baba", 5);
            Assert.IsTrue(ConditionEvaluator.Evaluate(cond, s));
            s.SetInt("rel_baba", 4);
            Assert.IsFalse(ConditionEvaluator.Evaluate(cond, s));
        }

        [Test]
        public void And_Binds_Tighter_Than_Or()
        {
            var s = TestData.State();
            // false && false || true  ==> (false && false) || true ==> true
            Assert.IsTrue(ConditionEvaluator.Evaluate("flag:got_lost_nhon && flag:pawn_fan || money>0", s));
            // true || false && false ==> true || (false && false) ==> true
            Assert.IsTrue(ConditionEvaluator.Evaluate("money>0 || flag:got_lost_nhon && flag:pawn_fan", s));
            // false || true && false ==> false || false ==> false
            Assert.IsFalse(ConditionEvaluator.Evaluate("flag:got_lost_nhon || money>0 && flag:pawn_fan", s));
        }

        [Test]
        public void All_Operators()
        {
            var s = TestData.State(); // rel_baba = 0
            Assert.IsTrue(ConditionEvaluator.Evaluate("rel_baba==0", s));
            Assert.IsTrue(ConditionEvaluator.Evaluate("rel_baba!=1", s));
            Assert.IsTrue(ConditionEvaluator.Evaluate("rel_baba<1", s));
            Assert.IsTrue(ConditionEvaluator.Evaluate("rel_baba>-1", s));
            Assert.IsTrue(ConditionEvaluator.Evaluate("rel_baba<=0", s));
            Assert.IsTrue(ConditionEvaluator.Evaluate("rel_baba>=0", s));
            Assert.IsTrue(ConditionEvaluator.Evaluate(" rel_baba == 0 ", s));
        }

        [Test]
        public void Quest_Done_Check()
        {
            var s = TestData.State();
            Assert.IsFalse(ConditionEvaluator.Evaluate("quest:done:Q01_A_ASK_BABA", s));
            s.StartQuest("Q01_A_ASK_BABA");
            Assert.IsFalse(ConditionEvaluator.Evaluate("quest:done:Q01_A_ASK_BABA", s));
            s.CompleteQuest("Q01_A_ASK_BABA");
            Assert.IsTrue(ConditionEvaluator.Evaluate("quest:done:Q01_A_ASK_BABA", s));
        }

        [Test]
        public void Parentheses_Are_Rejected()
        {
            Assert.Throws<NarrativeDataException>(() => ConditionEvaluator.Compile("(money>0)"));
        }

        [TestCase("money=1000")]
        [TestCase("money>=")]
        [TestCase("flag:")]
        [TestCase("&& money>0")]
        [TestCase("!!flag:pawn_fan")]
        [TestCase("money>=abc def")]
        public void Malformed_Conditions_Throw(string condition)
        {
            Assert.Throws<NarrativeDataException>(() => ConditionEvaluator.Compile(condition));
        }

        [Test]
        public void Unknown_Variable_Throws_On_Evaluate()
        {
            var s = TestData.State();
            Assert.Throws<NarrativeDataException>(() => ConditionEvaluator.Evaluate("nope>1", s));
            Assert.Throws<NarrativeDataException>(() => ConditionEvaluator.Evaluate("flag:nope", s));
        }
    }
}
