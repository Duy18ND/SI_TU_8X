using SiTu8X.Interaction;
using SiTu8X.LivingWorld;
using SiTu8X.Narrative;
using SiTu8X.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SiTu8X.Core
{
    /// <summary>
    /// Hồi 3-4 wired at runtime, so the scene files need no edits:
    /// - moves Tùng to the Lò (additive scene, parked far from Ngõ 199), the alley head, the yard and room 404;
    /// - puts Tí, Tuấn and Linh on stage according to WeekCast;
    /// - makes Tí's pawned bike interactable (TRG_TI_BIKE).
    /// LOC_BABA / LOC_COTU stay with DayCycleDirector. RenderSettings stay Ngõ 199's (the active scene never changes).
    /// </summary>
    public sealed class WeekWorldDirector : MonoBehaviour
    {
        private const string LoSceneName = "LoThayChin_Temp";
        private const string BikeTriggerId = "TRG_TI_BIKE";
        private const int PreloadFromDay = 2;
        private const float FadeSeconds = 0.6f;
        private const float FallLimit = -8f;

        private static readonly Vector3 LoOffset = new Vector3(500f, 0f, 0f);

        // Checked against the colliders in the scene files (capsule radius 0.35, height 1.75)
        private static readonly Vector3 StreetSpot = new Vector3(0f, 0f, 0f);
        private static readonly Vector3 StreetLook = new Vector3(0f, 0f, 10f);
        private static readonly Vector3 YardSpot = new Vector3(2f, 0f, 99f);
        private static readonly Vector3 YardLook = new Vector3(7.5f, 0f, 99f);
        private static readonly Vector3 RoomSpot = new Vector3(8.7f, 0f, 99f);
        private static readonly Vector3 RoomLook = new Vector3(10.1f, 0f, 100.68f);
        // Local to the Lò scene
        private static readonly Vector3 LoSpot = new Vector3(0f, 0f, 1.2f);
        private static readonly Vector3 LoLook = new Vector3(-0.5f, 0f, 8.9f);
        private static readonly Vector3 BenchSpot = new Vector3(8f, 0f, 2f);
        private static readonly Vector3 BenchTiSpot = new Vector3(6.4f, 0f, 2f);

        private static readonly Vector3 TiBoothSpot = new Vector3(1.95f, 0f, 65.75f);
        private static readonly Vector3 TiBoothLook = new Vector3(0f, 0f, 64.5f);
        private static readonly Vector3 TiYardSpot = new Vector3(4f, 0f, 99.1f);
        // Right of the bed, so he does not hide the cassette on it
        private static readonly Vector3 TiRoomSpot = new Vector3(10.55f, 0f, 99.6f);
        private static readonly Vector3 TiRoomLook = new Vector3(10.4f, 0f, 100.75f);
        private static readonly Vector3 TuanYardSpot = new Vector3(4.5f, 0f, 100.2f);
        private static readonly Vector3 LinhYardSpot = new Vector3(4.4f, 0f, 97.9f);

        // Outside the shop grille, just in front of Prop_Shop_ChuTam's collider, on the sightline to the bike
        private static readonly Vector3 BikeViewCenter = new Vector3(-2.27f, 1.15f, 72.9f);
        private static readonly Vector3 BikeViewSize = new Vector3(0.05f, 0.7f, 0.7f);

        private readonly Collider[] _overlaps = new Collider[8];

        private GameStateHost _host;
        private FirstPersonController _player;
        private CharacterController _playerBody;

        private string _location;
        private string _sceneId;

        private GameObject _tiSource;
        private GameObject _ti;
        private GameObject _tuan;
        private GameObject _linh;
        private Transform _castRoot;

        private Collider _bikeWindow;

        private bool _loRequested;
        private bool _loReady;
        private bool _placeInLoPending;
        private GameObject _loTiFront;
        private GameObject _loTiBench;
        private GameObject[] _loClass;

        private Canvas _fadeCanvas;
        private Image _fadeImage;
        private float _fadeRemaining;

        public void Initialize(GameStateHost host)
        {
            _host = host;

            host.Runner.OnGoto += HandleGoto;
            host.Runner.OnSceneStarted += HandleSceneChanged;
            host.Runner.OnSceneEnded += HandleSceneChanged;
            host.Runner.OnLineShown += HandleLineShown;
            host.State.OnChanged += HandleStateChanged;
            host.OnWorldReset += HandleWorldReset;
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void Start()
        {
            FindPlayer();
            WireTiBike();
            RefreshCast();
            PreloadIfDue();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            if (_host == null) return;
            _host.Runner.OnGoto -= HandleGoto;
            _host.Runner.OnSceneStarted -= HandleSceneChanged;
            _host.Runner.OnSceneEnded -= HandleSceneChanged;
            _host.Runner.OnLineShown -= HandleLineShown;
            _host.State.OnChanged -= HandleStateChanged;
            _host.OnWorldReset -= HandleWorldReset;
        }

        private void Update()
        {
            UpdateFade();

            // Safety net: never let Tùng drop out of the world
            if (_player != null && _player.transform.position.y < FallLimit)
            {
                _player.Teleport(StreetSpot, StreetLook);
            }
        }

        // ---------- Story events ----------

        private void HandleGoto(string locationId)
        {
            _location = locationId;
            _sceneId = _host.Runner.CurrentSceneId;
            _placeInLoPending = false;
            FindPlayer();
            RefreshCast();

            switch (locationId)
            {
                case WeekCast.LocationStreet: PlacePlayer(StreetSpot, StreetLook); break;
                case WeekCast.LocationYard: PlacePlayer(YardSpot, YardLook); break;
                case WeekCast.LocationRoom404: PlacePlayer(RoomSpot, RoomLook); break;
                case WeekCast.LocationLo:
                case WeekCast.LocationLoBench:
                    _placeInLoPending = true;
                    RequestLoScene();
                    if (_loReady) PlaceInLo();
                    break;
            }
        }

        // next_id can cross into another scene without SceneStarted, so lines are watched too
        private void HandleLineShown(DialogueLine line, string text) => HandleSceneChanged(_host.Runner.CurrentSceneId);

        private void HandleSceneChanged(string _)
        {
            if (_host.IsResetting) return;
            string sceneId = _host.Runner.CurrentSceneId;
            if (sceneId == _sceneId) return;
            _sceneId = sceneId;
            RefreshCast();
        }

        private void HandleStateChanged(string key)
        {
            RefreshCast();
            PreloadIfDue();
        }

        private void HandleWorldReset()
        {
            _location = null;
            _sceneId = null;
            _placeInLoPending = false;
            _fadeRemaining = 0f;
            if (_fadeCanvas != null) _fadeCanvas.enabled = false;
            RefreshCast();
        }

        // ---------- Placing Tùng ----------

        private void FindPlayer()
        {
            if (_player != null) return;
            _player = FindAnyObjectByType<FirstPersonController>();
            _playerBody = _player != null ? _player.GetComponent<CharacterController>() : null;
        }

        private void PlaceInLo()
        {
            _placeInLoPending = false;
            if (_location == WeekCast.LocationLoBench)
            {
                PlacePlayer(LoOffset + BenchSpot, LoOffset + BenchTiSpot);
            }
            else
            {
                PlacePlayer(LoOffset + LoSpot, LoOffset + LoLook);
            }
        }

        /// <summary>Teleports to the spot, or to the nearest free one around it.</summary>
        private void PlacePlayer(Vector3 spot, Vector3 lookAt)
        {
            if (_player == null || _playerBody == null) return;

            Vector3 target = spot;
            if (!IsSpotFree(spot) && !TryFindNearby(spot, out target))
            {
                target = spot;
                Debug.LogWarning($"[WeekWorld] No free spot around {spot}.", this);
            }

            _player.Teleport(target, lookAt);
            StartFade();
        }

        private bool TryFindNearby(Vector3 spot, out Vector3 found)
        {
            for (int ring = 1; ring <= 2; ring++)
            {
                for (int step = 0; step < 8; step++)
                {
                    found = spot + Quaternion.Euler(0f, step * 45f, 0f) * Vector3.forward * (ring * 0.4f);
                    if (IsSpotFree(found)) return true;
                }
            }
            found = spot;
            return false;
        }

        // Same capsule as DayCycleDirector.IsSpotFree, but Tùng standing there already does not count as an obstacle
        private bool IsSpotFree(Vector3 feet)
        {
            float radius = _playerBody.radius;
            Vector3 bottom = feet + Vector3.up * (radius + 0.25f);
            Vector3 top = feet + Vector3.up * (_playerBody.height - radius);
            int count = Physics.OverlapCapsuleNonAlloc(bottom, top, radius, _overlaps, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (_overlaps[i] != _playerBody) return false;
            }
            return true;
        }

        // ---------- Lò Thầy Chín ----------

        private void PreloadIfDue()
        {
            if (_host.State.GetInt(GameState.Day) >= PreloadFromDay) RequestLoScene();
        }

        private void RequestLoScene()
        {
            if (_loRequested) return;
            _loRequested = true;

            Scene loaded = SceneManager.GetSceneByName(LoSceneName);
            if (loaded.isLoaded)
            {
                SetUpLoScene(loaded);
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(LoSceneName))
            {
                Debug.LogWarning($"[WeekWorld] Scene {LoSceneName} is not in Build Settings; the story goes on without it.", this);
                return;
            }

            SceneManager.LoadSceneAsync(LoSceneName, LoadSceneMode.Additive);
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != LoSceneName || mode != LoadSceneMode.Additive || _loReady) return;
            SetUpLoScene(scene);
        }

        private void SetUpLoScene(Scene scene)
        {
            GameObject hall = null;
            var classmates = new System.Collections.Generic.List<GameObject>();

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Camera cam in root.GetComponentsInChildren<Camera>(true))
                {
                    cam.enabled = false;
                    cam.tag = "Untagged";
                }
                foreach (AudioListener listener in root.GetComponentsInChildren<AudioListener>(true)) listener.enabled = false;
                foreach (Light sun in root.GetComponentsInChildren<Light>(true))
                {
                    if (sun.type == LightType.Directional) sun.enabled = false;
                }

                root.transform.position += LoOffset;
                if (root.name == "LoThayChin_Temp_Root") hall = root;
            }

            if (hall != null)
            {
                foreach (Transform child in hall.transform)
                {
                    if (child.name.StartsWith("CramStudent_") || child.name == "NPC_ThayChin_Podium")
                    {
                        classmates.Add(child.gameObject);
                    }
                    else if (child.name == "NPC_Ti_FrontRowSleeping")
                    {
                        _loTiFront = child.gameObject;
                    }
                }

                if (_loTiFront != null)
                {
                    // Cloned before its first Update, so the rig takes the saved pose as its rest pose
                    _loTiBench = Instantiate(_loTiFront, hall.transform);
                    _loTiBench.name = "NPC_Ti_Bench";
                    _loTiBench.transform.position = LoOffset + BenchTiSpot;
                    _loTiBench.transform.rotation = Quaternion.LookRotation(Vector3.right, Vector3.up);
                    foreach (ArticulatedCharacterRig rig in _loTiBench.GetComponentsInChildren<ArticulatedCharacterRig>(true))
                    {
                        rig.CurrentPose = DailyActivityPose.SittingTea;
                    }
                }

                BuildBenchYard(hall.transform);
            }

            _loClass = classmates.ToArray();
            _loReady = true;
            Physics.SyncTransforms();
            RefreshCast();

            if (_placeInLoPending && WeekCast.IsLoLocation(_location))
            {
                FindPlayer();
                PlaceInLo();
            }
        }

        /// <summary>The noon bench stands outside the hall's side wall, where the saved scene has no ground.</summary>
        private void BuildBenchYard(Transform hall)
        {
            Transform hallFloor = hall.Find("Hall_Floor");
            Renderer floorLook = hallFloor != null ? hallFloor.GetComponent<Renderer>() : null;

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Runtime_BenchYard_Floor";
            ground.transform.SetParent(hall, false);
            ground.transform.localPosition = new Vector3(7.6f, -0.15f, 2f);
            ground.transform.localScale = new Vector3(4.8f, 0.3f, 8f);
            if (floorLook != null) ground.GetComponent<Renderer>().sharedMaterial = floorLook.sharedMaterial;

            // Invisible edges so Tùng cannot walk off the patch
            AddBarrier(hall, new Vector3(10.1f, 1.25f, 2f), new Vector3(0.2f, 2.5f, 8f));
            AddBarrier(hall, new Vector3(7.6f, 1.25f, -2.1f), new Vector3(4.8f, 2.5f, 0.2f));
            AddBarrier(hall, new Vector3(7.6f, 1.25f, 6.1f), new Vector3(4.8f, 2.5f, 0.2f));
        }

        private static void AddBarrier(Transform parent, Vector3 localPosition, Vector3 size)
        {
            var barrier = new GameObject("Runtime_BenchYard_Edge");
            barrier.transform.SetParent(parent, false);
            barrier.transform.localPosition = localPosition;
            barrier.AddComponent<BoxCollider>().size = size;
        }

        // ---------- Cast ----------

        private void RefreshCast()
        {
            if (_host == null) return;
            WeekCastPlan plan = WeekCast.Evaluate(_host.State, _sceneId, _location);

            if (_loReady)
            {
                for (int i = 0; i < _loClass.Length; i++) Show(_loClass[i], !plan.LoNoon);
                Show(_loTiFront, !plan.LoNoon);
                Show(_loTiBench, plan.LoNoon);
            }

            if (plan.Ti != TiPlace.Hidden && _ti == null) _ti = BorrowTi();
            if (_ti != null)
            {
                if (plan.Ti == TiPlace.Booth) Stand(_ti, TiBoothSpot, TiBoothLook);
                else if (plan.Ti == TiPlace.Yard) Stand(_ti, TiYardSpot, YardSpot);
                else if (plan.Ti == TiPlace.Room404) Stand(_ti, TiRoomSpot, TiRoomLook);
                Show(_ti, plan.Ti != TiPlace.Hidden);
            }

            if (plan.NeighboursInYard)
            {
                if (_tuan == null) _tuan = CloneActor("Actor_Tuan");
                if (_linh == null) _linh = CloneActor("Actor_Linh");
                if (_tuan != null) Stand(_tuan, TuanYardSpot, YardSpot);
                if (_linh != null) Stand(_linh, LinhYardSpot, YardSpot);
            }
            Show(_tuan, plan.NeighboursInYard);
            Show(_linh, plan.NeighboursInYard);

            // While the bike has nothing to say, its target must not block the ray to Chú Tám
            if (_bikeWindow != null)
            {
                _bikeWindow.enabled = _host.Triggers.CanTrigger(BikeTriggerId, TriggerInput.InteractE);
            }
        }

        private static void Show(GameObject go, bool visible)
        {
            if (go != null && go.activeSelf != visible) go.SetActive(visible);
        }

        private static void Stand(GameObject actor, Vector3 position, Vector3 lookAt)
        {
            Vector3 direction = lookAt - position;
            direction.y = 0f;
            actor.transform.SetPositionAndRotation(position, Quaternion.LookRotation(direction, Vector3.up));
        }

        private Transform CastRoot()
        {
            if (_castRoot == null) _castRoot = new GameObject("WeekCast_Root").transform;
            return _castRoot;
        }

        /// <summary>Takes Tí out of the inactive preview group; the group itself stays off.</summary>
        private GameObject BorrowTi()
        {
            if (_tiSource == null)
            {
                GameObject map = GameObject.Find("TempMap_Root");
                Transform ti = map != null ? map.transform.Find("Hoi34_Actors_Preview/NPC_Ti_BuiVanTien") : null;
                if (ti == null) return null;
                _tiSource = ti.gameObject;
                _tiSource.SetActive(false);
                _tiSource.transform.SetParent(CastRoot(), true);
            }
            return _tiSource;
        }

        // The night-drama actors carry only visuals and their pose rig, so a copy is safe to stand anywhere
        private GameObject CloneActor(string actorName)
        {
            GameObject zone = GameObject.Find("Zone1_Ngo199");
            Transform source = zone != null
                ? zone.transform.Find("Prop_Drama_HaiQuayXe/Vignette_HaiQuayXe_3D/" + actorName)
                : null;
            if (source == null) return null;

            GameObject copy = Instantiate(source.gameObject, CastRoot());
            copy.name = "WeekCast_" + actorName;
            return copy;
        }

        // ---------- Tí's bike ----------

        private void WireTiBike()
        {
            GameObject bike = GameObject.Find("MeshySlot_XeDapHoaBinh_CuaTi");
            if (bike == null || bike.GetComponent<WorldTriggerInteractable>() != null) return;

            Bounds bounds = LocalBounds(bike.transform);
            BoxCollider body = bike.AddComponent<BoxCollider>();
            body.isTrigger = true;
            body.center = bounds.center;
            body.size = bounds.size;

            // The bike is behind the grille, beyond the 3.2 m ray from the alley: add a target on the window
            var view = new GameObject("TiBike_WindowSightline");
            view.transform.position = BikeViewCenter;
            view.transform.SetParent(bike.transform, true);
            view.transform.rotation = Quaternion.identity;
            BoxCollider window = view.AddComponent<BoxCollider>();
            window.isTrigger = true;
            window.size = BikeViewSize;
            _bikeWindow = window;

            bike.AddComponent<WorldTriggerInteractable>()
                .Configure(_host, BikeTriggerId, "Xe đạp Hòa Bình", "Xem", "Soi");
        }

        private static Bounds LocalBounds(Transform root)
        {
            var bounds = new Bounds();
            bool any = false;
            foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.sharedMesh == null) continue;
                Bounds mesh = filter.sharedMesh.bounds;
                for (int corner = 0; corner < 8; corner++)
                {
                    var sign = new Vector3((corner & 1) == 0 ? -1f : 1f, (corner & 2) == 0 ? -1f : 1f, (corner & 4) == 0 ? -1f : 1f);
                    Vector3 point = root.InverseTransformPoint(
                        filter.transform.TransformPoint(mesh.center + Vector3.Scale(mesh.extents, sign)));
                    if (any) bounds.Encapsulate(point);
                    else bounds = new Bounds(point, Vector3.zero);
                    any = true;
                }
            }
            return any ? bounds : new Bounds(new Vector3(0f, 0.5f, 0f), new Vector3(0.6f, 1f, 1.7f));
        }

        // ---------- Fade ----------

        private void StartFade()
        {
            if (_fadeCanvas == null)
            {
                var go = new GameObject("WeekWorld_Fade");
                go.transform.SetParent(transform, false);
                _fadeCanvas = go.AddComponent<Canvas>();
                _fadeCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                _fadeCanvas.sortingOrder = 25; // under the dialogue canvas (30)

                var black = new GameObject("Black");
                black.transform.SetParent(go.transform, false);
                _fadeImage = black.AddComponent<Image>();
                _fadeImage.raycastTarget = false;
                RectTransform rect = _fadeImage.rectTransform;
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }

            _fadeRemaining = FadeSeconds;
            _fadeImage.color = Color.black;
            _fadeCanvas.enabled = true;
        }

        private void UpdateFade()
        {
            if (_fadeRemaining <= 0f) return;
            // Capped, so one long loading frame does not swallow the whole fade
            _fadeRemaining -= Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            _fadeImage.color = new Color(0f, 0f, 0f, Mathf.Clamp01(_fadeRemaining / FadeSeconds * 1.5f));
            if (_fadeRemaining <= 0f) _fadeCanvas.enabled = false;
        }
    }
}
