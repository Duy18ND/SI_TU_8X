using SiTu8X.Core;
using SiTu8X.Narrative;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiTu8X.UI
{
    /// <summary>The V-NÉT phone timer, top centre (sorting order 32). Display rules live in CallTimerRules.</summary>
    public sealed class CallTimerView : MonoBehaviour
    {
        private readonly CallTimerRules _rules = new CallTimerRules();
        private GameStateHost _host;
        private DialogueRunner _runner;
        private GameObject _canvas;
        private TMP_Text _timeText;
        private string[] _labels;
        private int _shownSeconds = -1;

        public void Initialize(GameStateHost host)
        {
            _host = host;
            _runner = host.Runner;
            _runner.OnNarrativeEvent += HandleEvent;
            _runner.OnLineShown += HandleLineShown;
            _runner.OnSceneEnded += HandleSceneEnded;
            _host.OnWorldReset += HandleWorldReset;
        }

        private void OnDestroy()
        {
            if (_runner != null)
            {
                _runner.OnNarrativeEvent -= HandleEvent;
                _runner.OnLineShown -= HandleLineShown;
                _runner.OnSceneEnded -= HandleSceneEnded;
            }
            if (_host != null) _host.OnWorldReset -= HandleWorldReset;
            if (_canvas != null) Destroy(_canvas);
        }

        private void Update()
        {
            if (!_rules.IsVisible) return;
            if (MainAndPauseMenuController.IsAnyMenuOpen || Time.timeScale == 0f) return;

            _rules.Tick(Time.unscaledDeltaTime);
            Refresh();
        }

        private void HandleEvent(string eventId)
        {
            if (eventId == "CALL_TIMER_START")
            {
                _rules.Start();
                Refresh();
            }
            else if (eventId == "CALL_TIMER_PAUSE")
            {
                _rules.Pause();
            }
        }

        private void HandleLineShown(DialogueLine line, string _)
        {
            _rules.OnLineShown(line.SceneId, line.LineId);
            Refresh();
        }

        private void HandleSceneEnded(string _)
        {
            _rules.Hide();
            Refresh();
        }

        private void HandleWorldReset()
        {
            _rules.Hide();
            Refresh();
        }

        private void Refresh()
        {
            if (!_rules.IsVisible)
            {
                if (_canvas != null) _canvas.SetActive(false);
                return;
            }

            if (_canvas == null) Build();
            _canvas.SetActive(true);

            int seconds = _rules.DisplaySeconds;
            if (seconds == _shownSeconds) return;
            _shownSeconds = seconds;
            _timeText.text = _labels[seconds];
            _timeText.color = _rules.IsUrgent ? RuntimeUi.Warning : RuntimeUi.TextPrimary;
        }

        private void Build()
        {
            _labels = new string[CallTimerRules.StartSeconds + 1];
            for (int i = 0; i < _labels.Length; i++)
            {
                _labels[i] = (i / 60) + ":" + (i % 60).ToString("00");
            }

            TMP_FontAsset font = RuntimeUi.FindSceneFont();
            _canvas = RuntimeUi.CreateCanvas("CallTimerCanvas", transform, 32);
            var top = new Vector2(0.5f, 1f);
            Image border = RuntimeUi.CreateImage("Border", _canvas.transform, top, new Vector2(0f, -28f),
                new Vector2(224f, 100f), RuntimeUi.Border);
            Image plate = RuntimeUi.CreateImage("Plate", border.transform, top, new Vector2(0f, -2f),
                new Vector2(220f, 96f), RuntimeUi.Backplate);
            TMP_Text label = RuntimeUi.CreateText("Label", plate.transform, font, top, new Vector2(0f, -6f),
                new Vector2(210f, 28f), 18f, RuntimeUi.TextMuted);
            label.text = "Thẻ điện thoại còn";
            _timeText = RuntimeUi.CreateText("Time", plate.transform, font, top, new Vector2(0f, -36f),
                new Vector2(210f, 52f), 40f, RuntimeUi.TextPrimary);
        }
    }
}
