using System;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// T15: Handles narrative events that chain scenes or combine state + scene jumps (schema §8):
    /// - EVT_COTU_SHOUT: starts scene EVT_COTU_SHOUT (Cô Tư shouts across the alley, spirit -= 30).
    /// - CAL_SHORTFALL: adds 1 debt meal (+5000đ) if debt_cotu_meals < 3, otherwise triggers EVT_COTU_SHOUT.
    /// </summary>
    public sealed class NarrativeEventRouter : IDisposable
    {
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
            }
        }
    }
}
