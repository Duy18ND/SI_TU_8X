using System.Collections.Generic;
using SiTu8X.Narrative;
using UnityEngine;

namespace SiTu8X.Core
{
    /// <summary>
    /// Primitive props for the endings, built at runtime so the scene files need no edits:
    /// the dinner tray of D05_E1 in the yard, the noodle tower and certificate of D05_E2 in room 404.
    /// What is out is decided by EndingProps; this class only builds and shows.
    /// </summary>
    public sealed class EndingPropsDirector : MonoBehaviour
    {
        private const string CertificatePath = "Papers/tex_certificate";
        private const string ShaderSourceName = "Ground_Courtyard";

        // The camera looks level from 1.55 m with a 65 degree vertical field of view and the dialogue
        // panel covers the lowest fifth: the tray needs a low stand and about 3 m of distance
        private static readonly Vector3 TrayFoot = new Vector3(4.9f, 0f, 98.45f);
        private const float TrayTop = 0.545f;

        // Far end of the bed (top of the reed mat), seen from the room spot above the dialogue panel
        private static readonly Vector3 TowerFoot = new Vector3(10.5f, 0.5f, 100.75f);
        // Just off the inner face of Wall_404_North (z = 101.25), above the bed
        private static readonly Vector3 CertificateSpot = new Vector3(10.1f, 1.45f, 101.24f);
        private static readonly Vector3 CertificateSize = new Vector3(0.75f, 0.5f, 1f);

        private static readonly Color Aluminium = new Color(0.72f, 0.74f, 0.76f);
        private static readonly Color Wood = new Color(0.36f, 0.23f, 0.12f);
        private static readonly Color Porcelain = new Color(0.93f, 0.92f, 0.86f);
        private static readonly Color Bamboo = new Color(0.78f, 0.6f, 0.32f);
        private static readonly Color Tofu = new Color(0.9f, 0.68f, 0.28f);
        private static readonly Color Greens = new Color(0.25f, 0.45f, 0.16f);
        private static readonly Color Clay = new Color(0.42f, 0.18f, 0.1f);
        private static readonly Color WrapperRed = new Color(0.75f, 0.12f, 0.1f);
        private static readonly Color WrapperOrange = new Color(0.92f, 0.45f, 0.08f);

        private readonly Dictionary<Color, Material> _materials = new Dictionary<Color, Material>();
        private readonly GameObject[] _places = new GameObject[4];
        private readonly GameObject[] _floors = new GameObject[EndingProps.MaxNoodleFloors];

        private GameStateHost _host;
        private Shader _shader;
        private string _location;
        private bool _certificateUp;

        private GameObject _dinner;
        private GameObject _tofuAndSoup;
        private GameObject _teapot;
        private GameObject _spareChopsticks;
        private GameObject _tower;
        private GameObject _certificate;
        private Material _certificateMaterial;
        private bool _certificateMissing;

        public void Initialize(GameStateHost host)
        {
            _host = host;

            host.Runner.OnGoto += HandleGoto;
            host.Runner.OnSceneStarted += HandleSceneChanged;
            host.Runner.OnSceneEnded += HandleSceneChanged;
            host.Runner.OnLineShown += HandleLineShown;
            host.State.OnChanged += HandleSceneChanged;
            host.OnWorldReset += HandleWorldReset;
        }

        private void OnDestroy()
        {
            if (_host != null)
            {
                _host.Runner.OnGoto -= HandleGoto;
                _host.Runner.OnSceneStarted -= HandleSceneChanged;
                _host.Runner.OnSceneEnded -= HandleSceneChanged;
                _host.Runner.OnLineShown -= HandleLineShown;
                _host.State.OnChanged -= HandleSceneChanged;
                _host.OnWorldReset -= HandleWorldReset;
            }

            if (_dinner != null) Destroy(_dinner);
            if (_tower != null) Destroy(_tower);
            if (_certificate != null) Destroy(_certificate);
            foreach (Material material in _materials.Values) Destroy(material);
            _materials.Clear();
            if (_certificateMaterial != null) Destroy(_certificateMaterial);
        }

        private void HandleGoto(string locationId)
        {
            _location = locationId;
            Refresh();
        }

        private void HandleSceneChanged(string _) => Refresh();

