using System;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// TM8 + TM9 (STORY_IDEAS B1–B3): hunger and exhaustion never kill and never end the game.
    /// They slow the player down, then hand over to someone in the alley who helps.
    /// </summary>
    public static class SurvivalRules
    {
        public const int HungrySlowBelow = 25;
        public const float HungrySpeedMultiplier = 0.7f;
        public const int FaintBelow = 10;

        public const string FaintScene = "EVT_FAINT";
        public const string CollapseScene = "EVT_COLLAPSE";
        public const string LateScene = "D03_LATE";

        /// <summary>Free play the player gets after waking up before the body may give up again.</summary>
        public const float SecondsFreeAfterRescue = 45f;

        public static bool IsRescueScene(string sceneId) => sceneId == FaintScene || sceneId == CollapseScene;

        public static bool IsTooHungryToRun(GameState state) => state.GetInt(GameState.Hunger) < HungrySlowBelow;

        /// <summary>Mom's jar opens the closing beat of the first night; nothing may interrupt it.</summary>
        public static bool IsClosingBeat(GameState state) =>
            state.GetInt(GameState.Day) == 1 && state.GetFlag("found_mom_money");

        /// <summary>Scene that should start now that the player is free, or null.</summary>
        /// <param name="secondsFreeSinceRescue">
        /// Free play since the last EVT_FAINT / EVT_COLLAPSE ended. EVT_COLLAPSE costs an hour and 10 hunger, which can
        /// drop a hungry player under the faint line: the next blackout waits instead of following 1.5s later.
        /// </param>
        public static string GetPendingScene(GameState state, float secondsFreeSinceRescue = float.MaxValue)
        {
            if (IsClosingBeat(state)) return null;
            if (secondsFreeSinceRescue < SecondsFreeAfterRescue) return null;

            if (state.GetInt(GameState.Spirit) <= 0) return CollapseScene;

            if (state.GetInt(GameState.Hunger) < FaintBelow &&
                state.GetInt("faint_day") != state.GetInt(GameState.Day))
            {
                return FaintScene;
            }

            return IsThursdayTooLate(state) ? LateScene : null;
        }

        /// <summary>
        /// QUEST_DESIGN.md Q03_D: Thursday afternoon ends by itself when the clock reaches its ceiling, so a player
        /// who never finds the way back to Room 404 still gets to the evening.
        /// </summary>
        private static bool IsThursdayTooLate(GameState state)
        {
            NarrativeDatabase db = state.Database;
            return state.GetInt(GameState.Day) == 4
                && state.GetInt(GameState.Clock) >= StoryClockRules.BeforeNightCeiling
                && db.HasScene(LateScene) && db.HasQuest("Q03_C_BENCH_TALK") && db.HasQuest("Q03_E_BREAKER")
                && state.GetQuestStatus("Q03_C_BENCH_TALK") == QuestStatus.Done
                && state.GetQuestStatus("Q03_E_BREAKER") == QuestStatus.NotStarted;
        }
    }

    /// <summary>TM8 (STORY_IDEAS B4): a bike only clips Tùng when he sprints across its nose while it is rolling.</summary>
    public static class StreetBumpRules
    {
        public const int SpiritLoss = 5;
        public const float MinPlayerSpeed = 5f;

        private const float HalfWidth = 0.75f;
        private const float MinCrossingSpeed = 3f;
        private const float MaxSecondsSinceRolling = 0.5f;

        /// <param name="forward">Player distance ahead of the vehicle root along its travel line.</param>
        /// <param name="lateral">Player distance sideways from that line.</param>
        /// <param name="crossingSpeed">Player speed perpendicular to the travel line.</param>
        public static bool IsBump(
            float forward, float lateral, float playerSpeed, float crossingSpeed,
            float cruiseSpeed, float secondsSinceRolling)
        {
            float reach = 1.6f + 0.12f * cruiseSpeed;
            return forward > 0f && forward <= reach
                && Math.Abs(lateral) <= HalfWidth
                && playerSpeed >= MinPlayerSpeed
                && Math.Abs(crossingSpeed) >= MinCrossingSpeed
                && secondsSinceRolling <= MaxSecondsSinceRolling;
        }
    }

    /// <summary>
    /// TM8 (B4) + T33: when the street may clip Tùng or ring at him. Nothing happens while he cannot move
    /// (dialogue, Sổ Tay, Soi giấy, pause), and a new game starts with every cooldown cleared.
    /// </summary>
    public sealed class StreetWarningCooldowns
    {
        public const float BumpSeconds = 8f;
        public const float WarningSeconds = 7.5f;

        private float _nextBump;
        private float _nextWarning;

        public bool CanBump(float now, bool playerBusy) => !playerBusy && now >= _nextBump;

        public bool CanWarn(float now, bool playerBusy) => !playerBusy && now >= _nextWarning;

        public void MarkBump(float now)
        {
            _nextBump = now + BumpSeconds;
            _nextWarning = now + BumpSeconds;
        }

        public void MarkWarning(float now) => _nextWarning = now + WarningSeconds;

        public void Reset()
        {
            _nextBump = 0f;
            _nextWarning = 0f;
        }
    }
}
