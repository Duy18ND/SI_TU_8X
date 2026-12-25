using System.Text;
using SiTu8X.Core;
using SiTu8X.Narrative;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SiTu8X.UI
{
    /// <summary>
    /// T09: F1 developer panel (DebugCanvas, sorting order 99) listing every variable, active flag,
    /// backpack item and quest status from GameState. Disabled in release builds.
    /// Text rebuilds only when the panel is visible and the state changed.
    /// </summary>
    public sealed class NarrativeDebugPanel : MonoBehaviour
    {
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private TMP_Text bodyText;

        private readonly StringBuilder _sb = new StringBuilder(2048);
        private InputAction _toggleAction;
        private readonly InputAction[] _jumpActions = new InputAction[StoryJump.Count];
        private NotebookUIController _notebook;
        private InspectCanvasController _inspect;
        private GameState _state;
        private bool _dirty = true;

        private void Awake()
        {
            if (!Debug.isDebugBuild)
            {
                gameObject.SetActive(false);
                return;
            }

            _toggleAction = new InputAction("ToggleDebug", InputActionType.Button, "<Keyboard>/f1");
            for (int i = 0; i < _jumpActions.Length; i++)
            {
                int slot = i + 1;
                _jumpActions[i] = new InputAction("StoryJump" + slot, InputActionType.Button, "<Keyboard>/" + slot);
                _jumpActions[i].performed += _ => Jump(slot);
            }
            _notebook = FindAnyObjectByType<NotebookUIController>();
            _inspect = FindAnyObjectByType<InspectCanvasController>();
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        private void OnEnable()
        {
            if (_toggleAction == null) return;
            _toggleAction.Enable();
            _toggleAction.performed += HandleToggle;
            foreach (InputAction action in _jumpActions) action.Enable();

            if (gameStateHost != null)
            {
                _state = gameStateHost.State;
                _state.OnChanged += HandleStateChanged;
            }
        }

        private void OnDisable()
        {
            if (_toggleAction != null)
            {
                _toggleAction.performed -= HandleToggle;
                _toggleAction.Disable();
                foreach (InputAction action in _jumpActions) action.Disable();
            }

            if (_state != null)
            {
                _state.OnChanged -= HandleStateChanged;
                _state = null;
            }
        }

        private void OnDestroy()
        {
            _toggleAction?.Dispose();
            foreach (InputAction action in _jumpActions) action?.Dispose();
        }

        /// <summary>Number keys jump through the story, but only while this panel is open.</summary>
        private void Jump(int slot)
        {
            if (gameStateHost == null || panelRoot == null || !panelRoot.activeSelf) return;
            if (MainAndPauseMenuController.IsAnyMenuOpen) return;
            if ((_notebook != null && _notebook.IsOpen) || (_inspect != null && _inspect.IsOpen)) return;

            // Same keys pick an answer: while a choice is on screen they belong to the dialogue
            DialogueRunner runner = gameStateHost.Runner;
            if (runner.IsRunning && runner.CurrentKind == DialogueStepKind.Choices) return;

            SetVisible(false);
            gameStateHost.JumpTo(slot);
        }

        private void LateUpdate()
        {
            if (!_dirty || panelRoot == null || !panelRoot.activeSelf || bodyText == null || _state == null) return;
            _dirty = false;
            bodyText.text = BuildText(_state);
        }

        public void SetVisible(bool visible)
        {
            if (panelRoot == null) return;
            panelRoot.SetActive(visible);
            _dirty = true;
        }

        private void HandleToggle(InputAction.CallbackContext _)
        {
            if (panelRoot != null) SetVisible(!panelRoot.activeSelf);
        }

        private void HandleStateChanged(string _)
        {
            _dirty = true;
        }

        private string BuildText(GameState state)
        {
            NarrativeDatabase db = state.Database;
            _sb.Clear();
            _sb.Append("<b>F1 · GAME STATE</b>\n\n<b>NHẢY TỚI (phím số)</b>\n").Append(StoryJump.Help).Append("\n\n<b>BIẾN SỐ</b>\n");

            int column = 0;
            foreach (VariableDef def in db.Variables)
            {
                if (def.Kind != VariableKind.Int) continue;
                _sb.Append(def.Id).Append(" = ").Append(state.GetInt(def.Id));
                _sb.Append(++column % 3 == 0 ? "\n" : "    ");
            }

            _sb.Append("\n\n<b>CỜ ĐANG BẬT</b>\n");
            int flagsOn = 0;
            foreach (VariableDef def in db.Variables)
            {
                if (def.Kind != VariableKind.Flag || !state.GetFlag(def.Id)) continue;
                if (flagsOn++ > 0) _sb.Append(", ");
                _sb.Append(def.Id);
            }
            if (flagsOn == 0) _sb.Append("(chưa có)");

            _sb.Append("\n\n<b>BALO</b>\n");
            if (state.Items.Count == 0) _sb.Append("(trống)");
            for (int i = 0; i < state.Items.Count; i++)
            {
                if (i > 0) _sb.Append(", ");
                ItemDef item = db.GetItem(state.Items[i]);
                _sb.Append(item != null ? item.NameVi : state.Items[i]);
            }

            _sb.Append("\n\n<b>QUEST</b>\n");
            int questLines = 0;
            foreach (QuestDef quest in db.Quests)
            {
                QuestStatus status = state.GetQuestStatus(quest.Id);
                if (status == QuestStatus.NotStarted) continue;
                _sb.Append(status == QuestStatus.Done ? "[x] " : "[ ] ").Append(quest.Id).Append('\n');
                questLines++;
            }
            if (questLines == 0) _sb.Append("(chưa mở quest nào)");

            return _sb.ToString();
        }
    }
}