        private void HandleLineShown(DialogueLine line, string text) => Refresh();

        private void HandleWorldReset()
        {
            _location = null;
            _certificateUp = false;
            Apply(default);
        }

        private void Refresh()
        {
            if (_host == null || _host.IsResetting) return;
            string sceneId = _host.Runner.CurrentSceneId;
            _certificateUp = EndingProps.CertificateUp(_certificateUp, sceneId, _host.Runner.CurrentLine?.LineId);
            Apply(EndingProps.Evaluate(_host.State, sceneId, _location, _certificateUp));
        }

        private void Apply(EndingPropsPlan plan)
        {
            if (plan.Dinner && _dinner == null) BuildDinner();
            Show(_dinner, plan.Dinner);
            if (plan.Dinner)
            {
                for (int i = 0; i < _places.Length; i++) Show(_places[i], i < plan.Bowls);
                Show(_tofuAndSoup, plan.TofuAndSoup);
                Show(_teapot, plan.Teapot);
                Show(_spareChopsticks, plan.SpareChopsticks);
            }

            if (plan.NoodleFloors > 0 && _tower == null) BuildTower();
            Show(_tower, plan.NoodleFloors > 0);
            for (int i = 0; _tower != null && i < _floors.Length; i++) Show(_floors[i], i < plan.NoodleFloors);

            if (plan.Certificate && _certificate == null && !_certificateMissing) BuildCertificate();
            Show(_certificate, plan.Certificate);
        }

        private static void Show(GameObject go, bool visible)
        {
            if (go != null && go.activeSelf != visible) go.SetActive(visible);
        }

        // ---------- Dinner tray (x points away from Tùng) ----------

        private void BuildDinner()
        {
            _dinner = new GameObject("Ending_Dinner");
            _dinner.transform.position = TrayFoot;
            Transform root = _dinner.transform;

            Cylinder(root, new Vector3(0f, 0.26f, 0f), 0.42f, 0.52f, Wood);
            Cylinder(root, new Vector3(0f, TrayTop - 0.0125f, 0f), 0.76f, 0.025f, Aluminium);

            // Tùng's place first, then the guests'
            var directions = new[] { Vector3.left, Vector3.forward, Vector3.back, Vector3.right };
            for (int i = 0; i < _places.Length; i++)
            {
                _places[i] = Group(root, "Place_" + i);
                Transform place = _places[i].transform;
                Cylinder(place, directions[i] * 0.25f + Vector3.up * (TrayTop + 0.025f), 0.11f, 0.05f, Porcelain);
                Chopsticks(place, directions[i] * 0.34f, Vector3.Cross(Vector3.up, directions[i]));
            }

            _tofuAndSoup = Group(root, "TofuAndSoup");
            Transform food = _tofuAndSoup.transform;
            var plate = new Vector3(-0.07f, TrayTop + 0.008f, 0.09f);
            Cylinder(food, plate, 0.2f, 0.016f, Porcelain);
            for (int i = 0; i < 4; i++)
            {
                var piece = new Vector3((i & 1) == 0 ? -0.033f : 0.033f, 0.025f, (i & 2) == 0 ? -0.033f : 0.033f);
                Box(food, plate + piece, new Vector3(0.055f, 0.035f, 0.055f), Tofu);
            }
            Cylinder(food, new Vector3(0.07f, TrayTop + 0.035f, -0.08f), 0.17f, 0.07f, Porcelain);
            Cylinder(food, new Vector3(0.07f, TrayTop + 0.073f, -0.08f), 0.14f, 0.008f, Greens);

            _teapot = Group(root, "Teapot");
            Transform pot = _teapot.transform;
            var belly = new Vector3(0.17f, TrayTop + 0.055f, 0.17f);
            Cylinder(pot, belly, 0.13f, 0.11f, Clay);
            Cylinder(pot, belly + Vector3.up * 0.065f, 0.07f, 0.02f, Clay);
            Cylinder(pot, belly + Vector3.up * 0.087f, 0.025f, 0.024f, Clay);
            Box(pot, belly + new Vector3(0f, 0.015f, -0.085f), new Vector3(0.025f, 0.025f, 0.07f), Clay)
                .localRotation = Quaternion.Euler(30f, 0f, 0f);
            Box(pot, belly + new Vector3(0f, 0f, 0.08f), new Vector3(0.018f, 0.07f, 0.035f), Clay);

            _spareChopsticks = Group(root, "SpareChopsticks");
            var corner = new Vector3(-0.21f, 0f, -0.21f);
            Chopsticks(_spareChopsticks.transform, corner, Vector3.Cross(Vector3.up, corner.normalized));
        }

