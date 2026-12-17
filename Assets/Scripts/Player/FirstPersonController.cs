using UnityEngine;
using UnityEngine.InputSystem;

namespace SiTu8X.Player
{
    /// <summary>
    /// M1 (T05): First-person movement & mouse look using Unity New Input System and CharacterController.
    /// Zero per-frame GC allocations; exposes IsMovementLocked for Dialogue/Notebook/Pause overlays.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class FirstPersonController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform cameraPivot;

        [Header("Movement")]
        [SerializeField] private float walkSpeed = 4.2f;
        [SerializeField] private float sprintSpeed = 6.0f;
        [SerializeField] private float gravity = -18f;

        [Header("Mouse Look")]
        [SerializeField] private float mouseSensitivity = 0.14f;
        [SerializeField] private float minPitch = -80f;
        [SerializeField] private float maxPitch = 80f;
        [SerializeField] private bool lockCursorOnStart = true;

        private CharacterController _controller;
        private InputAction _moveAction;
        private InputAction _lookAction;
        private InputAction _sprintAction;
        private InputAction _unlockCursorAction;

        private float _pitch;
        private float _verticalVelocity;
        private bool _isCursorLocked;

        public bool IsMovementLocked { get; set; }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();

            if (cameraPivot == null && Camera.main != null)
            {
                cameraPivot = Camera.main.transform;
            }

            _moveAction = new InputAction("Move", InputActionType.Value);
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");

            _lookAction = new InputAction("Look", InputActionType.Value, "<Mouse>/delta");
            _sprintAction = new InputAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
            _unlockCursorAction = new InputAction("UnlockCursor", InputActionType.Button, "<Keyboard>/escape");
        }

        private void OnEnable()
        {
            _moveAction.Enable();
            _lookAction.Enable();
            _sprintAction.Enable();
            _unlockCursorAction.Enable();
            _unlockCursorAction.performed += OnEscapePressed;

            if (lockCursorOnStart)
            {
                SetCursorLocked(true);
            }
        }

        private void OnDisable()
        {
            _unlockCursorAction.performed -= OnEscapePressed;
            _moveAction.Disable();
            _lookAction.Disable();
            _sprintAction.Disable();
            _unlockCursorAction.Disable();
        }

        private void OnDestroy()
        {
            _moveAction?.Dispose();
            _lookAction?.Dispose();
            _sprintAction?.Dispose();
            _unlockCursorAction?.Dispose();
        }

        private void Update()
        {
            if (IsMovementLocked)
            {
                return;
            }

            if (!_isCursorLocked && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                SetCursorLocked(true);
            }

            if (_isCursorLocked)
            {
                HandleLook();
            }

            HandleMove();
        }

        public void SetCursorLocked(bool locked)
        {
            _isCursorLocked = locked;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        private void OnEscapePressed(InputAction.CallbackContext _)
        {
            if (!IsMovementLocked)
            {
                SetCursorLocked(!_isCursorLocked);
            }
        }

        private void HandleLook()
        {
            Vector2 lookDelta = _lookAction.ReadValue<Vector2>();
            if (lookDelta.sqrMagnitude < 0.0001f)
            {
                return;
            }

            float yawDelta = lookDelta.x * mouseSensitivity;
            float pitchDelta = lookDelta.y * mouseSensitivity;

            transform.Rotate(0f, yawDelta, 0f, Space.Self);

            if (cameraPivot != null)
            {
                _pitch = Mathf.Clamp(_pitch - pitchDelta, minPitch, maxPitch);
                cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            }
        }

        private void HandleMove()
        {
            Vector2 moveInput = _moveAction.ReadValue<Vector2>();
            float speed = _sprintAction.IsPressed() ? sprintSpeed : walkSpeed;

            Vector3 planarMove = (transform.right * moveInput.x + transform.forward * moveInput.y);
            if (planarMove.sqrMagnitude > 1f)
            {
                planarMove.Normalize();
            }

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
            else
            {
                _verticalVelocity += gravity * Time.deltaTime;
            }

            Vector3 motion = planarMove * speed;
            motion.y = _verticalVelocity;
            _controller.Move(motion * Time.deltaTime);
        }
    }
}
