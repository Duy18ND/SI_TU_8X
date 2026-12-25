using System;
using System.Collections.Generic;

namespace SiTu8X.Narrative
{
    /// <summary>Effects that stay on for as long as the story is at that point.</summary>
    [Flags]
    public enum StoryEffects
    {
        None = 0,

        /// <summary>Thursday night: rain on the fibro roof, two leaks over the bed.</summary>
        RoofLeak = 1,

        /// <summary>The power is out: room 404 goes dark until the mini-game takes over the screen.</summary>
        PowerCut = 2,

        /// <summary>Room 403's cassette stands open on the bed (Saturday).</summary>
        Radio = 4,

        /// <summary>The cassette is broken: no music through the wall.</summary>
        RadioSilent = 8,

        /// <summary>The cassette plays again: sparkles rise from it.</summary>
        RadioMusic = 16,

        /// <summary>Hot soup on the dinner tray of ending 1.</summary>
        DinnerSteam = 32
    }

    /// <summary>Effects that happen once, when a line is first shown.</summary>
    public enum StoryBurst
    {
        None,
        PaperScraps,
        Lightning,
        Confetti
    }

    /// <summary>Which visual effect belongs to which story moment and hour. VfxDirector only draws.</summary>
    public static class StoryVfx
    {
        public const string RainScene = "D03_RAIN";
        public const string RadioScene = "D04_SAT";
        public const string RadioFixedLine = "D04_SAT_005";

        // The rain is still falling on the line that closes Thursday
        private const string RainLastLine = "D03_ROOM403_025";

        private const int KitchenOpens = 6 * 60;
        private const int KitchenCloses = 21 * 60;
        private const int SunbeamFrom = 6 * 60 + 30;
        private const int SunbeamTo = 17 * 60 + 30;

        private static readonly HashSet<string> DarkLines = new HashSet<string>(StringComparer.Ordinal)
        {
            "D03_BREAKER_008", "D03_BREAKER_009", "D03_BREAKER_010"
        };

        private static readonly HashSet<string> BrokenRadioLines = new HashSet<string>(StringComparer.Ordinal)
        {
            "D04_SAT_002", "D04_SAT_003", "D04_SAT_004"
        };

        /// <param name="sceneId">The running dialogue scene; null when Tùng is free to walk.</param>
        /// <param name="lineId">The line on screen; null while a choice is open.</param>
        /// <param name="locationId">The last goto location; null after a reset.</param>
        public static StoryEffects Evaluate(GameState state, string sceneId, string lineId, string locationId)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));

            var effects = StoryEffects.None;
            if (sceneId == RainScene || lineId == RainLastLine) effects |= StoryEffects.RoofLeak;
            if (lineId != null && DarkLines.Contains(lineId)) effects |= StoryEffects.PowerCut;

            if (sceneId == RadioScene && locationId == WeekCast.LocationRoom404)
            {
                bool broken = lineId == null || BrokenRadioLines.Contains(lineId);
                effects |= StoryEffects.Radio | (broken ? StoryEffects.RadioSilent : StoryEffects.RadioMusic);
            }

            if (EndingProps.Evaluate(state, sceneId, locationId, false).TofuAndSoup) effects |= StoryEffects.DinnerSteam;
            return effects;
        }

        public static StoryBurst BurstFor(string lineId)
        {
            if (lineId == null) return StoryBurst.None;
            if (lineId == "D03_RAIN_001") return StoryBurst.Lightning;
            if (lineId == EndingProps.CertificateLine) return StoryBurst.Confetti;
            return StorySounds.TryGetSound(lineId, out string sound) && sound == StorySounds.CalendarTear
                ? StoryBurst.PaperScraps
                : StoryBurst.None;
        }

        /// <summary>Steam over Cô Tư's glass cabinet.</summary>
        public static bool IsKitchenHot(int clock) => clock >= KitchenOpens && clock < KitchenCloses;

        /// <summary>Dust drifting in the daylight of room 404 and Lò Thầy Chín.</summary>
        public static bool HasSunbeams(int clock) => clock >= SunbeamFrom && clock < SunbeamTo;
    }
}
