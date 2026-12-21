using System;

namespace SiTu8X.Narrative
{
    /// <summary>T33: how loud each background sound is, from the hour and from where Tùng stands.</summary>
    public readonly struct SoundMix
    {
        public readonly float Cicada;
        public readonly float Night;
        public readonly float City;

        private SoundMix(float cicada, float night, float city)
        {
            Cicada = cicada;
            Night = night;
            City = city;
        }

        private const float StreetEndZ = 14f;
        private const float DeepAlleyZ = 80f;
        private const float IndoorFactor = 0.4f;

        public const int NeighboursWake = 6 * 60;
        public const int NeighboursSleep = 22 * 60 + 30;

        /// <summary>Room 403's cassette and chatter: from 06:00 until the tape is switched off at 22:30.</summary>
        public static bool AreNeighboursAwake(int clock) => clock >= NeighboursWake && clock < NeighboursSleep;

        /// <summary>The opening takes place in the village on a June night: crickets only.</summary>
        public static SoundMix Opening => new SoundMix(0f, 0.6f, 0f);

        /// <param name="z">Distance into the alley: the street is below 14, the courtyard starts near 85.</param>
        public static SoundMix At(float clock, float z, bool indoors)
        {
            float daylight = Ramp(clock, 330f, 390f) * (1f - Ramp(clock, 1050f, DaylightCurve.DuskMinute));
            float dark = 1f - Ramp(clock, 300f, 360f) * (1f - Ramp(clock, 1080f, DaylightCurve.NightMinute));
            float depth = Ramp(z, StreetEndZ, DeepAlleyZ);
            float room = indoors ? IndoorFactor : 1f;

            return new SoundMix(
                daylight * (0.55f + 0.45f * depth) * room,
                dark * (0.35f + 0.65f * depth) * room,
                (1f - 0.75f * depth) * (1f - 0.35f * dark) * room);
        }

        private static float Ramp(float value, float from, float to) =>
            Math.Max(0f, Math.Min(1f, (value - from) / (to - from)));
    }

    /// <summary>
    /// T33: volume of each looping bed on its way to the mix. A world reset silences every bed at once, so nothing
    /// from the last game (the street, the cassette next door) bleeds into the opening.
    /// </summary>
    public sealed class AmbientFader
    {
        public const float FadePerSecond = 0.6f;

        private readonly float[] _levels;

        public AmbientFader(int beds)
        {
            _levels = new float[beds];
        }

        public float this[int bed] => _levels[bed];

        public float Step(int bed, float target, float deltaSeconds)
        {
            float current = _levels[bed];
            float step = FadePerSecond * Math.Max(0f, deltaSeconds);
            float next = target > current ? Math.Min(target, current + step) : Math.Max(target, current - step);
            _levels[bed] = next;
            return next;
        }

        public void Silence() => Array.Clear(_levels, 0, _levels.Length);
    }

    /// <summary>T33: pitch of the typing blip, so every neighbour "sounds" different without voice acting.</summary>
    public static class VoicePitch
    {
        public static float For(string speakerId)
        {
            switch (speakerId)
            {
                case "TUNG": return 1f;
                case "TI": return 1.08f;
                case "BO": return 0.66f;
                case "ONG_BAY": return 0.72f;
                case "CHU_TAM": return 0.74f;
                case "THAY_CHIN": return 0.7f;
                case "TUAN": return 0.86f;
                case "ME": return 1.22f;
                case "BA_BA": return 1.16f;
                case "BA_SAU": return 1.3f;
                case "CO_TU": return 1.26f;
                case "LINH": return 1.42f;
                default: return 0.92f;
            }
        }
    }
}
