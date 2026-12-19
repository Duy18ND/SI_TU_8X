using System;
using SiTu8X.Core;
using SiTu8X.Interaction;
using SiTu8X.Narrative;
using UnityEngine;

namespace SiTu8X.LivingWorld
{
    /// <summary>
    /// Interactive roaming Vietnamese street dog ("Chó cỏ Hà Nội 2004") with articulated 4-leg trot & tail wag.
    /// Players can press [E] to pet/call the dog, and it reacts dynamically when the Dog-Snatcher motorbike event triggers!
    /// </summary>
    public sealed class StreetDogAgent : MonoBehaviour, IInteractable
    {
        [SerializeField] private string dogNameVi = "Chó cỏ vàng";
        [SerializeField] private Vector3[] patrolPoints;
        [SerializeField] private float trotSpeed = 1.65f;
        [SerializeField] private Transform tailPivot;
        [SerializeField] private Transform headPivot;
        [SerializeField] private Transform frontLeftLeg;
        [SerializeField] private Transform frontRightLeg;
        [SerializeField] private Transform backLeftLeg;
        [SerializeField] private Transform backRightLeg;
        [SerializeField] private Transform playerTransform;

        private int _wpIndex;
        private float _restTimer;
        private float _excitedTimer;
        private bool _fleeingSnatcher;
        private Vector3 _safeSidewalkSpot;
        private int _petIndex;

        private static readonly string[] PetReactionsVi =
        {
            "Con chó cỏ vẫy đuôi tít mù, dụi đầu vào ống quần Tùng.",
            "\"Gâu!\" — Nó hít hít mùi bánh mì và muối vừng trong balo.",
            "Chú cún nằm phịch xuống vỉa hè hóng gió chiều Ngõ 199."
        };

        public string DisplayName => dogNameVi;
        public bool CanInteractE => !_fleeingSnatcher;
        public string InteractPromptE => "Gọi cún";
        public bool CanInspectF => false;
        public string InspectPromptF => string.Empty;

        public void ConfigureDog(
            string nameVi,
            Vector3[] points,
            Vector3 safeSpot,
            Transform player,
            Transform tail,
            Transform head,
            Transform fl,
            Transform fr,
            Transform bl,
            Transform br)
        {
            dogNameVi = nameVi;
            patrolPoints = points;
            _safeSidewalkSpot = safeSpot;
            playerTransform = player;
            tailPivot = tail;
            headPivot = head;
            frontLeftLeg = fl;
            frontRightLeg = fr;
            backLeftLeg = bl;
            backRightLeg = br;
        }

        public void TriggerSnatcherPanic(float duration = 7f)
        {
            _fleeingSnatcher = true;
            _excitedTimer = duration;
            _restTimer = 0f;
        }

        public void ResetDog()
        {
            _fleeingSnatcher = false;
            _excitedTimer = 0f;
            _wpIndex = 0;
            if (patrolPoints != null && patrolPoints.Length > 0)
            {
                transform.position = patrolPoints[0];
            }
        }

        public void OnInteractE(InteractionContext context)
        {
            _excitedTimer = 2.8f;
            _restTimer = 2.8f;
            string line = PetReactionsVi[_petIndex % PetReactionsVi.Length];
            _petIndex++;
            context.ShowFeedback(line);
        }

        public void OnInspectF(InteractionContext context) { }

        private void Awake()
        {
            if (playerTransform == null)
            {
                var p = GameObject.Find("Player");
                if (p != null) playerTransform = p.transform;
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0.0001f) return;

            float t = Time.time + (Mathf.Abs(GetHashCode()) % 31) * 0.2f;

            if (_excitedTimer > 0f)
            {
                _excitedTimer -= dt;
                if (_excitedTimer <= 0f) _fleeingSnatcher = false;
            }

            // Wag tail faster when excited or greeted
            if (tailPivot != null)
            {
                float wagFreq = _excitedTimer > 0f ? 18f : 7f;
                float wagAmp = _excitedTimer > 0f ? 32f : 16f;
                tailPivot.localRotation = Quaternion.Euler(25f, Mathf.Sin(t * wagFreq) * wagAmp, 0f);
            }

            if (_fleeingSnatcher)
            {
                MoveToward(_safeSidewalkSpot, trotSpeed * 2.4f, dt, t);
                return;
            }

            if (_restTimer > 0f)
            {
                _restTimer -= dt;
                if (playerTransform != null && _excitedTimer > 0f)
                {
                    Vector3 toP = playerTransform.position - transform.position;
                    toP.y = 0f;
                    if (toP.sqrMagnitude > 0.04f)
                    {
                        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(toP.normalized, Vector3.up), 260f * dt);
                    }
                }
                AnimateLegs(0f, t);
                if (headPivot != null) headPivot.localRotation = Quaternion.Euler(Mathf.Sin(t * 2.4f) * 8f, Mathf.Sin(t * 1.5f) * 14f, 0f);
                return;
            }

            if (patrolPoints == null || patrolPoints.Length == 0)
            {
                AnimateLegs(0f, t);
                return;
            }

