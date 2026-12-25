using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>T15: Cô Tư shop 3-meal debt limit, EVT_COTU_SHOUT on 4th meal, debt repayment, and CAL_SHORTFALL.</summary>
    public sealed class ShopAndDebtTests
    {
        private static NarrativeDatabase LoadRealDb()
        {
            string dir = Path.Combine(Application.streamingAssetsPath, "Narrative");
            return NarrativeDatabase.LoadFromDirectory(dir);
        }

        [Test]
        public void CoTu_Allows_Three_Debt_Meals_And_Shouts_On_Fourth()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            var runner = new DialogueRunner(db, state);
            using var router = new NarrativeEventRouter(runner, state);

            // Take 3 debt meals cleanly
            for (int meal = 1; meal <= 3; meal++)
            {
                runner.StartScene("D_COTU");
                runner.Advance(); // D_COTU_001 -> CG:COTU_MENU
                int debtIdx = FindChoiceIndex(runner, "D_COTU_005");
                Assert.GreaterOrEqual(debtIdx, 0, $"Meal {meal}: D_COTU_005 should be visible");
                runner.Choose(debtIdx);
                AdvanceUntilEnd(runner);

                Assert.AreEqual(meal, state.GetInt("debt_cotu_meals"));
                Assert.AreEqual(meal * 3000, state.GetInt("debt_cotu_amount"));
                Assert.IsFalse(state.GetFlag("cotu_shouted"));
            }

            // On 4th attempt: D_COTU_005 is hidden, D_COTU_006 ("ghi thêm một bữa nữa") is visible and triggers EVT_COTU_SHOUT
            int spiritBefore = state.GetInt("spirit");
            runner.StartScene("D_COTU");
            runner.Advance();
            Assert.AreEqual(-1, FindChoiceIndex(runner, "D_COTU_005"));
            int fourthIdx = FindChoiceIndex(runner, "D_COTU_006");
            Assert.GreaterOrEqual(fourthIdx, 0);

            runner.Choose(fourthIdx);

            // Runner seamlessly switched into EVT_COTU_SHOUT_001
            Assert.AreEqual(DialogueStepKind.Line, runner.CurrentKind);
            Assert.AreEqual("EVT_COTU_SHOUT_001", runner.CurrentLine.LineId);
            Assert.IsTrue(state.GetFlag("cotu_shouted"));
            Assert.AreEqual(spiritBefore - 30, state.GetInt("spirit"));
            Assert.AreEqual(3, state.GetInt("debt_cotu_meals"));

            AdvanceUntilEnd(runner);
            Assert.AreEqual(DialogueStepKind.Ended, runner.CurrentKind);
        }

        [Test]
        public void CoTu_Pay_Debt_Resolves_Variable_Text_Clears_Debt_And_Gives_Egg()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            state.SetInt("debt_cotu_meals", 2);
            state.SetInt("debt_cotu_amount", 6000);
            state.SetInt("hunger", 50);

            var runner = new DialogueRunner(db, state);
            runner.StartScene("D_COTU");
            runner.Advance();

            int payIdx = FindChoiceIndex(runner, "D_COTU_007");
            Assert.GreaterOrEqual(payIdx, 0);
            StringAssert.Contains("6.000đ", runner.CurrentChoices[payIdx].Text);

            runner.Choose(payIdx);
            AdvanceUntilEnd(runner);

            Assert.AreEqual(444000, state.GetInt("money"));
            Assert.AreEqual(0, state.GetInt("debt_cotu_meals"));
            Assert.AreEqual(0, state.GetInt("debt_cotu_amount"));
            Assert.AreEqual(70, state.GetInt("hunger")); // +20 egg reward
        }

        [Test]
        public void Cal_Shortfall_Adds_Debt_Below_Limit_And_Shouts_At_Limit()
        {
            NarrativeDatabase db = LoadRealDb();
            var state = new GameState(db);
            var runner = new DialogueRunner(db, state);
            using var router = new NarrativeEventRouter(runner, state);

            // T_CAL_TUE_002 triggers CAL_SHORTFALL immediately on line show (before advancing into T_CAL_WED)
            state.SetInt("money", 10000);
            runner.StartScene("T_CAL_TUE");
            Assert.AreEqual(1, state.GetInt("debt_cotu_meals"));
            Assert.AreEqual(5000, state.GetInt("debt_cotu_amount"));
            Assert.IsFalse(state.GetFlag("cotu_shouted"));

            // Advance into T_CAL_WED -> triggers 2nd CAL_SHORTFALL
            runner.Advance();
            Assert.AreEqual(2, state.GetInt("debt_cotu_meals"));
            Assert.AreEqual(10000, state.GetInt("debt_cotu_amount"));
            Assert.IsFalse(state.GetFlag("cotu_shouted"));

            // Already at 3 meals -> Cô Tư shouts inside the calendar, and the week still reaches Sunday
            state.SetInt("debt_cotu_meals", 3);
            state.SetInt("money", 0);
            runner.StartScene("T_CAL_FRI");
            runner.Advance();
            Assert.AreEqual("T_CAL_FRI_004", runner.CurrentLine.LineId);
            Assert.IsTrue(state.GetFlag("cotu_shouted"));
            Assert.AreEqual(3, state.GetInt("debt_cotu_meals"));
            while (runner.IsRunning) runner.Advance();
            Assert.AreEqual(7, state.GetInt("day"));
        }

        private static int FindChoiceIndex(DialogueRunner runner, string lineId)
        {
            for (int i = 0; i < runner.CurrentChoices.Count; i++)
            {
                if (runner.CurrentChoices[i].Line.LineId == lineId) return i;
            }
            return -1;
        }

        private static void AdvanceUntilEnd(DialogueRunner runner)
        {
            for (int i = 0; i < 60 && runner.CurrentKind == DialogueStepKind.Line; i++)
            {
                runner.Advance();
            }
        }
    }
}
