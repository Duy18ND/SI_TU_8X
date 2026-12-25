using NUnit.Framework;

namespace SiTu8X.Narrative.Tests
{
    public sealed class MiniGameRulesTests
    {
        private const float Dt = 0.02f;

        /// <summary>Press only when the marker is well inside the zone, at most once every `gap` seconds.</summary>
        private static float PlayLo(LoMiniGame game, float gap)
        {
            float time = 0f;
            float wait = 0f;
            while (game.Result == MiniGameResult.Running && time < 100f)
            {
                game.Tick(Dt);
                time += Dt;
                wait -= Dt;
                if (wait <= 0f && game.IsMarkerInZone)
                {
                    game.Press();
                    wait = gap;
                }
            }
            return time;
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Lo_RelaxedPlayer_Wins(bool outline)
        {
            var game = new LoMiniGame(outline);
            float time = PlayLo(game, 3f);
            Assert.AreEqual(MiniGameResult.Won, game.Result);
            Assert.AreEqual(LoMiniGame.LineCount, game.LinesDone);
            Assert.Less(time, 50f);
        }

        [Test]
        public void Lo_Outline_NeedsFewerHits()
        {
            Assert.Less(new LoMiniGame(true).HitsPerLine, new LoMiniGame(false).HitsPerLine);
        }

        [Test]
        public void Lo_DoingNothing_NodsOffBeforeTimeOut()
        {
            var game = new LoMiniGame(false);
            for (int i = 0; i < 4000; i++) game.Tick(Dt);
            Assert.AreEqual(MiniGameResult.Lost, game.Result);
            Assert.Greater(game.TimeLeft, 0f);
        }

        [Test]
        public void Lo_TooSlow_TimesOutOrNodsOff()
        {
            var game = new LoMiniGame(false);
            PlayLo(game, 5.5f);
            Assert.AreEqual(MiniGameResult.Lost, game.Result);
        }

        [Test]
        public void Lo_Miss_RaisesSleep_HitLowersIt_CooldownIgnoresSpam()
        {
            var game = new LoMiniGame(false);
            Assert.IsFalse(game.IsMarkerInZone);
            float before = game.Sleepiness;
            Assert.IsFalse(game.Press());
            Assert.AreEqual(before + LoMiniGame.SleepPerMiss, game.Sleepiness, 0.001f);
            Assert.IsFalse(game.Press());
            Assert.AreEqual(before + LoMiniGame.SleepPerMiss, game.Sleepiness, 0.001f);

            game.Tick(0.7f); // marker at 0.49, inside the first zone
            before = game.Sleepiness;
            Assert.IsTrue(game.Press());
            Assert.Less(game.Sleepiness, before);
            Assert.AreEqual(1, game.HitsInLine);
        }

        private static void Walk(BreakerMiniGame game)
        {
            for (int i = 0; i < BreakerMiniGame.StepsNeeded; i++) Assert.IsTrue(game.PressStep(i % 2 == 0));
        }

        [Test]
        public void Breaker_LightWalkSwitch_Wins()
        {
            var game = new BreakerMiniGame();
            Assert.IsTrue(game.PressLight());
            Walk(game);
            Assert.AreEqual(BreakerStage.AtBreaker, game.Stage);
            Assert.IsTrue(game.PressSwitch());
            Assert.AreEqual(MiniGameResult.Won, game.Result);
        }

        [Test]
        public void Breaker_OutOfOrderPresses_DoNothing()
        {
            var game = new BreakerMiniGame();
            Assert.IsFalse(game.PressStep(true));
            Assert.IsFalse(game.PressSwitch());
            game.PressLight();
            Assert.IsTrue(game.PressStep(true));
            Assert.IsFalse(game.PressStep(true));
            Assert.IsFalse(game.PressSwitch());
            Assert.AreEqual(1f / BreakerMiniGame.StepsNeeded, game.Progress, 0.001f);
        }

        [Test]
        public void Breaker_TimeOut_Loses_AndStaysLost()
        {
            var game = new BreakerMiniGame();
            game.PressLight();
            Walk(game);
            game.Tick(BreakerMiniGame.Duration + 1f);
            Assert.AreEqual(MiniGameResult.Lost, game.Result);
            Assert.IsFalse(game.PressSwitch());
            Assert.AreEqual(MiniGameResult.Lost, game.Result);
        }

        [Test]
        public void CallTimer_NeverBelowOne_UntilLineIsCut()
        {
            var timer = new CallTimerRules();
            timer.Start();
            Assert.AreEqual(60, timer.DisplaySeconds);
            timer.Tick(50.5f);
            Assert.AreEqual(10, timer.DisplaySeconds);
            Assert.IsFalse(timer.IsUrgent);
            timer.Tick(100f);
            Assert.AreEqual(1, timer.DisplaySeconds);
            Assert.IsTrue(timer.IsUrgent);
            timer.OnLineShown("D04_CALL", "D04_CALL_036");
            Assert.AreEqual(0, timer.DisplaySeconds);
        }

        [Test]
        public void CallTimer_EarlyCut_ReadsZero()
        {
            var timer = new CallTimerRules();
            timer.Start();
            timer.Tick(12f);
            timer.OnLineShown("D04_CALL", "D04_CALL_043");
            Assert.AreEqual(0, timer.DisplaySeconds);
        }

        [Test]
        public void CallTimer_Pause_FreezesForGood_AndOtherSceneHides()
        {
            var timer = new CallTimerRules();
            timer.Start();
            timer.Tick(20f);
            timer.Pause();
            timer.OnLineShown("D05_E4", "D05_E4_001");
            timer.Tick(20f);
            Assert.IsTrue(timer.IsVisible);
            Assert.AreEqual(40, timer.DisplaySeconds);
            timer.OnLineShown("D04_TI_CALL", "D04_TI_CALL_001");
            Assert.IsFalse(timer.IsVisible);
        }
    }
}
