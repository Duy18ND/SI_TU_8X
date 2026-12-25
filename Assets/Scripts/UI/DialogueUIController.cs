using System.Collections.Generic;
using SiTu8X.Audio;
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
    /// T12: DialogueCanvas (Sorting Order 30) controller adhering strictly to UNITY_UI_DESIGN.md §5.2.
    /// Renders LINE (2004 notebook paper), THOUGHT (dark italic strip), CARD (fullscreen dark overlay),
    /// and CHOICE (1–4 paper strips with mouse + 1–4 hotkeys). Uses maxVisibleCharacters for GC-free typewriter.
    /// </summary>
    public sealed class DialogueUIController : MonoBehaviour
    {
        [Header("Core Bindings")]
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private InteractionRaycaster interactionRaycaster;
        [SerializeField] private InGameHudController hudController;

        [Header("Root")]
        [SerializeField] private GameObject dialogueRoot;

        [Header("LINE (2004 Notebook Paper)")]
        [SerializeField] private GameObject linePanelRoot;
        [SerializeField] private GameObject speakerTagRoot;
        [SerializeField] private TMP_Text speakerNameText;
        [SerializeField] private TMP_Text lineBodyText;
        [SerializeField] private TMP_Text continuePromptText;

        [Header("THOUGHT (Dark Translucent Strip)")]
        [SerializeField] private GameObject thoughtPanelRoot;
        [SerializeField] private TMP_Text thoughtBodyText;

        [Header("CARD (Fullscreen Transition Card)")]
        [SerializeField] private GameObject cardPanelRoot;
        [SerializeField] private Image cardBackgroundImage;
        [SerializeField] private TMP_Text cardBodyText;

        [Header("CHOICE (1–4 Vertical Paper Strips)")]
        [SerializeField] private GameObject choiceGroupRoot;
        [SerializeField] private DialogueChoiceItemView[] choiceItems;
        [SerializeField] private Image choiceTimerFill;

        [Header("Typewriter Tuning")]
        [SerializeField] private float charsPerSecond = 40f;

        private DialogueRunner _runner;
        private TMP_Text _activeBodyText;
        private int _totalChars;
        private float _visibleCharFloat;
        private bool _isTyping;
        private float _lineAutoAdvanceTimer;
        private float _choiceTimerRemaining;
        private float _choiceTimerDuration;
        private int _blockInputUntilFrame;

        private const int CharsPerBlip = 3;
        private string _blipSpeakerId; // null for thoughts and cards: only people who speak make a sound
        private int _nextBlipAt;

        private InputAction _advanceKeyAction;
        private InputAction _choice1Action;
        private InputAction _choice2Action;
        private InputAction _choice3Action;
        private InputAction _choice4Action;
        private InputAction _choice5Action;
        private InputAction _choice6Action;

        private void Awake()
        {
            _advanceKeyAction = new InputAction("DialogueAdvance", InputActionType.Button);
            _advanceKeyAction.AddBinding("<Keyboard>/e");
            _advanceKeyAction.AddBinding("<Keyboard>/space");

            _choice1Action = CreateChoiceKey("Choice1", "<Keyboard>/1", "<Keyboard>/numpad1");
            _choice2Action = CreateChoiceKey("Choice2", "<Keyboard>/2", "<Keyboard>/numpad2");
            _choice3Action = CreateChoiceKey("Choice3", "<Keyboard>/3", "<Keyboard>/numpad3");
            _choice4Action = CreateChoiceKey("Choice4", "<Keyboard>/4", "<Keyboard>/numpad4");
            _choice5Action = CreateChoiceKey("Choice5", "<Keyboard>/5", "<Keyboard>/numpad5");
            _choice6Action = CreateChoiceKey("Choice6", "<Keyboard>/6", "<Keyboard>/numpad6");

            HideAllPanels();
            if (dialogueRoot != null)
            {
                dialogueRoot.SetActive(false);
            }
        }

        private void OnEnable()
        {
            _advanceKeyAction.Enable();
            _choice1Action.Enable();
            _choice2Action.Enable();
            _choice3Action.Enable();
            _choice4Action.Enable();
            _choice5Action.Enable();
            _choice6Action.Enable();

            _advanceKeyAction.performed += OnAdvanceKey;
            _choice1Action.performed += OnChoice1;
            _choice2Action.performed += OnChoice2;
            _choice3Action.performed += OnChoice3;
            _choice4Action.performed += OnChoice4;
            _choice5Action.performed += OnChoice5;
            _choice6Action.performed += OnChoice6;

            if (gameStateHost != null)
            {
                _runner = gameStateHost.Runner;
                _runner.OnSceneStarted += HandleSceneStarted;
                _runner.OnLineShown += HandleLineShown;
                _runner.OnChoicesShown += HandleChoicesShown;
                _runner.OnSceneEnded += HandleSceneEnded;
            }
        }

        private void OnDisable()
        {
            _advanceKeyAction.performed -= OnAdvanceKey;
            _choice1Action.performed -= OnChoice1;
            _choice2Action.performed -= OnChoice2;
            _choice3Action.performed -= OnChoice3;
            _choice4Action.performed -= OnChoice4;
            _choice5Action.performed -= OnChoice5;
            _choice6Action.performed -= OnChoice6;

            _advanceKeyAction.Disable();
            _choice1Action.Disable();
            _choice2Action.Disable();
            _choice3Action.Disable();
            _choice4Action.Disable();
            _choice5Action.Disable();
            _choice6Action.Disable();

            if (_runner != null)
            {
                _runner.OnSceneStarted -= HandleSceneStarted;
                _runner.OnLineShown -= HandleLineShown;
                _runner.OnChoicesShown -= HandleChoicesShown;
                _runner.OnSceneEnded -= HandleSceneEnded;
                _runner = null;
            }
        }

        private void OnDestroy()
        {
            _advanceKeyAction?.Dispose();
            _choice1Action?.Dispose();
            _choice2Action?.Dispose();
            _choice3Action?.Dispose();
            _choice4Action?.Dispose();
            _choice5Action?.Dispose();
            _choice6Action?.Dispose();
        }

        private void Update()
        {
            if (_runner == null || !_runner.IsRunning)
            {
                return;
            }

            if (MainAndPauseMenuController.IsAnyMenuOpen || Time.frameCount <= MainAndPauseMenuController.LastMenuClosedFrame)
            {
                return;
            }

            float dt = Time.unscaledDeltaTime;

            if (_runner.CurrentKind == DialogueStepKind.Line)
            {
                UpdateTypewriter(dt);

                // Left mouse click advances LINE / THOUGHT / CARD (UNITY_UI_DESIGN.md §5.2)
                if (Time.frameCount >= _blockInputUntilFrame &&
                    Mouse.current != null &&
                    Mouse.current.leftButton.wasPressedThisFrame)
                {
                    RevealOrAdvance();
                }

                // Blink continue indicator gently when finished typing
                if (!_isTyping && continuePromptText != null && linePanelRoot != null && linePanelRoot.activeSelf)
                {
                    float pulse = 0.45f + 0.55f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 3.8f));
                    Color c = continuePromptText.color;
                    c.a = pulse;
                    continuePromptText.color = c;
                }

                // Optional auto-advance timer (time_limit > 0 on LINE/CARD)
                if (!_isTyping && _lineAutoAdvanceTimer > 0f)
                {
                    _lineAutoAdvanceTimer -= dt;
                    if (_lineAutoAdvanceTimer <= 0f)
                    {
                        _runner.Advance();
                    }
                }
            }
            else if (_runner.CurrentKind == DialogueStepKind.Choices && _choiceTimerDuration > 0f)
            {
                _choiceTimerRemaining -= dt;
                if (choiceTimerFill != null)
                {
                    choiceTimerFill.fillAmount = Mathf.Clamp01(_choiceTimerRemaining / _choiceTimerDuration);
                }

                if (_choiceTimerRemaining <= 0f)
                {
                    _choiceTimerDuration = 0f;
                    _runner.ChooseDefault();
                }
            }
        }

        public void RevealOrAdvance()
        {
            if (_runner == null || _runner.CurrentKind != DialogueStepKind.Line)
            {
                return;
            }

            if (_isTyping)
            {
                CompleteTypewriterImmediately();
                return;
            }

            _runner.Advance();
        }

        public void SelectChoice(int index)
        {
            if (_runner == null || _runner.CurrentKind != DialogueStepKind.Choices)
            {
                return;
            }

            if (index < 0 || index >= _runner.CurrentChoices.Count)
            {
                return;
            }

            _runner.Choose(index);
        }

        public void CompleteTypewriterImmediately()
        {
            if (!_isTyping || _activeBodyText == null)
            {
                return;
            }

            _isTyping = false;
            _activeBodyText.maxVisibleCharacters = _totalChars;
            SetContinueIndicatorVisible(true);
        }

        // ---------- Runner Callbacks ----------

        private void HandleSceneStarted(string _)
        {
            _blockInputUntilFrame = Time.frameCount + 1;

            if (dialogueRoot != null) dialogueRoot.SetActive(true);
            if (playerController != null)
            {
                playerController.IsMovementLocked = true;
                playerController.SetCursorLocked(false);
            }
            if (interactionRaycaster != null) interactionRaycaster.IsInteractionLocked = true;
            if (hudController != null) hudController.SetCrosshairVisible(false);
        }

        private void HandleLineShown(DialogueLine line, string resolvedText)
        {
            _blockInputUntilFrame = Time.frameCount + 1;
            HideAllPanels();
            _choiceTimerDuration = 0f;
            _blipSpeakerId = null;

            switch (line.Type)
            {
                case LineType.Line:
                    ShowLinePanel(line, resolvedText);
                    break;
                case LineType.Thought:
                    ShowThoughtPanel(resolvedText);
                    break;
                case LineType.Card:
                    ShowCardPanel(line, resolvedText);
                    break;
            }

            _lineAutoAdvanceTimer = line.TimeLimit > 0f ? line.TimeLimit : 0f;
        }

        private void HandleChoicesShown(IReadOnlyList<DialogueChoiceOption> options)
        {
            _blockInputUntilFrame = Time.frameCount + 1;
            CompleteTypewriterImmediately();
            SetContinueIndicatorVisible(false);

            // Keep LINE panel visible underneath choices if it was showing, hide CARD/THOUGHT
            if (thoughtPanelRoot != null) thoughtPanelRoot.SetActive(false);
            if (cardPanelRoot != null) cardPanelRoot.SetActive(false);

            if (choiceGroupRoot != null) choiceGroupRoot.SetActive(true);

            if (choiceItems != null)
            {
                for (int i = 0; i < choiceItems.Length; i++)
                {
                    if (i < options.Count)
                    {
                        choiceItems[i].Bind(options[i].DisplayIndex, options[i].Text, SelectChoice);
                    }
                    else
                    {
                        choiceItems[i].Hide();
                    }
                }
            }

            _choiceTimerDuration = _runner != null ? _runner.CurrentChoiceTimeLimit : 0f;
            _choiceTimerRemaining = _choiceTimerDuration;
            if (choiceTimerFill != null)
            {
                choiceTimerFill.gameObject.SetActive(_choiceTimerDuration > 0f);
                choiceTimerFill.fillAmount = 1f;
            }
        }

        private void HandleSceneEnded(string _)
        {
            HideAllPanels();
            if (dialogueRoot != null) dialogueRoot.SetActive(false);

            if (playerController != null)
            {
                playerController.IsMovementLocked = false;
                playerController.SetCursorLocked(true);
            }
            if (interactionRaycaster != null) interactionRaycaster.IsInteractionLocked = false;
            if (hudController != null) hudController.SetCrosshairVisible(true);
        }

        // ---------- Panel Helpers ----------

        private void ShowLinePanel(DialogueLine line, string text)
        {
            if (linePanelRoot != null) linePanelRoot.SetActive(true);

            string speaker = _runner != null ? _runner.Database.GetSpeakerDisplayName(line.SpeakerId) : string.Empty;
            bool hasSpeaker = !string.IsNullOrEmpty(speaker);
            if (speakerTagRoot != null) speakerTagRoot.SetActive(hasSpeaker);
            if (hasSpeaker && speakerNameText != null)
            {
                speakerNameText.text = speaker.ToUpperInvariant();
            }

            StartTypewriter(lineBodyText, text);
            _blipSpeakerId = line.SpeakerId;
            _nextBlipAt = 1;
        }

        private void ShowThoughtPanel(string text)
        {
            if (thoughtPanelRoot != null) thoughtPanelRoot.SetActive(true);
            StartTypewriter(thoughtBodyText, text);
        }

        private void ShowCardPanel(DialogueLine line, string text)
        {
            if (cardPanelRoot != null) cardPanelRoot.SetActive(true);
            if (cardBackgroundImage != null)
            {
                bool isSeeThrough = line != null &&
                    (line.SceneId == GameStateHost.OpeningSceneId || CardArt.ShowsScene(line.LineId));
                cardBackgroundImage.color = isSeeThrough
                    ? new Color32(0x0E, 0x0C, 0x0A, 0x8C) // 55% over opening storyboard (UNITY_UI_DESIGN §5.3)
                    : new Color32(0x0E, 0x0C, 0x0A, 0xF0);
            }
            StartTypewriter(cardBodyText, text);
        }

        private void StartTypewriter(TMP_Text target, string text)
        {
            _activeBodyText = target;
            if (target == null)
            {
                _isTyping = false;
                return;
            }

            target.text = text;
            target.ForceMeshUpdate();
            _totalChars = target.textInfo.characterCount;
            _visibleCharFloat = 0f;

            if (_totalChars == 0 || charsPerSecond <= 0f)
            {
                target.maxVisibleCharacters = _totalChars;
                _isTyping = false;
                SetContinueIndicatorVisible(true);
                return;
            }

            target.maxVisibleCharacters = 0;
            _isTyping = true;
            SetContinueIndicatorVisible(false);
        }

        private void UpdateTypewriter(float dt)
        {
            if (!_isTyping || _activeBodyText == null)
            {
                return;
            }

            _visibleCharFloat += charsPerSecond * dt;
            int shown = Mathf.Min(_totalChars, Mathf.FloorToInt(_visibleCharFloat));
            _activeBodyText.maxVisibleCharacters = shown;

            if (_blipSpeakerId != null && shown >= _nextBlipAt)
            {
                _nextBlipAt = shown + CharsPerBlip;
                GameAudio.PlayVoice(_blipSpeakerId);
            }

            if (shown >= _totalChars)
            {
                _isTyping = false;
                SetContinueIndicatorVisible(true);
            }
        }

        private void SetContinueIndicatorVisible(bool visible)
        {
            if (continuePromptText != null)
            {
                continuePromptText.gameObject.SetActive(visible);
            }
        }

        private void HideAllPanels()
        {
            _isTyping = false;
            _activeBodyText = null;
            if (linePanelRoot != null) linePanelRoot.SetActive(false);
            if (thoughtPanelRoot != null) thoughtPanelRoot.SetActive(false);
            if (cardPanelRoot != null) cardPanelRoot.SetActive(false);
            if (choiceGroupRoot != null) choiceGroupRoot.SetActive(false);
        }

        // ---------- Input Callbacks ----------

        private void OnAdvanceKey(InputAction.CallbackContext _)
        {
            if (Time.frameCount < _blockInputUntilFrame) return;
            if (MainAndPauseMenuController.IsAnyMenuOpen || Time.frameCount <= MainAndPauseMenuController.LastMenuClosedFrame) return;
            if (_runner != null && _runner.CurrentKind == DialogueStepKind.Line)
            {
                RevealOrAdvance();
            }
        }

        private void OnChoice1(InputAction.CallbackContext _) => TryPickChoiceHotkey(0);
        private void OnChoice2(InputAction.CallbackContext _) => TryPickChoiceHotkey(1);
        private void OnChoice3(InputAction.CallbackContext _) => TryPickChoiceHotkey(2);
        private void OnChoice4(InputAction.CallbackContext _) => TryPickChoiceHotkey(3);
        private void OnChoice5(InputAction.CallbackContext _) => TryPickChoiceHotkey(4);
        private void OnChoice6(InputAction.CallbackContext _) => TryPickChoiceHotkey(5);

        private void TryPickChoiceHotkey(int index)
        {
            if (Time.frameCount < _blockInputUntilFrame) return;
            if (MainAndPauseMenuController.IsAnyMenuOpen || Time.frameCount <= MainAndPauseMenuController.LastMenuClosedFrame) return;
            if (_runner != null && _runner.CurrentKind == DialogueStepKind.Choices)
            {
                SelectChoice(index);
            }
        }

        private static InputAction CreateChoiceKey(string name, string primary, string secondary)
        {
            var action = new InputAction(name, InputActionType.Button);
            action.AddBinding(primary);
            action.AddBinding(secondary);
            return action;
        }
    }
}
