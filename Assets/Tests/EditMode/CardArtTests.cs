using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SiTu8X.Narrative.Tests
{
    public sealed class CardArtTests
    {
        private NarrativeDatabase _db;

        [OneTimeSetUp]
        public void LoadData() =>
            _db = NarrativeDatabase.LoadFromDirectory(Path.Combine(Application.streamingAssetsPath, "Narrative"));

        [Test]
        public void Every_Paper_Belongs_To_A_Card_And_Has_Its_Picture()
        {
            foreach (var pair in CardArt.AllPapers)
            {
                Assert.AreEqual(LineType.Card, _db.GetLine(pair.Key).Type, pair.Key);
                string file = Path.Combine(Application.streamingAssetsPath, "../Resources", CardArt.PaperFolder, pair.Value + ".png");
                Assert.IsTrue(File.Exists(file), file);
            }
        }

        [Test]
        public void Every_See_Through_Card_Exists_And_Is_Not_Hidden_By_A_Paper()
        {
            foreach (string lineId in CardArt.AllSceneCards)
            {
                Assert.AreEqual(LineType.Card, _db.GetLine(lineId).Type, lineId);
                Assert.IsNull(CardArt.PaperFor(lineId));
            }
        }
    }
}
