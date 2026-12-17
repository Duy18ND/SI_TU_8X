using System.IO;
using SiTu8X.Narrative;
using UnityEngine;

namespace SiTu8X.Core
{
    /// <summary>
    /// Scene host for the narrative core: loads CSV tables from StreamingAssets, owns the single
    /// GameState, QuestLog, DialogueRunner, and HUD adapter. Runs before other gameplay scripts.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class GameStateHost : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private string narrativeFolder = "Narrative";
        [SerializeField] private bool validateOnLoad = true;

        [Header("Bootstrap")]
        [Tooltip("Starts Act 1 (Q01_MAIN_FIND_ROOM + opening backpack items) immediately when entering Ngo199 directly.")]
        [SerializeField] private bool startAct1OnAwake = true;

        [Header("HUD")]
        [SerializeField] private int deadlineMinutes = 1020; // 17:00
        [SerializeField] private string initialObjective = "Hỏi đường Bà Ba Trà Đá";

        private NarrativeDatabase _database;
        private GameState _state;
        private QuestLog _questLog;
        private DialogueRunner _runner;
        private NarrativeEventRouter _eventRouter;
        private GameHudState _hudState;

        public NarrativeDatabase Database { get { EnsureInitialized(); return _database; } }
        public GameState State { get { EnsureInitialized(); return _state; } }
        public QuestLog QuestLog { get { EnsureInitialized(); return _questLog; } }
        public DialogueRunner Runner { get { EnsureInitialized(); return _runner; } }
        public GameHudState HudState { get { EnsureInitialized(); return _hudState; } }

        private void Awake()
        {
            EnsureInitialized();
        }

        private void OnDestroy()
        {
            _hudState?.Dispose();
            _eventRouter?.Dispose();
            _questLog?.Dispose();
        }

        private void EnsureInitialized()
        {
            if (_state != null) return;

            string dir = Path.Combine(Application.streamingAssetsPath, narrativeFolder);
            _database = NarrativeDatabase.LoadFromDirectory(dir);

            foreach (string error in _database.LoadErrors)
            {
                Debug.LogError($"[Narrative] {error}", this);
            }

            if (validateOnLoad && Debug.isDebugBuild)
            {
                NarrativeValidationReport report = NarrativeValidator.Validate(_database);
                foreach (string error in report.Errors)
                {
                    Debug.LogError($"[Narrative] {error}", this);
                }
                Debug.Log($"[Narrative] Loaded {_database.Lines.Count} dialogue rows, {_database.Variables.Count} variables, " +
                          $"{_database.Objectives.Count} objectives. Validation: {report.Errors.Count} errors, {report.Warnings.Count} warnings.", this);
            }

            _state = new GameState(_database);
            _questLog = new QuestLog(_database, _state);
            _runner = new DialogueRunner(_database, _state);
            _eventRouter = new NarrativeEventRouter(_runner, _state);

            if (startAct1OnAwake)
            {
                BootstrapAct1();
            }

            _hudState = new GameHudState(_state, _questLog, deadlineMinutes, initialObjective);
        }

        private void BootstrapAct1()
        {
            if (_database.HasQuest("Q00_OPENING")) _state.CompleteQuest("Q00_OPENING");
            if (_database.HasQuest("Q01_MAIN_FIND_ROOM")) _state.StartQuest("Q01_MAIN_FIND_ROOM");
            if (_database.HasItem("item_address_note")) _state.AddItem("item_address_note");
            if (_database.HasItem("item_noodle_pack")) _state.AddItem("item_noodle_pack");
            if (_database.HasItem("item_muoi_vung_jar")) _state.AddItem("item_muoi_vung_jar");
        }
    }
}
