using System;

namespace SiTu8X.Narrative
{
    [Flags]
    public enum EncounterRoots
    {
        None = 0,
        GiangHo = 1 << 0,
        Reviewer = 1 << 1,
        Livestream = 1 << 2,
        DaCap = 1 << 3,
        Wibu = 1 << 4,
        HaiQuayXe = 1 << 5,
        Alley = GiangHo | Reviewer,
        DayOne = GiangHo | Reviewer | Livestream | DaCap | HaiQuayXe,
        All = DayOne | Wibu
    }

    public readonly struct EncounterPlan
    {
        /// <summary>Roots whose window is open: they may stay on screen. Every other root is put away.</summary>
        public readonly EncounterRoots Open;

        /// <summary>Roots that want to appear now, if the spawn cooldown and the distance guard allow.</summary>
        public readonly EncounterRoots Arm;

        public EncounterPlan(EncounterRoots open, EncounterRoots arm)
        {
            Open = open;
            Arm = arm & open;
        }

        public EncounterRoots ToClose(EncounterRoots active) => active & ~Open;

        public EncounterRoots ToArm(EncounterRoots active, bool cooldownReady) =>
            cooldownReady ? Arm & ~active : EncounterRoots.None;
    }

    /// <summary>
    /// Windows of the situational meme encounters (docs/specs/2026-12-17-dynamic-meme-encounters-design.md, TM8 F1).
    /// Day 1: the alley pair until Room 404 is clean, Đa Cấp at the door mid-cleanup, "Hải! Quay xe!" after it.
    /// Thursday evening: Anh 402. Once Mom's jar is opened the first night stays quiet.
    /// </summary>
    public static class EncounterWindows
    {
        public const int DayMonday = 1;
        public const int DayThursday = 4;

        public static EncounterPlan Evaluate(GameState state, EncounterRoots played, EncounterRoots active, bool reviewerFirst)
        {
            int day = state.GetInt(GameState.Day);
            if (day == DayMonday && state.GetFlag("found_mom_money")) return default;

            EncounterRoots open = EncounterRoots.None;
            EncounterRoots arm = EncounterRoots.None;

            bool isWibuWindow = day == DayThursday &&
                                state.GetInt(GameState.Clock) >= DaylightCurve.DuskMinute &&
                                state.GetQuestStatus("Q03_E_BREAKER") == QuestStatus.NotStarted;
            if (isWibuWindow)
            {
                open |= EncounterRoots.Wibu;
                if (!Has(played, EncounterRoots.Wibu)) arm |= EncounterRoots.Wibu;
            }

            if (day != DayMonday) return new EncounterPlan(open, arm);

            // Night: "Hải! Quay xe!" under the streetlamp; the afternoon skits are over
            if (state.GetQuestStatus("Q02_C_CLEAN_404") == QuestStatus.Done)
            {
                if (!Has(played, EncounterRoots.HaiQuayXe) && !state.GetFlag("watched_drama"))
                {
                    open |= EncounterRoots.HaiQuayXe;
                    arm |= EncounterRoots.HaiQuayXe;
                }
                return new EncounterPlan(open, arm);
            }

            open |= EncounterRoots.Alley;

            // Mid-cleanup: Chủ tịch đa cấp knocks while 4..7 pieces of rubbish are out
            int clean = state.GetInt("clean_count");
            if (clean >= 4 && clean < 8)
            {
                open |= EncounterRoots.DaCap;
                if (!Has(played, EncounterRoots.DaCap))
                {
                    arm |= EncounterRoots.DaCap;
                    return new EncounterPlan(open, arm);
                }
            }

            // Ngõ 199: shuffled pair, the second one only after both first progress beats
            bool milestone1 = state.GetFlag("heard_tien404") || state.GetFlag("took_flyer_room") || state.GetFlag("watched_drama");
            bool milestone2 = state.GetFlag("heard_tien404") && state.GetFlag("took_flyer_room");
            if (!milestone1) return new EncounterPlan(open, arm);

            // At most one skit in the alley at a time
            if ((active & EncounterRoots.Alley) != 0) return new EncounterPlan(open, arm);

            EncounterRoots first = reviewerFirst ? EncounterRoots.Reviewer : EncounterRoots.GiangHo;
            EncounterRoots second = reviewerFirst ? EncounterRoots.GiangHo : EncounterRoots.Reviewer;
            if (!Has(played, first)) arm |= first;
            else if (milestone2 && !Has(played, second)) arm |= second;

            return new EncounterPlan(open, arm);
        }

        private static bool Has(EncounterRoots set, EncounterRoots root) => (set & root) != 0;
    }
}
