using System;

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
    /// Pure C# runtime HUD state holder (GDD §6: plain C# class, never mutating ScriptableObjects).
    /// M2 GameState will drive or wrap this directly without touching HUD code.
    /// </summary>
    public sealed class GameHudState
    {
        public event Action<HudStateSnapshot> OnChanged;

        private int _money;
        private int _hunger;
        private int _spirit;
        private int _clockMinutes;
        private int _deadlineMinutes;
        private bool _showDeadline;
        private string _objectiveText;

        public GameHudState(
            int initialMoney = 450000,
            int initialHunger = 60,
            int initialSpirit = 70,
            int initialClockMinutes = 930, // 15:30
            int deadlineMinutes = 1020,    // 17:00
            bool showDeadline = true,
            string initialObjective = "Hỏi đường Bà Ba Trà Đá")
        {
            _money = initialMoney;
            _hunger = ClampStat(initialHunger);
            _spirit = ClampStat(initialSpirit);
            _clockMinutes = Math.Max(0, initialClockMinutes);
            _deadlineMinutes = deadlineMinutes;
            _showDeadline = showDeadline;
            _objectiveText = initialObjective;
        }

        public HudStateSnapshot Snapshot => new HudStateSnapshot(
            _money, _hunger, _spirit, _clockMinutes, _deadlineMinutes, _showDeadline, _objectiveText);

        public void AddMoney(int delta)
        {
            if (delta == 0) return;
            _money = Math.Max(0, _money + delta);
            NotifyChanged();
        }

        public void AddHunger(int delta)
        {
            int next = ClampStat(_hunger + delta);
            if (next == _hunger) return;
            _hunger = next;
            NotifyChanged();
        }

        public void AddSpirit(int delta)
        {
            int next = ClampStat(_spirit + delta);
            if (next == _spirit) return;
            _spirit = next;
            NotifyChanged();
        }

        public void AdvanceClock(int minutes)
        {
            if (minutes == 0) return;
            _clockMinutes = Math.Max(0, _clockMinutes + minutes);
            NotifyChanged();
        }

        public void SetObjective(string objectiveText)
        {
            string normalized = objectiveText ?? string.Empty;
            if (string.Equals(_objectiveText, normalized, StringComparison.Ordinal)) return;
            _objectiveText = normalized;
            NotifyChanged();
        }

        public void SetShowDeadline(bool show)
        {
            if (_showDeadline == show) return;
            _showDeadline = show;
            NotifyChanged();
        }

        public void ApplyDelta(int moneyDelta, int hungerDelta, int spiritDelta, int clockDeltaMinutes, string newObjective = null)
        {
            bool changed = false;

            if (moneyDelta != 0)
            {
                int nextMoney = Math.Max(0, _money + moneyDelta);
                if (nextMoney != _money) { _money = nextMoney; changed = true; }
            }

            if (hungerDelta != 0)
            {
                int nextHunger = ClampStat(_hunger + hungerDelta);
                if (nextHunger != _hunger) { _hunger = nextHunger; changed = true; }
            }

            if (spiritDelta != 0)
            {
                int nextSpirit = ClampStat(_spirit + spiritDelta);
                if (nextSpirit != _spirit) { _spirit = nextSpirit; changed = true; }
            }

            if (clockDeltaMinutes != 0)
            {
                int nextClock = Math.Max(0, _clockMinutes + clockDeltaMinutes);
                if (nextClock != _clockMinutes) { _clockMinutes = nextClock; changed = true; }
            }

            if (!string.IsNullOrEmpty(newObjective) && !string.Equals(_objectiveText, newObjective, StringComparison.Ordinal))
            {
                _objectiveText = newObjective;
                changed = true;
            }

            if (changed)
            {
                NotifyChanged();
            }
        }

        private static int ClampStat(int value)
        {
            if (value < 0) return 0;
            if (value > 100) return 100;
            return value;
        }

        private void NotifyChanged()
        {
            OnChanged?.Invoke(Snapshot);
        }
    }
}
