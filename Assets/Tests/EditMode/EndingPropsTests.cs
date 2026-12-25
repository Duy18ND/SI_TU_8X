using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    public sealed class EndingPropsTests
    {
        private static NarrativeDatabase Db() =>
            NarrativeDatabase.LoadFromDirectory(Path.Combine(Application.streamingAssetsPath, "Narrative"));

        private static GameState State(int relTi = 0, int rel403 = 0, int relBaBa = 0, int noodles = 0)
        {
            var state = new GameState(Db());
            state.SetInt("rel_ti", relTi);
            state.SetInt("rel_403", rel403);
            state.SetInt("rel_baba", relBaBa);
            state.SetInt("noodle_count", noodles);
            return state;
        }

        private static EndingPropsPlan Dinner(GameState state) =>
            EndingProps.Evaluate(state, WeekCast.DinnerEndingScene, WeekCast.LocationYard, false);

        private static EndingPropsPlan Room(GameState state, bool certificate = false) =>
            EndingProps.Evaluate(state, EndingProps.NoodleEndingScene, WeekCast.LocationRoom404, certificate);

        [Test]
        public void Dinner_EveryoneCame()
        {
            EndingPropsPlan plan = Dinner(State(relTi: 2, rel403: 2, relBaBa: 2, noodles: 3));

            Assert.IsTrue(plan.Dinner);
            Assert.AreEqual(4, plan.Bowls);
            Assert.IsTrue(plan.TofuAndSoup);
            Assert.IsTrue(plan.Teapot);
            Assert.IsFalse(plan.SpareChopsticks);
            Assert.AreEqual(0, plan.NoodleFloors);
        }

        [Test]
        public void Dinner_ColdRelations_LeaveOnlyASparePair()
        {
            EndingPropsPlan plan = Dinner(State(relTi: 1, rel403: 1, relBaBa: 1));

            Assert.IsTrue(plan.Dinner);
            Assert.AreEqual(1, plan.Bowls);
            Assert.IsFalse(plan.TofuAndSoup);
            Assert.IsFalse(plan.Teapot);
            Assert.IsTrue(plan.SpareChopsticks);
        }

        [Test]
        public void NothingBeforeTheGoto_OrInOtherScenes()
        {
            GameState state = State(noodles: 5);

            Assert.IsFalse(EndingProps.Evaluate(state, "D05_E1", WeekCast.LocationStreet, false).Dinner);
            Assert.AreEqual(0, EndingProps.Evaluate(state, "D05_E3", WeekCast.LocationRoom404, true).NoodleFloors);
            Assert.IsFalse(EndingProps.Evaluate(state, "D05_E3", WeekCast.LocationRoom404, true).Certificate);
            Assert.IsFalse(EndingProps.Evaluate(state, null, null, false).Dinner);
        }

        [TestCase(0, 0)]
        [TestCase(3, 3)]
        [TestCase(10, 10)]
        [TestCase(25, 10)]
        public void NoodleTower_OneFloorPerPack_UpToTen(int noodles, int floors)
        {
            Assert.AreEqual(floors, Room(State(noodles: noodles)).NoodleFloors);
        }

        [Test]
        public void Certificate_GoesUpOnItsLine_AndStaysForTheScene()
        {
            Assert.IsFalse(EndingProps.CertificateUp(false, "D05_E2", "D05_E2_002"));
            Assert.IsTrue(EndingProps.CertificateUp(false, "D05_E2", EndingProps.CertificateLine));
            Assert.IsTrue(EndingProps.CertificateUp(true, "D05_E2", "D05_E2_004"));
            Assert.IsTrue(EndingProps.CertificateUp(true, "D05_E2", null));
            Assert.IsFalse(EndingProps.CertificateUp(true, "D05_E1", null));
            Assert.IsTrue(Room(State(noodles: 1), certificate: true).Certificate);
        }

        [Test]
        public void TheSceneData_StillHasTheseRows()
        {
            NarrativeDatabase db = Db();

            Assert.AreEqual(EndingProps.NoodleEndingScene, db.GetLine(EndingProps.CertificateLine).SceneId);
            StringAssert.Contains("BẰNG KHEN", db.GetLine(EndingProps.CertificateLine).TextVi);
        }
    }
}
