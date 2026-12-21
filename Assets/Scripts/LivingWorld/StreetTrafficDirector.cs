using System;
using SiTu8X.Audio;
using SiTu8X.Core;
using SiTu8X.Interaction;
using SiTu8X.Narrative;
using SiTu8X.Player;
using UnityEngine;

namespace SiTu8X.LivingWorld
{
    [Serializable]
    public struct PooledVehicleSlot
    {
        public Transform root;
        public Transform[] wheels;
        public Transform pedalLeftLeg;
        public Transform pedalRightLeg;
        public float pedalBasePitch;
        public GameObject headlightRoot;
        public Vector3[] routeWaypoints;
        public float cruiseSpeed;
        public float stopRadiusForPlayer;
        public bool loopWrapJump; // True for straight boulevard lanes (jump end->start), false for ping-pong/circuit alley
        public string hornWarningVi;
    }

    /// <summary>
    /// Zero-GC pooled traffic director for 2004 Hanoi:
    /// 1) Everyday working-class & student bicycles (Xe đạp Hòa Bình / Thống Nhất / Mini Nhật) & 3-wheeled Hanoi Cyclos (Xích lô)
    ///    with live pedaling leg animation and bell warnings ("Kính coong!") when yielding to Tùng.
    ///    TM8 (B4): sprinting across a rolling bike's nose gets Tùng clipped (no injury). The bus always brakes in time.
    /// 2) 1 intercity Mỹ Đình bus + 1 rare flashy "Rich Kid / Đại gia" scooter cruising along Phố Mỹ Đình.
    /// </summary>
    public sealed class StreetTrafficDirector : MonoBehaviour
    {
        [Header("Bindings")]
        [SerializeField] private Transform playerTransform;
        [SerializeField] private DynamicEncounterDirector encounterDirector;
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private PooledVehicleSlot[] vehicles;

        private int[] _targetWaypointIndices;
        private float[] _currentSpeeds;
        private float[] _pedalPhases;
        private float[] _lastRollingTimes;
        private bool[] _isBus;
        private bool[] _isRichKid;
        private FirstPersonController _player;
        private SiTu8X.UI.InGameHudController _hud;
        private readonly StreetWarningCooldowns _cooldowns = new StreetWarningCooldowns();
        private GameStateHost _subscribedHost;
        private bool _lastNightState;

        public void ConfigureVehicles(
            Transform player,
            DynamicEncounterDirector director,
            GameStateHost host,
            PooledVehicleSlot[] slots)
        {
            playerTransform = player;
            encounterDirector = director;
            gameStateHost = host;
            vehicles = slots;
            InitializeRuntimeArrays();
        }

        private const string BusNamePart = "Bus";
        private const string RichKidNamePart = "RichKid";
        private const string RichKidScene = "EVT_CONGTU";
        private const string BumpToast = "\"Đi đứng thế à? Mắt để ở quê à?\"  (-5 Tinh thần)";

        private void Awake()
        {
            _player = FindAnyObjectByType<FirstPersonController>();
            _hud = FindAnyObjectByType<SiTu8X.UI.InGameHudController>();
            if (playerTransform == null)
            {
                var p = GameObject.Find("Player");
                if (p != null) playerTransform = p.transform;
            }
            if (encounterDirector == null)
            {
                encounterDirector = FindAnyObjectByType<DynamicEncounterDirector>();
            }
            if (gameStateHost == null)
            {
                gameStateHost = FindAnyObjectByType<GameStateHost>();
            }
            InitializeRuntimeArrays();
            SubscribeToHost();
        }

        private void OnDestroy()
        {
            if (_subscribedHost != null) _subscribedHost.OnWorldReset -= HandleWorldReset;
            _subscribedHost = null;
        }

        private void SubscribeToHost()
        {
            if (_subscribedHost == gameStateHost) return;
            if (_subscribedHost != null) _subscribedHost.OnWorldReset -= HandleWorldReset;
            _subscribedHost = gameStateHost;
            if (_subscribedHost != null) _subscribedHost.OnWorldReset += HandleWorldReset;
        }

        private void HandleWorldReset() => _cooldowns.Reset();

