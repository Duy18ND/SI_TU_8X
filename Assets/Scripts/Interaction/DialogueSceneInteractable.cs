using SiTu8X.Core;
using SiTu8X.Narrative;
using UnityEngine;

namespace SiTu8X.Interaction
{
    /// <summary>
    /// T12: Connects an in-world NPC or prop to a dialogue scene in dialogues_8x.csv via GameStateHost.Runner.
    /// Supports an optional primary condition and fallback scene (e.g. D01_BABA -> D01_BABA_IDLE after heard_tien404).
    /// </summary>
    public sealed class DialogueSceneInteractable : MonoBehaviour, IInteractable
    {
        [Header("Bindings")]
        [SerializeField] private GameStateHost gameStateHost;

        [Header("Prompt")]
        [SerializeField] private string displayName = "Bà Ba Trà Đá";
        [SerializeField] private string interactPromptE = "Nói chuyện";

        [Header("Scene Routing")]
        [SerializeField] private string primarySceneId = "D01_BABA";
        [SerializeField] private string primaryCondition = "!flag:heard_tien404";
        [SerializeField] private string fallbackSceneId = "D01_BABA_IDLE";

        public string DisplayName => displayName;
        public bool CanInteractE => true;
        public string InteractPromptE => interactPromptE;
        public bool CanInspectF => false;
        public string InspectPromptF => string.Empty;

        public void OnInteractE(InteractionContext context)
        {
            if (gameStateHost == null)
            {
                Debug.LogError($"[DialogueSceneInteractable] Missing GameStateHost on {name}", this);
                return;
            }

            DialogueRunner runner = gameStateHost.Runner;
            if (runner.IsRunning)
            {
                return;
            }

            bool usePrimary = !string.IsNullOrEmpty(primarySceneId) &&
                              ConditionEvaluator.Evaluate(primaryCondition, gameStateHost.State);

            string targetScene = usePrimary ? primarySceneId : fallbackSceneId;
            if (!string.IsNullOrEmpty(targetScene))
            {
                runner.StartScene(targetScene);
            }
        }

        public void OnInspectF(InteractionContext context)
        {
        }
    }
}
