using SiTu8X.Core;
using SiTu8X.Narrative;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SiTu8X.UI
{
    /// <summary>
    /// T18: Opening 7-frame greybox storyboard controller (UNITY_UI_DESIGN.md §5.3).
    /// Displays the current D00_OPENING frame card in the upper 72% of the screen (behind DialogueCanvas)
    /// and a top-right [Esc / Giữ Space] Bỏ qua button (Sorting Order 60) that cleanly fast-forwards all effects.
    /// </summary>
    public sealed class OpeningCanvasController : MonoBehaviour
    {
        private const string OpeningSceneId = "D00_OPENING";
        private const float HoldSpaceSeconds = 0.6f;

        private readonly struct FrameMeta
        {
            public readonly int Number;
            public readonly string Title;
            public readonly string Caption;
            public readonly Color32 BgColor;

            public FrameMeta(int number, string title, string caption, Color32 bgColor)
            {
                Number = number;
                Title = title;
                Caption = caption;
                BgColor = bgColor;
            }
        }

        private static readonly FrameMeta[] Frames =
        {
            new FrameMeta(1, "NHÀ Ở QUÊ · ĐÈN SỢI ĐỐT", "Tối Chủ nhật, tháng 6/2004 — Ông Bảy khoe thư thằng Tí học đến 12 giờ đêm.", new Color32(0x3B, 0x33, 0x2A, 0xFF)),
            new FrameMeta(2, "GIAN BẾP · LỌ MUỐI VỪNG", "Mẹ gói mì Mì-Lí-Kẹt và vặn thật chặt nắp lọ muối vừng.", new Color32(0x45, 0x3A, 0x2E, 0xFF)),
            new FrameMeta(3, "BẾN XE MỸ ĐÌNH (AMERICA ĐÌNH)", "Thứ Hai, nắng 40°C, bụi mù — Bố tự tin thuộc đường Hà Nội từ năm 85.", new Color32(0x5A, 0x4E, 0x38, 0xFF)),
            new FrameMeta(4, "LOA BẾN XE BÁO ÁP THẤP", "Chiều tối có mưa to — Lúa ngoài đồng ở quê vẫn chưa gặt!", new Color32(0x3D, 0x44, 0x4C, 0xFF)),
            new FrameMeta(5, "450.000₫ & TỜ GIẤY ĐỊA CHỈ", "Bố đưa tiền ăn tiền nhà cả tuần cùng mẩu giấy viết tay như mật mã.", new Color32(0x4E, 0x43, 0x34, 0xFF)),
            new FrameMeta(6, "LỜI HẸN TỐI CHỦ NHẬT", "Gọi về số nhà bác Bảy — nhớ tránh giờ Thời sự 19:00.", new Color32(0x37, 0x3C, 0x46, 0xFF)),
            new FrameMeta(7, "TẤM CHIẾU MỚI", "Xe ôm chở bố vòng qua mặt Tùng đúng ba vòng trước khi ra khỏi bến.", new Color32(0x52, 0x45, 0x34, 0xFF))
        };

        [Header("Bindings")]
        [SerializeField] private GameStateHost gameStateHost;

        [Header("Backdrop & 16:9 Frame (Sorting Order 25)")]
        [SerializeField] private GameObject backdropRoot;
        [SerializeField] private Image frameArtBackground;
        [SerializeField] private Sprite[] frameSprites;
        [SerializeField] private TMP_Text frameBadgeText;
        [SerializeField] private TMP_Text frameTitleText;
        [SerializeField] private TMP_Text frameCaptionText;

        [Header("Skip Overlay (Sorting Order 60)")]
        [SerializeField] private GameObject skipOverlayRoot;
        [SerializeField] private Button skipButton;
        [SerializeField] private Image holdProgressFill;

        private DialogueRunner _runner;
        private InputAction _spaceHoldAction;
        private float _spaceHoldTimer;
        private bool _isOpeningActive;
        private int _currentFrameIndex = -1;

        public bool IsOpeningActive => _isOpeningActive;
        public int CurrentFrameNumber => _currentFrameIndex >= 0 ? Frames[_currentFrameIndex].Number : 0;

        private void Awake()
        {
            _spaceHoldAction = new InputAction("SkipOpeningSpaceHold", InputActionType.Button, "<Keyboard>/space");

            if (skipButton != null)
            {
                skipButton.onClick.AddListener(SkipOpening);
            }

            SetVisible(false);
        }

        private void OnEnable()
        {
            _spaceHoldAction.Enable();

            if (gameStateHost != null)
            {
                _runner = gameStateHost.Runner;
                _runner.OnSceneStarted += HandleSceneStarted;
                _runner.OnLineShown += HandleLineShown;
                _runner.OnSceneEnded += HandleSceneEnded;

                if (_runner.IsRunning && _runner.CurrentSceneId == OpeningSceneId)
                {
                    SetVisible(true);
                    if (_runner.CurrentLine != null) UpdateFrameForLine(_runner.CurrentLine.LineId);
                }
            }
        }

        private void OnDisable()
        {
            _spaceHoldAction.Disable();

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
            if (skipButton != null)
            {
                skipButton.onClick.RemoveListener(SkipOpening);
            }
            _spaceHoldAction?.Dispose();
        }

        private void Update()
        {
            if (!_isOpeningActive || MainAndPauseMenuController.IsAnyMenuOpen) return;

            if (_spaceHoldAction.IsPressed())
            {
                _spaceHoldTimer += Time.unscaledDeltaTime;
                if (holdProgressFill != null)
                {
                    holdProgressFill.fillAmount = Mathf.Clamp01(_spaceHoldTimer / HoldSpaceSeconds);
                }

                if (_spaceHoldTimer >= HoldSpaceSeconds)
                {
                    _spaceHoldTimer = 0f;
                    SkipOpening();
                }
            }
            else if (_spaceHoldTimer > 0f)
            {
                _spaceHoldTimer = 0f;
                if (holdProgressFill != null) holdProgressFill.fillAmount = 0f;
            }
        }

        /// <summary>
        /// Fast-forwards D00_OPENING through DialogueRunner so every opening reward/item/quest effect applies identically.
        /// </summary>
        public void SkipOpening()
        {
            if (!_isOpeningActive || _runner == null) return;

            int guard = 0;
            while (_runner.IsRunning && _runner.CurrentSceneId == OpeningSceneId && guard++ < 60)
            {
                if (_runner.CurrentKind == DialogueStepKind.Line)
                {
                    _runner.Advance();
                }
                else if (_runner.CurrentKind == DialogueStepKind.Choices)
                {
                    _runner.Choose(0);
                }
                else
                {
                    break;
                }
            }

            SetVisible(false);
        }

        private void HandleSceneStarted(string sceneId)
        {
            if (sceneId == OpeningSceneId)
            {
                _spaceHoldTimer = 0f;
                if (holdProgressFill != null) holdProgressFill.fillAmount = 0f;
                SetVisible(true);
            }
        }

        private void HandleLineShown(DialogueLine line, string _)
        {
            if (line == null || line.SceneId != OpeningSceneId)
            {
                if (_isOpeningActive) SetVisible(false);
                return;
            }

            if (!_isOpeningActive) SetVisible(true);
            UpdateFrameForLine(line.LineId);
        }

        private void HandleSceneEnded(string sceneId)
        {
            if (sceneId == OpeningSceneId)
            {
                SetVisible(false);
            }
        }

        private void UpdateFrameForLine(string lineId)
        {
            int idx = ResolveFrameIndex(lineId);
            if (idx == _currentFrameIndex) return;
            _currentFrameIndex = idx;

            FrameMeta meta = Frames[idx];
            Sprite art = frameSprites != null && idx >= 0 && idx < frameSprites.Length ? frameSprites[idx] : null;
            bool hasArt = art != null;

            if (frameArtBackground != null)
            {
                frameArtBackground.sprite = art;
                frameArtBackground.preserveAspect = true;
                frameArtBackground.color = hasArt ? Color.white : (Color)meta.BgColor;
            }
            if (frameBadgeText != null) frameBadgeText.text = $"KHUNG {meta.Number} / 7  ·  {meta.Title}";
            if (frameTitleText != null)
            {
                frameTitleText.gameObject.SetActive(!hasArt);
                frameTitleText.text = meta.Title;
            }
            if (frameCaptionText != null)
            {
                frameCaptionText.gameObject.SetActive(!hasArt);
                frameCaptionText.text = meta.Caption;
            }
        }

        private static int ResolveFrameIndex(string lineId)
        {
            if (string.IsNullOrEmpty(lineId) || lineId.Length < 3) return 0;
            string suffix = lineId.Substring(lineId.Length - 3);
            if (!int.TryParse(suffix, out int num)) return 0;

            if (num <= 6) return 0;   // Frame 1: 001..006
            if (num == 7) return 1;   // Frame 2: 007
            if (num <= 11) return 2;  // Frame 3: 008..011
            if (num <= 13) return 3;  // Frame 4: 012..013
            if (num <= 17) return 4;  // Frame 5: 014..017
            if (num <= 19) return 5;  // Frame 6: 018..019
            return 6;                 // Frame 7: 020..023
        }

        private void SetVisible(bool visible)
        {
            _isOpeningActive = visible;
            if (!visible) _currentFrameIndex = -1;
            if (backdropRoot != null) backdropRoot.SetActive(visible);
            if (skipOverlayRoot != null) skipOverlayRoot.SetActive(visible);
        }
    }
}
