using System;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// T15 + T24: Handles narrative events that chain scenes or apply composite rules (schema §8):
    /// - EVT_COTU_SHOUT: starts scene EVT_COTU_SHOUT (Cô Tư shouts across the alley, spirit -= 30).
    /// - CAL_SHORTFALL: adds 1 debt meal (+5000đ) if debt_cotu_meals < 3, otherwise triggers EVT_COTU_SHOUT.
    /// - NIGHT: overnight stat rule (QUEST_DESIGN.md §2.3: hunger -= 10; spirit += 15 if has fan & not pawned, else -= 20).
    /// - END_DEMO_OR_CONTINUE: signals completion of the v0.1 playable demo (fires OnDemoEnded).
    /// - END_SCREEN: an ending was reached (fires OnWeekEnded, shown as the week sheet).
    /// </summary>
    public sealed class NarrativeEventRouter : IDisposable
    {
        public event Action OnDemoEnded;
        public event Action OnWeekEnded;

        private readonly DialogueRunner _runner;
        private readonly GameState _state;

        public NarrativeEventRouter(DialogueRunner runner, GameState state)
        {
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _runner.OnNarrativeEvent += HandleEvent;
        }

        public void Dispose()
        {
            _runner.OnNarrativeEvent -= HandleEvent;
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
                    else if (_runner.Database.HasScene("EVT_COTU_SHOUT"))
                    {
                        _runner.StartScene("EVT_COTU_SHOUT");
                    }
                    break;

                case "NIGHT":
                    _state.AddInt(GameState.Hunger, -10);
                    bool hasWorkingFan = _state.HasItem("item_fan") && !_state.GetFlag("pawn_fan");
                    _state.AddInt(GameState.Spirit, hasWorkingFan ? 15 : -20);
                    break;

                case "END_DEMO_OR_CONTINUE":
                    OnDemoEnded?.Invoke();
                    break;

                case "END_SCREEN":
                    OnWeekEnded?.Invoke();
                    break;
            }
        }
    }
}
