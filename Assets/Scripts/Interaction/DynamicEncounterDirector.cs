using SiTu8X.Core;
using SiTu8X.Narrative;
using UnityEngine;

namespace SiTu8X.Interaction
{
    /// <summary>
    /// Hybrid Windowed Surprise Encounter Director (docs/specs/2026-12-17-dynamic-meme-encounters-design.md).
    /// - Keeps all 5 situational meme groups hidden (SetActive(false)) at game start.
    /// - Unlocks them across 4 narrative windows with shuffled Alley order, minimum player distance guard
    ///   (so encounters never pop directly in front of the camera), and cooldown spacing.
    /// - Immediately disarms any remaining meme encounters once Mom's 50k jar is opened (flag:found_mom_money)
    ///   so the emotional ending beat stays completely pure.
    /// </summary>
    public sealed class DynamicEncounterDirector : MonoBehaviour
    {
        [Header("Core Bindings")]
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private Transform playerTransform;

        [Header("Encounter Roots (All start inactive)")]
        [SerializeField] private GameObject giangHoRoot;    // D_MEME_GIANGHO (Quán Cô Tư)
        [SerializeField] private GameObject reviewerRoot;   // D_MEME_REVIEWER (Quán Bà Ba)
        [SerializeField] private GameObject livestreamRoot; // D_MEME_LIVESTREAM (Sân Xóm Trọ sau soi 405)
        [SerializeField] private GameObject daCapRoot;      // D_MEME_DACAP (Cửa Phòng 404 khi clean_count >= 4)
        [SerializeField] private GameObject wibuRoot;       // D_MEME_WIBU (Sân đêm trước khi mở lọ muối vừng)

        [Header("Pacing Guards")]
        [SerializeField] private float minSpawnDistance = 6.2f;
        [SerializeField] private float cooldownSeconds = 35f;

        private bool _giangHoPlayed;
        private bool _reviewerPlayed;
        private bool _livestreamPlayed;
        private bool _daCapPlayed;
        private bool _wibuPlayed;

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

            // Hard emotional protection: once Mom's 50k jar is opened, disarm any active meme encounters
            if (state.GetFlag("found_mom_money"))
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
            _livestreamPlayed = false;
            _daCapPlayed = false;
            _wibuPlayed = false;
            _nextSpawnAllowedTime = 0f;
            _reviewerFirstInAlley = Random.Range(0, 2) == 1;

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
            // Window C2 (Night Courtyard before Mom's jar): Pháp sư Wibu
            if (state.GetQuestStatus("Q02_C_CLEAN_404") == QuestStatus.Done && !_wibuPlayed)
            {
                TryArmRoot(wibuRoot);
                return;
            }

            // Window C1 (Mid-Cleanup Room 404): Chủ tịch đa cấp gõ cửa khi clean_count >= 4
            if (state.GetInt("clean_count") >= 4 && state.GetInt("clean_count") < 8 && !_daCapPlayed)
            {
                TryArmRoot(daCapRoot);
                return;
            }

            // Window B (Stepping back into Courtyard after Room 405 inspection): Idol livestream múa quạt
            if (state.GetFlag("insp_done") && !_livestreamPlayed && state.GetInt("clean_count") < 4)
            {
                TryArmRoot(livestreamRoot);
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
                case "D_MEME_LIVESTREAM":
                    _livestreamPlayed = true;
                    break;
                case "D_MEME_DACAP":
                    _daCapPlayed = true;
                    break;
                case "D_MEME_WIBU":
                    _wibuPlayed = true;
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
        }

        private static bool IsActive(GameObject go) => go != null && go.activeSelf;
    }
}
