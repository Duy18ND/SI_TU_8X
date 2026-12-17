using SiTu8X.Core;
using SiTu8X.Narrative;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SiTu8X.UI
{
    /// <summary>
    /// T18: OpeningCanvas 7-frame greybox storyboard controller (UNITY_UI_DESIGN.md §5.3).
    /// Sits on Ngo199.unity at Sorting Order 25 (behind DialogueCanvas 30 so LINE/THOUGHT/CARD text stays on top),
    /// paired with a top-right skip button overlay (Order 60) supporting click, Esc tap, or holding Space (0.6s).
    /// </summary>
    public sealed class OpeningUIController : MonoBehaviour
    {
        private const float SpaceHoldSeconds = 0.6f;

        private readonly struct FrameSpec
        {
            public readonly string Title;
            public readonly string Description;
            public readonly Color32 BgColor;

            public FrameSpec(string title, string description, Color32 bgColor)
            {
                Title = title;
                Description = description;
                BgColor = bgColor;
            }
        }

        private static readonly FrameSpec[] Frames =
        {
            new FrameSpec("KHUNG 1 / 7 · NHÀ Ở QUÊ",
                "Tối Chủ nhật tháng 6/2004 — Đèn sợi đốt vàng, ông Bảy sang khoe thư thằng Tí.",
                new Color32(0x3B, 0x2F, 0x24, 0xFF)),
            new FrameSpec("KHUNG 2 / 7 · CĂN BẾP CỦA MẸ",
                "Mẹ gói mì Mì-Lí-Kẹt và vặn nắp lọ muối vừng hơi lâu một chút...",
                new Color32(0x47, 0x35, 0x22, 0xFF)),
            new FrameSpec("KHUNG 3 / 7 · BẾN XE MỸ ĐÌNH",
                "Trưa thứ Hai nắng 40°C, bụi mù — Bố tự tin thuộc đường Hà Nội từ năm 85.",
                new Color32(0x6E, 0x5A, 0x3A, 0xFF)),
            new FrameSpec("KHUNG 4 / 7 · LOA BẾN XE",
                "Tin áp thấp nhiệt đới sắp mưa to — Bố sực nhớ lúa ngoài đồng chưa gặt.",
                new Color32(0x4A, 0x4E, 0x57, 0xFF)),
            new FrameSpec("KHUNG 5 / 7 · 450.000Đ & TỜ GIẤY ĐỊA CHỈ",
                "Bố đưa tiền cả tuần và tờ giấy địa chỉ chữ ngoằn ngoèo như mật mã.",
                new Color32(0x5A, 0x49, 0x36, 0xFF)),
            new FrameSpec("KHUNG 6 / 7 · LỜI HẸN TỐI CHỦ NHẬT",
                "\"Tối Chủ nhật gọi về số nhà bác Bảy, bố sang đấy nghe. Đừng gọi giờ thời sự.\"",
                new Color32(0x36, 0x3B, 0x48, 0xFF)),
            new FrameSpec("KHUNG 7 / 7 · TẤM CHIẾU MỚI",
                "Xe ôm chở bố vòng qua mặt Tùng đúng ba vòng trước khi khuất sau bụi đường.",
                new Color32(0x23, 0x20, 0x1E, 0xFF)),
        };

        [Header("Bindings")]
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private GameObject backdropRoot;
        [SerializeField] private GameObject skipOverlayRoot;

        [Header("16:9 Greybox Frame")]
        [SerializeField] private Image frameBackgroundImage;
        [SerializeField] private TMP_Text frameTitleText;
        [SerializeField] private TMP_Text frameDescText;

        [Header("Skip Controls")]
        [SerializeField] private Button skipButton;
        [SerializeField] private Image holdProgressFill;

        private DialogueRunner _runner;
        private InputAction _skipEscAction;
        private InputAction _holdSpaceAction;
        private bool _isActive;
        private float _spaceHoldTimer;
        private int _currentFrameIndex = -1;

        public bool IsOpeningActive => _isActive;
        public int CurrentFrameIndex => _currentFrameIndex;

        private void Awake()
        {
            _skipEscAction = new InputAction("SkipOpeningEsc", InputActionType.Button, "<Keyboard>/escape");
            _holdSpaceAction = new InputAction("HoldSpaceSkip", InputActionType.Button, "<Keyboard>/space");

            if (skipButton != null)
            {
                skipButton.onClick.AddListener(TriggerSkip);
            }

            SetRootsActive(false);
        }

        private void OnEnable()
        {
            _skipEscAction.Enable();
            _holdSpaceAction.Enable();
            _skipEscAction.performed += OnEscPressed;

            if (gameStateHost != null)
            {
                _runner = gameStateHost.Runner;
                _runner.OnSceneStarted += HandleSceneStarted;
                _runner.OnLineShown += HandleLineShown;
                _runner.OnSceneEnded += HandleSceneEnded;

                if (_runner.IsRunning && _runner.CurrentSceneId == GameStateHost.OpeningSceneId)
                {
                    ActivateOpening();
                    if (_runner.CurrentLine != null) ApplyFrameForLine(_runner.CurrentLine.LineId);
                }
            }
        }

        private void OnDisable()
        {
            _skipEscAction.performed -= OnEscPressed;
            _skipEscAction.Disable();
            _holdSpaceAction.Disable();

            if (_runner != null)
            {
                _runner.OnSceneStarted -= HandleSceneStarted;
                _runner.OnLineShown -= HandleLineShown;
                _runner.OnSceneEnded -= HandleSceneEnded;
                _runner = null;
            }
        }

        private void OnDestroy()
        {
            if (skipButton != null) skipButton.onClick.RemoveListener(TriggerSkip);
            _skipEscAction?.Dispose();
            _holdSpaceAction?.Dispose();
        }

        private void Update()
        {
            if (!_isActive) return;

            if (_holdSpaceAction.IsPressed())
            {
                _spaceHoldTimer += Time.unscaledDeltaTime;
                if (holdProgressFill != null)
                {
                    holdProgressFill.fillAmount = Mathf.Clamp01(_spaceHoldTimer / SpaceHoldSeconds);
                }

                if (_spaceHoldTimer >= SpaceHoldSeconds)
                {
                    _spaceHoldTimer = 0f;
                    TriggerSkip();
                }
            }
            else if (_spaceHoldTimer > 0f)
            {
                _spaceHoldTimer = 0f;
                if (holdProgressFill != null) holdProgressFill.fillAmount = 0f;
            }
        }

        public void TriggerSkip()
        {
            if (!_isActive || gameStateHost == null) return;
            gameStateHost.SkipOpening();
        }

        private void OnEscPressed(InputAction.CallbackContext _)
        {
            if (_isActive) TriggerSkip();
        }

        private void HandleSceneStarted(string sceneId)
        {
            if (sceneId == GameStateHost.OpeningSceneId)
            {
                ActivateOpening();
            }
        }

        private void HandleLineShown(DialogueLine line, string _)
        {
            if (!_isActive || line == null || line.SceneId != GameStateHost.OpeningSceneId) return;
            ApplyFrameForLine(line.LineId);
        }

        private void HandleSceneEnded(string sceneId)
        {
            if (sceneId == GameStateHost.OpeningSceneId)
            {
                DeactivateOpening();
            }
        }

        private void ActivateOpening()
        {
            _isActive = true;
            _spaceHoldTimer = 0f;
            if (holdProgressFill != null) holdProgressFill.fillAmount = 0f;
            SetRootsActive(true);
            ApplyFrame(0);
        }

        private void DeactivateOpening()
        {
            _isActive = false;
            _currentFrameIndex = -1;
            SetRootsActive(false);
        }

        private void SetRootsActive(bool active)
        {
            if (backdropRoot != null) backdropRoot.SetActive(active);
            if (skipOverlayRoot != null) skipOverlayRoot.SetActive(active);
        }

        private void ApplyFrameForLine(string lineId)
        {
            int idx = ResolveFrameIndex(lineId);
            if (idx != _currentFrameIndex)
            {
                ApplyFrame(idx);
            }
        }

        private void ApplyFrame(int index)
        {
            index = Mathf.Clamp(index, 0, Frames.Length - 1);
            _currentFrameIndex = index;
            FrameSpec spec = Frames[index];

            if (frameBackgroundImage != null) frameBackgroundImage.color = spec.BgColor;
            if (frameTitleText != null) frameTitleText.text = spec.Title;
            if (frameDescText != null) frameDescText.text = spec.Description;
        }

        /// <summary>Maps D00_OPENING_001..023 to the 7 storyboard frames in DIALOGUE_DESIGN.md.</summary>
        public static int ResolveFrameIndex(string lineId)
        {
            if (string.IsNullOrEmpty(lineId) || lineId.Length < 3) return 0;
            string suffix = lineId.Substring(lineId.Length - 3);
            if (!int.TryParse(suffix, out int n)) return 0;

            if (n <= 6) return 0;   // Frame 1: Nhà ở quê
            if (n == 7) return 1;   // Frame 2: Bếp
            if (n <= 11) return 2;  // Frame 3: Bến xe Mỹ Đình
            if (n <= 13) return 3;  // Frame 4: Loa bến xe
            if (n <= 17) return 4;  // Frame 5: 450k & tờ giấy địa chỉ
            if (n <= 19) return 5;  // Frame 6: Lời hẹn Chủ nhật
            return 6;               // Frame 7: Tấm chiếu mới + Title card
        }
    }
}
