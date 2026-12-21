using System.Collections.Generic;

namespace SiTu8X.Narrative
{
    /// <summary>Album totals shown as "đã gặp / tổng". Múa Quạt is out of the game until v0.3.</summary>
    public static class MemeCatalog
    {
        public const string RetiredMemeId = "MEME_IDOL_MUA_QUAT";
        public const int DemoTotal = 8;
        public const int FullTotal = 13;

        public static int TotalFor(int day) => day <= 1 ? DemoTotal : FullTotal;
    }

    /// <summary>
    /// TM9 (STORY_IDEAS F4): end-of-week sheet. Facts, one remark and a title. Deliberately no total score
    /// or rank, because the story is about no longer measuring yourself against others.
    /// </summary>
    public sealed class WeekReport
    {
        public string Title { get; private set; }
        public string Remark { get; private set; }
        public string Facts { get; private set; }

        public static WeekReport Build(GameState s)
        {
            return new WeekReport
            {
                Title = GetTitle(s),
                Remark = GetRemark(s),
                Facts = GetFacts(s)
            };
        }

        private static string GetTitle(GameState s)
        {
            if (s.GetFlag("ending_4")) return "Đã Biết Đọc Chữ Bố";
            if (s.GetFlag("ending_1")) return "Tấm Chiếu Đã Từng Trải";
            if (s.GetFlag("ending_3")) return "Con Nuôi Ngõ 199";
            return "Chiến Thần Mì 2 Tôm";
        }

        private static string GetRemark(GameState s)
        {
            if (s.GetFlag("pawn_cmt")) return "Cái tên còn nằm trong ngăn kéo chú Tám.";
            if (s.GetFlag("fainted")) return "Có hôm ngất giữa đường. Có người trong ngõ đỡ dậy.";
            if (s.GetInt("debt_cotu_meals") > 0) return "Sổ cô Tư còn một dòng tên Tùng.";
            if (s.GetFlag("paid_ti_tea")) return "Sổ bà Ba bớt được một dòng.";
            return "Bảy ngày. Chưa đỗ gì, mà đã thuộc đường.";
        }

        private static string GetFacts(GameState s)
        {
            string money = DialogueRunner.FormatNumber(s.GetInt(GameState.Money));
            string debt = s.GetInt("debt_cotu_meals") == 0
                ? "không nợ"
                : DialogueRunner.FormatNumber(s.GetInt("debt_cotu_amount")) + "₫";

            return $"Ví còn {money}₫   ·   Mì đã ăn: {s.GetInt("noodle_count")} gói   ·   Nói thật: {s.GetInt("honesty")}/3\n" +
                   $"Cô Tư: {debt}   ·   Đang cắm: {GetPawned(s)}   ·   Meme bắt gặp: {s.Album.Count}/{MemeCatalog.FullTotal}";
        }

        private static string GetPawned(GameState s)
        {
            var names = new List<string>(3);
            if (s.GetFlag("pawn_fan")) names.Add("quạt");
            if (s.GetFlag("pawn_watch")) names.Add("đồng hồ");
            if (s.GetFlag("pawn_cmt")) names.Add("chứng minh thư");
            return names.Count == 0 ? "không" : string.Join(", ", names);
        }
    }
}
