using SiTu8X.Core;
using UnityEngine;

namespace SiTu8X.LivingWorld
{
    /// <summary>
    /// Zero-GC waypoint & daily-life routine controller for both Story NPCs and Ambient Hanoi 2004 citizens.
    /// Automatically pauses walking and smoothly faces the player when the player approaches closely or enters dialogue.
    /// </summary>
    public sealed class AmbientNpcRoutine : MonoBehaviour
    {
        [Header("Bindings")]
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private ArticulatedCharacterRig characterRig;

        [Header("Patrol & Routine Waypoints")]
        [SerializeField] private Vector3[] waypoints;
        [SerializeField] private DailyActivityPose[] waypointPoses;
        [SerializeField] private float[] waypointDwellSeconds;
        [SerializeField] private float[] waypointFacingYaws;
        [SerializeField] private float walkSpeed = 1.35f;
        [SerializeField] private float turnSpeedDeg = 260f;
        [SerializeField] private bool loopPingPong = true;

        [Header("Player Awareness")]
        [SerializeField] private bool facePlayerWhenClose = true;
        [SerializeField] private float attentionRadius = 3.1f;
        [SerializeField] private float personalSpaceStopRadius = 1.65f;

        private int _currentIndex;
        private int _direction = 1;
        private float _dwellTimer;
        private bool _isDwelling;
        private Vector3 _homePosition;
        private Quaternion _homeRotation;

        public void ConfigureRoutine(
            GameStateHost host,
            Transform player,
            ArticulatedCharacterRig rig,
            Vector3[] points,
            DailyActivityPose[] poses,
            float[] dwells,
            float[] facingYaws,
            float speed,
            bool pingPong,
            bool facePlayer)
        {
            gameStateHost = host;
            playerTransform = player;
            characterRig = rig;
            waypoints = points;
            waypointPoses = poses;
            waypointDwellSeconds = dwells;
            waypointFacingYaws = facingYaws;
            walkSpeed = speed;
            loopPingPong = pingPong;
            facePlayerWhenClose = facePlayer;
        }

        private void Awake()
        {
            _homePosition = transform.position;
            _homeRotation = transform.rotation;

            if (playerTransform == null)
            {
                var p = GameObject.Find("Player");
                if (p != null) playerTransform = p.transform;
            }
            if (characterRig == null)
            {
                characterRig = GetComponentInChildren<ArticulatedCharacterRig>();
            }
            if (gameStateHost != null)
            {
                gameStateHost.OnWorldReset += HandleWorldReset;
            }

            if (waypoints != null && waypoints.Length > 0)
            {
                _currentIndex = 0;
                _isDwelling = true;
                _dwellTimer = GetDwellForIndex(0) * 0.5f;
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
            transform.SetPositionAndRotation(_homePosition, _homeRotation);
            _currentIndex = 0;
            _direction = 1;
            _isDwelling = true;
            _dwellTimer = GetDwellForIndex(0) * 0.4f;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0.0001f) return;

            // 1. Check player proximity & active dialogue attention
            if (playerTransform != null)
            {
                Vector3 toPlayer = playerTransform.position - transform.position;
                toPlayer.y = 0f;
                float sqrDist = toPlayer.sqrMagnitude;
                bool dialogueActive = gameStateHost != null && gameStateHost.Runner.IsRunning;

                if ((facePlayerWhenClose && dialogueActive && sqrDist <= attentionRadius * attentionRadius * 1.8f) ||
                    (facePlayerWhenClose && sqrDist <= personalSpaceStopRadius * personalSpaceStopRadius))
                {
                    if (sqrDist > 0.01f)
                    {
                        Quaternion targetRot = Quaternion.LookRotation(toPlayer.normalized, Vector3.up);
                        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, turnSpeedDeg * dt);
                    }
                    SetRigState(dialogueActive ? DailyActivityPose.TalkingGesture : DailyActivityPose.IdleBreathing, 0f);
                    return;
                }
            }

            // 2. Stationary daily pose if <= 1 waypoint
            if (waypoints == null || waypoints.Length == 0)
            {
                SetRigState(DailyActivityPose.IdleBreathing, 0f);
                return;
            }

            if (waypoints.Length == 1)
            {
                ApplyFacingYaw(0, dt);
                SetRigState(GetPoseForIndex(0), 0f);
                return;
            }

            // 3. Dwell at current waypoint executing daily activity (pouring tea, sweeping, serving rice, chatting)
            if (_isDwelling)
            {
                _dwellTimer -= dt;
                ApplyFacingYaw(_currentIndex, dt);
                SetRigState(GetPoseForIndex(_currentIndex), 0f);

                if (_dwellTimer <= 0f)
                {
                    AdvanceWaypointIndex();
                    _isDwelling = false;
                }
                return;
            }

            // 4. Walk cleanly toward target waypoint
            Vector3 dest = waypoints[_currentIndex];
            Vector3 pos = transform.position;
            Vector3 delta = new Vector3(dest.x - pos.x, 0f, dest.z - pos.z);
            float dist = delta.magnitude;

            if (dist <= 0.12f)
            {
                transform.position = new Vector3(dest.x, pos.y, dest.z);
                _isDwelling = true;
                _dwellTimer = GetDwellForIndex(_currentIndex);
                SetRigState(GetPoseForIndex(_currentIndex), 0f);
                return;
            }

            Vector3 moveDir = delta / dist;
            Quaternion lookRot = Quaternion.LookRotation(moveDir, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRot, turnSpeedDeg * dt);
            transform.position = pos + moveDir * (Mathf.Min(dist, walkSpeed * dt));
            SetRigState(DailyActivityPose.Walking, walkSpeed / 1.35f);
        }

        private void AdvanceWaypointIndex()
        {
            if (waypoints == null || waypoints.Length <= 1) return;

            if (loopPingPong)
            {
                int next = _currentIndex + _direction;
                if (next >= waypoints.Length)
                {
                    _direction = -1;
                    next = waypoints.Length - 2;
                }
                else if (next < 0)
                {
                    _direction = 1;
                    next = 1;
                }
                _currentIndex = Mathf.Clamp(next, 0, waypoints.Length - 1);
            }
            else
            {
                _currentIndex = (_currentIndex + 1) % waypoints.Length;
            }
        }

        private DailyActivityPose GetPoseForIndex(int idx)
        {
            if (waypointPoses == null || idx < 0 || idx >= waypointPoses.Length)
            {
                return DailyActivityPose.IdleBreathing;
            }
            return waypointPoses[idx];
        }

        private float GetDwellForIndex(int idx)
        {
            if (waypointDwellSeconds == null || idx < 0 || idx >= waypointDwellSeconds.Length)
            {
                return 2.5f;
            }
            return Mathf.Max(0.2f, waypointDwellSeconds[idx]);
        }

        private void ApplyFacingYaw(int idx, float dt)
        {
            if (waypointFacingYaws == null || idx < 0 || idx >= waypointFacingYaws.Length) return;
            float yaw = waypointFacingYaws[idx];
            if (float.IsNaN(yaw)) return;
            Quaternion target = Quaternion.Euler(0f, yaw, 0f);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeedDeg * dt);
        }

        private void SetRigState(DailyActivityPose pose, float speedNorm)
        {
            if (characterRig == null) return;
            characterRig.CurrentPose = pose;
            characterRig.MoveSpeedNormalized = speedNorm;
        }
    }
}
