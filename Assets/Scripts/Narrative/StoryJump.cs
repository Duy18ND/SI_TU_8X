using System;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// Test shortcuts of the F1 panel: plays the real story on a scratch state up to a chosen point, so money,
    /// relations and flags are ones a player can really have. Never reachable in a release build.
    /// </summary>
    public static class StoryJump
    {
        public const int Count = 9;

        public const string Help =
            "1 Sáng T5 · 2 Chiều T5 · 3 Đêm mưa · 4 Tí sửa đài · 5 Chủ nhật 17:00\n" +
            "Trước cuộc gọi: 6 Kết 1 (\"Con chỉ biết con đang cố\") · 7 Kết 2, 8 Kết 3 (\"Con hơn hẳn nó\") · 9 Kết 4";

        private const int MaxSteps = 2000;

        /// <summary>Slots 6-9 stand Tùng at the phone booth instead of the alley head.</summary>
        public static bool StartsAtBooth(int slot) => slot >= 6;

        /// <param name="slot">1 to Count.</param>
        /// <param name="scene">Scene to start after copying the state, or null when Tùng is free to walk.</param>
        public static GameState Build(NarrativeDatabase db, int slot, out string scene)
        {
            if (slot < 1 || slot > Count) throw new ArgumentOutOfRangeException(nameof(slot));

            var state = new GameState(db);
            SetUpAfterMonday(state);
            var runner = new DialogueRunner(db, state);
            using (new QuestLog(db, state))
            using (new NarrativeEventRouter(runner, state))
            {
                scene = Play(runner, slot);
            }
            return state;
        }

        // A careful Monday: tip and tea from Bà Ba, room 404 cleaned, Mẹ's money found
        private static void SetUpAfterMonday(GameState state)
        {
            foreach (string quest in new[]
                     {
                         "Q00_OPENING", "Q01_A_ASK_BABA", "Q01_B_FLYER", "Q01_MAIN_FIND_ROOM", "Q02_A_INSPECT_ROOM",
                         "Q02_B_NEGOTIATE", "Q02_C_CLEAN_404", "Q02_D_FIRST_NIGHT"
                     })
            {
                state.CompleteQuest(quest);
            }
            foreach (string flag in new[]
                     {
                         "heard_tien404", "reached_xomtro", "insp_done", "rented_404", "read_letter", "kept_letter",
                         "found_mom_money", "read_breaker_note", "found_math_test", "got_hot_water", "watched_drama"
                     })
            {
                state.SetFlag(flag, true);
            }
            state.AddItem("item_fan");
            state.AddItem("item_letter");
            state.AddItem("item_address_note");
            state.SetInt("noodle_count", 1);
            state.SetInt("rel_baba", 2);
            state.SetInt(GameState.Money, 203000);
        }

        private static string Play(DialogueRunner runner, int slot)
        {
            bool toEnding3 = slot == 8;

            if (slot == 1)
            {
                Run(runner, "T_CAL_TUE", "D03_LO");
                return "D03_LO";
            }
            Run(runner, "T_CAL_TUE", null, toEnding3 ? "D03_LO_005" : "D03_LO_006");
            Run(runner, "D03_LO_WIN", null, "D03_MEETTI_003", "D03_BENCH_006", "D03_BENCH_029");
            if (slot == 2) return null;

            if (toEnding3)
            {
                Run(runner, "D_BABA", null, "D_BABA_003");
                Run(runner, "D_BABA", null, "D_BABA_005");
                Run(runner, "D_COTU", null, "D_COTU_003");
                Run(runner, "D_COTU", null, "D_COTU_004");
            }
            if (slot == 9) Run(runner, "D_CHUTAM", null, "D_CHUTAM_005", "D_CHUTAM_015", "D_CHUTAM_009");

            string stop = slot == 3 ? StoryVfx.RainScene : slot == 4 ? StoryVfx.RadioScene : null;
            Run(runner, "D03_BREAKER", stop, "D03_BREAKER_005", "D03_ROOM403_007", "D03_RAIN_003");
            if (stop != null || slot == 5) return stop;

            Run(runner, "D_BABA", null, "D_BABA_006");
            if (toEnding3) Run(runner, "D_BABA", null, "D_BABA_004", "D_BABA_009h");
            return null;
        }

        /// <summary>Plays a scene with the given picks, up to its end or to the first line of <paramref name="stopAt"/>.</summary>
        private static void Run(DialogueRunner runner, string scene, string stopAt, params string[] picks)
        {
            runner.StartScene(scene);
            int next = 0;
            for (int step = 0; runner.IsRunning; step++)
            {
                if (step > MaxSteps) throw new NarrativeDataException($"Story jump never leaves '{scene}'.");
                if (stopAt != null && runner.CurrentSceneId == stopAt) return;

                if (runner.CurrentKind == DialogueStepKind.Line)
                {
                    runner.Advance();
                    continue;
                }

                string pick = next < picks.Length ? picks[next++] : null;
                int index = -1;
                for (int i = 0; i < runner.CurrentChoices.Count; i++)
                {
                    if (runner.CurrentChoices[i].Line.LineId == pick) index = i;
                }
                if (index < 0) throw new NarrativeDataException($"Story jump: '{pick}' is not offered in '{runner.CurrentSceneId}'.");
                runner.Choose(index);
            }
        }
    }
}