        private void InitializeRuntimeArrays()
        {
            int count = vehicles != null ? vehicles.Length : 0;
            _targetWaypointIndices = new int[count];
            _currentSpeeds = new float[count];
            _pedalPhases = new float[count];
            _lastRollingTimes = new float[count];
            _isBus = new bool[count];
            _isRichKid = new bool[count];

            for (int i = 0; i < count; i++)
            {
                _currentSpeeds[i] = vehicles[i].cruiseSpeed;
                _pedalPhases[i] = i * 1.37f;
                if (vehicles[i].root != null)
                {
                    _isBus[i] = vehicles[i].root.name.Contains(BusNamePart);
                    _isRichKid[i] = vehicles[i].root.name.Contains(RichKidNamePart);
                }
                // Find closest forward waypoint from initial scene placement
                Vector3[] pts = vehicles[i].routeWaypoints;
                if (pts != null && pts.Length > 1 && vehicles[i].root != null)
                {
                    int bestNext = 1;
                    float bestDist = float.MaxValue;
                    Vector3 cur = vehicles[i].root.position;
                    for (int w = 1; w < pts.Length; w++)
                    {
                        float d = (pts[w] - cur).sqrMagnitude;
                        if (d < bestDist)
                        {
                            bestDist = d;
                            bestNext = w;
                        }
                    }
                    _targetWaypointIndices[i] = bestNext;
                }
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0.0001f || vehicles == null) return;

            bool isNight = encounterDirector != null && encounterDirector.IsNightAtmosphereApplied;
            if (isNight != _lastNightState)
            {
                _lastNightState = isNight;
                for (int i = 0; i < vehicles.Length; i++)
                {
                    if (vehicles[i].headlightRoot != null)
                    {
                        vehicles[i].headlightRoot.SetActive(isNight);
                    }
                }
            }

            Vector3 playerPos = playerTransform != null ? playerTransform.position : new Vector3(0f, -999f, 0f);

            // Dialogue, Sổ Tay, Soi giấy and pause all lock movement: the street neither rings at nor clips him then
            bool playerBusy = (gameStateHost != null && gameStateHost.Runner.IsRunning) ||
                              (_player != null && _player.IsMovementLocked);

            for (int i = 0; i < vehicles.Length; i++)
            {
                UpdateSingleVehicle(i, dt, playerPos, playerBusy);
            }
        }

