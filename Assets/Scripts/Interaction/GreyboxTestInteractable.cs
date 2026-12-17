using UnityEngine;

namespace SiTu8X.Interaction
{
    /// <summary>
    /// M1 greybox test prop implementing IInteractable to verify E/F prompts and live HUD state updates.
    /// </summary>
    public sealed class GreyboxTestInteractable : MonoBehaviour, IInteractable
    {
        [Header("Identity")]
        [SerializeField] private string displayName = "Khối thử";

        [Header("Action [E] — Interact")]
        [SerializeField] private bool canInteractE = true;
        [SerializeField] private string interactPromptE = "Tương tác";
        [SerializeField] private string interactFeedback = "Đã bấm [E] thành công!";
        [SerializeField] private int moneyDeltaE;
        [SerializeField] private int hungerDeltaE;
        [SerializeField] private int spiritDeltaE;
        [SerializeField] private int clockDeltaMinutesE;
        [SerializeField] private string newObjectiveE;

        [Header("Action [F] — Inspect")]
        [SerializeField] private bool canInspectF;
        [SerializeField] private string inspectPromptF = "Soi kỹ";
        [SerializeField] private string inspectFeedback = "Đã bấm [F] soi vật thể!";
        [SerializeField] private int clockDeltaMinutesF;

        public string DisplayName => displayName;
        public bool CanInteractE => canInteractE;
        public string InteractPromptE => interactPromptE;
        public bool CanInspectF => canInspectF;
        public string InspectPromptF => inspectPromptF;

        public void OnInteractE(InteractionContext context)
        {
            context.HudState?.ApplyDelta(moneyDeltaE, hungerDeltaE, spiritDeltaE, clockDeltaMinutesE, newObjectiveE);
            context.ShowFeedback?.Invoke(interactFeedback);
        }

        public void OnInspectF(InteractionContext context)
        {
            if (clockDeltaMinutesF != 0)
            {
                context.HudState?.AdvanceClock(clockDeltaMinutesF);
            }
            context.ShowFeedback?.Invoke(inspectFeedback);
        }
    }
}
