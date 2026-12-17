using System;
using SiTu8X.Narrative;

namespace SiTu8X.Core
{
    /// <summary>
    /// Immutable snapshot of HUD-visible state values so UI presenters update only on real changes.
    /// </summary>
    public readonly struct HudStateSnapshot
    {
        public readonly int Money;
        public readonly int Hunger;
        public readonly int Spirit;
        public readonly int ClockMinutes;
        public readonly int DeadlineMinutes;
        public readonly bool ShowDeadline;
        public readonly string ObjectiveText;

        public HudStateSnapshot(
            int money,
            int hunger,
            int spirit,
            int clockMinutes,
            int deadlineMinutes,
            bool showDeadline,
            string objectiveText)
        {
            Money = money;
            Hunger = hunger;
            Spirit = spirit;
            ClockMinutes = clockMinutes;
            DeadlineMinutes = deadlineMinutes;
            ShowDeadline = showDeadline;
            ObjectiveText = objectiveText ?? string.Empty;
        }
    }

    /// <summary>
    /// HUD-facing adapter over the narrative GameState (single source of truth since M2).
    /// Re-emits a HudStateSnapshot whenever a HUD-relevant value changes.
    /// The objective line is held here until QuestLog (T14) drives it.
    /// </summary>
    public sealed class GameHudState : IDisposable
    {
        private const string ReachedXomTroFlag = "reached_xomtro";

        public event Action<HudStateSnapshot> OnChanged;

        private readonly GameState _state;
        private readonly int _deadlineMinutes;
        private readonly bool _hasDeadlineFlag;
        private string _objectiveText;

        public GameHudState(GameState state, int deadlineMinutes, string initialObjective)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _deadlineMinutes = deadlineMinutes;
            _objectiveText = initialObjective ?? string.Empty;
            _hasDeadlineFlag = state.Database.IsFlag(ReachedXomTroFlag);
            _state.OnChanged += HandleStateChanged;
        }

        public HudStateSnapshot Snapshot => new HudStateSnapshot(
            _state.GetInt(GameState.Money),
            _state.GetInt(GameState.Hunger),
            _state.GetInt(GameState.Spirit),
            _state.GetInt(GameState.Clock),
            _deadlineMinutes,
            !_hasDeadlineFlag || !_state.GetFlag(ReachedXomTroFlag),
            _objectiveText);

        public void AddMoney(int delta) => _state.AddInt(GameState.Money, delta);
        public void AddHunger(int delta) => _state.AddInt(GameState.Hunger, delta);
        public void AddSpirit(int delta) => _state.AddInt(GameState.Spirit, delta);
        public void AdvanceClock(int minutes) => _state.AdvanceTime(minutes);

        public void SetObjective(string objectiveText)
        {
            string normalized = objectiveText ?? string.Empty;
            if (string.Equals(_objectiveText, normalized, StringComparison.Ordinal)) return;
            _objectiveText = normalized;
            OnChanged?.Invoke(Snapshot);
        }

        public void ApplyDelta(int moneyDelta, int hungerDelta, int spiritDelta, int clockDeltaMinutes, string newObjective = null)
        {
            if (moneyDelta != 0) _state.AddInt(GameState.Money, moneyDelta);
            if (hungerDelta != 0) _state.AddInt(GameState.Hunger, hungerDelta);
            if (spiritDelta != 0) _state.AddInt(GameState.Spirit, spiritDelta);
            if (clockDeltaMinutes != 0) _state.AdvanceTime(clockDeltaMinutes);
            if (!string.IsNullOrEmpty(newObjective)) SetObjective(newObjective);
        }

        public void Dispose()
        {
            _state.OnChanged -= HandleStateChanged;
        }

        private void HandleStateChanged(string key)
        {
            switch (key)
            {
                case "*":
                case GameState.Money:
                case GameState.Hunger:
                case GameState.Spirit:
                case GameState.Clock:
                case "flag:" + ReachedXomTroFlag:
                    OnChanged?.Invoke(Snapshot);
                    break;
            }
        }
    }
}
