using System;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// What the phone booth timer shows during D04_CALL: counts down from 60 real seconds, never below 1 while
    /// the line is still open, and reads 0 exactly when the line-cut card appears.
    /// </summary>
    public sealed class CallTimerRules
    {
        public const int StartSeconds = 60;
        public const int UrgentBelow = 10;

        private float _elapsed;
        private bool _paused;
        private bool _cut;

        public bool IsVisible { get; private set; }
        public bool IsUrgent => DisplaySeconds < UrgentBelow;

        public int DisplaySeconds
        {
            get
            {
                if (_cut) return 0;
                int left = (int)Math.Ceiling(StartSeconds - _elapsed);
                return left < 1 ? 1 : left;
            }
        }

        public void Start()
        {
            _elapsed = 0f;
            _paused = false;
            _cut = false;
            IsVisible = true;
        }

        /// <summary>Freezes the number for the rest of the call (the pawned id card ending).</summary>
        public void Pause() => _paused = true;

        public void Tick(float dt)
        {
            if (!IsVisible || _paused || _cut || dt <= 0f) return;
            _elapsed = Math.Min(StartSeconds, _elapsed + dt);
        }

        public void OnLineShown(string sceneId, string lineId)
        {
            if (!IsVisible) return;

            // D05_E4_006 is the card "Hai ngày sau": the call is long over by then.
            if ((sceneId != "D04_CALL" && sceneId != "D05_E4") || lineId == "D05_E4_006")
            {
                Hide();
            }
            else if (lineId == "D04_CALL_036" || lineId == "D04_CALL_043")
            {
                _cut = true;
            }
        }

        public void Hide() => IsVisible = false;
    }
}
