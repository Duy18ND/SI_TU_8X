using UnityEngine;

namespace SiTu8X.LivingWorld
{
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
}
