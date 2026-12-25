using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    public sealed class WeekCastTests
    {
        private static GameState State(int day = 1, bool tiWillCall = false, int relTi = 0, int rel403 = 0)
        {
            var db = NarrativeDatabase.LoadFromDirectory(Path.Combine(Application.streamingAssetsPath, "Narrative"));
            var state = new GameState(db);
            state.SetInt(GameState.Day, day);
            state.SetFlag("ti_will_call", tiWillCall);
            state.SetInt("rel_ti", relTi);
            state.SetInt("rel_403", rel403);
            return state;
        }

        [Test]
        public void DayOne_NobodyIsOnStage()
        {
            WeekCastPlan plan = WeekCast.Evaluate(State(relTi: 5, rel403: 2), null, null);

            Assert.AreEqual(TiPlace.Hidden, plan.Ti);
            Assert.IsFalse(plan.NeighboursInYard);
            Assert.IsFalse(plan.LoNoon);
        }

        [Test]
        public void Sunday_TiWaitsAtTheBooth_OnlyIfHeAgreedToCall()
        {
            Assert.AreEqual(TiPlace.Booth, WeekCast.Evaluate(State(7, true), "D04_PREP", WeekCast.LocationStreet).Ti);
            Assert.AreEqual(TiPlace.Hidden, WeekCast.Evaluate(State(7, false), "D04_PREP", WeekCast.LocationStreet).Ti);
            Assert.AreEqual(TiPlace.Hidden, WeekCast.Evaluate(State(6, true), "D04_PREP", WeekCast.LocationStreet).Ti);
        }

        [Test]
        public void AfterAnEnding_TiLeavesTheBooth()
        {
            GameState state = State(7, true);
            state.SetFlag("ending_2", true);

            Assert.AreEqual(TiPlace.Hidden, WeekCast.Evaluate(state, "D05_E2", WeekCast.LocationYard).Ti);
        }

        [Test]
        public void DinnerEnding_MovesCastToTheYard_ByRelation()
        {
            GameState state = State(7, true, relTi: 2, rel403: 2);

            WeekCastPlan atBooth = WeekCast.Evaluate(state, WeekCast.DinnerEndingScene, WeekCast.LocationStreet);
            WeekCastPlan atDinner = WeekCast.Evaluate(state, WeekCast.DinnerEndingScene, WeekCast.LocationYard);

            Assert.AreEqual(TiPlace.Booth, atBooth.Ti);
            Assert.IsFalse(atBooth.NeighboursInYard);
            Assert.AreEqual(TiPlace.Yard, atDinner.Ti);
            Assert.IsTrue(atDinner.NeighboursInYard);
        }

        [Test]
        public void DinnerEnding_ColdRelationsStayAway()
        {
            WeekCastPlan plan = WeekCast.Evaluate(State(7, true, relTi: 1, rel403: 1),
                WeekCast.DinnerEndingScene, WeekCast.LocationYard);

            Assert.AreEqual(TiPlace.Hidden, plan.Ti);
            Assert.IsFalse(plan.NeighboursInYard);
        }

        [Test]
        public void LoBench_IsTheNoonCast()
        {
            Assert.IsTrue(WeekCast.Evaluate(State(4), "D03_BENCH", WeekCast.LocationLoBench).LoNoon);
            Assert.IsFalse(WeekCast.Evaluate(State(4), "D03_LO", WeekCast.LocationLo).LoNoon);
        }
    }
}
