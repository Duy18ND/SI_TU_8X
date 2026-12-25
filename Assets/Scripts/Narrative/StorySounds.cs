using System.Collections.Generic;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// Which story line plays which synthesised sound (Resources/Audio/&lt;name&gt;.wav, made by Tools/gen_audio.py).
    /// Only the lines where the sound really happens are listed; each sound plays once, when its line is first shown.
    /// </summary>
    public static class StorySounds
    {
        public const string BreakerOff = "breaker_off";
        public const string BreakerOn = "breaker_on";
        public const string PhoneRing = "phone_ring";
        public const string PhoneCut = "phone_cut";
        public const string CalendarTear = "calendar_tear";
        public const string Loudspeaker = "loudspeaker";
        public const string Thunder = "thunder";
        public const string RadioFixed = "radio_fixed";

        /// <summary>Every sound name used by the map below, so the audio layer can load them up front.</summary>
        public static readonly string[] Names =
        {
            BreakerOff, BreakerOn, PhoneRing, PhoneCut, CalendarTear, Loudspeaker,
            Thunder, RadioFixed
        };

        private static readonly Dictionary<string, string> LineSounds = new Dictionary<string, string>
        {
            // Power goes out in the room, then comes back
            { "D03_BREAKER_008", BreakerOff },
            { "D03_BREAKER_OK_001", BreakerOn },

            // Thursday night rain, Saturday cassette
            { "D03_RAIN_001", Thunder },
            { "D04_SAT_005", RadioFixed },

            // Thầy Chín speaks through the tin horn
            { "D03_LO_002", Loudspeaker },

            // Phone box: dialing, then the line is cut
            { "D04_CALL_001", PhoneRing },
            { "D04_CALL_036", PhoneCut },
            { "D04_CALL_043", PhoneCut },
            { "D05_E4_005", PhoneCut },

            // Calendar page torn off: first card of the day, for each day the calendar is torn
            { "D03_LO_001", CalendarTear },
            { "D05_E1_010", CalendarTear },
            { "T_CAL_TUE_001", CalendarTear },
            { "T_CAL_TUE_002", CalendarTear },
            { "T_CAL_TUE_003", CalendarTear },
            { "T_CAL_WED_001", CalendarTear },
            { "T_CAL_WED_002", CalendarTear },
            { "T_CAL_WED_003", CalendarTear },
            { "T_CAL_FRI_001", CalendarTear },
            { "T_CAL_FRI_002", CalendarTear },
            { "T_CAL_FRI_003", CalendarTear },
            { "T_CAL_SAT_001", CalendarTear },
            { "T_CAL_SAT_002", CalendarTear },
            { "T_CAL_SAT_003", CalendarTear },
        };

        /// <summary>Line id to sound name.</summary>
        public static IReadOnlyDictionary<string, string> ByLine => LineSounds;

        public static bool TryGetSound(string lineId, out string sound)
        {
            if (lineId == null)
            {
                sound = null;
                return false;
            }

            return LineSounds.TryGetValue(lineId, out sound);
        }
    }
}