        private void Chopsticks(Transform parent, Vector3 centre, Vector3 along)
        {
            Vector3 side = Vector3.Cross(Vector3.up, along) * 0.009f;
            Quaternion rotation = Quaternion.LookRotation(along, Vector3.up);
            var size = new Vector3(0.008f, 0.008f, 0.22f);
            Vector3 height = Vector3.up * (TrayTop + 0.004f);
            Box(parent, centre + height + side, size, Bamboo).localRotation = rotation;
            Box(parent, centre + height - side, size, Bamboo).localRotation = rotation;
        }

        // ---------- Room 404 ----------

        private void BuildTower()
        {
            _tower = new GameObject("Ending_NoodleTower");
            _tower.transform.position = TowerFoot;

            for (int i = 0; i < _floors.Length; i++)
            {
                _floors[i] = Group(_tower.transform, "Floor_" + i);
                Transform pack = _floors[i].transform;
                pack.localPosition = new Vector3(0f, 0.025f + i * 0.05f, 0f);
                pack.localRotation = Quaternion.Euler(0f, -40f + (i % 3 - 1) * 14f, 0f);
                Box(pack, Vector3.zero, new Vector3(0.15f, 0.048f, 0.19f), i % 2 == 0 ? WrapperRed : WrapperOrange);
                Box(pack, Vector3.zero, new Vector3(0.153f, 0.016f, 0.08f), Tofu);
            }
        }

        private void BuildCertificate()
        {
            var texture = Resources.Load<Texture2D>(CertificatePath);
            if (texture == null)
            {
                _certificateMissing = true;
                return;
            }

            _certificateMaterial = new Material(SceneShader()) { mainTexture = texture };
            if (_certificateMaterial.HasProperty("_BaseMap")) _certificateMaterial.SetTexture("_BaseMap", texture);

            // A quad at identity faces -z, into the room
            _certificate = Primitive(PrimitiveType.Quad, null, CertificateSpot, CertificateSize, _certificateMaterial);
            _certificate.name = "Ending_Certificate";
        }

        // ---------- Primitives ----------

        private static GameObject Group(Transform parent, string name)
        {
            var group = new GameObject(name);
            group.transform.SetParent(parent, false);
            return group;
        }

        private Transform Box(Transform parent, Vector3 position, Vector3 size, Color colour) =>
            Primitive(PrimitiveType.Cube, parent, position, size, MaterialFor(colour)).transform;

        // Unity's cylinder is 1 wide and 2 tall
        private void Cylinder(Transform parent, Vector3 position, float diameter, float height, Color colour) =>
            Primitive(PrimitiveType.Cylinder, parent, position, new Vector3(diameter, height * 0.5f, diameter),
                MaterialFor(colour));

        private static GameObject Primitive(PrimitiveType type, Transform parent, Vector3 position, Vector3 size,
            Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            Collider collider = go.GetComponent<Collider>();
            collider.enabled = false; // Destroy only lands at the end of the frame
            Destroy(collider);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }

        private Material MaterialFor(Color colour)
        {
            if (_materials.TryGetValue(colour, out Material material)) return material;

            material = new Material(SceneShader()) { color = colour };
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", colour);
            _materials.Add(colour, material);
            return material;
        }

        /// <summary>The shader the scene already renders with, so the build keeps it and URP draws it.</summary>
        private Shader SceneShader()
        {
            if (_shader != null) return _shader;

            GameObject ground = GameObject.Find(ShaderSourceName);
            Renderer source = ground != null ? ground.GetComponent<Renderer>() : null;
            if (source == null) source = FindAnyObjectByType<MeshRenderer>();
            _shader = source != null && source.sharedMaterial != null
                ? source.sharedMaterial.shader
                : Shader.Find("Universal Render Pipeline/Lit");
            return _shader;
        }
    }
}
