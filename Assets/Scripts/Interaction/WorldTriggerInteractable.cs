using SiTu8X.Core;
using SiTu8X.Narrative;
using UnityEngine;

namespace SiTu8X.Interaction
{
    /// <summary>
    /// T17: Data-driven world interactable backed by triggers_8x.csv (TriggerTable).
    /// Exposes [E] and/or [F] dynamically only when a matching trigger condition is currently true.
    /// Optionally hides itself once exhausted and reveals a hidden prop underneath (e.g. Room 404 relics).
    /// </summary>
    public sealed class WorldTriggerInteractable : MonoBehaviour, IInteractable
    {
        [Header("Bindings")]
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private string triggerId;

        [Header("Display")]
        [SerializeField] private string displayName;
        [SerializeField] private string promptE = "Tương tác";
        [SerializeField] private string promptF = "Soi";

        [Header("Optional World Effects")]
        [SerializeField] private bool hideWhenExhausted;
        [SerializeField] private GameObject revealObjectOnFire;

        public string TriggerId => triggerId;
        public string DisplayName => displayName;
        public string InteractPromptE => promptE;
        public string InspectPromptF => promptF;

        public bool CanInteractE => HasValidTrigger(TriggerInput.InteractE);
        public bool CanInspectF => HasValidTrigger(TriggerInput.InspectF);

        private void OnEnable()
        {
            if (gameStateHost != null)
            {
                gameStateHost.State.OnChanged += HandleStateChanged;
            }
        }

        private void OnDisable()
        {
            if (gameStateHost != null && gameStateHost.State != null)
            {
                gameStateHost.State.OnChanged -= HandleStateChanged;
            }
        }

        public void OnInteractE(InteractionContext context)
        {
            Fire(TriggerInput.InteractE);
        }

        public void OnInspectF(InteractionContext context)
        {
            Fire(TriggerInput.InspectF);
        }

        private bool HasValidTrigger(TriggerInput input)
        {
            if (gameStateHost == null || string.IsNullOrEmpty(triggerId)) return false;
            return gameStateHost.Triggers.TryResolve(triggerId, input, gameStateHost.State, out _);
        }

        private void Fire(TriggerInput input)
        {
            if (gameStateHost == null || string.IsNullOrEmpty(triggerId)) return;

            if (gameStateHost.Triggers.TryFire(triggerId, input, gameStateHost.State, gameStateHost.Runner, out _))
            {
                if (revealObjectOnFire != null && !revealObjectOnFire.activeSelf)
                {
                    revealObjectOnFire.SetActive(true);
                }

                RefreshExhaustedVisibility();
            }
        }

        private void HandleStateChanged(string _)
        {
            RefreshExhaustedVisibility();
        }

        private void RefreshExhaustedVisibility()
        {
            if (!hideWhenExhausted) return;
            if (!CanInteractE && !CanInspectF && gameObject.activeSelf)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
