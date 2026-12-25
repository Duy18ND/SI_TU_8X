using System;
using System.IO;
using SiTu8X.Audio;
using SiTu8X.Narrative;
using SiTu8X.UI;
using UnityEngine;

namespace SiTu8X.Core
{
    /// <summary>
    /// Scene host for the narrative core: loads CSV tables from StreamingAssets, owns the single
    /// GameState, QuestLog, TriggerTable, DialogueRunner, NarrativeEventRouter, and HUD adapter.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class GameStateHost : MonoBehaviour
    {
        public const string OpeningSceneId = "D00_OPENING";

        public event Action OnDemoEnded;
        public event Action OnWeekEnded;
        public event Action OnWorldReset;

        [Header("Data")]
        [SerializeField] private string narrativeFolder = "Narrative";
        [SerializeField] private bool validateOnLoad = true;

        [Header("Startup Flow")]
        [Tooltip("Plays D00_OPENING (7 greybox frames) on scene start. Uncheck to spawn straight into Act 1.")]
        [SerializeField] private bool playOpeningOnStart = true;

        [Tooltip("Demo build: show the demo card after the first night. Off: the week goes on to the phone call and the four endings.")]
        [SerializeField] private bool stopAfterFirstNight = false;

        [Header("HUD")]
        [SerializeField] private int deadlineMinutes = 1020; // 17:00
        [SerializeField] private string initialObjective = "Hỏi đường Bà Ba Trà Đá";

        private NarrativeDatabase _database;
        private GameState _state;
        private QuestLog _questLog;
        private TriggerTable _triggers;
        private DialogueRunner _runner;
        private NarrativeEventRouter _eventRouter;
        private GameHudState _hudState;
        private bool _deferredToMainMenu;

        public NarrativeDatabase Database { get { EnsureInitialized(); return _database; } }
        public GameState State { get { EnsureInitialized(); return _state; } }
        public QuestLog QuestLog { get { EnsureInitialized(); return _questLog; } }
        public TriggerTable Triggers { get { EnsureInitialized(); return _triggers; } }
        public DialogueRunner Runner { get { EnsureInitialized(); return _runner; } }
        public GameHudState HudState { get { EnsureInitialized(); return _hudState; } }

        public Vector3 PlayerSpawnPosition => Vector3.zero;

        // Middle of the alley, facing the V-NÉT booth
        private static readonly Vector3 BoothSpot = new Vector3(0f, 0f, 64.5f);
        private static readonly Vector3 BoothLook = new Vector3(1.88f, 0f, 64.5f);

        /// <summary>True while a reset stops the running scene: its SceneEnded is not the story moving on.</summary>
        public bool IsResetting { get; private set; }

        private void Awake()
        {
            DisplayTuning.Apply();
            EnsureInitialized();
            gameObject.AddComponent<DayCycleDirector>().Initialize(this);
            gameObject.AddComponent<WeekWorldDirector>().Initialize(this);
            gameObject.AddComponent<MiniGameDirector>().Initialize(this);
            gameObject.AddComponent<CallTimerView>().Initialize(this);
            gameObject.AddComponent<PaperCardView>().Initialize(this);
            gameObject.AddComponent<EndingPropsDirector>().Initialize(this);
            gameObject.AddComponent<VfxDirector>().Initialize(this);
            gameObject.AddComponent<ScreenVfxView>().Initialize(this);
            gameObject.AddComponent<GameAudio>().Initialize(this);
        }

        private void Start()
        {
            if (_deferredToMainMenu)
            {
                return;
            }

            if (playOpeningOnStart && _database.HasScene(OpeningSceneId))
            {
                _runner.StartScene(OpeningSceneId);
            }
            else
            {
                EnsureAct1Started();
            }
        }

        /// <summary>
        /// Called by MainAndPauseMenuController.Awake when Main Menu owns initial startup.
        /// Prevents Opening or Act 1 from starting behind the Main Menu screen.
        /// </summary>
        public void DeferStartupToMainMenu()
        {
            _deferredToMainMenu = true;
        }

        /// <summary>
        /// Resets runtime state, triggers, player position, and world props without starting Opening or Act 1
        /// (used when returning to the Main Menu screen).
        /// </summary>
        public void ResetToMainMenuIdle()
        {
            EnsureInitialized();
            StopRunnerForReset();

            _triggers.Reset();
            _state.ResetToDefaults();
            _questLog.EvaluateAll(notify: true);
            ResetPlayerPosition();
            OnWorldReset?.Invoke();
        }

        private void OnDestroy()
        {
            if (_eventRouter != null)
            {
                _eventRouter.OnDemoEnded -= HandleRouterDemoEnded;
                _eventRouter.OnWeekEnded -= HandleRouterWeekEnded;
            }
            _hudState?.Dispose();
            _eventRouter?.Dispose();
            _questLog?.Dispose();
        }

        /// <summary>
        /// Skips D00_OPENING cleanly at any frame while guaranteeing all mandatory Q00_OPENING rewards and Act 1 state.
        /// </summary>
        public void SkipOpening()
        {
            EnsureInitialized();
            if (_runner.IsRunning && _runner.CurrentSceneId == OpeningSceneId)
            {
                _runner.Stop();
            }

            EnsureAct1Started();
        }

        /// <summary>Resets all runtime state and triggers cleanly for New Game / Restart.</summary>
        public void ResetForNewGame(bool startWithOpening)
        {
            EnsureInitialized();
            StopRunnerForReset();

            _triggers.Reset();
            _state.ResetToDefaults();
            _questLog.EvaluateAll(notify: true);

            ResetPlayerPosition();

            OnWorldReset?.Invoke();

            if (startWithOpening && _database.HasScene(OpeningSceneId))
            {
                _runner.StartScene(OpeningSceneId);
            }
            else
            {
                EnsureAct1Started();
            }
        }

        /// <summary>Test shortcut (F1 panel, development builds only): restarts the game at a later point of the story.</summary>
        public void JumpTo(int slot)
        {
            if (!Debug.isDebugBuild) return;
            EnsureInitialized();

            GameState target = StoryJump.Build(_database, slot, out string scene); // first: it may throw
            ResetForNewGame(startWithOpening: false);
            _state.CopyFrom(target);
            _questLog.EvaluateAll(notify: true);

            if (scene != null)
            {
                _runner.StartScene(scene);
                return;
            }

            var player = FindAnyObjectByType<Player.FirstPersonController>();
            if (player == null) return;
            if (StoryJump.StartsAtBooth(slot)) player.Teleport(BoothSpot, BoothLook);
            player.IsMovementLocked = false;
            player.SetCursorLocked(true);
            var raycaster = FindAnyObjectByType<Interaction.InteractionRaycaster>();
            if (raycaster != null) raycaster.IsInteractionLocked = false;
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
                          $"{_database.Objectives.Count} objectives, {_database.Triggers.Count} triggers. " +
                          $"Validation: {report.Errors.Count} errors, {report.Warnings.Count} warnings.", this);
            }

