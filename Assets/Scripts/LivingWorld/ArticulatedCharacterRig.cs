using UnityEngine;

namespace SiTu8X.LivingWorld
{
    public enum DailyActivityPose
    {
        IdleBreathing = 0,
        Walking = 1,
        SittingTea = 2,
        SweepingYard = 3,
        ServingCounter = 4,
        TalkingGesture = 5
    }

    /// <summary>
    /// Procedural zero-GC humanoid pose & gait driver for articulated multi-part characters in Phase 1,
    /// with seamless Animator forwarding once Meshy rigged FBX models are attached in Phase 2.
    /// </summary>
    public sealed class ArticulatedCharacterRig : MonoBehaviour
    {
        private static readonly int AnimSpeedHash = Animator.StringToHash("Speed");
        private static readonly int AnimPoseHash = Animator.StringToHash("Pose");

        [Header("Articulated Pivots (Optional if Animator is used)")]
        [SerializeField] private Transform pelvisRoot;
        [SerializeField] private Transform torsoPivot;
        [SerializeField] private Transform headPivot;
        [SerializeField] private Transform leftArmPivot;
        [SerializeField] private Transform rightArmPivot;
        [SerializeField] private Transform leftLegPivot;
        [SerializeField] private Transform rightLegPivot;
        [SerializeField] private Animator fbxAnimator;

        [Header("State")]
        [SerializeField] private DailyActivityPose currentPose = DailyActivityPose.IdleBreathing;
        [SerializeField] private float moveSpeedNormalized;
        [SerializeField] private float phaseOffset;

        private Vector3 _pelvisBaseLocalPos;
        private bool _capturedBase;

        public DailyActivityPose CurrentPose
        {
            get => currentPose;
            set => currentPose = value;
        }

        public float MoveSpeedNormalized
        {
            get => moveSpeedNormalized;
            set => moveSpeedNormalized = Mathf.Clamp(value, 0f, 2f);
        }

        public void BindPivots(
            Transform pelvis,
            Transform torso,
            Transform head,
            Transform armL,
            Transform armR,
            Transform legL,
            Transform legR,
            float seedOffset)
        {
            pelvisRoot = pelvis;
            torsoPivot = torso;
            headPivot = head;
            leftArmPivot = armL;
            rightArmPivot = armR;
            leftLegPivot = legL;
            rightLegPivot = legR;
            phaseOffset = seedOffset;
            CaptureBaseIfNeeded();
        }

        private void Awake()
        {
            if (Mathf.Approximately(phaseOffset, 0f))
            {
                phaseOffset = (Mathf.Abs(GetHashCode()) % 97) * 0.13f;
            }
            CaptureBaseIfNeeded();
        }

        private void CaptureBaseIfNeeded()
        {
            if (_capturedBase) return;
            if (pelvisRoot != null)
            {
                _pelvisBaseLocalPos = pelvisRoot.localPosition;
                _capturedBase = true;
            }
        }

        private void Update()
        {
            if (Time.timeScale <= 0.0001f) return;

            if (fbxAnimator != null && fbxAnimator.runtimeAnimatorController != null)
            {
                fbxAnimator.SetFloat(AnimSpeedHash, moveSpeedNormalized);
                fbxAnimator.SetInteger(AnimPoseHash, (int)currentPose);
                return;
            }

            CaptureBaseIfNeeded();
            float t = Time.time + phaseOffset;

            switch (currentPose)
            {
                case DailyActivityPose.Walking:
                    ApplyWalkGait(t, Mathf.Max(0.45f, moveSpeedNormalized));
                    break;
                case DailyActivityPose.SittingTea:
                    ApplySittingTea(t);
                    break;
                case DailyActivityPose.SweepingYard:
                    ApplySweeping(t);
                    break;
                case DailyActivityPose.ServingCounter:
                    ApplyServing(t);
                    break;
                case DailyActivityPose.TalkingGesture:
                    ApplyTalking(t);
                    break;
                default:
                    ApplyIdle(t);
                    break;
            }
        }

        private void ApplyWalkGait(float t, float speed)
        {
            float freq = 5.4f * Mathf.Clamp(speed, 0.5f, 1.6f);
            float swing = Mathf.Sin(t * freq) * 28f * Mathf.Clamp01(speed);
            float bob = Mathf.Abs(Mathf.Cos(t * freq)) * 0.035f * Mathf.Clamp01(speed);

            if (pelvisRoot != null)
            {
                pelvisRoot.localPosition = new Vector3(_pelvisBaseLocalPos.x, _pelvisBaseLocalPos.y + bob, _pelvisBaseLocalPos.z);
            }
            if (torsoPivot != null) torsoPivot.localRotation = Quaternion.Euler(3f, Mathf.Sin(t * freq) * 3f, 0f);
            if (headPivot != null) headPivot.localRotation = Quaternion.Euler(0f, Mathf.Sin(t * 0.9f) * 5f, 0f);
            if (leftLegPivot != null) leftLegPivot.localRotation = Quaternion.Euler(swing, 0f, 0f);
            if (rightLegPivot != null) rightLegPivot.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (leftArmPivot != null) leftArmPivot.localRotation = Quaternion.Euler(-swing * 0.75f, 0f, 4f);
            if (rightArmPivot != null) rightArmPivot.localRotation = Quaternion.Euler(swing * 0.75f, 0f, -4f);
        }

