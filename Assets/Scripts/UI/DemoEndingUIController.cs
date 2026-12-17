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
    /// </summary>
    public sealed class DemoEndingUIController : MonoBehaviour
    {
        private const float AnimDuration = 0.22f;

        [Header("Bindings")]
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private InteractionRaycaster interactionRaycaster;
        [SerializeField] private InGameHudController hudController;

        [Header("UI Elements")]
        [SerializeField] private GameObject endingRoot;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text summaryStatsText;
        [SerializeField] private UnityEngine.UI.Button replayFullButton;
        [SerializeField] private UnityEngine.UI.Button replaySkipOpeningButton;

        private bool _pendingShowAfterScene;
        private bool _isOpen;
        private float _animProgress;

        public bool IsOpen => _isOpen;

        private void Awake()
        {
            if (replayFullButton != null) replayFullButton.onClick.AddListener(HandleReplayFull);
            if (replaySkipOpeningButton != null) replaySkipOpeningButton.onClick.AddListener(HandleReplayAct1);

            if (endingRoot != null) endingRoot.SetActive(false);
            if (canvasGroup != null) canvasGroup.alpha = 0f;
        }

        private void OnEnable()
        {
            if (gameStateHost != null)
            {
                gameStateHost.OnDemoEnded += HandleDemoEndedSignal;
                gameStateHost.Runner.OnSceneEnded += HandleRunnerSceneEnded;
            }
        }

        private void OnDisable()
        {
            if (gameStateHost != null)
            {
                gameStateHost.OnDemoEnded -= HandleDemoEndedSignal;
                if (gameStateHost.Runner != null)
                {
                    gameStateHost.Runner.OnSceneEnded -= HandleRunnerSceneEnded;
                }
            }
        }

        private void OnDestroy()
        {
            if (replayFullButton != null) replayFullButton.onClick.RemoveListener(HandleReplayFull);
            if (replaySkipOpeningButton != null) replaySkipOpeningButton.onClick.RemoveListener(HandleReplayAct1);
        }

        private void Update()
        {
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

        private void HandleDemoEndedSignal()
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
            int money = s.GetInt(GameState.Money);
            int spirit = s.GetInt(GameState.Spirit);
            string letterState = s.GetFlag("kept_letter") ? "Đã cất giữ cho Tí" : "Đã bỏ qua";
            int memes = s.Album.Count;

            summaryStatsText.text =
                $"Tổng kết Ngày 1   ·   Ví còn <b>{DialogueRunner.FormatNumber(money)}₫</b>   ·   Tinh thần <b>{spirit}/100</b>\n" +
                $"Lá thư phòng 404: <b>{letterState}</b>   ·   Ký sự Meme bắt gặp: <b>{memes}</b>";
        }

        private void HandleReplayFull()
        {
            CloseOverlay();
            if (gameStateHost != null) gameStateHost.ResetForNewGame(startWithOpening: true);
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
