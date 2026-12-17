using System.IO;
using SiTu8X.Narrative;
using UnityEngine;

namespace SiTu8X.Core
{
    /// <summary>
    /// Scene host for the narrative core: loads CSV tables from StreamingAssets, owns the single
    /// GameState, the DialogueRunner, and the HUD adapter. Runs before other gameplay scripts.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class GameStateHost : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private string narrativeFolder = "Narrative";
        [SerializeField] private bool validateOnLoad = true;

        [Header("HUD")]
        [SerializeField] private int deadlineMinutes = 1020; // 17:00
        [SerializeField] private string initialObjective = "Hỏi đường Bà Ba Trà Đá";

        private NarrativeDatabase _database;
        private GameState _state;
        private DialogueRunner _runner;
        private GameHudState _hudState;

        public NarrativeDatabase Database { get { EnsureInitialized(); return _database; } }
        public GameState State { get { EnsureInitialized(); return _state; } }
        public DialogueRunner Runner { get { EnsureInitialized(); return _runner; } }
        public GameHudState HudState { get { EnsureInitialized(); return _hudState; } }

        private void Awake()
        {
            EnsureInitialized();
        }

        private void OnDestroy()
        {
            _hudState?.Dispose();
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
                Debug.Log($"[Narrative] Loaded {_database.Lines.Count} dialogue rows, {_database.Variables.Count} variables. " +
                          $"Validation: {report.Errors.Count} errors, {report.Warnings.Count} warnings.", this);
            }

            _state = new GameState(_database);
            _runner = new DialogueRunner(_database, _state);
            _hudState = new GameHudState(_state, deadlineMinutes, initialObjective);
        }
    }
}
