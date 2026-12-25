using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>
    /// Acts 3-4 played on the real data from the first night to an ending, the way the game layer drives them:
    /// mini-games answer with their result scene, everything else is a world trigger.
    /// </summary>
    public sealed class WeekFlowTests
    {
        private NarrativeDatabase _db;
        private GameState _state;
        private QuestLog _questLog;
        private TriggerTable _triggers;
        private DialogueRunner _runner;
        private NarrativeEventRouter _router;
        private readonly List<string> _shown = new List<string>();
        private readonly List<string> _events = new List<string>();
        private int _weekEnded;

        [SetUp]
        public void SetUp()
        {
            _db = NarrativeDatabase.LoadFromDirectory(Path.Combine(Application.streamingAssetsPath, "Narrative"));
            _state = new GameState(_db);
            _questLog = new QuestLog(_db, _state);
            _triggers = new TriggerTable(_db, _state);
            _runner = new DialogueRunner(_db, _state);
            _router = new NarrativeEventRouter(_runner, _state) { StopAfterFirstNight = false };
            _shown.Clear();
            _events.Clear();
            _weekEnded = 0;
            _runner.OnLineShown += (line, _) => _shown.Add(line.LineId);
            _runner.OnNarrativeEvent += _events.Add;
            _router.OnWeekEnded += () => _weekEnded++;

            foreach (string quest in new[] { "Q00_OPENING", "Q01_A_ASK_BABA", "Q01_B_FLYER", "Q01_MAIN_FIND_ROOM", "Q02_A_INSPECT_ROOM", "Q02_B_NEGOTIATE", "Q02_C_CLEAN_404" })
            {
                _state.CompleteQuest(quest);
            }
            foreach (string flag in new[] { "heard_tien404", "reached_xomtro", "rented_404", "read_letter", "kept_letter", "found_mom_money", "read_breaker_note", "found_math_test" })
            {
                _state.SetFlag(flag, true);
            }
            _state.AddItem("item_fan");
            _state.AddItem("item_letter");
            _state.SetInt("noodle_count", 1);
            _state.SetInt("rel_baba", 2);
            _state.SetInt(GameState.Money, 203000);
        }

        [TearDown]
        public void TearDown()
        {
            _router.Dispose();
            _questLog.Dispose();
        }

        private void Play(params string[] picks)
        {
            int next = 0;
            for (int guard = 0; _runner.IsRunning; guard++)
            {
                Assert.Less(guard, 500, "Scene never ends");
                if (_runner.CurrentKind == DialogueStepKind.Line) { _runner.Advance(); continue; }

                Assert.Less(next, picks.Length, $"Unexpected choice in {_runner.CurrentSceneId}");
                int index = -1;
                for (int i = 0; i < _runner.CurrentChoices.Count; i++)
                {
                    if (_runner.CurrentChoices[i].Line.LineId == picks[next]) index = i;
                }
                Assert.GreaterOrEqual(index, 0, $"Choice {picks[next]} is not offered");
                next++;
                _runner.Choose(index);
            }
            Assert.AreEqual(picks.Length, next, "Not every pick was reached");
        }

        private void Press(string triggerId, string expectedScene, params string[] picks)
        {
            Assert.IsTrue(_triggers.TryExecute(triggerId, TriggerInput.InteractE, _runner, out TriggerDef fired), $"{triggerId} does nothing");
            Assert.AreEqual(expectedScene, fired.SceneId);
            Play(picks);
        }

        private void PlayToThursdayAfternoon()
        {
            Press("TRG_NIGHT_BED", "D02_NIGHT_BED", "D03_LO_006");
            Assert.AreEqual("MINIGAME_LO", _events[_events.Count - 1]);
            _runner.StartScene("D03_LO_WIN");
            Play("D03_MEETTI_003", "D03_BENCH_006", "D03_BENCH_029");
            Assert.AreEqual(4, _state.GetInt(GameState.Day));
            Assert.IsTrue(_state.GetFlag("ti_will_call"));
        }

        [Test]
        public void Whole_Week_Plays_From_First_Night_To_Ending_1()
        {
            PlayToThursdayAfternoon();
            Assert.AreEqual("Xoay tiền rồi về phòng 404 trước 21:00", _questLog.GetHudObjectiveSummary());

            Press("TRG_TI_BIKE", "D03_TI_BIKE");
            Assert.IsFalse(_triggers.CanTrigger("TRG_TI_BIKE", TriggerInput.InspectF));
            Press("TRG_COTU", "D_COTU", "D_COTU_004");
            Press("TRG_NIGHT_BED", "D03_HOME", "D03_HOME_002");
            Assert.AreEqual(18 * 60 + 45, _state.GetInt(GameState.Clock));
            Assert.IsTrue(_triggers.CanTrigger("TRG_MEME_WIBU", TriggerInput.InteractE));

            Press("TRG_NIGHT_BED", "D03_HOME", "D03_HOME_003", "D03_BREAKER_005", "D03_ROOM403_007", "D03_RAIN_003");
            Assert.AreEqual(7, _state.GetInt(GameState.Day));
            Assert.IsFalse(_state.HasItem("item_noodle_pack"));

            Press("TRG_BOOTH", "D04_NO_CARD");
            Press("TRG_BABA", "D_BABA", "D_BABA_006");
            Assert.AreEqual("Ra bốt V-NÉT gọi điện về nhà", _questLog.GetHudObjectiveSummary());
            Press("TRG_BOOTH", "D04_TI_BOOTH");
            Press("TRG_BOOTH", "D04_CALL", "D04_CALL_008", "D04_CALL_021", "D04_CALL_033");

            Assert.IsTrue(_state.GetFlag("ending_1"));
            Assert.AreEqual(1, _weekEnded);
            CollectionAssert.Contains(_shown, "D04_TI_CALL_005", "Tí's bike pays off");
        }

        // The three recipes below are the ones written in docs/CAN_KIEM_TRA_TRONG_GAME.md
        [Test]
        public void Recipe_Ending_2_Lie_To_Father_With_Money_Left()
        {
            PlayToThursdayAfternoon();
            Press("TRG_NIGHT_BED", "D03_HOME", "D03_HOME_003", "D03_BREAKER_005", "D03_ROOM403_007", "D03_RAIN_003");
            Press("TRG_BABA", "D_BABA", "D_BABA_006");
            Press("TRG_BOOTH", "D04_TI_BOOTH");
            Press("TRG_BOOTH", "D04_CALL", "D04_CALL_008", "D04_CALL_021", "D04_CALL_032");
            Assert.Greater(_state.GetInt(GameState.Money), 10000);
            Assert.IsTrue(_state.GetFlag("ending_2"));
        }

        [Test]
        public void Recipe_Ending_3_Broke_And_Loved_By_Ba_Ba()
        {
            Press("TRG_NIGHT_BED", "D02_NIGHT_BED", "D03_LO_005");
            _runner.StartScene("D03_LO_WIN");
            Play("D03_MEETTI_003", "D03_BENCH_006", "D03_BENCH_029");
            Press("TRG_BABA", "D_BABA", "D_BABA_003");
            Press("TRG_BABA", "D_BABA", "D_BABA_005");
            Press("TRG_COTU", "D_COTU", "D_COTU_003");
            Press("TRG_COTU", "D_COTU", "D_COTU_004");
            Press("TRG_NIGHT_BED", "D03_HOME", "D03_HOME_003", "D03_BREAKER_005", "D03_ROOM403_007", "D03_RAIN_003");
            Press("TRG_BABA", "D_BABA", "D_BABA_006");
            Press("TRG_BABA", "D_BABA", "D_BABA_004", "D_BABA_009h");
            Assert.LessOrEqual(_state.GetInt(GameState.Money), 10000);
            Assert.GreaterOrEqual(_state.GetInt("rel_baba"), 5);
            Press("TRG_BOOTH", "D04_TI_BOOTH");
            Press("TRG_BOOTH", "D04_CALL", "D04_CALL_008", "D04_CALL_021", "D04_CALL_032");
            Assert.IsTrue(_state.GetFlag("ending_3"));
        }

        [Test]
        public void Recipe_Ending_4_Id_Card_Still_At_The_Pawnshop()
        {
            PlayToThursdayAfternoon();
            Press("TRG_CHUTAM", "D_CHUTAM", "D_CHUTAM_005", "D_CHUTAM_015", "D_CHUTAM_009");
            Press("TRG_NIGHT_BED", "D03_HOME", "D03_HOME_003", "D03_BREAKER_005", "D03_ROOM403_007", "D03_RAIN_003");
            Press("TRG_BABA", "D_BABA", "D_BABA_006");
            Press("TRG_BOOTH", "D04_TI_BOOTH");
            Press("TRG_BOOTH", "D04_CALL", "D04_CALL_008", "D04_CALL_021");
            Assert.IsTrue(_state.GetFlag("ending_4"));
        }

        [Test]
        public void Rain_Radio_Ledger_And_Rice_Pay_Off_In_The_Call_And_Ending_1()
        {
            PlayToThursdayAfternoon();
            _state.SetInt("rel_baba", 3);
            string radioRoom = null;
            _runner.OnGoto += place => { if (_runner.CurrentSceneId == StoryVfx.RadioScene) radioRoom = place; };
            Press("TRG_NIGHT_BED", "D03_HOME", "D03_HOME_003", "D03_BREAKER_005", "D03_ROOM403_007", "D03_RAIN_005");
            CollectionAssert.Contains(_shown, "D03_RAIN_009");
            Assert.AreEqual(WeekCast.LocationRoom404, radioRoom, "Tí is put on stage by this goto");
            Assert.IsTrue(_state.GetFlag("ti_fixed_radio"));
            Assert.AreEqual(7, _state.GetInt(GameState.Day));
            Assert.AreEqual(17 * 60, _state.GetInt(GameState.Clock));

            Press("TRG_BABA", "D_BABA", "D_BABA_004", "D_BABA_009g");
            Press("TRG_BABA", "D_BABA", "D_BABA_006");
            Press("TRG_BOOTH", "D04_TI_BOOTH");
            Press("TRG_BOOTH", "D04_CALL", "D04_CALL_008b", "D04_CALL_021", "D04_CALL_034b");

            Assert.AreEqual(3, _state.GetInt("honesty"));
            Assert.IsTrue(_state.GetFlag("ending_1"));
            CollectionAssert.Contains(_shown, "D05_E1_012c");
        }

        [TestCase("father_85_revealed", true)]
        [TestCase("father_loan_admitted", true)]
        [TestCase("asked_rice", false)]
        public void Hung_Is_Only_Recognised_After_Father_Told_About_85(string told, bool recognised)
        {
            _state.SetFlag("saw_first_page", true);
            _state.SetFlag(told, true);
            _runner.StartScene("D05_E1");
            Play();
            Assert.AreEqual(recognised, _shown.Contains("D05_E1_012d"));
        }

        [Test]
        public void Rain_Gives_A_Second_Chance_With_Room_403()
        {
            _runner.StartScene("D03_RAIN");
            while (_runner.CurrentKind == DialogueStepKind.Line) _runner.Advance();
            _runner.Choose(2);
            Assert.AreEqual("D03_RAIN_011", _runner.CurrentLine.LineId, "Linh throws his own excuse back first");
            Assert.AreEqual(1, _state.GetInt("rel_403"));
        }

        [Test]
        public void Without_The_Dream_Saturday_Has_No_Radio()
        {
            _runner.StartScene("T_CAL_SAT");
            Play();
            Assert.IsFalse(_state.GetFlag("ti_fixed_radio"));
            CollectionAssert.DoesNotContain(_shown, "D04_SAT_002");
            Assert.AreEqual(7, _state.GetInt(GameState.Day));
        }

        [Test]
        public void Reset_During_The_Night_Does_Not_Start_Tuesday()
        {
            _runner.StartScene("D02_NIGHT_BED");
            while (_runner.CurrentLine.LineId != "D02_NIGHT_BED_003") _runner.Advance();
            _router.CancelPending();
            _runner.Stop();
            Assert.IsFalse(_runner.IsRunning);
        }

        [Test]
        public void Three_Debts_And_No_Money_Still_Reach_Thursday_And_Sunday()
        {
            _state.SetInt("debt_cotu_meals", 3);
            _state.SetInt(GameState.Money, 0);
            Press("TRG_NIGHT_BED", "D02_NIGHT_BED", "D03_LO_006");
            Assert.AreEqual(4, _state.GetInt(GameState.Day));
            Assert.IsTrue(_state.GetFlag("cotu_shouted"));
            Assert.AreEqual(3, _state.GetInt("debt_cotu_meals"));

            _runner.StartScene("D03_BREAKER_OK");
            Play("D03_ROOM403_006", "D03_RAIN_005");
            Assert.AreEqual(7, _state.GetInt(GameState.Day));
        }

        [TestCase(5000, 3500, "D03_BREAKER_001b")]
        [TestCase(1000, 1000, "D03_BREAKER_001c")]
        public void Thursday_Noodles_Are_Bought_Or_Given_Never_Free_From_Nowhere(int money, int left, string line)
        {
            _state.SetInt(GameState.Money, money);
            _runner.StartScene("D03_BREAKER");
            Assert.AreEqual(line, _runner.CurrentLine.LineId);
            Assert.AreEqual(left, _state.GetInt(GameState.Money));
            Assert.IsTrue(_state.HasItem("item_noodle_pack"));
        }

        [Test]
        public void Thursday_Ends_By_Itself_At_The_Clock_Ceiling()
        {
            PlayToThursdayAfternoon();
            _state.SetInt(GameState.Hunger, 80);
            Assert.IsNull(SurvivalRules.GetPendingScene(_state));
            _state.SetInt(GameState.Clock, StoryClockRules.BeforeNightCeiling);
            Assert.AreEqual("D03_LATE", SurvivalRules.GetPendingScene(_state));
            _runner.StartScene("D03_LATE");
            Assert.IsNotNull(_runner.CurrentLine);
            _runner.Advance();
            Assert.IsNull(SurvivalRules.GetPendingScene(_state));
        }

        [TestCase(false, "D05_E1_012", "D05_E1_012b")]
        [TestCase(true, "D05_E1_012b", "D05_E1_012")]
        public void Ending_1_Does_Not_Boast_About_A_Pawned_Fan(bool pawned, string expected, string absent)
        {
            _state.SetFlag("pawn_fan", pawned);
            _state.SetFlag("father_85_revealed", true);
            _runner.StartScene("D05_E1");
            Play();
            CollectionAssert.Contains(_shown, expected);
            CollectionAssert.DoesNotContain(_shown, absent);
        }

        [TestCase(30, 8f)]
        [TestCase(29, 6f)]
        public void Tired_Player_Has_Less_Time_To_Answer(int spirit, float seconds)
        {
            _state.SetInt(GameState.Spirit, spirit);
            _runner.StartScene("D04_CALL");
            while (_runner.CurrentKind == DialogueStepKind.Line) _runner.Advance();
            Assert.AreEqual(seconds, _runner.CurrentChoiceTimeLimit);
        }
    }
}