            _state = new GameState(_database);
            _questLog = new QuestLog(_database, _state);
            _triggers = new TriggerTable(_database, _state);
            _runner = new DialogueRunner(_database, _state);
            _eventRouter = new NarrativeEventRouter(_runner, _state) { StopAfterFirstNight = stopAfterFirstNight };
            _eventRouter.OnDemoEnded += HandleRouterDemoEnded;
            _eventRouter.OnWeekEnded += HandleRouterWeekEnded;
            _hudState = new GameHudState(_state, _questLog, deadlineMinutes, initialObjective);
        }

        private void HandleRouterDemoEnded() => OnDemoEnded?.Invoke();
        private void HandleRouterWeekEnded() => OnWeekEnded?.Invoke();

        private void StopRunnerForReset()
        {
            _eventRouter.CancelPending();
            if (!_runner.IsRunning) return;
            IsResetting = true;
            try
            {
                _runner.Stop();
            }
            finally
            {
                IsResetting = false;
            }
        }

        private void ResetPlayerPosition()
        {
            // Teleport also levels the camera, clears the fall speed and any stumble from the last game
            var player = FindAnyObjectByType<Player.FirstPersonController>();
            if (player != null)
            {
                player.Teleport(PlayerSpawnPosition, PlayerSpawnPosition + Vector3.forward);
                return;
            }

            var playerGo = GameObject.Find("Player");
            if (playerGo != null)
            {
                var cc = playerGo.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;
                playerGo.transform.position = PlayerSpawnPosition;
                playerGo.transform.rotation = Quaternion.identity;
                if (cc != null) cc.enabled = true;
            }
        }

        private void EnsureAct1Started()
        {
            _state.SetInt(GameState.Money, 450000);
            _state.SetInt(GameState.Day, 1);
            _state.SetInt(GameState.Clock, 930); // 15:30
            if (_database.HasItem("item_noodle_pack")) _state.AddItem("item_noodle_pack");
            if (_database.HasItem("item_muoi_vung_jar")) _state.AddItem("item_muoi_vung_jar");
            if (_database.HasItem("item_address_note")) _state.AddItem("item_address_note");
            if (_database.HasQuest("Q00_OPENING")) _state.CompleteQuest("Q00_OPENING");
            if (_database.HasQuest("Q01_MAIN_FIND_ROOM")) _state.StartQuest("Q01_MAIN_FIND_ROOM");
        }
    }
}
