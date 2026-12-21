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
}
