using System;
using SiTu8X.Core;
using SiTu8X.Interaction;
using SiTu8X.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SiTu8X.UI
{
    /// <summary>
    /// T25: MenuCanvas (Sorting Order 80) per UNITY_UI_DESIGN.md §4.2 & §5.6.
    /// Owns Main Menu (left-aligned over sunlit Ngõ 199: Chơi mới / Thoát) and
    /// Pause Menu (Esc, Time.timeScale = 0f, unscaledDeltaTime animation: Tiếp tục / Chơi lại từ đầu / Thoát game).
    /// Arbitrates Esc cleanly so InspectCanvas, NotebookCanvas, OpeningCanvas, and DemoEndingCanvas never collide.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class MainAndPauseMenuController : MonoBehaviour
    {
        private const float AnimDuration = 0.16f;

        /// <summary>True whenever either Main Menu or Pause Menu is currently open.</summary>
        public static bool IsAnyMenuOpen { get; private set; }

        /// <summary>Frame number when another overlay (Inspect/Notebook/Opening) consumed Escape.</summary>
        public static int LastEscConsumedFrame { get; private set; } = -1;

        /// <summary>Frame number when Pause/Main Menu just closed (guards underlying clicks/keys for 1 frame).</summary>
        public static int LastMenuClosedFrame { get; private set; } = -1;

        public static void ConsumeEscapeThisFrame()
        {
            LastEscConsumedFrame = Time.frameCount;
        }

        [Header("Startup")]
        [SerializeField] private bool showMainMenuOnStart = true;

        [Header("Core Bindings")]
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private InteractionRaycaster interactionRaycaster;
        [SerializeField] private InGameHudController hudController;
        [SerializeField] private NotebookUIController notebookController;
        [SerializeField] private InspectCanvasController inspectController;
        [SerializeField] private OpeningCanvasController openingController;
        [SerializeField] private DemoEndingUIController demoEndingController;

        [Header("Main Menu UI")]
        [SerializeField] private GameObject mainMenuRoot;
        [SerializeField] private CanvasGroup mainMenuCanvasGroup;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button mainQuitButton;

        [Header("Pause Menu UI")]
        [SerializeField] private GameObject pauseMenuRoot;
        [SerializeField] private CanvasGroup pauseCanvasGroup;
        [SerializeField] private RectTransform pauseCardRect;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button pauseQuitButton;

        private bool _isMainMenuOpen;
        private bool _isPaused;
        private float _pauseAnimProgress;
        private bool _wasDialogueRunningBeforePause;
        private bool _wasMovementLockedBeforePause;
        private bool _wasInteractionLockedBeforePause;

        public bool IsMainMenuOpen => _isMainMenuOpen;
        public bool IsPaused => _isPaused;
        public bool ShowMainMenuOnStart
        {
            get => showMainMenuOnStart;
            set => showMainMenuOnStart = value;
        }

        private void Awake()
        {
            if (newGameButton != null) newGameButton.onClick.AddListener(StartNewGame);
            if (mainQuitButton != null) mainQuitButton.onClick.AddListener(QuitGame);
            if (resumeButton != null) resumeButton.onClick.AddListener(ResumeGame);
            if (restartButton != null) restartButton.onClick.AddListener(RestartFromBeginning);
            if (pauseQuitButton != null) pauseQuitButton.onClick.AddListener(QuitGame);

            if (pauseMenuRoot != null) pauseMenuRoot.SetActive(false);
            if (pauseCanvasGroup != null) pauseCanvasGroup.alpha = 0f;

            if (showMainMenuOnStart && gameStateHost != null)
            {
                gameStateHost.DeferStartupToMainMenu();
            }
        }

        private void Start()
        {
            if (showMainMenuOnStart)
            {
                ShowMainMenu(resetWorld: false);
            }
            else
            {
                if (mainMenuRoot != null) mainMenuRoot.SetActive(false);
                if (mainMenuCanvasGroup != null) mainMenuCanvasGroup.alpha = 0f;
                SyncGlobalMenuFlag();
            }
        }

        private void OnDisable()
        {
            if (_isPaused)
            {
                Time.timeScale = 1f;
                _isPaused = false;
            }
            _isMainMenuOpen = false;
            SyncGlobalMenuFlag();
        }

        private void OnDestroy()
        {
            if (newGameButton != null) newGameButton.onClick.RemoveListener(StartNewGame);
            if (mainQuitButton != null) mainQuitButton.onClick.RemoveListener(QuitGame);
            if (resumeButton != null) resumeButton.onClick.RemoveListener(ResumeGame);
            if (restartButton != null) restartButton.onClick.RemoveListener(RestartFromBeginning);
            if (pauseQuitButton != null) pauseQuitButton.onClick.RemoveListener(QuitGame);

            if (Time.timeScale == 0f)
            {
                Time.timeScale = 1f;
            }
            IsAnyMenuOpen = false;
        }

        private void Update()
        {
            UpdatePauseAnimation();

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                HandleEscapeKey();
            }
        }

        /// <summary>
        /// Displays Main Menu over the live Ngõ 199 camera view, locking movement/HUD and unlocking cursor.
        /// </summary>
        public void ShowMainMenu(bool resetWorld = true)
        {
            ClosePauseImmediate(restoreGameplayLocks: false);

            if (notebookController != null && notebookController.IsOpen)
            {
                notebookController.SetOpen(false, instant: true);
            }
            if (inspectController != null && inspectController.IsOpen)
            {
                inspectController.Close();
            }

            if (resetWorld && gameStateHost != null)
            {
                gameStateHost.ResetToMainMenuIdle();
            }

            _isMainMenuOpen = true;
            Time.timeScale = 1f;
            SyncGlobalMenuFlag();

            if (mainMenuRoot != null) mainMenuRoot.SetActive(true);
            if (mainMenuCanvasGroup != null) mainMenuCanvasGroup.alpha = 1f;

            if (playerController != null)
            {
                playerController.IsMovementLocked = true;
                playerController.SetCursorLocked(false);
            }
            if (interactionRaycaster != null) interactionRaycaster.IsInteractionLocked = true;
            if (hudController != null)
            {
                hudController.ClearFeedbackToast();
                hudController.SetCrosshairVisible(false);
                hudController.SetHudVisible(false);
            }
        }

        /// <summary>Starts a fresh game from Opening (7 frames) with clean state.</summary>
        public void StartNewGame()
        {
            _isMainMenuOpen = false;
            ClosePauseImmediate(restoreGameplayLocks: false);
            Time.timeScale = 1f;
            LastMenuClosedFrame = Time.frameCount;
            SyncGlobalMenuFlag();

            if (mainMenuRoot != null) mainMenuRoot.SetActive(false);
            if (mainMenuCanvasGroup != null) mainMenuCanvasGroup.alpha = 0f;

            if (hudController != null)
            {
                hudController.SetHudVisible(true);
            }

            if (gameStateHost != null)
            {
                gameStateHost.ResetForNewGame(startWithOpening: true);
            }
        }

        /// <summary>Opens Pause Menu, freezes Time.timeScale = 0f, unlocks cursor.</summary>
        public void OpenPause()
        {
            if (_isMainMenuOpen || _isPaused) return;
            if (!CanOpenPauseNow()) return;

            _wasDialogueRunningBeforePause = gameStateHost != null && gameStateHost.Runner.IsRunning;
            _wasMovementLockedBeforePause = playerController != null && playerController.IsMovementLocked;
            _wasInteractionLockedBeforePause = interactionRaycaster != null && interactionRaycaster.IsInteractionLocked;

            _isPaused = true;
            Time.timeScale = 0f;
            SyncGlobalMenuFlag();

            if (pauseMenuRoot != null) pauseMenuRoot.SetActive(true);

            if (playerController != null)
            {
                playerController.IsMovementLocked = true;
                playerController.SetCursorLocked(false);
            }
            if (interactionRaycaster != null) interactionRaycaster.IsInteractionLocked = true;
            if (hudController != null) hudController.SetCrosshairVisible(false);
        }

        /// <summary>Resumes gameplay cleanly from Pause Menu, restoring exact pre-pause lock & cursor state.</summary>
        public void ResumeGame()
        {
            if (!_isPaused) return;

            _isPaused = false;
            Time.timeScale = 1f;
            LastMenuClosedFrame = Time.frameCount;
            SyncGlobalMenuFlag();

            bool keepLockedForDialogue = _wasDialogueRunningBeforePause ||
                                         (gameStateHost != null && gameStateHost.Runner.IsRunning);

            if (playerController != null)
            {
                bool shouldLockMovement = keepLockedForDialogue || _wasMovementLockedBeforePause;
                playerController.IsMovementLocked = shouldLockMovement;
                playerController.SetCursorLocked(!shouldLockMovement);
            }
            if (interactionRaycaster != null)
            {
                interactionRaycaster.IsInteractionLocked = keepLockedForDialogue || _wasInteractionLockedBeforePause;
            }
            if (hudController != null)
            {
                hudController.SetCrosshairVisible(!keepLockedForDialogue && !_wasMovementLockedBeforePause);
            }
        }

        /// <summary>Toggles Pause Menu when eligible.</summary>
        public void TogglePause()
        {
            if (_isPaused) ResumeGame();
            else OpenPause();
        }

        /// <summary>Pause menu "Chơi lại từ đầu": resets all state cleanly and restarts from Opening.</summary>
        public void RestartFromBeginning()
        {
            ClosePauseImmediate(restoreGameplayLocks: false);

            if (notebookController != null && notebookController.IsOpen)
            {
                notebookController.SetOpen(false, instant: true);
            }
            if (inspectController != null && inspectController.IsOpen)
            {
                inspectController.Close();
            }

            Time.timeScale = 1f;
            LastMenuClosedFrame = Time.frameCount;
            SyncGlobalMenuFlag();

            if (hudController != null)
            {
                hudController.SetHudVisible(true);
            }

            if (gameStateHost != null)
            {
                gameStateHost.ResetForNewGame(startWithOpening: true);
            }
        }

        /// <summary>Exits standalone application (or stops Play Mode inside Unity Editor).</summary>
        public void QuitGame()
        {
            Time.timeScale = 1f;
            IsAnyMenuOpen = false;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        /// <summary>Pure-logic eligibility check for unit tests and Esc arbitration.</summary>
        public bool CanOpenPauseNow()
        {
            if (_isMainMenuOpen || _isPaused) return false;
            if (LastEscConsumedFrame == Time.frameCount) return false;
            if (inspectController != null && inspectController.IsOpen) return false;
            if (notebookController != null && notebookController.IsOpen) return false;
            if (demoEndingController != null && demoEndingController.IsOpen) return false;
            return true;
        }

        /// <summary>Handles Escape key with strict priority below Inspect / Notebook / Opening / DemoEnding.</summary>
        public void HandleEscapeKey()
        {
            if (_isMainMenuOpen) return;
            if (LastEscConsumedFrame == Time.frameCount) return;

            if (_isPaused)
            {
                ResumeGame();
                return;
            }

            if (CanOpenPauseNow())
            {
                OpenPause();
            }
        }

        private void ClosePauseImmediate(bool restoreGameplayLocks)
        {
            _isPaused = false;
            _pauseAnimProgress = 0f;
            if (pauseCanvasGroup != null) pauseCanvasGroup.alpha = 0f;
            if (pauseCardRect != null) pauseCardRect.localScale = Vector3.one;
            if (pauseMenuRoot != null) pauseMenuRoot.SetActive(false);

            if (restoreGameplayLocks)
            {
                Time.timeScale = 1f;
            }
        }

        private void UpdatePauseAnimation()
        {
            float target = _isPaused ? 1f : 0f;
            if (!Mathf.Approximately(_pauseAnimProgress, target))
            {
                _pauseAnimProgress = Mathf.MoveTowards(_pauseAnimProgress, target, Time.unscaledDeltaTime / AnimDuration);
                if (pauseCanvasGroup != null) pauseCanvasGroup.alpha = _pauseAnimProgress;
                if (pauseCardRect != null)
                {
                    float s = Mathf.Lerp(0.96f, 1f, _pauseAnimProgress);
                    pauseCardRect.localScale = new Vector3(s, s, 1f);
                }

                if (!_isPaused && _pauseAnimProgress <= 0f && pauseMenuRoot != null)
                {
                    pauseMenuRoot.SetActive(false);
                }
            }
        }

        private void SyncGlobalMenuFlag()
        {
            IsAnyMenuOpen = _isMainMenuOpen || _isPaused;
        }
    }
}
