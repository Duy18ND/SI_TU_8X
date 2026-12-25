using SiTu8X.Core;
using SiTu8X.Interaction;
using SiTu8X.Narrative;
using SiTu8X.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SiTu8X.UI
{
    /// <summary>
    /// Runs the two mini-games of Act 3 (sorting order 35). The dialogue raises MINIGAME_LO / MINIGAME_BREAKER
    /// and ends; this opens the game, holds the player still, then starts the win or lose scene.
    /// Scoring and timing live in MiniGameRules; every game ends by itself when its time runs out.
    /// </summary>
    public sealed class MiniGameDirector : MonoBehaviour
    {
        private enum Kind { None, Lo, Breaker }

        private const float IntroSeconds = 3f;
        private const float ResultSeconds = 1.2f;
        private const float LoBarWidth = 900f;
        private const float BreakerBarWidth = 700f;

        private static readonly string[] LoLines =
        {
            "Thức khuya mới biết đêm dài.",
            "Chép đi chép lại cho vào đầu.",
            "Đỗ đại học rồi ngủ bù sau."
        };

        private GameStateHost _host;
        private DialogueRunner _runner;
        private FirstPersonController _player;
        private InteractionRaycaster _raycaster;
        private InGameHudController _hud;
        private NotebookUIController _notebook;
        private InspectCanvasController _inspect;

        private Kind _kind;
        private LoMiniGame _lo;
        private BreakerMiniGame _breaker;
        private bool _holding;
        private float _intro;
        private float _resultTimer;

        private InputAction _copyAction;
        private InputAction _lightAction;
        private InputAction _leftAction;
        private InputAction _rightAction;
        private InputAction _switchAction;

        private TMP_FontAsset _font;
        private GameObject _canvas;
        private TMP_Text _hintText;
        private TMP_Text _timeText;
        private TMP_Text _feedbackText;
        private int _shownSeconds;

        // Lò
        private RectTransform _marker;
        private RectTransform _zone;
        private RectTransform _sleepFill;
        private Image _sleepImage;
        private TMP_Text _lineLabel;
        private TMP_Text _copyText;
        private int _shownLine;
        private int _shownHits;

        // Breaker
        private Image _darkness;
        private Image _torch;
        private RectTransform _progressFill;
        private Texture2D _torchTexture;
        private Sprite _torchSprite;
        private BreakerStage _shownStage;
        private float _sway;

        public void Initialize(GameStateHost host)
        {
            _host = host;
            _runner = host.Runner;
            _runner.OnNarrativeEvent += HandleEvent;
            _host.OnWorldReset += HandleWorldReset;

            _copyAction = CreateButton("MiniGameCopy", "<Keyboard>/e");
            _copyAction.AddBinding("<Keyboard>/space");
            _copyAction.AddBinding("<Mouse>/leftButton");
            _lightAction = CreateButton("MiniGameLight", "<Keyboard>/f");
            _leftAction = CreateButton("MiniGameLeft", "<Keyboard>/a");
            _rightAction = CreateButton("MiniGameRight", "<Keyboard>/d");
            _switchAction = CreateButton("MiniGameSwitch", "<Keyboard>/e");
        }

        private static InputAction CreateButton(string name, string binding)
        {
            var action = new InputAction(name, InputActionType.Button);
            action.AddBinding(binding);
            action.Enable();
            return action;
        }

        private void OnDestroy()
        {
            if (_runner != null) _runner.OnNarrativeEvent -= HandleEvent;
            if (_host != null) _host.OnWorldReset -= HandleWorldReset;

            _copyAction?.Dispose();
            _lightAction?.Dispose();
            _leftAction?.Dispose();
            _rightAction?.Dispose();
            _switchAction?.Dispose();
            Close();
        }

        private void HandleEvent(string eventId)
        {
            Kind kind = eventId == "MINIGAME_LO" ? Kind.Lo : eventId == "MINIGAME_BREAKER" ? Kind.Breaker : Kind.None;
            if (kind == Kind.None) return;

            Close();
            _kind = kind; // opened by Update once the dialogue scene has fully ended
        }

        private void HandleWorldReset()
        {
            Release();
            Close();
        }

        private void Update()
        {
            if (_kind == Kind.None) return;

            if (MainAndPauseMenuController.IsAnyMenuOpen || Time.timeScale == 0f) return;

            if (_runner.IsRunning)
            {
                // Another scene owns the screen: wait, it manages the player itself.
                _holding = false;
                if (_canvas != null) _canvas.SetActive(false);
                return;
            }

            if (_canvas == null) Open();
            _canvas.SetActive(true);

            // A paper opened from the notebook needs the cursor: wait until it is closed
            if (_inspect != null && _inspect.IsOpen) return;
            Hold();

            // The notebook draws over the game, so the clock waits for it.
            if (_notebook != null && _notebook.IsOpen) return;

            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            bool acceptInput = Time.frameCount > MainAndPauseMenuController.LastMenuClosedFrame;

            if (_intro > 0f)
            {
                _intro -= dt;
                if (_intro <= 0f) _feedbackText.text = string.Empty;
                return;
            }

            MiniGameResult result = _kind == Kind.Lo ? UpdateLo(dt, acceptInput) : UpdateBreaker(dt, acceptInput);
            if (result == MiniGameResult.Running) return;

            if (_resultTimer <= 0f)
            {
                _resultTimer = ResultSeconds;
                ShowResult(result == MiniGameResult.Won);
                return;
            }

            _resultTimer -= dt;
            if (_resultTimer <= 0f) Finish(result == MiniGameResult.Won);
        }

        private void Finish(bool won)
        {
            string scene = _kind == Kind.Lo
                ? (won ? "D03_LO_WIN" : "D03_LO_LOSE")
                : (won ? "D03_BREAKER_OK" : "D03_BREAKER_FAIL");

            Release();
            Close();
            _runner.StartScene(scene);
        }

        private void Hold()
        {
            _holding = true;
            if (_player != null)
            {
                _player.IsMovementLocked = true;
                if (_notebook == null || !_notebook.IsOpen) _player.SetCursorLocked(true);
            }
            if (_raycaster != null) _raycaster.IsInteractionLocked = true;
            if (_hud != null) _hud.SetCrosshairVisible(false);
        }

        private void Release()
        {
            if (!_holding) return;
            _holding = false;
            if (_player != null)
            {
                _player.IsMovementLocked = false;
                _player.SetCursorLocked(true);
            }
            if (_raycaster != null) _raycaster.IsInteractionLocked = false;
            if (_hud != null) _hud.SetCrosshairVisible(true);
        }

        private void Close()
        {
            _kind = Kind.None;
            _lo = null;
            _breaker = null;
            _intro = 0f;
            _resultTimer = 0f;
            if (_canvas != null)
            {
                _canvas.SetActive(false);
                Destroy(_canvas);
                _canvas = null;
            }
            if (_torchSprite != null) Destroy(_torchSprite);
            if (_torchTexture != null) Destroy(_torchTexture);
            _torchSprite = null;
            _torchTexture = null;
        }

        // ---------- Building ----------

        private void Open()
        {
            if (_player == null) _player = FindAnyObjectByType<FirstPersonController>();
            if (_raycaster == null) _raycaster = FindAnyObjectByType<InteractionRaycaster>();
            if (_hud == null) _hud = FindAnyObjectByType<InGameHudController>();
            if (_notebook == null) _notebook = FindAnyObjectByType<NotebookUIController>();
            if (_inspect == null) _inspect = FindAnyObjectByType<InspectCanvasController>();
            if (_font == null) _font = RuntimeUi.FindSceneFont();

            _canvas = RuntimeUi.CreateCanvas("MiniGameCanvas", transform, 35);
            _shownSeconds = -1;
            _intro = IntroSeconds;
            _resultTimer = 0f;

            if (_kind == Kind.Lo) BuildLo();
            else BuildBreaker();
        }

        private TMP_Text Label(string name, Transform parent, float y, float size, Color color, string text)
        {
            var center = new Vector2(0.5f, 0.5f);
            TMP_Text label = RuntimeUi.CreateText(name, parent, _font, center, new Vector2(0f, y),
                new Vector2(1100f, size * 1.8f), size, color);
            label.text = text;
            return label;
        }

        private Image Box(string name, Transform parent, float y, float width, float height, Color color)
        {
            var center = new Vector2(0.5f, 0.5f);
            return RuntimeUi.CreateImage(name, parent, center, new Vector2(0f, y), new Vector2(width, height), color);
        }

        /// <summary>A bar that fills from the left by moving its right anchor.</summary>
        private static RectTransform Fill(Image track, Color color)
        {
            Image fill = RuntimeUi.CreateImage("Fill", track.transform, Vector2.zero, Vector2.zero, Vector2.zero, color);
            RuntimeUi.Stretch(fill.rectTransform);
            return fill.rectTransform;
        }

        private void BuildLo()
        {
            _lo = new LoMiniGame(_host.State.GetFlag("bought_outline"));
            _shownLine = -1;
            _shownHits = -1;

            Transform root = _canvas.transform;
            Image dim = Box("Dim", root, 0f, 0f, 0f, new Color32(0x12, 0x0E, 0x0A, 0xA6));
            RuntimeUi.Stretch(dim.rectTransform);
            Image panel = Box("Panel", root, 0f, 1160f, 640f, RuntimeUi.Backplate);
            Transform p = panel.transform;

            Label("Title", p, 270f, 42f, RuntimeUi.TextPrimary, "Lò luyện thi: chống gục, chép bài");
            _timeText = Label("Time", p, 210f, 28f, RuntimeUi.Gold, string.Empty);
            _lineLabel = Label("LineNumber", p, 150f, 22f, RuntimeUi.TextMuted, string.Empty);
            _copyText = Label("CopyText", p, 100f, 32f, RuntimeUi.TextPrimary, string.Empty);

            Image bar = Box("Bar", p, 10f, LoBarWidth, 44f, RuntimeUi.Track);
            _zone = Box("Zone", bar.transform, 0f, LoBarWidth * LoMiniGame.ZoneHalfWidth * 2f, 44f, RuntimeUi.Good)
                .rectTransform;
            _marker = Box("Marker", bar.transform, 0f, 12f, 68f, RuntimeUi.TextPrimary).rectTransform;
            _feedbackText = Label("Feedback", p, -55f, 26f, RuntimeUi.Gold, "Chuẩn bị...");

            Label("SleepLabel", p, -110f, 20f, RuntimeUi.TextMuted, "Buồn ngủ (đầy là gục)");
            Image track = Box("SleepTrack", p, -145f, LoBarWidth, 20f, RuntimeUi.Track);
            _sleepFill = Fill(track, RuntimeUi.Gold);
            _sleepImage = _sleepFill.GetComponent<Image>();

            _hintText = Label("Hint", p, -215f, 24f, RuntimeUi.TextPrimary,
                "Bấm [E] / [Space] / chuột trái khi vạch trắng nằm trong vùng xanh");
            Label("Goal", p, -265f, 20f, RuntimeUi.TextMuted, "Chép đủ 3 dòng trước khi hết giờ");

            DrawLo();
        }

        private void BuildBreaker()
        {
            _breaker = new BreakerMiniGame();
            _shownStage = BreakerStage.Dark;
            _sway = 0f;

            Transform root = _canvas.transform;
            _darkness = Box("Darkness", root, 0f, 0f, 0f, new Color32(0x03, 0x03, 0x05, 0xFA));
            RuntimeUi.Stretch(_darkness.rectTransform);

            CreateTorchSprite();
            _torch = Box("Torch", root, 0f, 4600f, 4600f, Color.white);
            _torch.sprite = _torchSprite;
            _torch.enabled = false;

            Label("Title", root, 440f, 42f, RuntimeUi.TextPrimary, "Mất điện! Gạt lại cầu dao trước khi Bà Sáu ra");
            _timeText = Label("Time", root, 375f, 34f, RuntimeUi.Gold, string.Empty);
            _feedbackText = Label("Feedback", root, -270f, 26f, RuntimeUi.Gold, "Chuẩn bị...");
            _hintText = Label("Hint", root, -330f, 30f, RuntimeUi.TextPrimary, "Bấm [F] để bật đèn pin");
            Label("Keys", root, -390f, 20f, RuntimeUi.TextMuted,
                "[F] đèn pin   ·   [A] [D] lần tường   ·   [E] gạt cầu dao");
            Image track = Box("Distance", root, -445f, BreakerBarWidth, 18f, RuntimeUi.Track);
            _progressFill = Fill(track, RuntimeUi.Border);

            DrawBreaker();
        }

        /// <summary>Black square with a soft clear circle in the middle: the beam of the torch.</summary>
        private void CreateTorchSprite()
        {
            const int size = 256;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) / size - 0.5f;
                    float dy = (y + 0.5f) / size - 0.5f;
                    float t = Mathf.Clamp01((Mathf.Sqrt(dx * dx + dy * dy) - 0.04f) / 0.1f);
                    byte alpha = (byte)(245f * t * t * (3f - 2f * t));
                    pixels[y * size + x] = new Color32(0x03, 0x03, 0x05, alpha);
                }
            }
            _torchTexture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            _torchTexture.SetPixels32(pixels);
            _torchTexture.Apply();
            _torchSprite = Sprite.Create(_torchTexture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f));
        }

        // ---------- Playing ----------

        private MiniGameResult UpdateLo(float dt, bool acceptInput)
        {
            if (_lo.Result != MiniGameResult.Running) return _lo.Result;

            // Press first so it is judged against the marker the player is looking at.
            if (acceptInput && _copyAction.WasPressedThisFrame())
            {
                bool hit = _lo.Press();
                _feedbackText.text = hit ? "Chép được!" : "Trượt tay... mắt díp lại";
                _feedbackText.color = hit ? RuntimeUi.Good : RuntimeUi.Warning;
            }
            _lo.Tick(dt);
            DrawLo();
            return _lo.Result;
        }

        private void DrawLo()
        {
            _zone.anchoredPosition = new Vector2((_lo.ZoneCenter - 0.5f) * LoBarWidth, 0f);
            _marker.anchoredPosition = new Vector2((_lo.Marker - 0.5f) * LoBarWidth, 0f);
            float sleep = _lo.Sleepiness / LoMiniGame.SleepMax;
            _sleepFill.anchorMax = new Vector2(sleep, 1f);
            _sleepImage.color = sleep > 0.75f ? RuntimeUi.Warning : RuntimeUi.Gold;
            DrawSeconds(_lo.TimeLeft);

            if (_shownLine == _lo.LinesDone && _shownHits == _lo.HitsInLine) return;
            _shownLine = _lo.LinesDone;
            _shownHits = _lo.HitsInLine;

            // Keep the last line fully written once everything is copied.
            bool done = _shownLine >= LoMiniGame.LineCount;
            int index = done ? LoMiniGame.LineCount - 1 : _shownLine;
            _lineLabel.text = "Dòng " + (index + 1) + "/" + LoMiniGame.LineCount;
            _copyText.text = LoLines[index];
            _copyText.maxVisibleCharacters = done
                ? LoLines[index].Length
                : LoLines[index].Length * _shownHits / _lo.HitsPerLine;
        }

        private MiniGameResult UpdateBreaker(float dt, bool acceptInput)
        {
            if (_breaker.Result != MiniGameResult.Running) return _breaker.Result;

            if (acceptInput)
            {
                if (_lightAction.WasPressedThisFrame()) _breaker.PressLight();
                if (_leftAction.WasPressedThisFrame()) Step(true);
                if (_rightAction.WasPressedThisFrame()) Step(false);
                if (_switchAction.WasPressedThisFrame()) _breaker.PressSwitch();
            }
            _breaker.Tick(dt);
            DrawBreaker();
            return _breaker.Result;
        }

        private void Step(bool left)
        {
            if (_breaker.Stage != BreakerStage.Corridor) return;
            if (_breaker.PressStep(left))
            {
                _sway = left ? -45f : 45f;
                _feedbackText.text = string.Empty;
            }
            else
            {
                _feedbackText.text = left ? "Đổi tay: bấm [D]" : "Đổi tay: bấm [A]";
            }
        }

        private void DrawBreaker()
        {
            DrawSeconds(_breaker.TimeLeft);
            _progressFill.anchorMax = new Vector2(_breaker.Progress, 1f);
            _sway = Mathf.MoveTowards(_sway, 0f, 180f * Time.unscaledDeltaTime);
            _torch.rectTransform.anchoredPosition = new Vector2(_sway, Mathf.Sin(Time.unscaledTime * 2.3f) * 14f);

            if (_shownStage == _breaker.Stage) return;
            _shownStage = _breaker.Stage;
            _darkness.enabled = !_breaker.IsLightOn;
            _torch.enabled = _breaker.IsLightOn;
            _hintText.text = _shownStage == BreakerStage.Corridor
                ? "Bấm luân phiên [A] và [D] để lần theo hành lang"
                : "Đến nơi rồi! Bấm [E] gạt cầu dao";
        }

        private void DrawSeconds(float timeLeft)
        {
            int seconds = Mathf.CeilToInt(timeLeft);
            if (seconds == _shownSeconds) return;
            _shownSeconds = seconds;
            _timeText.text = "Còn " + seconds + " giây";
            _timeText.color = seconds <= 5 ? RuntimeUi.Warning : RuntimeUi.Gold;
        }

        private void ShowResult(bool won)
        {
            if (_kind == Kind.Lo)
            {
                _feedbackText.text = won ? "Chép đủ ba dòng!" : "Gục mất rồi...";
            }
            else
            {
                _feedbackText.text = won ? "Tách! Đèn sáng rồi!" : "Muộn mất rồi...";
                if (won)
                {
                    _darkness.enabled = false;
                    _torch.enabled = false;
                }
            }
            _feedbackText.color = won ? RuntimeUi.Good : RuntimeUi.Warning;
        }
    }
}
