using SiTu8X.Core;
using SiTu8X.Narrative;
using UnityEngine;

namespace SiTu8X.Interaction
{
    /// <summary>
    /// T17: Data-driven world prop/NPC wired to triggers_8x.csv by triggerId.
    /// Dynamically reports CanInteractE / CanInspectF from TriggerTable so completed once=1 props hide prompts automatically.
    /// </summary>
    public sealed class WorldTriggerInteractable : MonoBehaviour, IInteractable
    {
        [Header("Bindings")]
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private string triggerId;

        [Header("Display Prompts")]
        [SerializeField] private string displayName = "Vật thể";
        [SerializeField] private string interactPromptE = "Tương tác";
        [SerializeField] private string inspectPromptF = "Soi";

        [Header("Optional Behaviour")]
        [Tooltip("Deactivate this GameObject once its one-shot trigger completes (e.g. picked-up trash/items or dispersed crowd).")]
        [SerializeField] private bool hideAfterOnceTrigger;
        [SerializeField] private GameObject extraObjectToHide;

        private bool _hideOnSceneEndPending;

        private void Awake()
        {
            if (gameStateHost != null)
            {
                gameStateHost.OnWorldReset += HandleWorldReset;
            }
        }

        /// <summary>For props wired from code (AddComponent) instead of in the scene.</summary>
        public void Configure(GameStateHost host, string id, string propName, string promptE, string promptF)
        {
            if (gameStateHost != null) gameStateHost.OnWorldReset -= HandleWorldReset;
            gameStateHost = host;
            triggerId = id;
            displayName = propName;
            interactPromptE = promptE;
            inspectPromptF = promptF;
            if (gameStateHost != null) gameStateHost.OnWorldReset += HandleWorldReset;
        }

        private void OnDestroy()
        {
            if (gameStateHost != null)
            {
                gameStateHost.OnWorldReset -= HandleWorldReset;
            }
        }

        private void HandleWorldReset()
        {
            _hideOnSceneEndPending = false;
            if (hideAfterOnceTrigger)
            {
                if (extraObjectToHide != null) extraObjectToHide.SetActive(true);
                gameObject.SetActive(true);
            }
        }

        public string TriggerId => triggerId;
        public string DisplayName => displayName;

        public bool CanInteractE =>
            gameStateHost != null &&
            !string.IsNullOrEmpty(triggerId) &&
            gameStateHost.Triggers.CanTrigger(triggerId, TriggerInput.InteractE);

        public string InteractPromptE => interactPromptE;

        public bool CanInspectF =>
            gameStateHost != null &&
            !string.IsNullOrEmpty(triggerId) &&
            gameStateHost.Triggers.CanTrigger(triggerId, TriggerInput.InspectF);

        public string InspectPromptF => inspectPromptF;

        public void OnInteractE(InteractionContext context)
        {
            TryFire(TriggerInput.InteractE);
        }

        public void OnInspectF(InteractionContext context)
        {
            TryFire(TriggerInput.InspectF);
        }

        private void OnDisable()
        {
            if (_hideOnSceneEndPending && gameStateHost != null)
            {
                gameStateHost.Runner.OnSceneEnded -= HandleRunnerSceneEnded;
                _hideOnSceneEndPending = false;
            }
        }

        private void TryFire(TriggerInput input)
        {
            if (gameStateHost == null || string.IsNullOrEmpty(triggerId)) return;

            if (gameStateHost.Triggers.TryExecute(triggerId, input, gameStateHost.Runner, out TriggerDef fired))
            {
                if (hideAfterOnceTrigger && fired.Once)
                {
                    if (gameStateHost.Runner.IsRunning)
                    {
                        if (!_hideOnSceneEndPending)
                        {
                            _hideOnSceneEndPending = true;
                            gameStateHost.Runner.OnSceneEnded += HandleRunnerSceneEnded;
                        }
                    }
                    else
                    {
                        HideTargets();
                    }
                }
            }
        }

        private void HandleRunnerSceneEnded(string _)
        {
            if (gameStateHost != null)
            {
                gameStateHost.Runner.OnSceneEnded -= HandleRunnerSceneEnded;
            }
            _hideOnSceneEndPending = false;
            HideTargets();
        }

        private void HideTargets()
        {
            if (extraObjectToHide != null) extraObjectToHide.SetActive(false);
            gameObject.SetActive(false);
        }
    }
}
