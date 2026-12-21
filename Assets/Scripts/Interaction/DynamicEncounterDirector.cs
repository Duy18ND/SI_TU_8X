using SiTu8X.Core;
using SiTu8X.Narrative;
using UnityEngine;

namespace SiTu8X.Interaction
{
    /// <summary>
    /// Hybrid Windowed Surprise Encounter Director (docs/specs/2026-12-17-dynamic-meme-encounters-design.md).
    /// - Keeps all situational meme groups hidden (SetActive(false)) at game start.
    /// - Unlocks them across narrative windows with shuffled Alley order, minimum player distance guard
    ///   (so encounters never pop directly in front of the camera), and cooldown spacing.
    /// - TM8 (F1): Day 1 plays Giang Hồ, Reviewer, Đa Cấp and the night drama; Anh 402 waits for Thursday evening;
    ///   Múa Quạt is out until v0.3.
    /// - TM8 (E3): daylight follows the game clock (DaylightPainter).
    /// - Immediately disarms any remaining meme encounters once Mom's 50k jar is opened (flag:found_mom_money)
    ///   so the emotional ending beat stays completely pure.
    /// </summary>
    public sealed class DynamicEncounterDirector : MonoBehaviour
    {
        [Header("Core Bindings")]
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private Transform playerTransform;

        [Header("Encounter Roots (All start inactive)")]
        [SerializeField] private GameObject giangHoRoot;       // D_MEME_GIANGHO (Quán Cô Tư)
        [SerializeField] private GameObject reviewerRoot;      // D_MEME_REVIEWER (Quán Bà Ba)
        [SerializeField] private GameObject livestreamRoot;    // D_MEME_LIVESTREAM (không còn cửa sổ nào bật, để v0.3)
        [SerializeField] private GameObject daCapRoot;         // D_MEME_DACAP (Cửa Phòng 404 khi clean_count >= 4)
        [SerializeField] private GameObject wibuRoot;          // D_MEME_WIBU (Sân, tối Thứ Năm)
        [SerializeField] private GameObject haiQuayXeNightRoot;// D01_DRAMA ("Hải! Quay xe!" buổi tối dưới đèn đường)

        [Header("Daylight")]
        [SerializeField] private Light sunLight;
        [SerializeField] private GameObject nightStreetLampLight;

        [Header("Pacing Guards")]
        [SerializeField] private float minSpawnDistance = 6.2f;
        [SerializeField] private float cooldownSeconds = 35f;

        private const float SceneSavedMinute = 930f; // 15:30, the look the scene is saved with

        private EncounterRoots _played;
        private DaylightPainter _daylight;
        private float _paintedMinute = SceneSavedMinute;

        public bool IsNightAtmosphereApplied => DaylightCurve.IsDark(_paintedMinute);

        private bool _reviewerFirstInAlley;
        private float _nextSpawnAllowedTime;

        public bool BypassCooldownAndDistanceForTesting { get; set; }

        private void Awake()
        {
            if (playerTransform == null)
            {
                var p = GameObject.Find("Player");
                if (p != null) playerTransform = p.transform;
            }

            CaptureDayAtmosphereIfNeeded();

            ResetAllEncounters();

            if (gameStateHost != null)
            {
                gameStateHost.Runner.OnSceneStarted += HandleSceneStarted;
                gameStateHost.Runner.OnSceneEnded += HandleSceneEnded;
                gameStateHost.OnWorldReset += ResetAllEncounters;
            }
        }

        private void OnDestroy()
        {
            _daylight?.RestoreScene();

            if (gameStateHost != null)
            {
                if (gameStateHost.Runner != null)
                {
                    gameStateHost.Runner.OnSceneStarted -= HandleSceneStarted;
                    gameStateHost.Runner.OnSceneEnded -= HandleSceneEnded;
                }
                gameStateHost.OnWorldReset -= ResetAllEncounters;
            }
        }

        private void Update()
        {
            if (gameStateHost == null) return;
            GameState state = gameStateHost.State;

            FollowClock(state.GetInt(GameState.Clock));

            // Hard emotional protection: once Mom's 50k jar is opened, the rest of the first night stays quiet
            if (SurvivalRules.IsClosingBeat(state))
            {
                HideAllActiveRoots();
                return;
            }

            // Never pop or put away an encounter while a dialogue scene is running (its NPC may be talking)
            if (gameStateHost.Runner.IsRunning) return;

            EvaluateWindows(state);
        }

        public void ResetAllEncounters()
        {
            _played = EncounterRoots.None;
            _nextSpawnAllowedTime = 0f;
            _reviewerFirstInAlley = Random.Range(0, 2) == 1;

            ApplyAtmosphere(isNight: false);
            HideAllActiveRoots();
        }

        public void ForceEvaluateNow()
        {
            if (gameStateHost != null)
            {
                EvaluateWindows(gameStateHost.State);
            }
        }

        /// <summary>
        /// Windows that ran out are always put away; the spawn cooldown (game time, so pausing does not spend it)
        /// only holds back new arrivals.
        /// </summary>
        private void EvaluateWindows(GameState state)
        {
            EncounterRoots active = GetActiveRoots();
            EncounterPlan plan = EncounterWindows.Evaluate(state, _played, active, _reviewerFirstInAlley);

            EncounterRoots close = plan.ToClose(active);
            if (close != EncounterRoots.None)
            {
                for (int i = 0; i < RootOrder.Length; i++)
                {
                    if ((close & RootOrder[i]) != 0) GetRoot(RootOrder[i]).SetActive(false);
                }
            }

            bool cooldownReady = BypassCooldownAndDistanceForTesting || Time.time >= _nextSpawnAllowedTime;
            EncounterRoots arm = plan.ToArm(active & ~close, cooldownReady);
            if (arm == EncounterRoots.None) return;
            for (int i = 0; i < RootOrder.Length; i++)
            {
                if ((arm & RootOrder[i]) != 0) TryArmRoot(GetRoot(RootOrder[i]));
            }
        }

