using System;
using SiTu8X.Core;
using UnityEngine;

namespace SiTu8X.Interaction
{
    public readonly struct InteractionContext
    {
        public readonly GameObject Interactor;
        public readonly GameHudState HudState;
        public readonly Action<string> ShowFeedback;

        public InteractionContext(GameObject interactor, GameHudState hudState, Action<string> showFeedback)
        {
            Interactor = interactor;
            HudState = hudState;
            ShowFeedback = showFeedback;
        }
    }

    /// <summary>
    /// M1 (T06): Unified E (Interact) / F (Inspect) contract for all world props and NPCs (GDD §5, §6).
    /// </summary>
    public interface IInteractable
    {
        string DisplayName { get; }
        bool CanInteractE { get; }
        string InteractPromptE { get; }
        bool CanInspectF { get; }
        string InspectPromptF { get; }
        void OnInteractE(InteractionContext context);
        void OnInspectF(InteractionContext context);
    }
}
