using System;
using SiTu8X.Core;
using SiTu8X.Interaction;
using SiTu8X.Narrative;
using UnityEngine;

namespace SiTu8X.LivingWorld
{
    /// <summary>
    /// Dynamic 2004 Vietnam street commotion event: "Trộm chó phóng xe máy qua ngõ!"
    /// Fires once naturally during daytime alley exploration (never during active dialogue or emotional Night sequence):
    /// 1) 1.8s warning shout & dog panic fleeing to sidewalk so the player can step onto the curb.
    /// 2) 2-rider dog-snatcher motorbike speeds through the alley roadway and escapes down the side alley.
    /// 3) Dodging onto the sidewalk rewards a sharp-reflex toast; getting brushed in the middle of the lane stumbles slightly (-2 Spirit).
    /// </summary>
    public sealed class StreetDogAndSnatcherDirector : MonoBehaviour
    {
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private SiTu8X.UI.InGameHudController hudController;
        [SerializeField] private GameObject snatcherBikeRoot;
        [SerializeField] private Transform[] snatcherWheels;
        [SerializeField] private Vector3[] snatcherEscapeRoute;
        [SerializeField] private StreetDogAgent[] streetDogs;
        [SerializeField] private float snatcherSpeed = 9.2f;
        [SerializeField] private float triggerMinZ = 31f;
        [SerializeField] private float triggerMaxZ = 60f;

        private enum EventPhase { Armed, WarningLeadIn, BikeCharging, Completed }

        private EventPhase _phase = EventPhase.Armed;
        private float _phaseTimer;
        private int _routeIdx;
        private bool _checkedBrushPlayer;

        public bool HasTriggered => _phase == EventPhase.Completed || _phase == EventPhase.BikeCharging || _phase == EventPhase.WarningLeadIn;

        public void Configure(
            GameStateHost host,
            Transform player,
            SiTu8X.UI.InGameHudController hud,
            GameObject bikeRoot,
            Transform[] wheels,
            Vector3[] route,
            StreetDogAgent[] dogs)
        {
            gameStateHost = host;
            playerTransform = player;
            hudController = hud;
            snatcherBikeRoot = bikeRoot;
            snatcherWheels = wheels;
            snatcherEscapeRoute = route;
            streetDogs = dogs;
            if (snatcherBikeRoot != null) snatcherBikeRoot.SetActive(false);
        }

        private void Awake()
        {
            if (playerTransform == null)
            {
                var p = GameObject.Find("Player");
                if (p != null) playerTransform = p.transform;
            }
            if (hudController == null)
            {
                hudController = FindAnyObjectByType<SiTu8X.UI.InGameHudController>();
            }
            if (snatcherBikeRoot != null)
            {
                snatcherBikeRoot.SetActive(false);
            }
            if (gameStateHost != null)
            {
                gameStateHost.OnWorldReset += ResetDirector;
            }
        }

        private void OnDestroy()
        {
            if (gameStateHost != null)
            {
                gameStateHost.OnWorldReset -= ResetDirector;
            }
        }

        public void ResetDirector()
        {
            _phase = EventPhase.Armed;
            _phaseTimer = 0f;
            _routeIdx = 0;
            _checkedBrushPlayer = false;
            if (snatcherBikeRoot != null) snatcherBikeRoot.SetActive(false);
            if (streetDogs != null)
            {
                for (int i = 0; i < streetDogs.Length; i++)
                {
                    if (streetDogs[i] != null) streetDogs[i].ResetDog();
                }
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0.0001f || gameStateHost == null || playerTransform == null) return;

            if (_phase == EventPhase.Completed) return;

            GameState state = gameStateHost.State;

            // Never fire during Night emotional sequence or while a dialogue/menu overlay is open
            if (state.GetQuestStatus("Q02_C_CLEAN_404") == QuestStatus.Done || state.GetFlag("found_mom_money"))
            {
                if (_phase != EventPhase.Armed && snatcherBikeRoot != null) snatcherBikeRoot.SetActive(false);
                _phase = EventPhase.Completed;
                return;
            }

            if (_phase == EventPhase.Armed)
            {
                if (gameStateHost.Runner.IsRunning || SiTu8X.UI.MainAndPauseMenuController.IsAnyMenuOpen) return;
                if (!state.GetFlag("heard_tien404")) return; // Wait until player has started exploring Ngõ 199 after Bà Ba

                float pz = playerTransform.position.z;
                if (pz >= triggerMinZ && pz <= triggerMaxZ)
                {
                    StartSnatcherWarning();
                }
                return;
            }

            if (_phase == EventPhase.WarningLeadIn)
            {
                _phaseTimer -= dt;
                if (_phaseTimer <= 0f)
                {
                    LaunchSnatcherBike();
                }
                return;
            }

            if (_phase == EventPhase.BikeCharging)
            {
                UpdateSnatcherCharge(dt, state);
            }
        }

