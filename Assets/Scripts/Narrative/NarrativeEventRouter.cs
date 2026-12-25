using System;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// T15 + T24: Handles narrative events that chain scenes or apply composite rules (schema §8):
    /// - EVT_COTU_SHOUT: starts scene EVT_COTU_SHOUT (Cô Tư shouts across the alley, spirit -= 30).
    /// - CAL_SHORTFALL: adds 1 debt meal (+5000đ) if debt_cotu_meals < 3. It never starts a scene: that would cut the
    ///   calendar chain and strand the player mid-week, so the shout at the limit lives in the T_CAL_* rows themselves.
    /// - END_DEMO_OR_CONTINUE: demo build fires OnDemoEnded; full week starts T_CAL_TUE once the night scene has ended.
    /// - END_SCREEN: an ending was reached (fires OnWeekEnded, shown as the week sheet).
    /// </summary>
    public sealed class NarrativeEventRouter : IDisposable
    {
        public event Action OnDemoEnded;
        public event Action OnWeekEnded;

        public const string WeekStartScene = "T_CAL_TUE";

        /// <summary>True: the first night is the end of the game (v0.1 demo). False: the week goes on.</summary>
        public bool StopAfterFirstNight { get; set; } = true;

        private bool _continueWeekAfterScene;

        private readonly DialogueRunner _runner;
        private readonly GameState _state;

        public NarrativeEventRouter(DialogueRunner runner, GameState state)
        {
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _runner.OnNarrativeEvent += HandleEvent;
            _runner.OnSceneEnded += HandleSceneEnded;
        }

        public void Dispose()
        {
            _runner.OnNarrativeEvent -= HandleEvent;
            _runner.OnSceneEnded -= HandleSceneEnded;
        }

        /// <summary>A reset stops the running scene; that stop must not carry the old game into Tuesday.</summary>
        public void CancelPending() => _continueWeekAfterScene = false;

        private void HandleSceneEnded(string _)
        {
            if (!_continueWeekAfterScene) return;
            _continueWeekAfterScene = false;
            _runner.StartScene(WeekStartScene);
        }

        private void HandleEvent(string eventId)
        {
            switch (eventId)
            {
                case "EVT_COTU_SHOUT":
                    if (_runner.Database.HasScene("EVT_COTU_SHOUT"))
                    {
                        _runner.StartScene("EVT_COTU_SHOUT");
                    }
                    break;

                case "CAL_SHORTFALL":
                    if (_state.GetInt("debt_cotu_meals") < 3)
                    {
                        _state.AddInt("debt_cotu_meals", 1);
                        _state.AddInt("debt_cotu_amount", 5000);
                    }
                    break;

                case "END_DEMO_OR_CONTINUE":
                    if (!StopAfterFirstNight && _runner.Database.HasScene(WeekStartScene)) _continueWeekAfterScene = true;
                    else OnDemoEnded?.Invoke();
                    break;

                case "END_SCREEN":
                    OnWeekEnded?.Invoke();
                    break;
            }
        }
    }
}
