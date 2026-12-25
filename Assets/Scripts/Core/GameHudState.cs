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

        /// <summary>False while the Ca-Si-Ô watch sits in Chú Tám's drawer.</summary>
        public readonly bool ShowClock;

        public HudStateSnapshot(
            int money,
            int hunger,
            int spirit,
            int clockMinutes,
            int deadlineMinutes,
            bool showDeadline,
            string objectiveText,
            bool showClock = true)
        {
            ShowClock = showClock;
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
    /// HUD-facing adapter over GameState and QuestLog (single source of truth).
    /// Re-emits a HudStateSnapshot whenever a HUD-relevant stat or active objective changes.
    /// </summary>
    public sealed class GameHudState : IDisposable
    {
        private const string ReachedXomTroFlag = "reached_xomtro";
        private const string PawnWatchFlag = "pawn_watch";

        public event Action<HudStateSnapshot> OnChanged;

        private readonly GameState _state;
        private readonly QuestLog _questLog;
        private readonly int _deadlineMinutes;
        private readonly bool _hasDeadlineFlag;
        private string _manualObjectiveFallback;

        public GameHudState(GameState state, QuestLog questLog, int deadlineMinutes, string initialObjective)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _questLog = questLog;
            _deadlineMinutes = deadlineMinutes;
            _manualObjectiveFallback = initialObjective ?? string.Empty;
            _hasDeadlineFlag = state.Database.IsFlag(ReachedXomTroFlag);

            _state.OnChanged += HandleStateChanged;
            if (_questLog != null)
            {
                _questLog.OnQuestLogChanged += HandleQuestLogChanged;
            }
        }

        public HudStateSnapshot Snapshot => new HudStateSnapshot(
            _state.GetInt(GameState.Money),
            _state.GetInt(GameState.Hunger),
            _state.GetInt(GameState.Spirit),
            _state.GetInt(GameState.Clock),
            _deadlineMinutes,
            !_hasDeadlineFlag || !_state.GetFlag(ReachedXomTroFlag),
            ResolveObjectiveText(),
            !IsWatchPawned(_state));

        /// <summary>No watch, no time: used by the HUD and the notebook header.</summary>
        public static bool IsWatchPawned(GameState state) =>
            state.Database.IsFlag(PawnWatchFlag) && state.GetFlag(PawnWatchFlag);

        public void AddMoney(int delta) => _state.AddInt(GameState.Money, delta);
        public void AddHunger(int delta) => _state.AddInt(GameState.Hunger, delta);
        public void AddSpirit(int delta) => _state.AddInt(GameState.Spirit, delta);
        public void AdvanceClock(int minutes) => _state.AdvanceTime(minutes);

        public void SetObjective(string objectiveText)
        {
            string normalized = objectiveText ?? string.Empty;
            if (string.Equals(_manualObjectiveFallback, normalized, StringComparison.Ordinal)) return;
            _manualObjectiveFallback = normalized;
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
            if (_questLog != null)
            {
                _questLog.OnQuestLogChanged -= HandleQuestLogChanged;
            }
        }

        private string ResolveObjectiveText()
        {
            if (_questLog != null)
            {
                string summary = _questLog.GetHudObjectiveSummary();
                if (!string.IsNullOrEmpty(summary)) return summary;
            }
            return _manualObjectiveFallback;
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
                case "flag:" + PawnWatchFlag:
                    OnChanged?.Invoke(Snapshot);
                    break;
            }
        }

        private void HandleQuestLogChanged()
        {
            OnChanged?.Invoke(Snapshot);
        }
    }
}