        private void StartSnatcherWarning()
        {
            _phase = EventPhase.WarningLeadIn;
            _phaseTimer = 1.75f;

            if (streetDogs != null)
            {
                for (int i = 0; i < streetDogs.Length; i++)
                {
                    if (streetDogs[i] != null) streetDogs[i].TriggerSnatcherPanic(8f);
                }
            }

            ShowToast("Tiếng hô đầu ngõ: \"TRỘM CHÓ! Hai thằng trộm chó phóng xe sắt vụn kìa! Né lên vỉa hè!\"");
        }

        private void LaunchSnatcherBike()
        {
            if (snatcherBikeRoot == null || snatcherEscapeRoute == null || snatcherEscapeRoute.Length < 2)
            {
                _phase = EventPhase.Completed;
                return;
            }

            _phase = EventPhase.BikeCharging;
            _routeIdx = 1;
            _checkedBrushPlayer = false;
            snatcherBikeRoot.transform.position = snatcherEscapeRoute[0];
            Vector3 initDir = snatcherEscapeRoute[1] - snatcherEscapeRoute[0];
            initDir.y = 0f;
            if (initDir.sqrMagnitude > 0.01f)
            {
                snatcherBikeRoot.transform.rotation = Quaternion.LookRotation(initDir.normalized, Vector3.up);
            }
            snatcherBikeRoot.SetActive(true);
        }

        private void UpdateSnatcherCharge(float dt, GameState state)
        {
            if (snatcherBikeRoot == null)
            {
                _phase = EventPhase.Completed;
                return;
            }

            Vector3 target = snatcherEscapeRoute[_routeIdx];
            Vector3 pos = snatcherBikeRoot.transform.position;
            Vector3 delta = new Vector3(target.x - pos.x, 0f, target.z - pos.z);
            float dist = delta.magnitude;

            if (dist <= 0.4f)
            {
                _routeIdx++;
                if (_routeIdx >= snatcherEscapeRoute.Length)
                {
                    snatcherBikeRoot.SetActive(false);
                    _phase = EventPhase.Completed;
                    if (!_checkedBrushPlayer)
                    {
                        ShowToast("Hai tên trộm chó rồ ga rẽ vào ngách mất hút — cún vàng trong ngõ thoát nạn!");
                    }
                    return;
                }
                return;
            }

            Vector3 dir = delta / dist;
            snatcherBikeRoot.transform.rotation = Quaternion.RotateTowards(
                snatcherBikeRoot.transform.rotation,
                Quaternion.LookRotation(dir, Vector3.up),
                320f * dt);
            snatcherBikeRoot.transform.position = pos + dir * Mathf.Min(dist, snatcherSpeed * dt);

            if (snatcherWheels != null)
            {
                float spin = snatcherSpeed * dt * 260f;
                for (int i = 0; i < snatcherWheels.Length; i++)
                {
                    if (snatcherWheels[i] != null) snatcherWheels[i].Rotate(spin, 0f, 0f, Space.Self);
                }
            }

            if (!_checkedBrushPlayer && playerTransform != null)
            {
                Vector3 toP = playerTransform.position - snatcherBikeRoot.transform.position;
                toP.y = 0f;
                if (toP.sqrMagnitude < 1.55f * 1.55f)
                {
                    _checkedBrushPlayer = true;
                    int curSpirit = state.GetInt(GameState.Spirit);
                    state.SetInt(GameState.Spirit, Mathf.Max(15, curSpirit - 2));
                    ShowToast("Suýt bị xe máy trộm chó quẹt trúng giữa đường! (-2 Tinh thần — đi sát vỉa hè cho an toàn)");
                }
            }
        }

        private void ShowToast(string message)
        {
            if (hudController != null)
            {
                hudController.ShowFeedbackToast(message);
            }
        }
    }
}
