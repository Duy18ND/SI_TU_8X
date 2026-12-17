using System;
using SiTu8X.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SiTu8X.Interaction
{
    /// <summary>
    /// M1 (T06): Raycasts from the player's camera to detect IInteractable targets and dispatches E / F input.
    /// </summary>
    public sealed class InteractionRaycaster : MonoBehaviour
    {
        public event Action<IInteractable> OnTargetChanged;
        public event Action<string> OnFeedbackMessage;

        [Header("References")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private GameStateHost gameStateHost;

        [Header("Raycast")]
        [SerializeField] private float maxDistance = 3.2f;
        [SerializeField] private LayerMask interactionLayers = ~0;

        private InputAction _interactEAction;
        private InputAction _inspectFAction;
        private IInteractable _currentTarget;

        public bool IsInteractionLocked { get; set; }
        public IInteractable CurrentTarget => _currentTarget;

        private void Awake()
        {
            if (playerCamera == null)
            {
                playerCamera = Camera.main;
            }

            _interactEAction = new InputAction("InteractE", InputActionType.Button, "<Keyboard>/e");
            _inspectFAction = new InputAction("InspectF", InputActionType.Button, "<Keyboard>/f");
        }

        private void OnEnable()
        {
            _interactEAction.Enable();
            _inspectFAction.Enable();
            _interactEAction.performed += HandleInteractE;
            _inspectFAction.performed += HandleInspectF;
        }

        private void OnDisable()
        {
            _interactEAction.performed -= HandleInteractE;
            _inspectFAction.performed -= HandleInspectF;
            _interactEAction.Disable();
            _inspectFAction.Disable();
        }

        private void OnDestroy()
        {
            _interactEAction?.Dispose();
            _inspectFAction?.Dispose();
        }

        private void Update()
        {
            if (IsInteractionLocked || playerCamera == null)
            {
                SetCurrentTarget(null);
                return;
            }

            Transform camTransform = playerCamera.transform;
            IInteractable hitTarget = null;

            if (Physics.Raycast(camTransform.position, camTransform.forward, out RaycastHit hit, maxDistance, interactionLayers, QueryTriggerInteraction.Collide))
            {
                hitTarget = hit.collider.GetComponentInParent<IInteractable>();
                if (hitTarget != null && !hitTarget.CanInteractE && !hitTarget.CanInspectF)
                {
                    hitTarget = null;
                }
            }

            SetCurrentTarget(hitTarget);
        }

        public void TriggerInteractE()
        {
            if (IsInteractionLocked || _currentTarget == null || !_currentTarget.CanInteractE)
            {
                return;
            }

            _currentTarget.OnInteractE(BuildContext());
        }

        public void TriggerInspectF()
        {
            if (IsInteractionLocked || _currentTarget == null || !_currentTarget.CanInspectF)
            {
                return;
            }

            _currentTarget.OnInspectF(BuildContext());
        }

        private void HandleInteractE(InputAction.CallbackContext _) => TriggerInteractE();
        private void HandleInspectF(InputAction.CallbackContext _) => TriggerInspectF();

        private InteractionContext BuildContext()
        {
            GameHudState hudState = gameStateHost != null ? gameStateHost.HudState : null;
            return new InteractionContext(gameObject, hudState, RaiseFeedback);
        }

        private void RaiseFeedback(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                Debug.Log($"[M1 Interact] {message}");
                OnFeedbackMessage?.Invoke(message);
            }
        }

        private void SetCurrentTarget(IInteractable next)
        {
            if (ReferenceEquals(_currentTarget, next))
            {
                return;
            }

            _currentTarget = next;
            OnTargetChanged?.Invoke(_currentTarget);
        }
    }
}
