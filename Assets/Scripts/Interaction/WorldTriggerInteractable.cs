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
        [Tooltip("Deactivate this GameObject once its one-shot trigger fires (e.g. picked-up trash/items).")]
        [SerializeField] private bool hideAfterOnceTrigger;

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

        private void TryFire(TriggerInput input)
        {
            if (gameStateHost == null || string.IsNullOrEmpty(triggerId)) return;

            if (gameStateHost.Triggers.TryExecute(triggerId, input, gameStateHost.Runner, out TriggerDef fired))
            {
                if (hideAfterOnceTrigger && fired.Once)
                {
                    gameObject.SetActive(false);
                }
            }
        }
    }
}
