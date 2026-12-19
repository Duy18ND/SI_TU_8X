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

        private const int DayMonday = 1;
        private const int DayThursday = 4;
        private const float SceneSavedMinute = 930f; // 15:30, the look the scene is saved with
        private const float CatchUpMinutesPerSecond = 120f;

        private bool _giangHoPlayed;
        private bool _reviewerPlayed;
        private bool _daCapPlayed;
        private bool _wibuPlayed;
        private bool _haiQuayXePlayed;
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
            if (state.GetInt(GameState.Day) == DayMonday && state.GetFlag("found_mom_money"))
            {
                HideAllActiveRoots();
                return;
            }

            // Never pop a new encounter while a dialogue scene is currently running
            if (gameStateHost.Runner.IsRunning) return;

            if (!BypassCooldownAndDistanceForTesting && Time.unscaledTime < _nextSpawnAllowedTime)
            {
                return;
            }

            EvaluateWindows(state);
        }

        public void ResetAllEncounters()
        {
            _giangHoPlayed = false;
            _reviewerPlayed = false;
            _daCapPlayed = false;
            _wibuPlayed = false;
            _haiQuayXePlayed = false;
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

        private void EvaluateWindows(GameState state)
        {
            int day = state.GetInt(GameState.Day);

            // Thursday evening, between dusk and cooking noodles: Anh 402 ngộ truyện tranh by the drying rack
            bool isWibuWindow = day == DayThursday &&
                                state.GetInt(GameState.Clock) >= DaylightCurve.DuskMinute &&
                                state.GetQuestStatus("Q03_E_BREAKER") == QuestStatus.NotStarted;
            if (!isWibuWindow)
            {
                if (IsActive(wibuRoot)) wibuRoot.SetActive(false);
            }
            else if (!_wibuPlayed)
            {
                TryArmRoot(wibuRoot);
            }

            if (day != DayMonday) return;

            // Window C2 (Night Courtyard & Streetlamp before Mom's jar):
            // "Hải! Quay xe!" under night streetlamp outside Xóm Trọ gate
            if (state.GetQuestStatus("Q02_C_CLEAN_404") == QuestStatus.Done)
            {
                if (!_haiQuayXePlayed && !state.GetFlag("watched_drama"))
                {
                    TryArmRoot(haiQuayXeNightRoot);
                }
                return;
            }

            // Window C1 (Mid-Cleanup Room 404): Chủ tịch đa cấp gõ cửa khi clean_count >= 4
            if (state.GetInt("clean_count") >= 4 && state.GetInt("clean_count") < 8 && !_daCapPlayed)
            {
                TryArmRoot(daCapRoot);
                return;
            }

            // Window A (Ngõ 199 — shuffled pair unlocked progressively after first progress beat)
            bool alleyMilestone1 = state.GetFlag("heard_tien404") || state.GetFlag("took_flyer_room") || state.GetFlag("watched_drama");
            bool alleyMilestone2 = state.GetFlag("heard_tien404") && state.GetFlag("took_flyer_room");
            if (!alleyMilestone1) return;

            // Keep at most ONE active encounter in Ngõ 199 at a time so two skits never cluster together
            if (IsActive(giangHoRoot) || IsActive(reviewerRoot)) return;

            if (_reviewerFirstInAlley)
            {
                if (!_reviewerPlayed) TryArmRoot(reviewerRoot);
                else if (alleyMilestone2 && !_giangHoPlayed) TryArmRoot(giangHoRoot);
            }
            else
            {
                if (!_giangHoPlayed) TryArmRoot(giangHoRoot);
                else if (alleyMilestone2 && !_reviewerPlayed) TryArmRoot(reviewerRoot);
            }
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
                case "D_MEME_GIANGHO":
                    _giangHoPlayed = true;
                    break;
                case "D_MEME_REVIEWER":
                    _reviewerPlayed = true;
                    break;
                case "D_MEME_DACAP":
                    _daCapPlayed = true;
                    break;
                case "D_MEME_WIBU":
                    _wibuPlayed = true;
                    break;
                case "D01_DRAMA":
                    _haiQuayXePlayed = true;
                    break;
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
                _nextSpawnAllowedTime = Time.unscaledTime + cooldownSeconds;
            }
        }

        private void HideAllActiveRoots()
        {
            if (giangHoRoot != null) giangHoRoot.SetActive(false);
            if (reviewerRoot != null) reviewerRoot.SetActive(false);
            if (livestreamRoot != null) livestreamRoot.SetActive(false);
            if (daCapRoot != null) daCapRoot.SetActive(false);
            if (wibuRoot != null) wibuRoot.SetActive(false);
            if (haiQuayXeNightRoot != null) haiQuayXeNightRoot.SetActive(false);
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

        /// <summary>Minute ticks melt into each other; story jumps (set:clock=21:00) sweep over in a couple of seconds.</summary>
        private void FollowClock(int clock)
        {
            if (Mathf.Approximately(_paintedMinute, clock)) return;
            float gap = Mathf.Abs(clock - _paintedMinute);
            float rate = gap > 2f ? CatchUpMinutesPerSecond : 1f / StoryClock.RealSecondsPerGameMinute;
            PaintMinute(Mathf.MoveTowards(_paintedMinute, clock, rate * Time.deltaTime));
        }

        private static bool IsActive(GameObject go) => go != null && go.activeSelf;
    }
}
