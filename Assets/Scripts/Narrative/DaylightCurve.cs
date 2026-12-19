using System;

namespace SiTu8X.Narrative
{
    public enum DaylightPhase
    {
        Night,
        Dawn,
        Day,
        Golden,
        Dusk
    }

    public readonly struct DaylightBlend
    {
        public readonly DaylightPhase From;
        public readonly DaylightPhase To;
        public readonly float T;

        public DaylightBlend(DaylightPhase from, DaylightPhase to, float t)
        {
            From = from;
            To = to;
            T = t;
        }
    }

    /// <summary>TM8 (STORY_IDEAS E3): 15:30 harsh sun, 17:30 golden, 18:45 dusk, 19:15 night.</summary>
    public static class DaylightCurve
    {
        public const int DuskMinute = 18 * 60 + 45;
        public const int NightMinute = 19 * 60 + 15;

        private const int DawnMinute = 5 * 60 + 30;
        private const int FirstLampMinute = 18 * 60 + 15;

        private static readonly int[] Minutes = { 0, 285, DawnMinute, 420, 960, 1050, DuskMinute, NightMinute, 1440 };

        private static readonly DaylightPhase[] Phases =
        {
            DaylightPhase.Night, DaylightPhase.Night, DaylightPhase.Dawn, DaylightPhase.Day, DaylightPhase.Day,
            DaylightPhase.Golden, DaylightPhase.Dusk, DaylightPhase.Night, DaylightPhase.Night
        };

        public static DaylightBlend Evaluate(float minute)
        {
            if (minute <= 0f) return new DaylightBlend(Phases[0], Phases[0], 0f);
            for (int i = 1; i < Minutes.Length; i++)
            {
                if (minute > Minutes[i]) continue;
                float span = Minutes[i] - Minutes[i - 1];
                return new DaylightBlend(Phases[i - 1], Phases[i], (minute - Minutes[i - 1]) / span);
            }
            return new DaylightBlend(DaylightPhase.Night, DaylightPhase.Night, 0f);
        }

        private const float CatchUpMinutesPerSecond = 120f;

        /// <summary>
        /// Next minute to paint on the way to the game clock. Minute ticks melt into each other and story jumps
        /// (set:clock=21:00) sweep over in a few seconds. A clock that went back means a new day: no sweep.
        /// </summary>
        public static float Follow(float painted, float clock, float deltaSeconds)
        {
            float gap = clock - painted;
            if (gap <= 0f) return clock;
            float rate = gap > 2f ? CatchUpMinutesPerSecond : 1f / StoryClock.RealSecondsPerGameMinute;
            return Math.Min(clock, painted + rate * deltaSeconds);
        }

        /// <summary>Dark enough for headlights and night staging.</summary>
        public static bool IsDark(float minute) => minute >= DuskMinute || minute < DawnMinute;

        /// <summary>Street lamps come on one after another between 18:15 and 19:15 and go off at dawn.</summary>
        public static bool IsLampOn(int index, int count, float minute)
        {
            if (minute < DawnMinute) return true;
            float step = count > 1 ? (NightMinute - FirstLampMinute) / (float)(count - 1) : 0f;
            return minute >= FirstLampMinute + step * index;
        }
    }
}
