using System;

namespace SiTu8X.Narrative
{
    public enum MiniGameResult
    {
        Running,
        Won,
        Lost
    }

    /// <summary>
    /// Q03_A "Chảo lửa": a marker sweeps across a bar; a press inside the green zone copies a bit of the line.
    /// Sleepiness climbs on its own and on missed presses. Three lines copied wins; time out or nodding off loses.
    /// </summary>
    public sealed class LoMiniGame
    {
        public const float Duration = 60f;
        public const int LineCount = 3;
        public const int HitsPerLineOutline = 3;
        public const int HitsPerLineByHand = 4;
        public const float SweepSpeed = 0.7f;      // bar lengths per second
        public const float ZoneHalfWidth = 0.14f;
        public const float PressCooldown = 0.35f;
        public const float SleepStart = 20f;
        public const float SleepMax = 100f;
        public const float SleepPerSecond = 2.5f;
        public const float SleepPerMiss = 8f;
        public const float SleepPerHit = 14f;

        private static readonly float[] ZoneCenters = { 0.5f, 0.3f, 0.7f, 0.42f, 0.62f };

        private float _phase;
        private float _cooldown;
        private int _zoneIndex;

        public LoMiniGame(bool boughtOutline)
        {
            HitsPerLine = boughtOutline ? HitsPerLineOutline : HitsPerLineByHand;
            TimeLeft = Duration;
            Sleepiness = SleepStart;
        }

        public MiniGameResult Result { get; private set; }
        public int HitsPerLine { get; }
        public int HitsInLine { get; private set; }
        public int LinesDone { get; private set; }
        public float TimeLeft { get; private set; }
        public float Sleepiness { get; private set; }
        public float ZoneCenter => ZoneCenters[_zoneIndex % ZoneCenters.Length];
        public bool IsMarkerInZone => Math.Abs(Marker - ZoneCenter) <= ZoneHalfWidth;

        /// <summary>Marker position 0..1, bouncing between both ends.</summary>
        public float Marker
        {
            get
            {
                float t = _phase % 2f;
                return t <= 1f ? t : 2f - t;
            }
        }

        public void Tick(float dt)
        {
            if (Result != MiniGameResult.Running || dt <= 0f) return;

            _phase = (_phase + dt * SweepSpeed) % 2f;
            _cooldown = Math.Max(0f, _cooldown - dt);
            TimeLeft = Math.Max(0f, TimeLeft - dt);
            Sleepiness = Math.Min(SleepMax, Sleepiness + SleepPerSecond * dt);

            if (Sleepiness >= SleepMax || TimeLeft <= 0f) Result = MiniGameResult.Lost;
        }

        /// <summary>Returns true for a good hit. Presses during the short cooldown are ignored.</summary>
        public bool Press()
        {
            if (Result != MiniGameResult.Running || _cooldown > 0f) return false;
            _cooldown = PressCooldown;

            if (!IsMarkerInZone)
            {
                Sleepiness = Math.Min(SleepMax, Sleepiness + SleepPerMiss);
                if (Sleepiness >= SleepMax) Result = MiniGameResult.Lost;
                return false;
            }

            Sleepiness = Math.Max(0f, Sleepiness - SleepPerHit);
            _zoneIndex++;
            HitsInLine++;
            if (HitsInLine >= HitsPerLine)
            {
                LinesDone++;
                HitsInLine = 0;
                if (LinesDone >= LineCount) Result = MiniGameResult.Won;
            }
            return true;
        }
    }

    public enum BreakerStage
    {
        Dark,
        Corridor,
        AtBreaker
    }

    /// <summary>
    /// Q03_E: F turns the torch on, A/D in turn gropes along the corridor, E flips the breaker. 15 seconds.
    /// </summary>
    public sealed class BreakerMiniGame
    {
        public const float Duration = 15f;
        public const int StepsNeeded = 16;

        private int _steps;
        private int _lastSide; // -1 = A, 1 = D, 0 = no step yet

        public MiniGameResult Result { get; private set; }
        public BreakerStage Stage { get; private set; }
        public float TimeLeft { get; private set; } = Duration;
        public float Progress => _steps / (float)StepsNeeded;
        public bool IsLightOn => Stage != BreakerStage.Dark;

        public void Tick(float dt)
        {
            if (Result != MiniGameResult.Running || dt <= 0f) return;

            TimeLeft = Math.Max(0f, TimeLeft - dt);
            if (TimeLeft <= 0f) Result = MiniGameResult.Lost;
        }

        public bool PressLight()
        {
            if (Result != MiniGameResult.Running || Stage != BreakerStage.Dark) return false;
            Stage = BreakerStage.Corridor;
            return true;
        }

        /// <summary>Returns true if the step moved Tùng forward; the same side twice does not.</summary>
        public bool PressStep(bool left)
        {
            if (Result != MiniGameResult.Running || Stage != BreakerStage.Corridor) return false;

            int side = left ? -1 : 1;
            if (side == _lastSide) return false;
            _lastSide = side;

            _steps++;
            if (_steps >= StepsNeeded) Stage = BreakerStage.AtBreaker;
            return true;
        }

        public bool PressSwitch()
        {
            if (Result != MiniGameResult.Running || Stage != BreakerStage.AtBreaker) return false;
            Result = MiniGameResult.Won;
            return true;
        }
    }
}
