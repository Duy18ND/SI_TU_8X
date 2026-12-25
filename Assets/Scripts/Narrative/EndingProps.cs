using System;

namespace SiTu8X.Narrative
{
    public readonly struct EndingPropsPlan
    {
        /// <summary>D05_E1: the tray with bowls and chopsticks stands in the yard.</summary>
        public readonly bool Dinner;

        /// <summary>Places laid with a bowl and chopsticks: Tùng and whoever came.</summary>
        public readonly int Bowls;

        /// <summary>Tofu plate and soup bowl brought by Tuấn and Linh (D05_E1_007).</summary>
        public readonly bool TofuAndSoup;

        /// <summary>Bà Ba's teapot (D05_E1_008).</summary>
        public readonly bool Teapot;

        /// <summary>The pair nobody takes, because Tí did not come (D05_E1_009a).</summary>
        public readonly bool SpareChopsticks;

        /// <summary>D05_E2: floors of the noodle-pack tower in room 404, 0 = no tower.</summary>
        public readonly int NoodleFloors;

        /// <summary>D05_E2: the certificate is on the wall (from D05_E2_003 on).</summary>
        public readonly bool Certificate;

        public EndingPropsPlan(bool dinner, int bowls, bool tofuAndSoup, bool teapot, bool spareChopsticks,
            int noodleFloors, bool certificate)
        {
            Dinner = dinner;
            Bowls = bowls;
            TofuAndSoup = tofuAndSoup;
            Teapot = teapot;
            SpareChopsticks = spareChopsticks;
            NoodleFloors = noodleFloors;
            Certificate = certificate;
        }
    }

    /// <summary>ENDING_DESIGN.md §4.3-4.4: which ending props are out for a given state, scene, place and line.</summary>
    public static class EndingProps
    {
        public const string NoodleEndingScene = "D05_E2";
        public const string CertificateLine = "D05_E2_003";
        public const int MaxNoodleFloors = 10;

        /// <summary>
        /// Latches the certificate: it goes up on the line that mentions it and stays for the rest of that scene.
        /// </summary>
        /// <param name="lineId">The line on screen; null between lines and after the scene ended.</param>
        public static bool CertificateUp(bool wasUp, string sceneId, string lineId) =>
            sceneId == NoodleEndingScene && (wasUp || lineId == CertificateLine);

        /// <param name="sceneId">The running (or just finished) dialogue scene; null after a reset.</param>
        /// <param name="locationId">The last goto location; null after a reset.</param>
        public static EndingPropsPlan Evaluate(GameState state, string sceneId, string locationId, bool certificateUp)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));

            if (sceneId == WeekCast.DinnerEndingScene && locationId == WeekCast.LocationYard)
            {
                bool neighbours = state.GetInt("rel_403") >= 2;
                bool ti = state.GetInt("rel_ti") >= 2;
                int bowls = 1 + (neighbours ? 2 : 0) + (ti ? 1 : 0);
                return new EndingPropsPlan(true, bowls, neighbours, state.GetInt("rel_baba") >= 2, !ti, 0, false);
            }

            if (sceneId == NoodleEndingScene && locationId == WeekCast.LocationRoom404)
            {
                int floors = Math.Max(0, Math.Min(state.GetInt("noodle_count"), MaxNoodleFloors));
                return new EndingPropsPlan(false, 0, false, false, false, floors, certificateUp);
            }

            return default;
        }
    }
}
