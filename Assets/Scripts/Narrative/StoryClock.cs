using System;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// TM8 (STORY_IDEAS E2): latest clock value each story beat may reach before the story itself jumps
    /// the clock forward (set:clock=21:00...). Keeps time from ever running backwards.
    /// </summary>
    public static class StoryClockRules
    {
        public const int NoCeiling = int.MaxValue;

        public const int Act1Ceiling = 18 * 60 + 30;
        public const int BeforeNightCeiling = 20 * 60 + 45;
        public const int NightCeiling = 23 * 60;
        public const int LoMorningCeiling = 11 * 60 + 15;
        public const int BenchTalkCeiling = 12 * 60 + 45;
        public const int SundayCeiling = 22 * 60;

        public static int GetCeiling(GameState state)
        {
            if (!state.TryGetInt(GameState.Day, out int day)) return NoCeiling;

            switch (day)
            {
                case 1:
                    if (!state.Database.IsFlag("reached_xomtro")) return NoCeiling;
                    if (IsQuestDone(state, "Q02_C_CLEAN_404")) return NightCeiling;
                    return state.GetFlag("reached_xomtro") ? BeforeNightCeiling : Act1Ceiling;

                case 4:
                    if (!IsQuestDone(state, "Q03_B_MEET_TI")) return LoMorningCeiling;
                    if (!IsQuestDone(state, "Q03_C_BENCH_TALK")) return BenchTalkCeiling;
                    return IsQuestStarted(state, "Q03_E_BREAKER") ? NightCeiling : BeforeNightCeiling;

                case 7:
                    return SundayCeiling;

                default:
                    return NoCeiling;
            }
        }

        private static bool IsQuestStarted(GameState state, string questId) =>
            state.Database.HasQuest(questId) && state.GetQuestStatus(questId) != QuestStatus.NotStarted;

        private static bool IsQuestDone(GameState state, string questId) =>
            state.Database.HasQuest(questId) && state.GetQuestStatus(questId) == QuestStatus.Done;
    }

    /// <summary>
    /// TM8 (STORY_IDEAS E1): running clock at 1:5 (12 real seconds = 1 game minute). The caller ticks it only
    /// while the player is in control. At the ceiling time stands still, so hunger does not drain either.
    /// </summary>
    public sealed class StoryClock
    {
        public const float RealSecondsPerGameMinute = 12f;

        private readonly GameState _state;
        private float _accumulator;
        private int _day = -1;

        public StoryClock(GameState state)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));
        }

        public void Reset()
        {
            _accumulator = 0f;
            _day = -1;
        }

        public void Tick(float realSeconds)
        {
            if (realSeconds <= 0f) return;

            // Seconds lived yesterday belong to yesterday: a new day starts on a whole minute
            int day = _state.TryGetInt(GameState.Day, out int d) ? d : 0;
            if (day != _day)
            {
                _day = day;
                _accumulator = 0f;
            }

            int room = StoryClockRules.GetCeiling(_state) - _state.GetInt(GameState.Clock);
            if (room <= 0)
            {
                _accumulator = 0f;
                return;
            }

            _accumulator += realSeconds;
            int minutes = (int)(_accumulator / RealSecondsPerGameMinute);
            if (minutes <= 0) return;

            _accumulator -= minutes * RealSecondsPerGameMinute;
            _state.AdvanceTime(Math.Min(minutes, room));
        }
    }

    /// <summary>TM9 (STORY_IDEAS E4): evening beats of Ngõ 199, announced once as the running clock passes them.</summary>
    public static class AlleyEveningBeats
    {
        public const int KidsCalledHome = 17 * 60 + 30;
        public const int DinnerSmoke = 18 * 60;
        public const int NewsHour = 19 * 60;
        public const int KidsBackOut = 6 * 60;

        /// <summary>Longer jumps are story skips (set:clock), not time the player lived through.</summary>
        private const int MaxLivedJump = 60;

        private static readonly int[] Beats = { KidsCalledHome, DinnerSmoke, NewsHour };

        public static bool AreKidsOut(int clock) => clock >= KidsBackOut && clock < KidsCalledHome;

        /// <summary>Latest beat inside (previous, now], or -1.</summary>
        public static int GetCrossedBeat(int previous, int now)
        {
            if (now <= previous || now - previous > MaxLivedJump) return -1;
            for (int i = Beats.Length - 1; i >= 0; i--)
            {
                if (Beats[i] > previous && Beats[i] <= now) return Beats[i];
            }
            return -1;
        }
    }
}
