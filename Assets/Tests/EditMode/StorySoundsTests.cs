using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>Story sound map: every line exists in dialogues_8x.csv and every sound has its wav in Resources/Audio.</summary>
    public sealed class StorySoundsTests
    {
        private static NarrativeDatabase LoadRealDb()
        {
            string dir = Path.Combine(Application.streamingAssetsPath, "Narrative");
            return NarrativeDatabase.LoadFromDirectory(dir);
        }

        [Test]
        public void Every_Mapped_Line_Exists_In_The_Dialogue_Csv()
        {
            NarrativeDatabase db = LoadRealDb();

            foreach (string lineId in StorySounds.ByLine.Keys)
            {
                Assert.IsNotNull(db.GetLine(lineId), $"StorySounds maps unknown line '{lineId}'.");
            }
        }

        [Test]
        public void Every_Sound_Name_Has_A_Wav_File()
        {
            string folder = Path.Combine(Application.dataPath, "Resources", "Audio");

            foreach (string sound in StorySounds.Names)
            {
                Assert.IsTrue(File.Exists(Path.Combine(folder, sound + ".wav")), $"Missing Resources/Audio/{sound}.wav");
            }
        }

        [Test]
        public void Every_Mapped_Sound_Is_Listed_In_Names()
        {
            foreach (string sound in StorySounds.ByLine.Values)
            {
                CollectionAssert.Contains(StorySounds.Names, sound);
            }
        }

        [Test]
        public void Power_Cut_And_Restore_Lines_Map_To_Breaker_Sounds()
        {
            Assert.IsTrue(StorySounds.TryGetSound("D03_BREAKER_008", out string off));
            Assert.AreEqual(StorySounds.BreakerOff, off);

            Assert.IsTrue(StorySounds.TryGetSound("D03_BREAKER_OK_001", out string on));
            Assert.AreEqual(StorySounds.BreakerOn, on);
        }

        [Test]
        public void Phone_Lines_Map_To_Ring_And_Cut()
        {
            Assert.IsTrue(StorySounds.TryGetSound("D04_CALL_001", out string ring));
            Assert.AreEqual(StorySounds.PhoneRing, ring);

            foreach (string lineId in new[] { "D04_CALL_036", "D04_CALL_043", "D05_E4_005" })
            {
                Assert.IsTrue(StorySounds.TryGetSound(lineId, out string cut), lineId);
                Assert.AreEqual(StorySounds.PhoneCut, cut, lineId);
            }
        }

        [Test]
        public void Unknown_Or_Null_Line_Has_No_Sound()
        {
            Assert.IsFalse(StorySounds.TryGetSound("D03_BREAKER_009", out string unknown));
            Assert.IsNull(unknown);

            Assert.IsFalse(StorySounds.TryGetSound(null, out string none));
            Assert.IsNull(none);
        }
    }
}