            Vector3 dest = patrolPoints[_wpIndex];
            if (MoveToward(dest, trotSpeed, dt, t))
            {
                _wpIndex = (_wpIndex + 1) % patrolPoints.Length;
                _restTimer = 3.2f;
            }
        }

        private bool MoveToward(Vector3 target, float speed, float dt, float animTime)
        {
            Vector3 pos = transform.position;
            Vector3 delta = new Vector3(target.x - pos.x, 0f, target.z - pos.z);
            float dist = delta.magnitude;
            if (dist <= 0.15f)
            {
                AnimateLegs(0f, animTime);
                return true;
            }

            Vector3 dir = delta / dist;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(dir, Vector3.up), 300f * dt);
            transform.position = pos + dir * Mathf.Min(dist, speed * dt);
            AnimateLegs(speed / Mathf.Max(0.5f, trotSpeed), animTime);
            return false;
        }

        private void AnimateLegs(float speedFactor, float t)
        {
            if (speedFactor <= 0.05f)
            {
                if (frontLeftLeg != null) frontLeftLeg.localRotation = Quaternion.identity;
                if (frontRightLeg != null) frontRightLeg.localRotation = Quaternion.identity;
                if (backLeftLeg != null) backLeftLeg.localRotation = Quaternion.identity;
                if (backRightLeg != null) backRightLeg.localRotation = Quaternion.identity;
                return;
            }

            float swing = Mathf.Sin(t * 11f) * 28f * Mathf.Clamp(speedFactor, 0.5f, 1.8f);
            if (frontLeftLeg != null) frontLeftLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
            if (backRightLeg != null) backRightLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
            if (frontRightLeg != null) frontRightLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (backLeftLeg != null) backLeftLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
        }
    }

    /// <summary>
    /// Dynamic 2004 Vietnam street commotion event: "Trộm chó phóng xe máy qua ngõ!"
    /// Fires once naturally during daytime alley exploration (never during active dialogue or emotional Night sequence):
    /// 1) 1.8s warning shout & dog panic fleeing to sidewalk so the player can step onto the curb.
    /// 2) 2-rider dog-snatcher motorbike speeds through the alley roadway and escapes down the side alley.
    /// 3) Dodging onto the sidewalk rewards a sharp-reflex toast; getting brushed in the middle of the lane stumbles slightly (-2 Spirit).
    /// </summary>
    public sealed class StreetDogAndSnatcherDirector : MonoBehaviour
    {
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private SiTu8X.UI.InGameHudController hudController;
        [SerializeField] private GameObject snatcherBikeRoot;
        [SerializeField] private Transform[] snatcherWheels;
        [SerializeField] private Vector3[] snatcherEscapeRoute;
        [SerializeField] private StreetDogAgent[] streetDogs;
        [SerializeField] private float snatcherSpeed = 9.2f;
        [SerializeField] private float triggerMinZ = 31f;
        [SerializeField] private float triggerMaxZ = 60f;

        private enum EventPhase { Armed, WarningLeadIn, BikeCharging, Completed }

        private EventPhase _phase = EventPhase.Armed;
        private float _phaseTimer;
        private int _routeIdx;
        private bool _checkedBrushPlayer;

        public bool HasTriggered => _phase == EventPhase.Completed || _phase == EventPhase.BikeCharging || _phase == EventPhase.WarningLeadIn;

        public void Configure(
            GameStateHost host,
            Transform player,
            SiTu8X.UI.InGameHudController hud,
            GameObject bikeRoot,
            Transform[] wheels,
            Vector3[] route,
            StreetDogAgent[] dogs)
        {
            gameStateHost = host;
            playerTransform = player;
            hudController = hud;
            snatcherBikeRoot = bikeRoot;
            snatcherWheels = wheels;
            snatcherEscapeRoute = route;
            streetDogs = dogs;
            if (snatcherBikeRoot != null) snatcherBikeRoot.SetActive(false);
        }

        private void Awake()
        {
            if (playerTransform == null)
            {
                var p = GameObject.Find("Player");
                if (p != null) playerTransform = p.transform;
            }
            if (hudController == null)
            {
                hudController = FindAnyObjectByType<SiTu8X.UI.InGameHudController>();
            }
            if (snatcherBikeRoot != null)
            {
                snatcherBikeRoot.SetActive(false);
            }
            if (gameStateHost != null)
            {
                gameStateHost.OnWorldReset += ResetDirector;
            }
        }

        private void OnDestroy()
        {
            if (gameStateHost != null)
            {
                gameStateHost.OnWorldReset -= ResetDirector;
            }
        }

        public void ResetDirector()
        {
            _phase = EventPhase.Armed;
            _phaseTimer = 0f;
            _routeIdx = 0;
            _checkedBrushPlayer = false;
            if (snatcherBikeRoot != null) snatcherBikeRoot.SetActive(false);
            if (streetDogs != null)
            {
                for (int i = 0; i < streetDogs.Length; i++)
                {
                    if (streetDogs[i] != null) streetDogs[i].ResetDog();
                }
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0.0001f || gameStateHost == null || playerTransform == null) return;

            if (_phase == EventPhase.Completed) return;

            GameState state = gameStateHost.State;

            // Never fire during Night emotional sequence or while a dialogue/menu overlay is open
            if (state.GetQuestStatus("Q02_C_CLEAN_404") == QuestStatus.Done || state.GetFlag("found_mom_money"))
            {
                if (_phase != EventPhase.Armed && snatcherBikeRoot != null) snatcherBikeRoot.SetActive(false);
                _phase = EventPhase.Completed;
                return;
            }

            if (_phase == EventPhase.Armed)
            {
                if (gameStateHost.Runner.IsRunning || SiTu8X.UI.MainAndPauseMenuController.IsAnyMenuOpen) return;
                if (!state.GetFlag("heard_tien404")) return; // Wait until player has started exploring Ngõ 199 after Bà Ba

                float pz = playerTransform.position.z;
                if (pz >= triggerMinZ && pz <= triggerMaxZ)
                {
                    StartSnatcherWarning();
                }
                return;
            }

            if (_phase == EventPhase.WarningLeadIn)
            {
                _phaseTimer -= dt;
                if (_phaseTimer <= 0f)
                {
                    LaunchSnatcherBike();
                }
                return;
            }

            if (_phase == EventPhase.BikeCharging)
            {
                UpdateSnatcherCharge(dt, state);
            }
        }

        private void StartSnatcherWarning()
        {
            _phase = EventPhase.WarningLeadIn;
            _phaseTimer = 1.75f;

            if (streetDogs != null)
            {
                for (int i = 0; i < streetDogs.Length; i++)
                {
                    if (streetDogs[i] != null) streetDogs[i].TriggerSnatcherPanic(8f);
                }
            }

            ShowToast("Tiếng hô đầu ngõ: \"TRỘM CHÓ! Hai thằng trộm chó phóng xe sắt vụn kìa! Né lên vỉa hè!\"");
        }

        private void LaunchSnatcherBike()
        {
            if (snatcherBikeRoot == null || snatcherEscapeRoute == null || snatcherEscapeRoute.Length < 2)
            {
                _phase = EventPhase.Completed;
                return;
            }

            _phase = EventPhase.BikeCharging;
            _routeIdx = 1;
            _checkedBrushPlayer = false;
            snatcherBikeRoot.transform.position = snatcherEscapeRoute[0];
            Vector3 initDir = snatcherEscapeRoute[1] - snatcherEscapeRoute[0];
            initDir.y = 0f;
            if (initDir.sqrMagnitude > 0.01f)
            {
                snatcherBikeRoot.transform.rotation = Quaternion.LookRotation(initDir.normalized, Vector3.up);
            }
            snatcherBikeRoot.SetActive(true);
        }

        private void UpdateSnatcherCharge(float dt, GameState state)
        {
            if (snatcherBikeRoot == null)
            {
                _phase = EventPhase.Completed;
                return;
            }

            Vector3 target = snatcherEscapeRoute[_routeIdx];
            Vector3 pos = snatcherBikeRoot.transform.position;
            Vector3 delta = new Vector3(target.x - pos.x, 0f, target.z - pos.z);
            float dist = delta.magnitude;

            if (dist <= 0.4f)
            {
                _routeIdx++;
                if (_routeIdx >= snatcherEscapeRoute.Length)
                {
                    snatcherBikeRoot.SetActive(false);
                    _phase = EventPhase.Completed;
                    if (!_checkedBrushPlayer)
                    {
                        ShowToast("Hai tên trộm chó rồ ga rẽ vào ngách mất hút — cún vàng trong ngõ thoát nạn!");
                    }
                    return;
                }
                return;
            }

            Vector3 dir = delta / dist;
            snatcherBikeRoot.transform.rotation = Quaternion.RotateTowards(
                snatcherBikeRoot.transform.rotation,
                Quaternion.LookRotation(dir, Vector3.up),
                320f * dt);
            snatcherBikeRoot.transform.position = pos + dir * Mathf.Min(dist, snatcherSpeed * dt);

            if (snatcherWheels != null)
            {
                float spin = snatcherSpeed * dt * 260f;
                for (int i = 0; i < snatcherWheels.Length; i++)
                {
                    if (snatcherWheels[i] != null) snatcherWheels[i].Rotate(spin, 0f, 0f, Space.Self);
                }
            }

            if (!_checkedBrushPlayer && playerTransform != null)
            {
                Vector3 toP = playerTransform.position - snatcherBikeRoot.transform.position;
                toP.y = 0f;
                if (toP.sqrMagnitude < 1.55f * 1.55f)
                {
                    _checkedBrushPlayer = true;
                    int curSpirit = state.GetInt(GameState.Spirit);
                    state.SetInt(GameState.Spirit, Mathf.Max(15, curSpirit - 2));
                    ShowToast("Suýt bị xe máy trộm chó quẹt trúng giữa đường! (-2 Tinh thần — đi sát vỉa hè cho an toàn)");
                }
            }
        }

        private void ShowToast(string message)
        {
            if (hudController != null)
            {
                hudController.ShowFeedbackToast(message);
            }
        }
    }
}
