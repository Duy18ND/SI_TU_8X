using NUnit.Framework;

namespace SiTu8X.Narrative.Tests
{
    /// <summary>T33: background sound follows the hour, the distance from the street and the room door.</summary>
    public sealed class SoundMixTests
    {
        private const float Street = 0f;
        private const float Courtyard = 100f;

        [Test]
        public void Cicadas_SingByDay_AndCricketsTakeOverAtNight()
        {
            SoundMix afternoon = SoundMix.At(15 * 60 + 30, Courtyard, indoors: false);
            SoundMix night = SoundMix.At(21 * 60, Courtyard, indoors: false);

            Assert.AreEqual(1f, afternoon.Cicada, 0.001f);
            Assert.AreEqual(0f, afternoon.Night, 0.001f);
            Assert.AreEqual(0f, night.Cicada, 0.001f);
            Assert.AreEqual(1f, night.Night, 0.001f);
        }

        [Test]
        public void SomethingIsAlwaysHeard_AtEveryMinuteOfTheDay()
        {
            for (int minute = 0; minute < 24 * 60; minute++)
            {
                SoundMix mix = SoundMix.At(minute, Courtyard, indoors: false);
                Assert.Greater(mix.Cicada + mix.Night, 0.2f, $"silent at {minute / 60:00}:{minute % 60:00}");
            }
        }

        [Test]
        public void City_FadesDeepInTheAlley_AndWallsMuffleEverything()
        {
            SoundMix street = SoundMix.At(930, Street, indoors: false);
            SoundMix yard = SoundMix.At(930, Courtyard, indoors: false);
            SoundMix room = SoundMix.At(930, Courtyard, indoors: true);

            Assert.Greater(street.City, yard.City * 3f);
            Assert.Less(room.Cicada, yard.Cicada);
            Assert.Less(room.City, yard.City);
        }

        [Test]
        public void Opening_InTheVillage_HasNoCityAndNoCicadas()
        {
            Assert.AreEqual(0f, SoundMix.Opening.City);
            Assert.AreEqual(0f, SoundMix.Opening.Cicada);
            Assert.Greater(SoundMix.Opening.Night, 0f);
        }

        [Test]
        public void EveryVoicePitch_StaysNatural()
        {
            foreach (string id in new[] { "TUNG", "BO", "ME", "LINH", "TUAN", "CO_TU", "nobody", null })
            {
                Assert.That(VoicePitch.For(id), Is.InRange(0.6f, 1.5f), id);
            }
        }
    }
}