        private static readonly EncounterRoots[] RootOrder =
        {
            EncounterRoots.GiangHo, EncounterRoots.Reviewer, EncounterRoots.Livestream,
            EncounterRoots.DaCap, EncounterRoots.Wibu, EncounterRoots.HaiQuayXe
        };

        private GameObject GetRoot(EncounterRoots root)
        {
            switch (root)
            {
                case EncounterRoots.GiangHo: return giangHoRoot;
                case EncounterRoots.Reviewer: return reviewerRoot;
                case EncounterRoots.Livestream: return livestreamRoot;
                case EncounterRoots.DaCap: return daCapRoot;
                case EncounterRoots.Wibu: return wibuRoot;
                case EncounterRoots.HaiQuayXe: return haiQuayXeNightRoot;
                default: return null;
            }
        }

        private EncounterRoots GetActiveRoots()
        {
            EncounterRoots active = EncounterRoots.None;
            for (int i = 0; i < RootOrder.Length; i++)
            {
                if (IsActive(GetRoot(RootOrder[i]))) active |= RootOrder[i];
            }
            return active;
        }

        private void TryArmRoot(GameObject root)
        {
            if (root == null || root.activeSelf) return;

            if (!BypassCooldownAndDistanceForTesting && playerTransform != null)
            {
                Vector3 a = playerTransform.position;
                Vector3 b = root.transform.position;
                float dx = a.x - b.x;
                float dz = a.z - b.z;
                if ((dx * dx + dz * dz) < minSpawnDistance * minSpawnDistance)
                {
                    return; // Wait until player is far enough away so spawn feels natural
                }
            }

            root.SetActive(true);
        }

        private void HandleSceneStarted(string sceneId)
        {
            switch (sceneId)
            {
                case "D_MEME_GIANGHO": _played |= EncounterRoots.GiangHo; break;
                case "D_MEME_REVIEWER": _played |= EncounterRoots.Reviewer; break;
                case "D_MEME_DACAP": _played |= EncounterRoots.DaCap; break;
                case "D_MEME_WIBU": _played |= EncounterRoots.Wibu; break;
                case "D01_DRAMA": _played |= EncounterRoots.HaiQuayXe; break;
            }
        }

        private void HandleSceneEnded(string sceneId)
        {
            bool wasMemeSkit = false;
            switch (sceneId)
            {
                case "D_MEME_GIANGHO":
                    if (giangHoRoot != null) giangHoRoot.SetActive(false);
                    wasMemeSkit = true;
                    break;
                case "D_MEME_REVIEWER":
                    if (reviewerRoot != null) reviewerRoot.SetActive(false);
                    wasMemeSkit = true;
                    break;
                case "D_MEME_LIVESTREAM":
                    if (livestreamRoot != null) livestreamRoot.SetActive(false);
                    wasMemeSkit = true;
                    break;
                case "D_MEME_DACAP":
                    if (daCapRoot != null) daCapRoot.SetActive(false);
                    wasMemeSkit = true;
                    break;
                case "D_MEME_WIBU":
                    if (wibuRoot != null) wibuRoot.SetActive(false);
                    wasMemeSkit = true;
                    break;
                case "D01_DRAMA":
                    if (haiQuayXeNightRoot != null) haiQuayXeNightRoot.SetActive(false);
                    wasMemeSkit = true;
                    break;
            }

            if (wasMemeSkit)
            {
                _nextSpawnAllowedTime = Time.time + cooldownSeconds;
            }
        }

        private void HideAllActiveRoots()
        {
            for (int i = 0; i < RootOrder.Length; i++)
            {
                GameObject root = GetRoot(RootOrder[i]);
                if (IsActive(root)) root.SetActive(false);
            }
        }

        /// <summary>Remembers the saved scene as the 15:30 look. Must run before anything is painted.</summary>
        public void CaptureDayAtmosphereIfNeeded()
        {
            if (_daylight != null) return;
            _daylight = new DaylightPainter(sunLight, nightStreetLampLight, Camera.main);
        }

        /// <summary>Jumps straight to full night (19:15 and later) or back to the saved 15:30 look.</summary>
        public void ApplyAtmosphere(bool isNight)
        {
            CaptureDayAtmosphereIfNeeded();
            if (isNight)
            {
                PaintMinute(DaylightCurve.NightMinute);
            }
            else
            {
                _paintedMinute = SceneSavedMinute;
                _daylight.RestoreScene();
            }
        }

        /// <summary>Paints any minute of the day at once (editor previews, screenshots).</summary>
        public void PaintMinute(float minute)
        {
            CaptureDayAtmosphereIfNeeded();
            _paintedMinute = minute;
            _daylight.Paint(minute);
        }

        private void FollowClock(int clock)
        {
            if (Mathf.Approximately(_paintedMinute, clock)) return;
            PaintMinute(DaylightCurve.Follow(_paintedMinute, clock, Time.deltaTime));
        }

        private static bool IsActive(GameObject go) => go != null && go.activeSelf;
    }
}
