using SiTu8X.Core;
using SiTu8X.Interaction;
using SiTu8X.Narrative;
using SiTu8X.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiTu8X.UI
{
    /// <summary>
    /// T24: Demo Ending Screen (END_DEMO_OR_CONTINUE, Sorting Order 65) per UNITY_UI_DESIGN.md §5.6.
    /// Warm dark #120E0A backdrop with "Còn 6 ngày. Còn một cuộc gọi.", Day 1 summary stats,
    /// and 2 buttons: "Chơi lại" (full reset with opening) and "Chơi lại từ Ngõ 199" (quick skip to Act 1).
    /// TM9 (F4): after one of the four endings (END_SCREEN) the same canvas shows the week sheet instead.
    /// </summary>
    public sealed class DemoEndingUIController : MonoBehaviour
    {
        private const float AnimDuration = 0.22f;

        [Header("Bindings")]
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private InteractionRaycaster interactionRaycaster;
        [SerializeField] private InGameHudController hudController;
        [SerializeField] private MainAndPauseMenuController menuController;

        [Header("UI Elements")]
        [SerializeField] private GameObject endingRoot;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text summaryStatsText;
        [SerializeField] private UnityEngine.UI.Button replayFullButton;
        [SerializeField] private UnityEngine.UI.Button replaySkipOpeningButton;

        private TMP_Text _headlineText;
        private TMP_Text _subtitleText;
        private TMP_Text _badgeText;
        private string _demoHeadline;
        private string _demoSubtitle;
        private string _demoBadge;
        private bool _showWeekReport;

        private bool _pendingShowAfterScene;
        private bool _isOpen;
        private float _animProgress;

        public bool IsOpen => _isOpen;

        private void Awake()
        {
            if (replayFullButton != null) replayFullButton.onClick.AddListener(HandleReplayFull);
            if (replaySkipOpeningButton != null) replaySkipOpeningButton.onClick.AddListener(HandleSecondaryButton);

            _headlineText = FindText("HeadlineText", out _demoHeadline);
            _subtitleText = FindText("SubtitleText", out _demoSubtitle);
            _badgeText = FindText("DemoBadge/BadgeText", out _demoBadge);

            if (endingRoot != null) endingRoot.SetActive(false);
            if (canvasGroup != null) canvasGroup.alpha = 0f;
        }

        private TMP_Text FindText(string path, out string original)
        {
            Transform found = endingRoot != null ? endingRoot.transform.Find(path) : null;
            TMP_Text text = found != null ? found.GetComponent<TMP_Text>() : null;
            original = text != null ? text.text : string.Empty;
            return text;
        }

        private void OnEnable()
        {
            if (gameStateHost != null)
            {
                gameStateHost.OnDemoEnded += HandleDemoEndedSignal;
                gameStateHost.OnWeekEnded += HandleWeekEndedSignal;
                gameStateHost.Runner.OnSceneEnded += HandleRunnerSceneEnded;
                gameStateHost.OnWorldReset += HandleWorldReset;
            }
        }

        private void OnDisable()
        {
            if (gameStateHost != null)
            {
                gameStateHost.OnDemoEnded -= HandleDemoEndedSignal;
                gameStateHost.OnWeekEnded -= HandleWeekEndedSignal;
                gameStateHost.OnWorldReset -= HandleWorldReset;
                if (gameStateHost.Runner != null)
                {
                    gameStateHost.Runner.OnSceneEnded -= HandleRunnerSceneEnded;
                }
            }
        }

        private void OnDestroy()
        {
            if (replayFullButton != null) replayFullButton.onClick.RemoveListener(HandleReplayFull);
            if (replaySkipOpeningButton != null) replaySkipOpeningButton.onClick.RemoveListener(HandleSecondaryButton);
        }

        private void Update()
        {
            if (_isOpen) HoldPlayer();

            float target = _isOpen ? 1f : 0f;
            if (!Mathf.Approximately(_animProgress, target))
            {
                _animProgress = Mathf.MoveTowards(_animProgress, target, Time.unscaledDeltaTime / AnimDuration);
                if (canvasGroup != null) canvasGroup.alpha = _animProgress;

                if (!_isOpen && _animProgress <= 0f && endingRoot != null)
                {
                    endingRoot.SetActive(false);
                }
            }
        }

        // The dialogue UI also reacts to the end of the last scene, in no fixed order, and unlocks the player
        private void HoldPlayer()
        {
            if (MainAndPauseMenuController.IsAnyMenuOpen || playerController == null) return;
            if (playerController.IsMovementLocked && Cursor.lockState == CursorLockMode.None) return;

            playerController.IsMovementLocked = true;
            playerController.SetCursorLocked(false);
            if (interactionRaycaster != null) interactionRaycaster.IsInteractionLocked = true;
            if (hudController != null) hudController.SetCrosshairVisible(false);
        }

        public void ShowImmediate()
        {
            _pendingShowAfterScene = false;
            _isOpen = true;
            _animProgress = 1f;

            RefreshSummaryText();
            if (endingRoot != null) endingRoot.SetActive(true);
            if (canvasGroup != null) canvasGroup.alpha = 1f;

            if (playerController != null)
            {
                playerController.IsMovementLocked = true;
                playerController.SetCursorLocked(false);
            }
            if (interactionRaycaster != null) interactionRaycaster.IsInteractionLocked = true;
            if (hudController != null) hudController.SetCrosshairVisible(false);
        }

        public void ReplayFull() => HandleReplayFull();
        public void ReplayFromAct1() => HandleReplayAct1();
        public void ReturnToMainMenu() => HandleReturnToMainMenu();

        private void HandleDemoEndedSignal()
        {
            _showWeekReport = false;
            ShowNowOrAfterScene();
        }

        private void HandleWeekEndedSignal()
        {
            _showWeekReport = true;
            ShowNowOrAfterScene();
        }

        private void ShowNowOrAfterScene()
        {
            if (gameStateHost != null && gameStateHost.Runner.IsRunning)
            {
                _pendingShowAfterScene = true;
            }
            else
            {
                ShowImmediate();
            }
        }

        private void HandleRunnerSceneEnded(string _)
        {
            if (!_pendingShowAfterScene) return;
            _pendingShowAfterScene = false;

            // Restart from Pause stops the scene that was meant to lead into this screen: show nothing
            if (gameStateHost != null && gameStateHost.IsResetting) return;

            _isOpen = true;

            RefreshSummaryText();
            if (endingRoot != null) endingRoot.SetActive(true);

            if (playerController != null)
            {
                playerController.IsMovementLocked = true;
                playerController.SetCursorLocked(false);
            }
            if (interactionRaycaster != null) interactionRaycaster.IsInteractionLocked = true;
            if (hudController != null) hudController.SetCrosshairVisible(false);
        }

        private void RefreshSummaryText()
        {
            if (summaryStatsText == null || gameStateHost == null) return;
            GameState s = gameStateHost.State;

            if (_showWeekReport)
            {
                WeekReport report = WeekReport.Build(s);
                SetText(_badgeText, "PHIẾU CUỐI TUẦN");
                SetText(_headlineText, report.Title);
                SetText(_subtitleText, report.Remark);
                summaryStatsText.text = report.Facts;
                return;
            }

            SetText(_badgeText, _demoBadge);
            SetText(_headlineText, _demoHeadline);
            SetText(_subtitleText, _demoSubtitle);
            int money = s.GetInt(GameState.Money);
            int spirit = s.GetInt(GameState.Spirit);
            string letterState = s.GetFlag("kept_letter") ? "Đã cất vào balo" : "Đã bỏ qua";
            int memes = s.Album.Count;

            summaryStatsText.text =
                $"Tổng kết Ngày 1   ·   Ví còn <b>{DialogueRunner.FormatNumber(money)}₫</b>   ·   Tinh thần <b>{spirit}/100</b>\n" +
                $"Lá thư phòng 404: <b>{letterState}</b>   ·   Ký sự Meme bắt gặp: <b>{memes}/{MemeCatalog.DemoTotal}</b>";
        }

        private static void SetText(TMP_Text target, string value)
        {
            if (target != null) target.text = value;
        }

        private void HandleReplayFull()
        {
            CloseOverlay();
            if (gameStateHost != null) gameStateHost.ResetForNewGame(startWithOpening: true);
        }

        private void HandleSecondaryButton()
        {
            if (menuController != null)
            {
                HandleReturnToMainMenu();
            }
            else
            {
                HandleReplayAct1();
            }
        }

        private void HandleReturnToMainMenu()
        {
            CloseOverlay();
            if (menuController != null)
            {
                menuController.ShowMainMenu(resetWorld: true);
            }
        }

        private void HandleReplayAct1()
        {
            CloseOverlay();
            if (gameStateHost != null)
            {
                gameStateHost.ResetForNewGame(startWithOpening: false);
                if (playerController != null)
                {
                    playerController.IsMovementLocked = false;
                    playerController.SetCursorLocked(true);
                }
                if (interactionRaycaster != null) interactionRaycaster.IsInteractionLocked = false;
                if (hudController != null) hudController.SetCrosshairVisible(true);
            }
        }

        /// <summary>A new game never inherits an ending that was waiting for the last scene to finish.</summary>
        private void HandleWorldReset()
        {
            if (_isOpen || _pendingShowAfterScene) CloseOverlay();
        }

        private void CloseOverlay()
        {
            _isOpen = false;
            _pendingShowAfterScene = false;
            _animProgress = 0f;
            if (canvasGroup != null) canvasGroup.alpha = 0f;
            if (endingRoot != null) endingRoot.SetActive(false);
        }
    }
}
