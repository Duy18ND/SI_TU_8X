using SiTu8X.Audio;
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
        [Tooltip("Disable when MainAndPauseMenuController owns the Escape key for Pause.")]
        [SerializeField] private bool toggleCursorOnEscape = false;

        private CharacterController _controller;
        private InputAction _moveAction;
        private InputAction _lookAction;
        private InputAction _sprintAction;
        private InputAction _unlockCursorAction;

        private const float StumbleDuration = 1f;
        private const float StumbleDrop = 0.6f;
        private const float StumbleRoll = 16f;

        private float _pitch;
        private float _stumbleRemaining;
        private Vector3 _cameraRestPosition;
        private float _verticalVelocity;
        private bool _isCursorLocked;

        public bool IsMovementLocked { get; set; }

        /// <summary>False while too hungry to run (SurvivalRules).</summary>
        public bool CanSprint { get; set; } = true;

        /// <summary>Scales walking speed (0.7 while hungry).</summary>
        public float SpeedMultiplier { get; set; } = 1f;

        public bool IsStumbling => _stumbleRemaining > 0f;

        /// <summary>Horizontal velocity the player asked for this frame; zero when not in control.</summary>
        public Vector3 PlanarVelocity { get; private set; }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();

            if (cameraPivot == null && Camera.main != null)
            {
                cameraPivot = Camera.main.transform;
            }
            if (cameraPivot != null) _cameraRestPosition = cameraPivot.localPosition;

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
            UpdateStumble();

            if (IsMovementLocked)
            {
                PlanarVelocity = Vector3.zero;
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

        /// <summary>Knocks Tùng onto his backside for a second: no movement, camera dips and tilts, no injury.</summary>
        public void Stumble()
        {
            _stumbleRemaining = StumbleDuration;
            GameAudio.Play(Sfx.Thud);
        }

        public void CancelStumble()
        {
            _stumbleRemaining = 0f;
            ApplyCameraPose();
        }

        /// <summary>Moves the player and turns them to face a point.</summary>
        public void Teleport(Vector3 position, Vector3 lookAt)
        {
            CancelStumble();
            _controller.enabled = false;
            transform.position = position;
            Vector3 direction = lookAt - position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
            _pitch = 0f;
            _verticalVelocity = 0f;
            ApplyCameraPose();
            _controller.enabled = true;
        }

        private void UpdateStumble()
        {
            if (_stumbleRemaining <= 0f) return;
            _stumbleRemaining = Mathf.Max(0f, _stumbleRemaining - Time.deltaTime);
            ApplyCameraPose();
        }

        private void ApplyCameraPose()
        {
            if (cameraPivot == null) return;
            // Fast fall, slow rise; zero at both ends
            float progress = 1f - _stumbleRemaining / StumbleDuration;
            float amount = _stumbleRemaining <= 0f ? 0f : Mathf.Sin(Mathf.Sqrt(progress) * Mathf.PI);
            cameraPivot.localPosition = _cameraRestPosition + Vector3.down * (StumbleDrop * amount);
            cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, StumbleRoll * amount);
        }

        public void SetCursorLocked(bool locked)
        {
            _isCursorLocked = locked;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        private void OnEscapePressed(InputAction.CallbackContext _)
        {
            if (!toggleCursorOnEscape) return;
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
                ApplyCameraPose();
            }
        }

        private void HandleMove()
        {
            Vector2 moveInput = IsStumbling ? Vector2.zero : _moveAction.ReadValue<Vector2>();
            float speed = (CanSprint && _sprintAction.IsPressed() ? sprintSpeed : walkSpeed) * SpeedMultiplier;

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
            PlanarVelocity = motion;
            motion.y = _verticalVelocity;
            _controller.Move(motion * Time.deltaTime);
        }
    }
}
