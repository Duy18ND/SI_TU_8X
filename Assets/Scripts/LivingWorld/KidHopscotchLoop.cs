using UnityEngine;

namespace SiTu8X.LivingWorld
{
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
}
