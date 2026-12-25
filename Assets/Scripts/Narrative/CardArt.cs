using System;
using System.Collections.Generic;

namespace SiTu8X.Narrative
{
    /// <summary>Cards that show a paper up close, and cards that must let the 3D scene show through.</summary>
    public static class CardArt
    {
        public const string PaperFolder = "Papers/";

        private static readonly Dictionary<string, string> Papers = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "D05_E4_009", "tex_father_note" },
            { "D05_E3_006", "tex_ledger_tung" },
            { "D05_E3_007", "tex_ledger_tung_struck" },
            { "D05_E1_008a", "tex_ledger_struck" },
            { "D05_E2_003", "tex_certificate" }
        };

        // The noodle tower and the spare chopsticks stand in the scene behind the card
        private static readonly HashSet<string> SceneCards = new HashSet<string>(StringComparer.Ordinal)
        {
            // Rain, power cut and the cassette are effects in the room or on the screen
            "D03_BREAKER_008", "D03_RAIN_001", "D03_RAIN_002", "D04_SAT_002", "D04_SAT_005", "D04_SAT_010",
            "D05_E1_009a", "D05_E1_010", "D05_E2_001", "D05_E2_002"
        };

        public static IReadOnlyDictionary<string, string> AllPapers => Papers;
        public static IReadOnlyCollection<string> AllSceneCards => SceneCards;

        /// <summary>Texture name under Resources/Papers, or null.</summary>
        public static string PaperFor(string lineId) =>
            lineId != null && Papers.TryGetValue(lineId, out string paper) ? paper : null;

        public static bool ShowsScene(string lineId) => lineId != null && SceneCards.Contains(lineId);
    }
}
