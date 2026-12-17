using SiTu8X.Core;
using SiTu8X.Narrative;
using SiTu8X.UI;
using UnityEngine;

namespace SiTu8X.Interaction
{
    /// <summary>
    /// T19: Tùng's backpack & Father's handwritten address note right at Ngõ 199 spawn.
    /// Pressing E (Nhặt balo) or F (Soi tờ giấy địa chỉ) opens InspectCanvas for 'item_address_note',
    /// hides the dropped backpack prop, and chains into TRG_INTRO (D01_INTRO) upon closing if not yet triggered.
    /// </summary>
    public sealed class BackpackInspectInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private InspectCanvasController inspectController;
        [SerializeField] private string documentId = "item_address_note";
        [SerializeField] private string introTriggerId = "TRG_INTRO";
        [SerializeField] private string displayName = "Balo & Tờ giấy địa chỉ";
        [SerializeField] private string interactPromptE = "Nhặt balo & đọc giấy";
        [SerializeField] private string inspectPromptF = "Soi tờ giấy địa chỉ";

        private bool _pickedUp;

        private void Awake()
        {
            if (gameStateHost != null)
            {
                gameStateHost.OnWorldReset += HandleWorldReset;
            }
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
            _pickedUp = false;
            gameObject.SetActive(true);
        }

        public string DisplayName => displayName;
        public bool CanInteractE => !_pickedUp && inspectController != null;
        public string InteractPromptE => interactPromptE;
        public bool CanInspectF => !_pickedUp && inspectController != null;
        public string InspectPromptF => inspectPromptF;

        public void OnInteractE(InteractionContext context)
        {
            OpenAndPickUp();
        }

        public void OnInspectF(InteractionContext context)
        {
            OpenAndPickUp();
        }

        private void OpenAndPickUp()
        {
            if (_pickedUp || inspectController == null) return;

            if (inspectController.ShowDocument(documentId, returnToNotebook: false, onClosed: HandleInspectClosed))
            {
                _pickedUp = true;
                gameObject.SetActive(false);
            }
        }

        private void HandleInspectClosed()
        {
            if (gameStateHost == null || string.IsNullOrEmpty(introTriggerId)) return;
            gameStateHost.Triggers.TryExecute(introTriggerId, TriggerInput.EnterZone, gameStateHost.Runner, out _);
        }
    }
}
