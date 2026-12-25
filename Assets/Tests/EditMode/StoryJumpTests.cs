using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>F1 shortcuts: every slot lands where the panel says, with a state the story can go on from.</summary>
    public sealed class StoryJumpTests
    {
        private NarrativeDatabase _db;

        [SetUp]
        public void SetUp() =>
            _db = NarrativeDatabase.LoadFromDirectory(Path.Combine(Application.streamingAssetsPath, "Narrative"));

        [TestCase(1, "D03_LO", 3)]
        [TestCase(2, null, 4)]
        [TestCase(3, "D03_RAIN", 4)]
        [TestCase(4, "D04_SAT", 6)]
        [TestCase(5, null, 7)]
        [TestCase(6, null, 7)]
        [TestCase(7, null, 7)]
        [TestCase(8, null, 7)]
        [TestCase(9, null, 7)]
        public void Slot_Lands_On_Its_Day_And_Scene(int slot, string scene, int day)
        {
            GameState state = StoryJump.Build(_db, slot, out string start);
            Assert.AreEqual(scene, start);
            if (slot == 1) Assert.GreaterOrEqual(state.GetInt(GameState.Day), day);
            else Assert.AreEqual(day, state.GetInt(GameState.Day));
            Assert.AreEqual(slot >= 6, state.GetFlag("has_phone_card"));
        }

        [TestCase(6, "ending_1", "D04_CALL_033")]
        [TestCase(7, "ending_2", "D04_CALL_032")]
        [TestCase(8, "ending_3", "D04_CALL_032")]
        [TestCase(9, "ending_4", null)]
        public void Call_Slots_Reach_Their_Ending(int slot, string ending, string answerToFather)
        {
            var live = new GameState(_db);
            live.CopyFrom(StoryJump.Build(_db, slot, out _));
            var runner = new DialogueRunner(_db, live);

            runner.StartScene("D04_CALL");
            for (int guard = 0; runner.IsRunning; guard++)
            {
                Assert.Less(guard, 300);
                if (runner.CurrentKind == DialogueStepKind.Line) { runner.Advance(); continue; }
                int pick = 0;
                for (int i = 0; i < runner.CurrentChoices.Count; i++)
                {
                    if (runner.CurrentChoices[i].Line.LineId == answerToFather) pick = i;
                }
                runner.Choose(pick);
            }
            Assert.IsTrue(live.GetFlag(ending));
        }

        [Test]
        public void Copy_Leaves_Nothing_Of_The_Old_Game()
        {
            var live = new GameState(_db);
            live.SetFlag("fainted", true);
            live.AddItem("item_coil_stove");
            GameState target = StoryJump.Build(_db, 5, out _);

            live.CopyFrom(target);

            Assert.IsFalse(live.GetFlag("fainted"));
            CollectionAssert.AreEqual(target.Items, live.Items);
            CollectionAssert.AreEqual(target.Album, live.Album);
            foreach (VariableDef def in _db.Variables)
            {
                if (def.Kind == VariableKind.Int) Assert.AreEqual(target.GetInt(def.Id), live.GetInt(def.Id), def.Id);
            }
            foreach (QuestDef quest in _db.Quests)
            {
                Assert.AreEqual(target.GetQuestStatus(quest.Id), live.GetQuestStatus(quest.Id), quest.Id);
            }
        }
    }
}