        private void UpdateSingleVehicle(int idx, float dt, Vector3 playerPos, bool playerBusy)
        {
            ref PooledVehicleSlot slot = ref vehicles[idx];
            if (slot.root == null || slot.routeWaypoints == null || slot.routeWaypoints.Length < 2) return;

            int wpIdx = _targetWaypointIndices[idx];
            Vector3 target = slot.routeWaypoints[wpIdx];
            Vector3 pos = slot.root.position;
            Vector3 delta = new Vector3(target.x - pos.x, 0f, target.z - pos.z);
            float dist = delta.magnitude;

            if (dist <= 0.35f)
            {
                int nextIdx = wpIdx + 1;
                if (nextIdx >= slot.routeWaypoints.Length)
                {
                    if (slot.loopWrapJump)
                    {
                        Vector3 start = slot.routeWaypoints[0];
                        slot.root.position = new Vector3(start.x, pos.y, start.z);
                        Vector3 firstDir = slot.routeWaypoints[1] - start;
                        firstDir.y = 0f;
                        if (firstDir.sqrMagnitude > 0.01f)
                        {
                            slot.root.rotation = Quaternion.LookRotation(firstDir.normalized, Vector3.up);
                        }
                        _targetWaypointIndices[idx] = 1;
                        return;
                    }
                    nextIdx = 0;
                }
                _targetWaypointIndices[idx] = nextIdx;
                return;
            }

            Vector3 dir = delta / dist;

            if (_currentSpeeds[idx] > slot.cruiseSpeed * 0.4f) _lastRollingTimes[idx] = Time.time;
            if (!playerBusy) TryBumpPlayer(idx, slot, dir, playerPos - pos);

            // Check if player or another vehicle ahead requires braking
            float desiredSpeed = slot.cruiseSpeed;
            Vector3 toPlayer = new Vector3(playerPos.x - pos.x, 0f, playerPos.z - pos.z);
            float stopR = Mathf.Max(2.2f, slot.stopRadiusForPlayer);

            if (toPlayer.sqrMagnitude < (stopR + 3.2f) * (stopR + 3.2f))
            {
                float fwdDot = Vector3.Dot(dir, toPlayer);
                if (fwdDot > -0.4f && fwdDot < stopR + 3.0f)
                {
                    // Lateral distance from vehicle travel line
                    Vector3 lat = toPlayer - dir * fwdDot;
                    if (lat.sqrMagnitude < 2.25f * 2.25f)
                    {
                        desiredSpeed = fwdDot <= stopR ? 0f : slot.cruiseSpeed * 0.25f;

                        if (!string.IsNullOrEmpty(slot.hornWarningVi) && _cooldowns.CanWarn(Time.time, playerBusy))
                        {
                            _cooldowns.MarkWarning(Time.time);
                            ShowSubtleHudFeedback(slot.hornWarningVi);
                            Sfx warning = _isBus[idx] ? Sfx.HornBus : _isRichKid[idx] ? Sfx.HornScooter : Sfx.Bell;
                            GameAudio.PlayAt(warning, pos);
                        }
                    }
                }
            }

            // Same-lane spacing guard so vehicles never overlap each other
            for (int j = 0; j < vehicles.Length; j++)
            {
                if (j == idx || vehicles[j].root == null) continue;
                Vector3 toOther = vehicles[j].root.position - pos;
                toOther.y = 0f;
                if (toOther.sqrMagnitude < 49f) // 7m check
                {
                    float fwd = Vector3.Dot(dir, toOther);
                    if (fwd > 0.5f && fwd < 6.5f)
                    {
                        Vector3 lat = toOther - dir * fwd;
                        if (lat.sqrMagnitude < 1.8f * 1.8f && Vector3.Dot(dir, vehicles[j].root.forward) > 0.6f)
                        {
                            desiredSpeed = Mathf.Min(desiredSpeed, _currentSpeeds[j] * 0.85f);
                            if (fwd < 4.2f) desiredSpeed = 0f;
                        }
                    }
                }
            }

            float accel = desiredSpeed < _currentSpeeds[idx] ? 11f : 4.5f;
            float speed = Mathf.MoveTowards(_currentSpeeds[idx], desiredSpeed, accel * dt);
            _currentSpeeds[idx] = speed;

            Quaternion wantRot = Quaternion.LookRotation(dir, Vector3.up);
            slot.root.rotation = Quaternion.RotateTowards(slot.root.rotation, wantRot, 165f * dt);

            if (speed > 0.01f)
            {
                slot.root.position = pos + dir * (Mathf.Min(dist, speed * dt));

                if (slot.wheels != null)
                {
                    float wheelDeg = speed * dt * 210f;
                    for (int w = 0; w < slot.wheels.Length; w++)
                    {
                        if (slot.wheels[w] != null)
                        {
                            slot.wheels[w].Rotate(wheelDeg, 0f, 0f, Space.Self);
                        }
                    }
                }

                // Zero-GC pedaling leg motion for Bicycles & Hanoi Cyclos
                if (slot.pedalLeftLeg != null || slot.pedalRightLeg != null)
                {
                    _pedalPhases[idx] += speed * dt * 4.4f;
                    float ph = _pedalPhases[idx];
                    float basePitch = Mathf.Abs(slot.pedalBasePitch) > 0.1f ? slot.pedalBasePitch : -42f;
                    float swing = Mathf.Sin(ph) * 26f;
                    if (slot.pedalLeftLeg != null)
                    {
                        slot.pedalLeftLeg.localRotation = Quaternion.Euler(basePitch + swing, 0f, 0f);
                    }
                    if (slot.pedalRightLeg != null)
                    {
                        slot.pedalRightLeg.localRotation = Quaternion.Euler(basePitch - swing, 0f, 0f);
                    }
                }
            }
        }

        private void TryBumpPlayer(int idx, in PooledVehicleSlot slot, Vector3 dir, Vector3 toPlayer)
        {
            if (_isBus[idx] || _player == null || gameStateHost == null) return;
            if (!_cooldowns.CanBump(Time.time, playerBusy: false) || _player.IsStumbling) return;
            if (SurvivalRules.IsClosingBeat(gameStateHost.State)) return;

            Vector3 velocity = _player.PlanarVelocity;
            Vector3 side = new Vector3(dir.z, 0f, -dir.x);
            bool bumped = StreetBumpRules.IsBump(
                Vector3.Dot(dir, toPlayer),
                Vector3.Dot(side, toPlayer),
                velocity.magnitude,
                Vector3.Dot(side, velocity),
                slot.cruiseSpeed,
                Time.time - _lastRollingTimes[idx]);
            if (!bumped) return;

            _cooldowns.MarkBump(Time.time);
            _player.Stumble();

            GameState state = gameStateHost.State;
            if (_isRichKid[idx] && !state.GetFlag("met_cong_tu"))
            {
                gameStateHost.Runner.StartScene(RichKidScene);
                return;
            }

            state.AddInt(GameState.Spirit, -StreetBumpRules.SpiritLoss);
            ShowSubtleHudFeedback(BumpToast);
        }

        private void ShowSubtleHudFeedback(string msg)
        {
            if (_hud != null) _hud.ShowFeedbackToast(msg);
        }
    }
}