        private void ApplyIdle(float t)
        {
            float breath = Mathf.Sin(t * 1.9f) * 0.012f;
            if (pelvisRoot != null)
            {
                pelvisRoot.localPosition = new Vector3(_pelvisBaseLocalPos.x, _pelvisBaseLocalPos.y + breath, _pelvisBaseLocalPos.z);
            }
            if (torsoPivot != null) torsoPivot.localRotation = Quaternion.Euler(Mathf.Sin(t * 1.9f) * 1.5f, 0f, 0f);
            if (headPivot != null) headPivot.localRotation = Quaternion.Euler(Mathf.Sin(t * 0.7f) * 3f, Mathf.Sin(t * 0.55f) * 14f, 0f);
            if (leftLegPivot != null) leftLegPivot.localRotation = Quaternion.identity;
            if (rightLegPivot != null) rightLegPivot.localRotation = Quaternion.identity;
            if (leftArmPivot != null) leftArmPivot.localRotation = Quaternion.Euler(Mathf.Sin(t * 1.4f) * 3f, 0f, 5f);
            if (rightArmPivot != null) rightArmPivot.localRotation = Quaternion.Euler(-Mathf.Sin(t * 1.4f) * 3f, 0f, -5f);
        }

        private void ApplySittingTea(float t)
        {
            if (pelvisRoot != null)
            {
                pelvisRoot.localPosition = new Vector3(_pelvisBaseLocalPos.x, _pelvisBaseLocalPos.y - 0.34f, _pelvisBaseLocalPos.z);
            }
            if (torsoPivot != null) torsoPivot.localRotation = Quaternion.Euler(6f, Mathf.Sin(t * 0.8f) * 4f, 0f);
            if (headPivot != null) headPivot.localRotation = Quaternion.Euler(4f + Mathf.Sin(t * 1.1f) * 4f, Mathf.Sin(t * 0.6f) * 16f, 0f);
            if (leftLegPivot != null) leftLegPivot.localRotation = Quaternion.Euler(-78f, -6f, 0f);
            if (rightLegPivot != null) rightLegPivot.localRotation = Quaternion.Euler(-78f, 6f, 0f);

            // Occasional tea-sip right arm gesture
            float sipWave = Mathf.Max(0f, Mathf.Sin(t * 0.65f));
            float rightPitch = Mathf.Lerp(-28f, -72f, sipWave * sipWave);
            if (leftArmPivot != null) leftArmPivot.localRotation = Quaternion.Euler(-26f, 10f, 6f);
            if (rightArmPivot != null) rightArmPivot.localRotation = Quaternion.Euler(rightPitch, -12f, -6f);
        }

        private void ApplySweeping(float t)
        {
            float sweep = Mathf.Sin(t * 3.1f);
            if (pelvisRoot != null) pelvisRoot.localPosition = _pelvisBaseLocalPos;
            if (torsoPivot != null) torsoPivot.localRotation = Quaternion.Euler(12f, sweep * 14f, 0f);
            if (headPivot != null) headPivot.localRotation = Quaternion.Euler(14f, sweep * 8f, 0f);
            if (leftLegPivot != null) leftLegPivot.localRotation = Quaternion.Euler(4f, 0f, 0f);
            if (rightLegPivot != null) rightLegPivot.localRotation = Quaternion.Euler(-4f, 0f, 0f);
            if (leftArmPivot != null) leftArmPivot.localRotation = Quaternion.Euler(-42f + sweep * 12f, 18f, 8f);
            if (rightArmPivot != null) rightArmPivot.localRotation = Quaternion.Euler(-48f - sweep * 16f, -18f, -8f);
        }

        private void ApplyServing(float t)
        {
            float reach = Mathf.Sin(t * 2.2f);
            if (pelvisRoot != null) pelvisRoot.localPosition = _pelvisBaseLocalPos;
            if (torsoPivot != null) torsoPivot.localRotation = Quaternion.Euler(5f, reach * 8f, 0f);
            if (headPivot != null) headPivot.localRotation = Quaternion.Euler(6f, Mathf.Sin(t * 0.9f) * 12f, 0f);
            if (leftLegPivot != null) leftLegPivot.localRotation = Quaternion.identity;
            if (rightLegPivot != null) rightLegPivot.localRotation = Quaternion.identity;
            if (leftArmPivot != null) leftArmPivot.localRotation = Quaternion.Euler(-24f, 8f, 5f);
            if (rightArmPivot != null) rightArmPivot.localRotation = Quaternion.Euler(-42f + reach * 22f, -10f, -6f);
        }

        private void ApplyTalking(float t)
        {
            if (pelvisRoot != null) pelvisRoot.localPosition = _pelvisBaseLocalPos;
            if (torsoPivot != null) torsoPivot.localRotation = Quaternion.Euler(2f, Mathf.Sin(t * 1.5f) * 5f, 0f);
            if (headPivot != null) headPivot.localRotation = Quaternion.Euler(Mathf.Sin(t * 2.8f) * 5f, Mathf.Sin(t * 1.2f) * 8f, 0f);
            if (leftLegPivot != null) leftLegPivot.localRotation = Quaternion.identity;
            if (rightLegPivot != null) rightLegPivot.localRotation = Quaternion.identity;
            if (leftArmPivot != null) leftArmPivot.localRotation = Quaternion.Euler(-22f + Mathf.Sin(t * 3.2f) * 14f, 10f, 8f);
            if (rightArmPivot != null) rightArmPivot.localRotation = Quaternion.Euler(-28f + Mathf.Cos(t * 2.7f) * 18f, -10f, -8f);
        }
    }
}
