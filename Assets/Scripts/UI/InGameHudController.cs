using System.Collections.Generic;
using System.Globalization;
using SiTu8X.Core;
using SiTu8X.Interaction;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiTu8X.UI
{
    /// <summary>
    /// M1 (T07): In-Game HUD controller adhering strictly to UNITY_UI_DESIGN.md (§2, §4.2, §4.3, §5.1).
    /// Updates only on state/target events; animations use Time.unscaledDeltaTime.
    /// </summary>
    public sealed class InGameHudController : MonoBehaviour
    {
        private static readonly Color32 ColorHungerNormal = new Color32(0xE6, 0x8A, 0x2E, 0xFF);
        private static readonly Color32 ColorSpiritNormal = new Color32(0x4C, 0xA6, 0xA8, 0xFF);
        private static readonly Color32 ColorDangerRed = new Color32(0xD9, 0x48, 0x3B, 0xFF);
        private static readonly Color32 ColorMoneyGold = new Color32(0xF2, 0xC1, 0x4E, 0xFF);
        private static readonly Color32 ColorIncreaseGreen = new Color32(0x48, 0xC7, 0x64, 0xFF);
        private static readonly Color32 ColorMutedText = new Color32(0xB8, 0xAF, 0xA2, 0xFF);
        private static readonly Color32 ColorCrosshairIdle = new Color32(0xFA, 0xF5, 0xEB, 0xB3); // 70% alpha
        private static readonly Color32 ColorCrosshairFocus = new Color32(0xF2, 0xC1, 0x4E, 0xFF);

        private static readonly CultureInfo ViCulture = new CultureInfo("vi-VN");

        private static readonly Dictionary<string, string> MemeToastTitles = new Dictionary<string, string>
        {
            { "MEME_QUAY_XE", "Hải! Quay xe! (Cãi nhau dưới đèn đường tối)" },
            { "MEME_AO_THAT", "Ảo thật đấy!" },
            { "MEME_CAI_NIT", "Còn đúng cái nịt!" },
            { "MEME_HUAN_DAO_LY", "Giang hồ đạo lý: Có làm thì mới có ăn!" },
            { "MEME_CHIEN_THAN_REVIEW", "Chiến thần diễn đàn ăn chổi đót Bà Ba!" },
            { "MEME_IDOL_MUA_QUAT", "Đài cassette múa quạt suýt sập cầu dao!" },
            { "MEME_CHU_TICH_LUA_GA", "Chủ tịch đa cấp 2004 đi mượn xe đạp!" },
            { "MEME_PHAP_SU_WIBU", "Sĩ tử phòng 402 kết ấn Phân thân chi thuật!" }
        };

        [Header("Bindings")]
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private InteractionRaycaster interactionRaycaster;
        [SerializeField] private GameObject[] hudCanvasesToHideOnMenu;

        [Header("Top-Left Bars & Objective")]
        [SerializeField] private Image hungerFillImage;
        [SerializeField] private TMP_Text hungerValueText;
        [SerializeField] private Image spiritFillImage;
        [SerializeField] private TMP_Text spiritValueText;
        [SerializeField] private TMP_Text objectiveText;

        [Header("Top-Right Clock & Money")]
        [SerializeField] private TMP_Text clockText;
        [SerializeField] private TMP_Text deadlineText;
        [SerializeField] private TMP_Text moneyText;

        [Header("Center Crosshair & Prompt")]
        [SerializeField] private RectTransform crosshairRect;
        [SerializeField] private Image crosshairImage;
        [SerializeField] private GameObject promptRoot;
        [SerializeField] private TMP_Text promptText;
        [SerializeField] private GameObject controlsHintRoot;

        [Header("M1 Feedback Toast")]
        [SerializeField] private CanvasGroup feedbackGroup;
        [SerializeField] private TMP_Text feedbackText;
        [SerializeField] private float feedbackDuration = 3.0f;

        private bool _hasLastSnapshot;
        private HudStateSnapshot _lastSnapshot;
        private float _moneyFlashTimer;
        private Color32 _moneyFlashColor;
        private float _feedbackTimer;
        private int _lastAlbumCount;

        private void Awake()
        {
            // Keep Feedback Toast anchored at top-center between Top-Left & Top-Right HUD bars
            // so it never collides with bottom Dialogue or Notebook footer hints.
            if (feedbackGroup != null)
            {
                var rt = feedbackGroup.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.anchorMin = new Vector2(0.5f, 1f);
                    rt.anchorMax = new Vector2(0.5f, 1f);
                    rt.pivot = new Vector2(0.5f, 1f);
                    rt.anchoredPosition = new Vector2(0f, -24f);
                }
            }
        }

        public void ClearFeedbackToast()
        {
            _feedbackTimer = 0f;
            if (feedbackGroup != null) feedbackGroup.alpha = 0f;
        }

        public void ShowFeedbackToast(string message)
        {
            HandleFeedbackMessage(message);
        }

        private void OnEnable()
        {
            if (gameStateHost != null)
            {
                _lastAlbumCount = gameStateHost.State.Album.Count;
                gameStateHost.State.OnChanged += HandleGameStateChanged;
                gameStateHost.HudState.OnChanged += HandleHudStateChanged;
                HandleHudStateChanged(gameStateHost.HudState.Snapshot);
            }

            if (interactionRaycaster != null)
            {
                interactionRaycaster.OnTargetChanged += HandleTargetChanged;
                interactionRaycaster.OnFeedbackMessage += HandleFeedbackMessage;
                HandleTargetChanged(interactionRaycaster.CurrentTarget);
            }
        }

        private void OnDisable()
        {
            if (gameStateHost != null)
            {
                if (gameStateHost.State != null)
                {
                    gameStateHost.State.OnChanged -= HandleGameStateChanged;
                }
                gameStateHost.HudState.OnChanged -= HandleHudStateChanged;
            }

            if (interactionRaycaster != null)
            {
                interactionRaycaster.OnTargetChanged -= HandleTargetChanged;
                interactionRaycaster.OnFeedbackMessage -= HandleFeedbackMessage;
            }
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;

            if (_moneyFlashTimer > 0f && moneyText != null)
            {
                _moneyFlashTimer -= dt;
                float t = Mathf.Clamp01(_moneyFlashTimer / 0.20f);
                moneyText.color = Color32.Lerp(ColorMoneyGold, _moneyFlashColor, t);
            }

            if (_feedbackTimer > 0f && feedbackGroup != null)
            {
                _feedbackTimer -= dt;
                if (_feedbackTimer <= 0f)
                {
                    feedbackGroup.alpha = 0f;
                }
                else if (_feedbackTimer < 0.35f)
                {
                    feedbackGroup.alpha = _feedbackTimer / 0.35f;
                }
            }
        }

        private void HandleHudStateChanged(HudStateSnapshot state)
        {
            // Hunger bar
            if (hungerFillImage != null)
            {
                hungerFillImage.fillAmount = state.Hunger * 0.01f;
                hungerFillImage.color = state.Hunger < 25 ? ColorDangerRed : ColorHungerNormal;
            }
            if (hungerValueText != null)
            {
                hungerValueText.SetText("{0}/100", state.Hunger);
            }

            // Spirit bar
            if (spiritFillImage != null)
            {
                spiritFillImage.fillAmount = state.Spirit * 0.01f;
                spiritFillImage.color = state.Spirit < 25 ? ColorDangerRed : ColorSpiritNormal;
            }
            if (spiritValueText != null)
            {
                spiritValueText.SetText("{0}/100", state.Spirit);
            }

            // Objective
            if (objectiveText != null)
            {
                objectiveText.text = string.IsNullOrEmpty(state.ObjectiveText)
                    ? string.Empty
                    : $"> {state.ObjectiveText}";
            }

            // Clock (monospace tabular via <mspace>)
            if (clockText != null)
            {
                int hours = (state.ClockMinutes / 60) % 24;
                int mins = state.ClockMinutes % 60;
                clockText.text = state.ShowClock ? $"<mspace=0.58em>{hours:00}:{mins:00}</mspace>" : "--:--";
            }

            if (deadlineText != null)
            {
                deadlineText.gameObject.SetActive(state.ShowDeadline);
                if (state.ShowDeadline)
                {
                    int dHours = (state.DeadlineMinutes / 60) % 24;
                    int dMins = state.DeadlineMinutes % 60;
                    deadlineText.text = $"HẠN {dHours:00}:{dMins:00}";
                    deadlineText.color = state.ClockMinutes > state.DeadlineMinutes ? ColorDangerRed : ColorMutedText;
                }
            }

            // Money (vi-VN thousand separator + ₫)
            if (moneyText != null)
            {
                moneyText.text = $"<mspace=0.56em>{state.Money.ToString("N0", ViCulture)}₫</mspace>";
                if (_hasLastSnapshot && state.Money != _lastSnapshot.Money)
                {
                    _moneyFlashColor = state.Money > _lastSnapshot.Money ? ColorIncreaseGreen : ColorDangerRed;
                    _moneyFlashTimer = 0.20f;
                    moneyText.color = _moneyFlashColor;
                }
                else
                {
                    moneyText.color = ColorMoneyGold;
                }
            }

            _lastSnapshot = state;
            _hasLastSnapshot = true;
        }

        public void SetCrosshairVisible(bool visible)
        {
            if (crosshairRect != null)
            {
                crosshairRect.gameObject.SetActive(visible);
            }
            if (controlsHintRoot != null)
            {
                controlsHintRoot.SetActive(visible);
            }
            if (!visible && promptRoot != null)
            {
                promptRoot.SetActive(false);
            }
        }

        /// <summary>Hides or restores the full In-Game HUD canvases (e.g. while Main Menu is shown).</summary>
        public void SetHudVisible(bool visible)
        {
            if (hudCanvasesToHideOnMenu != null)
            {
                for (int i = 0; i < hudCanvasesToHideOnMenu.Length; i++)
                {
                    if (hudCanvasesToHideOnMenu[i] != null)
                    {
                        hudCanvasesToHideOnMenu[i].SetActive(visible);
                    }
                }
            }
        }

        private void HandleTargetChanged(IInteractable target)
        {
            bool hasTarget = target != null;

            if (crosshairRect != null)
            {
                float size = hasTarget ? 6f : 4f;
                crosshairRect.sizeDelta = new Vector2(size, size);
            }

            if (crosshairImage != null)
            {
                crosshairImage.color = hasTarget ? ColorCrosshairFocus : ColorCrosshairIdle;
            }

            if (promptRoot != null)
            {
                promptRoot.SetActive(hasTarget);
            }

            if (hasTarget && promptText != null)
            {
                if (target.CanInteractE && target.CanInspectF)
                {
                    promptText.text = $"<b>[E]</b> {target.InteractPromptE}  ·  <b>[F]</b> {target.InspectPromptF} — {target.DisplayName}";
                }
                else if (target.CanInteractE)
                {
                    promptText.text = $"<b>[E]</b> {target.InteractPromptE} — {target.DisplayName}";
                }
                else if (target.CanInspectF)
                {
                    promptText.text = $"<b>[F]</b> {target.InspectPromptF} — {target.DisplayName}";
                }
            }
        }

        private void HandleFeedbackMessage(string message)
        {
            if (feedbackGroup == null || feedbackText == null)
            {
                return;
            }

            feedbackText.text = message;
            feedbackGroup.alpha = 1f;
            _feedbackTimer = feedbackDuration;
        }

        private void HandleGameStateChanged(string _)
        {
            if (gameStateHost == null) return;
            var album = gameStateHost.State.Album;
            if (album.Count < _lastAlbumCount)
            {
                _lastAlbumCount = album.Count;
                return;
            }
            if (album.Count == _lastAlbumCount) return;

            string newestMeme = album[album.Count - 1];
            _lastAlbumCount = album.Count;

            if (gameStateHost.Runner.CurrentSceneId == GameStateHost.OpeningSceneId) return;
            if (MemeToastTitles.TryGetValue(newestMeme, out string titleVi))
            {
                HandleFeedbackMessage($"[MEME] Bắt gặp: {titleVi}");
            }
        }
    }
}
