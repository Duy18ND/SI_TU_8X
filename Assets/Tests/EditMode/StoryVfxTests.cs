using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>Which effect is on at which story moment; the drawing itself needs Play Mode.</summary>
    public sealed class StoryVfxTests
    {
        private NarrativeDatabase _db;
        private GameState _state;

        [SetUp]
        public void SetUp()
        {
            _db = NarrativeDatabase.LoadFromDirectory(Path.Combine(Application.streamingAssetsPath, "Narrative"));
            _state = new GameState(_db);
        }

        private StoryEffects At(string scene, string line, string place = WeekCast.LocationRoom404) =>
            StoryVfx.Evaluate(_state, scene, line, place);

        [Test]
        public void Nothing_Is_On_While_Walking()
        {
            Assert.AreEqual(StoryEffects.None, At(null, null));
            Assert.AreEqual(StoryEffects.None, At("D_BABA", "D_BABA_001"));
        }

        [Test]
        public void Rain_Falls_From_The_First_Line_Through_Choices_To_The_Last_Thought()
        {
            Assert.AreEqual(StoryEffects.RoofLeak, At("D03_RAIN", "D03_RAIN_001"));
            Assert.AreEqual(StoryEffects.RoofLeak, At("D03_RAIN", null));
            Assert.AreEqual(StoryEffects.RoofLeak, At("D03_ROOM403", "D03_ROOM403_025"));
            Assert.AreEqual(StoryEffects.None, At("D03_ROOM403", "D03_ROOM403_024"));
            Assert.AreEqual(StoryEffects.None, At("T_CAL_FRI", "T_CAL_FRI_001"));
        }

        [Test]
        public void Room_Is_Dark_Only_Until_The_Mini_Game()
        {
            Assert.AreEqual(StoryEffects.None, At("D03_BREAKER", "D03_BREAKER_004"));
            Assert.AreEqual(StoryEffects.PowerCut, At("D03_BREAKER", "D03_BREAKER_008"));
            Assert.AreEqual(StoryEffects.PowerCut, At("D03_BREAKER", "D03_BREAKER_010"));
            Assert.AreEqual(StoryEffects.None, At("D03_BREAKER_OK", "D03_BREAKER_OK_001"));
        }

        [Test]
        public void Cassette_Is_Silent_Until_Ti_Fixes_It()
        {
            Assert.AreEqual(StoryEffects.Radio | StoryEffects.RadioSilent, At("D04_SAT", "D04_SAT_004"));
            Assert.AreEqual(StoryEffects.Radio | StoryEffects.RadioMusic, At("D04_SAT", StoryVfx.RadioFixedLine));
            Assert.AreEqual(StoryEffects.Radio | StoryEffects.RadioMusic, At("D04_SAT", "D04_SAT_012"));
            Assert.AreEqual(StoryEffects.None, At("D04_PREP", "D04_PREP_001", WeekCast.LocationStreet));
        }

        [Test]
        public void Ti_Stands_In_His_Old_Room_Only_While_Fixing_The_Radio()
        {
            Assert.AreEqual(TiPlace.Room404, WeekCast.Evaluate(_state, "D04_SAT", WeekCast.LocationRoom404).Ti);
            Assert.AreEqual(TiPlace.Hidden, WeekCast.Evaluate(_state, "D03_RAIN", WeekCast.LocationRoom404).Ti);
        }

        [Test]
        public void Soup_Steams_Only_When_Room_403_Brought_It()
        {
            Assert.AreEqual(StoryEffects.None, At("D05_E1", "D05_E1_007", WeekCast.LocationYard));
            _state.SetInt("rel_403", 2);
            Assert.AreEqual(StoryEffects.DinnerSteam, At("D05_E1", "D05_E1_007", WeekCast.LocationYard));
        }

        [TestCase("T_CAL_TUE_001", StoryBurst.PaperScraps)]
        [TestCase("D05_E1_010", StoryBurst.PaperScraps)]
        [TestCase("D03_RAIN_001", StoryBurst.Lightning)]
        [TestCase("D05_E2_003", StoryBurst.Confetti)]
        [TestCase("D03_RAIN_002", StoryBurst.None)]
        [TestCase(null, StoryBurst.None)]
        public void Bursts_Belong_To_Their_Line(string line, StoryBurst expected)
        {
            Assert.AreEqual(expected, StoryVfx.BurstFor(line));
            if (line != null) Assert.IsNotNull(_db.GetLine(line), $"{line} is not in the CSV");
        }

        [Test]
        public void Kitchen_Steam_And_Sunbeams_Follow_The_Clock()
        {
            Assert.IsTrue(StoryVfx.IsKitchenHot(12 * 60));
            Assert.IsFalse(StoryVfx.IsKitchenHot(23 * 60));
            Assert.IsTrue(StoryVfx.HasSunbeams(12 * 60));
            Assert.IsFalse(StoryVfx.HasSunbeams(20 * 60));
        }
    }
}
