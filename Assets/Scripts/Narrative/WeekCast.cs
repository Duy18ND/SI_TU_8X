using System;

namespace SiTu8X.Narrative
{
    public enum TiPlace
    {
        Hidden,
        Booth,
        Yard,
        Room404
    }

    public readonly struct WeekCastPlan
    {
        /// <summary>Where Tí stands in Ngõ 199 / Xóm Trọ.</summary>
        public readonly TiPlace Ti;

        /// <summary>Tuấn and Linh eat with Tùng in the yard.</summary>
        public readonly bool NeighboursInYard;

        /// <summary>Lò Thầy Chín at noon: the class has gone home, only Tí is left on the bench.</summary>
        public readonly bool LoNoon;

        public WeekCastPlan(TiPlace ti, bool neighboursInYard, bool loNoon)
        {
            Ti = ti;
            NeighboursInYard = neighboursInYard;
            LoNoon = loNoon;
        }
    }

    /// <summary>Hồi 3-4: who is on stage for a given state, dialogue scene and place.</summary>
    public static class WeekCast
    {
        public const string LocationStreet = "LOC_NGO199";
        public const string LocationYard = "LOC_XOMTRO";
        public const string LocationRoom404 = "LOC_ROOM404";
        public const string LocationLo = "LOC_LO";
        public const string LocationLoBench = "LOC_LO_BENCH";
        public const string DinnerEndingScene = "D05_E1";
        public const int DaySunday = 7;

        public static bool IsLoLocation(string locationId) =>
            locationId == LocationLo || locationId == LocationLoBench;

        /// <param name="sceneId">The running (or just finished) dialogue scene; null after a reset.</param>
        /// <param name="locationId">The last goto location; null after a reset.</param>
        public static WeekCastPlan Evaluate(GameState state, string sceneId, string locationId)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));

            bool dinner = sceneId == DinnerEndingScene && locationId == LocationYard;
            TiPlace ti = TiPlace.Hidden;
            if (dinner)
            {
                if (state.GetInt("rel_ti") >= 2) ti = TiPlace.Yard;
            }
            else if (sceneId == StoryVfx.RadioScene && locationId == LocationRoom404)
            {
                ti = TiPlace.Room404;
            }
            else if (state.GetInt(GameState.Day) == DaySunday && state.GetFlag("ti_will_call") && !HasEnded(state))
            {
                ti = TiPlace.Booth;
            }

            bool neighbours = dinner && state.GetInt("rel_403") >= 2;
            return new WeekCastPlan(ti, neighbours, locationId == LocationLoBench);
        }

        private static bool HasEnded(GameState state) =>
            state.GetFlag("ending_1") || state.GetFlag("ending_2") ||
            state.GetFlag("ending_3") || state.GetFlag("ending_4");
    }
}
