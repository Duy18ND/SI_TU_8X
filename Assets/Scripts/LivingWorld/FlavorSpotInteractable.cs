using SiTu8X.Interaction;
using UnityEngine;

namespace SiTu8X.LivingWorld
{
    /// <summary>
    /// Lightweight zero-side-effect [E] nostalgia flavor spot for 2004 kids' games & student hangouts.
    /// Shows vivid 2004 memories on the HUD toast without altering narrative flags/money/clock.
    /// </summary>
    public sealed class FlavorSpotInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string displayNameVi = "Góc phố 2004";
        [SerializeField] private string promptEVi = "Xem";
        [SerializeField] private string[] flavorLinesVi;

        private int _lineIdx;

        public string DisplayName => displayNameVi;
        public bool CanInteractE => flavorLinesVi != null && flavorLinesVi.Length > 0;
        public string InteractPromptE => promptEVi;
        public bool CanInspectF => false;
        public string InspectPromptF => string.Empty;

        public void Configure(string nameVi, string actionVi, string[] linesVi)
        {
            displayNameVi = nameVi;
            promptEVi = actionVi;
            flavorLinesVi = linesVi;
        }

        public void OnInteractE(InteractionContext context)
        {
            if (flavorLinesVi == null || flavorLinesVi.Length == 0) return;
            string msg = flavorLinesVi[_lineIdx % flavorLinesVi.Length];
            _lineIdx++;
            context.ShowFeedback(msg);
        }

        public void OnInspectF(InteractionContext context) { }
    }
}
