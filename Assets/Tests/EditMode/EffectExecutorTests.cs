using System.Collections.Generic;
using NUnit.Framework;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>T10: effects from NARRATIVE_DATA_SCHEMA.md §7 and GameState clamping / time decay.</summary>
    public sealed class EffectExecutorTests
    {
        private sealed class RecordingHost : IEffectHost
        {
            public readonly List<string> Calls = new List<string>();
            public void OnNarrativeEvent(string eventId) => Calls.Add("event:" + eventId);
            public void OnGoto(string locationId) => Calls.Add("goto:" + locationId);
            public void OnAlbumUnlocked(string memeId) => Calls.Add("album:" + memeId);
        }

        [Test]
        public void Add_Subtract_And_Variable_Operand()
        {
            var s = TestData.State();
            EffectExecutor.Apply("money-=1000; rel_baba+=1", s, null);
            Assert.AreEqual(449000, s.GetInt("money"));
            Assert.AreEqual(1, s.GetInt("rel_baba"));

            s.SetInt("debt_cotu_amount", 9000);
            EffectExecutor.Apply("money-=debt_cotu_amount", s, null);
            Assert.AreEqual(440000, s.GetInt("money"));
        }

        [Test]
        public void Money_Never_Goes_Below_Zero()
        {
            var s = TestData.State();
            EffectExecutor.Apply("money-=999999", s, null);
            Assert.AreEqual(0, s.GetInt("money"));
        }

        [Test]
        public void Variables_Clamp_To_Min_Max()
        {
            var s = TestData.State();
            EffectExecutor.Apply("rel_baba-=5", s, null);
            Assert.AreEqual(-1, s.GetInt("rel_baba"));
            EffectExecutor.Apply("rel_baba+=50", s, null);
            Assert.AreEqual(6, s.GetInt("rel_baba"));
            EffectExecutor.Apply("hunger+=500", s, null);
            Assert.AreEqual(100, s.GetInt("hunger"));
        }

        [Test]
        public void Set_With_Number_And_Clock()
        {
            var s = TestData.State();
            EffectExecutor.Apply("set:day=4; set:clock=05:30", s, null);
            Assert.AreEqual(4, s.GetInt("day"));
            Assert.AreEqual(330, s.GetInt("clock"));
        }

        [Test]
        public void Flags_And_Items()
        {
            var s = TestData.State();
            EffectExecutor.Apply("flag+=pawn_fan; item+=item_key_404", s, null);
            Assert.IsTrue(s.GetFlag("pawn_fan"));
            Assert.IsTrue(s.HasItem("item_key_404"));

            EffectExecutor.Apply("flag-=pawn_fan; item-=item_key_404", s, null);
            Assert.IsFalse(s.GetFlag("pawn_fan"));
            Assert.IsFalse(s.HasItem("item_key_404"));
        }

        [Test]
        public void Time_Advances_Clock_With_Hunger_And_Spirit_Decay()
        {
            var s = TestData.State(); // clock 930, hunger 60, spirit 70
            EffectExecutor.Apply("time+=60", s, null);
            Assert.AreEqual(990, s.GetInt("clock"));
            Assert.AreEqual(54, s.GetInt("hunger"));  // -1 / 10 min
            Assert.AreEqual(67, s.GetInt("spirit"));  // -1 / 20 min
        }

        [Test]
        public void Time_Decay_Carries_Remainders()
        {
            var s = TestData.State();
            EffectExecutor.Apply("time+=15", s, null); // hunger -1 (rem 5), spirit 0 (rem 15)
            Assert.AreEqual(59, s.GetInt("hunger"));
            Assert.AreEqual(70, s.GetInt("spirit"));
            EffectExecutor.Apply("time+=5", s, null);  // hunger -1 (rem 0), spirit -1 (rem 0)
            Assert.AreEqual(58, s.GetInt("hunger"));
            Assert.AreEqual(69, s.GetInt("spirit"));
            Assert.AreEqual(950, s.GetInt("clock"));
        }

        [Test]
        public void Quests_Objectives_Notebook_Album()
        {
            var s = TestData.State();
            var host = new RecordingHost();
            EffectExecutor.Apply("quest:start:Q02_B_NEGOTIATE; obj:done:OBJ_BUY_CARD; notebook+=NOTE_BREAKER; album+=MEME_AO_THAT", s, host);
            Assert.AreEqual(QuestStatus.Active, s.GetQuestStatus("Q02_B_NEGOTIATE"));
            Assert.IsTrue(s.IsObjectiveDone("OBJ_BUY_CARD"));
            CollectionAssert.Contains(s.Notebook, "NOTE_BREAKER");
            CollectionAssert.Contains(s.Album, "MEME_AO_THAT");
            CollectionAssert.AreEqual(new[] { "album:MEME_AO_THAT" }, host.Calls);

            EffectExecutor.Apply("quest:done:Q02_B_NEGOTIATE; album+=MEME_AO_THAT", s, host);
            Assert.AreEqual(QuestStatus.Done, s.GetQuestStatus("Q02_B_NEGOTIATE"));
            Assert.AreEqual(1, host.Calls.Count, "Album unlock only notifies once.");
        }

        [Test]
        public void Goto_And_Event_Are_Forwarded_In_Order()
        {
            var s = TestData.State();
            var host = new RecordingHost();
            EffectExecutor.Apply("goto:LOC_XOMTRO; event:NIGHT", s, host);
            CollectionAssert.AreEqual(new[] { "goto:LOC_XOMTRO", "event:NIGHT" }, host.Calls);
        }

        [Test]
        public void Effects_Apply_Left_To_Right()
        {
            var s = TestData.State();
            EffectExecutor.Apply("set:money=1000; money-=400; money+=50", s, null);
            Assert.AreEqual(650, s.GetInt("money"));
        }

        [TestCase("money*=2")]
        [TestCase("set:money")]
        [TestCase("flag+=")]
        [TestCase("random text")]
        public void Malformed_Effects_Throw(string effect)
        {
            Assert.Throws<NarrativeDataException>(() => EffectExecutor.Compile(effect));
        }

        [Test]
        public void Unknown_Ids_Throw_On_Apply()
        {
            var s = TestData.State();
            Assert.Throws<NarrativeDataException>(() => EffectExecutor.Apply("ghost+=1", s, null));
            Assert.Throws<NarrativeDataException>(() => EffectExecutor.Apply("flag+=ghost", s, null));
            Assert.Throws<NarrativeDataException>(() => EffectExecutor.Apply("item+=item_ghost", s, null));
        }
    }
}
