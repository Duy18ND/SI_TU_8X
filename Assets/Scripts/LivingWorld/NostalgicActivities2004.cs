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

    /// <summary>
    /// Zero-GC parabolic shuttlecock / plastic-ball volley animator between two players
    /// (used for Kids kicking "Cầu chinh / Bóng nhựa" in Ngách 199/12 and Students playing "Cầu lông" in Courtyard).
    /// </summary>
    public sealed class ParabolicVolleyLoop : MonoBehaviour
    {
        [SerializeField] private Transform projectile;
        [SerializeField] private Transform playerALimb;
        [SerializeField] private Transform playerBLimb;
        [SerializeField] private Vector3 pointA;
        [SerializeField] private Vector3 pointB;
        [SerializeField] private float arcHeight = 1.65f;
        [SerializeField] private float flightDuration = 1.15f;
        [SerializeField] private bool isFootKick;

        private float _timer;
        private bool _forward = true;

        public void Configure(
            Transform proj,
            Transform limbA,
            Transform limbB,
            Vector3 a,
            Vector3 b,
            float height,
            float duration,
            bool footKick)
        {
            projectile = proj;
            playerALimb = limbA;
            playerBLimb = limbB;
            pointA = a;
            pointB = b;
            arcHeight = height;
            flightDuration = Mathf.Max(0.35f, duration);
            isFootKick = footKick;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0.0001f || projectile == null) return;

            _timer += dt;
            if (_timer >= flightDuration)
            {
                _timer -= flightDuration;
                _forward = !_forward;
            }

            float u = Mathf.Clamp01(_timer / flightDuration);
            Vector3 from = _forward ? pointA : pointB;
            Vector3 to = _forward ? pointB : pointA;

            Vector3 pos = Vector3.Lerp(from, to, u);
            pos.y += 4f * arcHeight * u * (1f - u);
            projectile.position = pos;
            projectile.Rotate(240f * dt, 140f * dt, 0f, Space.Self);

            // Swing striking arm (badminton racket) or kicking leg right near launch/impact!
            float strikeA = _forward ? Mathf.Max(0f, 1f - u * 4.5f) : Mathf.Max(0f, (u - 0.78f) * 4.5f);
            float strikeB = !_forward ? Mathf.Max(0f, 1f - u * 4.5f) : Mathf.Max(0f, (u - 0.78f) * 4.5f);
            float angleMax = isFootKick ? -52f : -95f;

            if (playerALimb != null)
            {
                playerALimb.localRotation = Quaternion.Euler(strikeA * angleMax, 0f, 0f);
            }
            if (playerBLimb != null)
            {
                playerBLimb.localRotation = Quaternion.Euler(strikeB * angleMax, 0f, 0f);
            }
        }
    }

    /// <summary>
    /// Zero-GC joyful hopscotch ("Nhảy lò cò") loop for a blocky child jumping across chalk squares on the courtyard concrete.
    /// </summary>
    public sealed class KidHopscotchLoop : MonoBehaviour
    {
        [SerializeField] private Vector3[] squareCenters;
        [SerializeField] private Transform leftArm;
        [SerializeField] private Transform rightArm;
        [SerializeField] private Transform raisedLeg;
        [SerializeField] private float hopDuration = 0.58f;
        [SerializeField] private float hopHeight = 0.28f;

        private int _index;
        private int _dir = 1;
        private float _timer;

        public void Configure(Vector3[] squares, Transform armL, Transform armR, Transform legUp)
        {
            squareCenters = squares;
            leftArm = armL;
            rightArm = armR;
            raisedLeg = legUp;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0.0001f || squareCenters == null || squareCenters.Length < 2) return;

            _timer += dt;
            if (_timer >= hopDuration)
            {
                _timer -= hopDuration;
                int next = _index + _dir;
                if (next >= squareCenters.Length)
                {
                    _dir = -1;
                    next = squareCenters.Length - 2;
                }
                else if (next < 0)
                {
                    _dir = 1;
                    next = 1;
                }
                _index = Mathf.Clamp(next, 0, squareCenters.Length - 1);
            }

            int targetIdx = Mathf.Clamp(_index + _dir, 0, squareCenters.Length - 1);
            float u = Mathf.Clamp01(_timer / hopDuration);

            Vector3 from = squareCenters[_index];
            Vector3 to = squareCenters[targetIdx];
            Vector3 pos = Vector3.Lerp(from, to, u);
            float jumpArc = 4f * hopHeight * u * (1f - u);
            pos.y += jumpArc;
            transform.position = pos;

            Vector3 look = to - from;
            look.y = 0f;
            if (look.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(look.normalized, Vector3.up), 12f * dt);
            }

            // One leg bent up ("lò cò 1 chân") + arms balancing outward
            if (raisedLeg != null) raisedLeg.localRotation = Quaternion.Euler(65f, 0f, 0f);
            float armFlap = 26f + jumpArc * 95f;
            if (leftArm != null) leftArm.localRotation = Quaternion.Euler(0f, 0f, armFlap);
            if (rightArm != null) rightArm.localRotation = Quaternion.Euler(0f, 0f, -armFlap);
        }
    }

    /// <summary>
    /// Zero-GC acoustic guitar strumming & rhythmic clapping loop for 2004 university students sitting on collective stairs.
    /// </summary>
    public sealed class StudentGuitarAndClapLoop : MonoBehaviour
    {
        [SerializeField] private Transform guitaristStrumArm;
        [SerializeField] private Transform guitaristHead;
        [SerializeField] private Transform[] clapperLeftArms;
        [SerializeField] private Transform[] clapperRightArms;
        [SerializeField] private Transform[] crtScreenGlows;

        private void Update()
        {
            if (Time.timeScale <= 0.0001f) return;
            float t = Time.time;

            // Acoustic guitar strumming rhythm (~108 BPM)
            if (guitaristStrumArm != null)
            {
                float strum = Mathf.Sin(t * 9.2f) * 18f;
                guitaristStrumArm.localRotation = Quaternion.Euler(-46f + strum, -24f, -12f);
            }
            if (guitaristHead != null)
            {
                guitaristHead.localRotation = Quaternion.Euler(6f + Mathf.Sin(t * 4.6f) * 7f, Mathf.Sin(t * 1.4f) * 8f, 0f);
            }

            // Friends clapping hands together on the beat
            float clap = Mathf.Abs(Mathf.Sin(t * 4.6f));
            float inwardYaw = Mathf.Lerp(26f, 4f, 1f - clap);
            if (clapperLeftArms != null)
            {
                for (int i = 0; i < clapperLeftArms.Length; i++)
                {
                    if (clapperLeftArms[i] != null)
                        clapperLeftArms[i].localRotation = Quaternion.Euler(-48f, inwardYaw, 10f);
                }
            }
            if (clapperRightArms != null)
            {
                for (int i = 0; i < clapperRightArms.Length; i++)
                {
                    if (clapperRightArms[i] != null)
                        clapperRightArms[i].localRotation = Quaternion.Euler(-48f, -inwardYaw, -10f);
                }
            }

            // Subtle CRT monitor refresh flicker in the 2004 AOE/Half-Life net café
            if (crtScreenGlows != null)
            {
                float pulse = 0.96f + 0.04f * Mathf.Sin(t * 17f);
                for (int i = 0; i < crtScreenGlows.Length; i++)
                {
                    if (crtScreenGlows[i] != null)
                        crtScreenGlows[i].localScale = new Vector3(0.38f * pulse, 0.28f * pulse, 0.02f);
                }
            }
        }
    }
}
