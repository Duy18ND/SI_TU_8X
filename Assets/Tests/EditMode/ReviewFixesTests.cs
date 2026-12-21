using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>
    /// Independent review 21/12 of TM8 / TM9 / T32 / T33: one block per finding (3 P1 + 3 P2).
    /// Each test fails on the code before the fix.
    /// </summary>
    public sealed class ReviewFixesTests
    {
        private NarrativeDatabase _db;
        private GameState _state;

        [SetUp]
        public void SetUp()
        {
            _db = NarrativeDatabase.LoadFromDirectory(Path.Combine(Application.streamingAssetsPath, "Narrative"));
            _state = new GameState(_db);
        }

        // ---------- P1-1: GameAudio on world reset ----------

        [Test]
        public void P1_World_Reset_Silences_Every_Bed_So_The_Opening_Starts_From_Quiet()
        {
            const int city = 2;
            const int night = 1;
            var fader = new AmbientFader(6);
            for (int i = 0; i < 60; i++) fader.Step(city, 0.34f, 1f / 60f);
            Assert.AreEqual(0.34f, fader[city], 0.001f, "street is at full level before the restart");

            fader.Silence();
            float cityInOpening = fader.Step(city, SoundMix.Opening.City, 0.1f);
            float nightInOpening = fader.Step(night, SoundMix.Opening.Night * 0.22f, 0.1f);

            Assert.AreEqual(0f, cityInOpening, "no street noise bleeds into the village opening");
            Assert.AreEqual(AmbientFader.FadePerSecond * 0.1f, nightInOpening, 0.0001f, "crickets fade in from silence");
        }

        // ---------- P1-2: encounter windows ----------

        [Test]
        public void P1_Day_One_Skits_Are_Put_Away_When_The_Day_Changes()
        {
            EncounterRoots active = EncounterRoots.GiangHo | EncounterRoots.DaCap;
            _state.SetInt(GameState.Day, 4);
            _state.SetInt(GameState.Clock, 8 * 60);

            EncounterPlan plan = EncounterWindows.Evaluate(_state, EncounterRoots.None, active, reviewerFirst: false);

            Assert.AreEqual(active, plan.ToClose(active));
        }

        [Test]
        public void P1_Da_Cap_Leaves_The_Door_When_The_Cleanup_Moves_On()
        {
            _state.SetInt("clean_count", 5);
            EncounterPlan during = EncounterWindows.Evaluate(_state, EncounterRoots.None, EncounterRoots.None, false);
            Assert.AreEqual(EncounterRoots.DaCap, during.Arm);

            _state.SetInt("clean_count", 8);
            EncounterPlan after = EncounterWindows.Evaluate(_state, EncounterRoots.None, EncounterRoots.DaCap, false);
            Assert.AreEqual(EncounterRoots.DaCap, after.ToClose(EncounterRoots.DaCap));

            _state.CompleteQuest("Q02_C_CLEAN_404");
            EncounterRoots afternoon = EncounterRoots.DaCap | EncounterRoots.Reviewer;
            EncounterPlan night = EncounterWindows.Evaluate(_state, EncounterRoots.None, afternoon, false);
            Assert.AreEqual(afternoon, night.ToClose(afternoon), "the night drama never shares the alley with an afternoon skit");
            Assert.AreEqual(EncounterRoots.HaiQuayXe, night.Arm);
        }

        [Test]
        public void P1_An_Expired_Window_Closes_Even_While_The_Spawn_Cooldown_Runs()
        {
            _state.SetInt(GameState.Day, 4);
            _state.SetInt(GameState.Clock, DaylightCurve.DuskMinute + 10);
            EncounterPlan open = EncounterWindows.Evaluate(_state, EncounterRoots.None, EncounterRoots.None, false);
            Assert.AreEqual(EncounterRoots.Wibu, open.ToArm(EncounterRoots.None, cooldownReady: true));
            Assert.AreEqual(EncounterRoots.None, open.ToArm(EncounterRoots.None, cooldownReady: false));

            _state.StartQuest("Q03_E_BREAKER");
            EncounterPlan closed = EncounterWindows.Evaluate(_state, EncounterRoots.None, EncounterRoots.Wibu, false);

            Assert.AreEqual(EncounterRoots.Wibu, closed.ToClose(EncounterRoots.Wibu));
            Assert.AreEqual(EncounterRoots.None, closed.ToArm(EncounterRoots.Wibu, cooldownReady: false));
        }

        [Test]
        public void P1_Moms_Jar_Puts_Every_Skit_Away()
        {
            _state.SetFlag("found_mom_money", true);
            EncounterPlan plan = EncounterWindows.Evaluate(_state, EncounterRoots.None, EncounterRoots.All, false);

            Assert.AreEqual(EncounterRoots.All, plan.ToClose(EncounterRoots.All));
            Assert.AreEqual(EncounterRoots.None, plan.Arm);
        }

        [Test]
        public void P1_Alley_Order_Still_Follows_The_Shuffle_And_The_Milestones()
        {
            _state.SetFlag("heard_tien404", true);
            Assert.AreEqual(EncounterRoots.Reviewer,
                EncounterWindows.Evaluate(_state, EncounterRoots.None, EncounterRoots.None, reviewerFirst: true).Arm);
            Assert.AreEqual(EncounterRoots.None,
                EncounterWindows.Evaluate(_state, EncounterRoots.Reviewer, EncounterRoots.None, true).Arm,
                "second skit waits for both milestones");

            _state.SetFlag("took_flyer_room", true);
            Assert.AreEqual(EncounterRoots.GiangHo,
                EncounterWindows.Evaluate(_state, EncounterRoots.Reviewer, EncounterRoots.None, true).Arm);
            Assert.AreEqual(EncounterRoots.None,
                EncounterWindows.Evaluate(_state, EncounterRoots.Reviewer, EncounterRoots.GiangHo, true).Arm,
                "one skit in the alley at a time");
        }

        // ---------- P1-3: street horns while the player cannot move ----------

        [Test]
        public void P1_Street_Stays_Quiet_While_The_Notebook_Or_Inspect_Is_Open()
        {
            var cooldowns = new StreetWarningCooldowns();
            Assert.IsFalse(cooldowns.CanWarn(10f, playerBusy: true));
            Assert.IsFalse(cooldowns.CanBump(10f, playerBusy: true));
            Assert.IsTrue(cooldowns.CanWarn(10f, playerBusy: false));
        }

        [Test]
        public void P1_World_Reset_Clears_The_Street_Cooldowns()
        {
            var cooldowns = new StreetWarningCooldowns();
            cooldowns.MarkBump(100f);
            Assert.IsFalse(cooldowns.CanBump(105f, false));
            Assert.IsFalse(cooldowns.CanWarn(105f, false), "a clip also mutes the next bell");

            cooldowns.Reset();
            Assert.IsTrue(cooldowns.CanBump(105f, false));
            Assert.IsTrue(cooldowns.CanWarn(105f, false));

            cooldowns.MarkWarning(200f);
            Assert.IsFalse(cooldowns.CanWarn(200f + StreetWarningCooldowns.WarningSeconds - 0.1f, false));
            Assert.IsTrue(cooldowns.CanWarn(200f + StreetWarningCooldowns.WarningSeconds, false));
        }

        // ---------- P2-1: leftovers of yesterday ----------

        [Test]
        public void P2_New_Day_Does_Not_Carry_Yesterdays_Decay_Remainders()
        {
            _state.AdvanceTime(19); // hunger -1 with 9 minutes left over, spirit 19 minutes left over
            Assert.AreEqual(59, _state.GetInt(GameState.Hunger));
            Assert.AreEqual(70, _state.GetInt(GameState.Spirit));

            Assert.IsTrue(BuiltinNarrativeEvents.TryHandle("NEW_DAY", _state));
            Assert.AreEqual(50, _state.GetInt(GameState.Hunger));
            Assert.AreEqual(65, _state.GetInt(GameState.Spirit));

            _state.AdvanceTime(1);
            Assert.AreEqual(50, _state.GetInt(GameState.Hunger));
            Assert.AreEqual(65, _state.GetInt(GameState.Spirit));
        }

        [Test]
        public void P2_Story_Clock_Starts_A_New_Day_On_A_Whole_Minute()
        {
            var clock = new StoryClock(_state);
            clock.Tick(11f);
            Assert.AreEqual(930, _state.GetInt(GameState.Clock));

            _state.SetInt(GameState.Day, 2);
            _state.SetInt(GameState.Clock, 6 * 60);
            clock.Tick(1f);
            Assert.AreEqual(6 * 60, _state.GetInt(GameState.Clock), "yesterday's 11 seconds do not count");

            clock.Tick(11f);
            Assert.AreEqual(6 * 60 + 1, _state.GetInt(GameState.Clock));
        }

        // ---------- P2-2: collapse followed by a faint ----------

        [Test]
        public void P2_A_Faint_Never_Follows_A_Collapse_Straight_Away()
        {
            _state.SetInt(GameState.Hunger, 20);
            _state.SetInt(GameState.Spirit, 0);

            var runner = new DialogueRunner(_db, _state);
            runner.StartScene(SurvivalRules.CollapseScene);
            while (runner.IsRunning) runner.Advance();
            Assert.Less(_state.GetInt(GameState.Hunger), SurvivalRules.FaintBelow, "time+=60 and hunger-=10 leave him starving");

            Assert.IsNull(SurvivalRules.GetPendingScene(_state, 1.5f));
            Assert.IsNull(SurvivalRules.GetPendingScene(_state, SurvivalRules.SecondsFreeAfterRescue - 0.1f));
            Assert.AreEqual(SurvivalRules.FaintScene, SurvivalRules.GetPendingScene(_state, SurvivalRules.SecondsFreeAfterRescue));
            Assert.IsTrue(SurvivalRules.IsRescueScene(SurvivalRules.CollapseScene));
            Assert.IsTrue(SurvivalRules.IsRescueScene(SurvivalRules.FaintScene));
            Assert.IsFalse(SurvivalRules.IsRescueScene("EVT_CONGTU"));
        }

        // ---------- P2-3: daylight after a story jump, sun at dusk ----------

        [Test]
        public void P2_A_Story_Jump_Lands_Within_A_Few_Seconds_Without_Crawling()
        {
            const float dt = 1f / 60f;
            float painted = 930f;
            float seconds = 0f;
            while (painted < 1259f && seconds < 60f)
            {
                painted = DaylightCurve.Follow(painted, 1260f, dt);
                seconds += dt;
            }
            Assert.Less(seconds, 3.5f, "15:30 -> 21:00 sweeps to one tick behind the clock");

            while (painted < 1260f && seconds < 60f)
            {
                painted = DaylightCurve.Follow(painted, 1260f, dt);
                seconds += dt;
            }
            Assert.Less(seconds, 16f, "the last minute melts like a normal tick, not 24s over two minutes");
        }

        [Test]
        public void P2_Light_Never_Climbs_Back_Up_The_Sky_Between_Dusk_And_Night()
        {
            const float duskPitch = 10f;
            const float moonPitch = 50f;

            DaylightBlend before = DaylightCurve.Evaluate(18 * 60 + 59);
            DaylightBlend middle = DaylightCurve.Evaluate(19 * 60);
            DaylightBlend after = DaylightCurve.Evaluate(19 * 60 + 1);

            Assert.IsTrue(DaylightCurve.IsSunMoonHandover(before));
            Assert.AreEqual(duskPitch, DaylightCurve.SunPitch(before, duskPitch, moonPitch));
            Assert.AreEqual(moonPitch, DaylightCurve.SunPitch(after, duskPitch, moonPitch));
            Assert.AreEqual(0f, DaylightCurve.SunIntensity(middle, 0.12f, 0.3f), 0.0001f, "angle swaps while the light is out");
            Assert.Greater(DaylightCurve.SunIntensity(DaylightCurve.Evaluate(DaylightCurve.NightMinute), 0.12f, 0.3f), 0.29f);

            DaylightBlend dawn = DaylightCurve.Evaluate(5 * 60);
            Assert.IsTrue(DaylightCurve.IsSunMoonHandover(dawn), "same at sunrise");

            DaylightBlend golden = DaylightCurve.Evaluate(1087.5f);
            Assert.IsFalse(DaylightCurve.IsSunMoonHandover(golden));
            Assert.AreEqual(17f, DaylightCurve.SunPitch(golden, 24f, 10f), 0.01f, "daytime phases still blend smoothly");
        }

        // ---------- P3 (v0.2 list, fixed early) ----------

        [TestCase("Intel(R) UHD Graphics 620", 1024, true)]
        [TestCase("Intel(R) Arc(TM) A770 Graphics", 16384, false)]
        [TestCase("AMD Radeon(TM) Graphics", 4096, true)]
        [TestCase("AMD Radeon(TM) RX Vega 10 Graphics", 2048, true)]
        [TestCase("AMD Radeon 780M Graphics", 8192, true)]
        [TestCase("AMD Radeon RX 6600", 8192, false)]
        [TestCase("Radeon RX Vega 56", 8192, false)]
        [TestCase("NVIDIA GeForce RTX 2050", 4096, false)]
        [TestCase("NVIDIA GeForce MX130", 1024, true)]
        [TestCase(null, 0, true)]
        [TestCase("", 4096, true)]
        public void P3_Light_Mode_Picks_Integrated_Chips_Including_Ryzen_Apus(string gpu, int vramMb, bool integrated)
        {
            Assert.AreEqual(integrated, GpuRules.IsIntegrated(gpu, vramMb));
        }

        [TestCase(3 * 60, false)]
        [TestCase(5 * 60 + 59, false)]
        [TestCase(6 * 60, true)]
        [TestCase(15 * 60 + 30, true)]
        [TestCase(22 * 60 + 29, true)]
        [TestCase(22 * 60 + 30, false)]
        public void P3_Room_403_Is_Quiet_From_Lights_Out_Until_Morning(int clock, bool awake)
        {
            Assert.AreEqual(awake, SoundMix.AreNeighboursAwake(clock));
        }

        [Test]
        public void P3_Week_Sheet_Uses_The_Dong_Sign_And_Does_Not_Count_Faints()
        {
            _state.SetFlag("fainted", true);
            _state.SetInt(GameState.Money, 12000);
            _state.SetInt("debt_cotu_meals", 1);
            _state.SetInt("debt_cotu_amount", 3000);
            WeekReport report = WeekReport.Build(_state);

            StringAssert.DoesNotContain("một lần", report.Remark);
            StringAssert.Contains("Ví còn 12.000₫", report.Facts);
            StringAssert.Contains("3.000₫", report.Facts);
            StringAssert.DoesNotContain("0đ", report.Facts);
        }
    }
}
