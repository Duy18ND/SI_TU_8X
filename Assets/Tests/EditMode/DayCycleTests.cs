using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>TM8 + TM9: running clock, story ceilings, hunger / faint / collapse, daylight curve, street bumps.</summary>
    public sealed class DayCycleTests
    {
        private NarrativeDatabase _db;
        private GameState _state;

        [SetUp]
        public void SetUp()
        {
            _db = NarrativeDatabase.LoadFromDirectory(Path.Combine(Application.streamingAssetsPath, "Narrative"));
            _state = new GameState(_db);
        }

        private void PlayScene(string sceneId, int choice = 0)
        {
            var runner = new DialogueRunner(_db, _state);
            runner.StartScene(sceneId);
            while (runner.IsRunning)
            {
                if (runner.CurrentKind == DialogueStepKind.Choices) runner.Choose(choice);
                else runner.Advance();
            }
        }

        // ---------- E1 ----------

        [Test]
        public void Clock_Runs_One_Game_Minute_Per_Twelve_Real_Seconds()
        {
            var clock = new StoryClock(_state);
            for (int i = 0; i < 60 * 60; i++) clock.Tick(1f / 60f); // one real minute at 60 fps

            Assert.That(_state.GetInt(GameState.Clock), Is.InRange(934, 935));
        }

        [Test]
        public void Clock_Drains_Hunger_And_Spirit_At_The_Same_Rate_As_Event_Time()
        {
            new StoryClock(_state).Tick(12f * 40f);

            Assert.AreEqual(970, _state.GetInt(GameState.Clock));
            Assert.AreEqual(56, _state.GetInt(GameState.Hunger));
            Assert.AreEqual(68, _state.GetInt(GameState.Spirit));
        }

        // ---------- E2 ----------

        [Test]
        public void Clock_Stands_Still_At_The_Act1_Ceiling_Without_Starving_The_Player()
        {
            var clock = new StoryClock(_state);
            clock.Tick(12f * 1000f);
            Assert.AreEqual(StoryClockRules.Act1Ceiling, _state.GetInt(GameState.Clock));

            int hunger = _state.GetInt(GameState.Hunger);
            clock.Tick(12f * 1000f);
            Assert.AreEqual(StoryClockRules.Act1Ceiling, _state.GetInt(GameState.Clock));
            Assert.AreEqual(hunger, _state.GetInt(GameState.Hunger));
        }

        [Test]
        public void Ceiling_Moves_With_The_Story_On_Day_One()
        {
            Assert.AreEqual(18 * 60 + 30, StoryClockRules.GetCeiling(_state));
            _state.SetFlag("reached_xomtro", true);
            Assert.AreEqual(20 * 60 + 45, StoryClockRules.GetCeiling(_state));
            _state.CompleteQuest("Q02_C_CLEAN_404");
            Assert.AreEqual(23 * 60, StoryClockRules.GetCeiling(_state));
        }

        [Test]
        public void Event_Time_Never_Passes_The_Ceiling_So_Nine_PM_Is_Never_A_Step_Back()
        {
            _state.SetFlag("reached_xomtro", true);
            _state.SetFlag("rented_404", true);
            _state.SetInt(GameState.Clock, 20 * 60 + 40);
            _state.SetInt("clean_count", 6);

            PlayScene("D02_CLEAN_NOODLE");
            PlayScene("D02_USE_MONEY");
            Assert.AreEqual(20 * 60 + 45, _state.GetInt(GameState.Clock));

            PlayScene("D02_CLEAN_SOCKS"); // eighth item: story jumps to 21:00
            Assert.AreEqual(21 * 60, _state.GetInt(GameState.Clock));
        }

        [Test]
        public void Every_Story_Jump_In_Hoi3_And_Hoi4_Moves_Forward_From_Its_Ceiling()
        {
            _state.SetInt(GameState.Day, 4);
            Assert.Less(StoryClockRules.GetCeiling(_state), 11 * 60 + 30);
            _state.CompleteQuest("Q03_B_MEET_TI");
            Assert.Less(StoryClockRules.GetCeiling(_state), 13 * 60);
            _state.CompleteQuest("Q03_C_BENCH_TALK");
            Assert.Less(StoryClockRules.GetCeiling(_state), 21 * 60);
            _state.StartQuest("Q03_E_BREAKER");
            Assert.Greater(StoryClockRules.GetCeiling(_state), 21 * 60);
        }

        // ---------- B1-B3 ----------

        [Test]
        public void Hungry_Below_25_Cannot_Run()
        {
            _state.SetInt(GameState.Hunger, 25);
            Assert.IsFalse(SurvivalRules.IsTooHungryToRun(_state));
            _state.SetInt(GameState.Hunger, 24);
            Assert.IsTrue(SurvivalRules.IsTooHungryToRun(_state));
        }

        [Test]
        public void Faint_Happens_Once_Per_Day_And_Costs_A_Meal()
        {
            _state.SetInt(GameState.Hunger, 10);
            Assert.IsNull(SurvivalRules.GetPendingScene(_state));
            _state.SetInt(GameState.Hunger, 9);
            Assert.AreEqual(SurvivalRules.FaintScene, SurvivalRules.GetPendingScene(_state));

            PlayScene(SurvivalRules.FaintScene);
            Assert.IsTrue(_state.GetFlag("fainted"));
            Assert.AreEqual(447000, _state.GetInt(GameState.Money));
            Assert.AreEqual(46, _state.GetInt(GameState.Hunger)); // 9 - 3 (30 min) + 40
            Assert.AreEqual(960, _state.GetInt(GameState.Clock));

            _state.SetInt(GameState.Hunger, 0);
            Assert.IsNull(SurvivalRules.GetPendingScene(_state), "Only once per played day");
            _state.SetInt(GameState.Day, 4);
            Assert.AreEqual(SurvivalRules.FaintScene, SurvivalRules.GetPendingScene(_state));
        }

        [Test]
        public void Faint_Without_Money_Goes_On_The_Tab_And_With_A_Full_Tab_Linh_Feeds_Him_For_Free()
        {
            _state.SetInt(GameState.Money, 2999);
            _state.SetInt("debt_cotu_meals", 2);
            _state.SetInt("debt_cotu_amount", 6000);
            PlayScene(SurvivalRules.FaintScene);
            Assert.AreEqual(3, _state.GetInt("debt_cotu_meals"));
            Assert.AreEqual(9000, _state.GetInt("debt_cotu_amount"));

            PlayScene(SurvivalRules.FaintScene);
            Assert.AreEqual(3, _state.GetInt("debt_cotu_meals"));
            Assert.AreEqual(9000, _state.GetInt("debt_cotu_amount"));
            Assert.AreEqual(2999, _state.GetInt(GameState.Money));
        }

        [Test]
        public void Collapse_Shows_The_Fake_Game_Over_Only_Once()
        {
            _state.SetInt(GameState.Spirit, 0);
            Assert.AreEqual(SurvivalRules.CollapseScene, SurvivalRules.GetPendingScene(_state));

            var runner = new DialogueRunner(_db, _state);
            runner.StartScene(SurvivalRules.CollapseScene);
            Assert.AreEqual("EVT_COLLAPSE_001", runner.CurrentLine.LineId);
            while (runner.IsRunning) runner.Advance();
            Assert.AreEqual(20, _state.GetInt(GameState.Spirit));
            Assert.AreEqual(990, _state.GetInt(GameState.Clock));

            runner.StartScene(SurvivalRules.CollapseScene);
            Assert.AreEqual("EVT_COLLAPSE_003", runner.CurrentLine.LineId);
        }

        [Test]
        public void Nothing_Interrupts_The_First_Night_After_Moms_Jar()
        {
            _state.SetInt(GameState.Hunger, 0);
            _state.SetInt(GameState.Spirit, 0);
            _state.SetFlag("found_mom_money", true);
            Assert.IsNull(SurvivalRules.GetPendingScene(_state));

            _state.SetInt(GameState.Day, 4);
            Assert.IsNotNull(SurvivalRules.GetPendingScene(_state));
        }

        // ---------- B4-B5 ----------

        [Test]
        public void Bikes_Only_Clip_A_Player_Sprinting_Across_Their_Nose()
        {
            Assert.IsTrue(StreetBumpRules.IsBump(1.2f, 0.3f, 6f, 6f, 2.8f, 0.1f));
            Assert.IsFalse(StreetBumpRules.IsBump(1.2f, 0.3f, 4.2f, 4.2f, 2.8f, 0.1f), "walking");
            Assert.IsFalse(StreetBumpRules.IsBump(1.2f, 0.3f, 6f, 0.5f, 2.8f, 0.1f), "running along the road");
            Assert.IsFalse(StreetBumpRules.IsBump(-0.5f, 0.3f, 6f, 6f, 2.8f, 0.1f), "behind the bike");
            Assert.IsFalse(StreetBumpRules.IsBump(1.2f, 1.4f, 6f, 6f, 2.8f, 0.1f), "passing beside it");
            Assert.IsFalse(StreetBumpRules.IsBump(1.2f, 0.3f, 6f, 6f, 2.8f, 2f), "bike already stopped");
        }

        [Test]
        public void Rich_Kid_Offers_Money_Or_Dignity()
        {
            PlayScene("EVT_CONGTU", choice: 0);
            Assert.AreEqual(470000, _state.GetInt(GameState.Money));
            Assert.AreEqual(60, _state.GetInt(GameState.Spirit));
            Assert.IsTrue(_state.GetFlag("met_cong_tu"));

            SetUp();
            PlayScene("EVT_CONGTU", choice: 1);
            Assert.AreEqual(450000, _state.GetInt(GameState.Money));
            Assert.AreEqual(80, _state.GetInt(GameState.Spirit));
        }

        // ---------- E3-E4 ----------

        [TestCase(930f, DaylightPhase.Day)]
        [TestCase(1050f, DaylightPhase.Golden)]
        [TestCase(1125f, DaylightPhase.Dusk)]
        [TestCase(1155f, DaylightPhase.Night)]
        [TestCase(1260f, DaylightPhase.Night)]
        [TestCase(330f, DaylightPhase.Dawn)]
        [TestCase(0f, DaylightPhase.Night)]
        public void Daylight_Hits_Each_Phase_On_Time(float minute, DaylightPhase expected)
        {
            DaylightBlend b = DaylightCurve.Evaluate(minute);
            Assert.AreEqual(expected, b.T >= 0.999f ? b.To : b.From);
            Assert.IsTrue(b.From == b.To || b.T <= 0.001f || b.T >= 0.999f);
        }

        [Test]
        public void Daylight_Sweeps_Forward_But_Never_Rewinds_Into_A_New_Day()
        {
            Assert.AreEqual(330f, DaylightCurve.Follow(1380f, 330f, 0.016f), "23:00 -> next 05:30 is a cut");
            Assert.AreEqual(1245f + 12f, DaylightCurve.Follow(1245f, 1260f, 0.1f), 0.01f, "story jump sweeps");
            Assert.AreEqual(1260f, DaylightCurve.Follow(1259.9f, 1260f, 10f), "never overshoots");
            Assert.AreEqual(930f + 1f / 12f, DaylightCurve.Follow(930f, 931f, 1f), 0.001f, "ticks melt");
        }

        [Test]
        public void Closing_Beat_Is_Only_The_First_Night_After_Moms_Jar()
        {
            Assert.IsFalse(SurvivalRules.IsClosingBeat(_state));
            _state.SetFlag("found_mom_money", true);
            Assert.IsTrue(SurvivalRules.IsClosingBeat(_state));
            _state.SetInt(GameState.Day, 4);
            Assert.IsFalse(SurvivalRules.IsClosingBeat(_state));
        }

        [Test]
        public void Street_Lamps_Come_On_One_By_One()
        {
            int LitAt(float minute)
            {
                int lit = 0;
                for (int i = 0; i < 7; i++) if (DaylightCurve.IsLampOn(i, 7, minute)) lit++;
                return lit;
            }

            Assert.AreEqual(0, LitAt(930f));
            Assert.AreEqual(0, LitAt(1094f));
            Assert.AreEqual(1, LitAt(1095f));
            Assert.That(LitAt(1125f), Is.InRange(3, 5));
            Assert.AreEqual(7, LitAt(1155f));
            Assert.AreEqual(7, LitAt(60f));
            Assert.AreEqual(0, LitAt(400f));
        }

        [Test]
        public void Evening_Beats_Fire_When_Lived_Through_But_Not_On_Story_Jumps()
        {
            Assert.AreEqual(AlleyEveningBeats.KidsCalledHome, AlleyEveningBeats.GetCrossedBeat(1049, 1050));
            Assert.AreEqual(-1, AlleyEveningBeats.GetCrossedBeat(1050, 1051));
            Assert.AreEqual(AlleyEveningBeats.DinnerSmoke, AlleyEveningBeats.GetCrossedBeat(1075, 1095));
            Assert.AreEqual(-1, AlleyEveningBeats.GetCrossedBeat(1000, 1260), "set:clock=21:00");
            Assert.AreEqual(-1, AlleyEveningBeats.GetCrossedBeat(1300, 930), "new game");
            Assert.IsTrue(AlleyEveningBeats.AreKidsOut(1049));
            Assert.IsFalse(AlleyEveningBeats.AreKidsOut(1050));
        }
    }
}
