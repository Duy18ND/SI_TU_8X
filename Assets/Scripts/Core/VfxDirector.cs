using System.Collections.Generic;
using SiTu8X.Narrative;
using SiTu8X.Player;
using UnityEngine;

namespace SiTu8X.Core
{
    /// <summary>
    /// Particle effects built at runtime, so the scene files need no edits:
    /// kitchen steam, falling leaves, insects round the street lamps, dust in the daylight, roof leaks, the cassette.
    /// What is on is decided by StoryVfx; screen-space effects are ScreenVfxView's.
    /// </summary>
    public sealed class VfxDirector : MonoBehaviour
    {
        // Always included in builds (GraphicsSettings) and drawn by URP; respects particle colour and alpha
        private const string ParticleShader = "Sprites/Default";
        private const string LampRootName = "NightStreetLamp_Light";
        private const float VisibleDistance = 28f;
        private const float RefreshSeconds = 0.25f;

        // Anchors read from Ngo199.unity (Lò Thầy Chín is parked at x = 500 by WeekWorldDirector)
        private static readonly Vector3 GlassCabinet = new Vector3(4.4f, 1.55f, 45.5f);
        private static readonly Vector3 BanyanCanopy = new Vector3(-4.6f, 4.4f, 20.6f);
        private static readonly Vector3 Room404Centre = new Vector3(9.37f, 1.35f, 99f);
        private static readonly Vector3 ClassCentre = new Vector3(500f, 1.7f, 4f);
        // Far side of the bed: nearer drops would land behind the dialogue panel
        private static readonly Vector3 LeakOverPillow = new Vector3(10.2f, 2.54f, 101f);
        private static readonly Vector3 LeakOverOutline = new Vector3(10.8f, 2.54f, 100.75f);
        private const float BedTop = 0.51f;
        private static readonly Vector3 RadioFoot = new Vector3(10.5f, 0.505f, 100.75f);
        private static readonly Vector3 DinnerSoup = new Vector3(4.97f, 0.64f, 98.37f);

        private sealed class Ambient
        {
            public ParticleSystem System;
            public Light Lamp;
            public int Kind;
        }

        private const int Kitchen = 0;
        private const int Leaves = 1;
        private const int Dust = 2;
        private const int Insects = 3;

        private readonly List<Ambient> _ambient = new List<Ambient>();

        private GameStateHost _host;
        private Transform _root;
        private Transform _player;
        private Texture2D _dotTexture;
        private Material _dotMaterial;
        private ParticleSystem[] _leaks;
        private ParticleSystem _dinnerSteam;
        private ParticleSystem _music;
        private GameObject _radio;
        private readonly List<Material> _radioMaterials = new List<Material>();
        private string _location;
        private float _untilRefresh;

        public void Initialize(GameStateHost host)
        {
            _host = host;
            host.Runner.OnGoto += HandleGoto;
            host.Runner.OnLineShown += HandleLineShown;
            host.Runner.OnSceneEnded += HandleSceneEnded;
            host.OnWorldReset += HandleWorldReset;
        }

        private void Start()
        {
            Shader shader = Shader.Find(ParticleShader);
            if (_host == null || shader == null)
            {
                Debug.LogWarning($"[Vfx] Shader {ParticleShader} is missing; the game goes on without particles.", this);
                return;
            }

            var player = FindAnyObjectByType<FirstPersonController>();
            _player = player != null ? player.transform : null;
            _dotTexture = CreateSoftDot();
            _dotMaterial = new Material(shader) { mainTexture = _dotTexture };
            _root = new GameObject("Vfx_Root").transform;

            _ambient.Add(new Ambient { Kind = Kitchen, System = CreateSteam("KitchenSteam", GlassCabinet, new Vector3(0.4f, 0.05f, 2.4f), 5f) });
            _ambient.Add(new Ambient { Kind = Leaves, System = CreateLeaves() });
            _ambient.Add(new Ambient { Kind = Dust, System = CreateDust("Dust_Room404", Room404Centre, new Vector3(3.2f, 2f, 4f), 7f) });
            _ambient.Add(new Ambient { Kind = Dust, System = CreateDust("Dust_Class", ClassCentre, new Vector3(9f, 2.4f, 9f), 14f) });

            GameObject lamps = FindLampRoot();
            if (lamps != null)
            {
                foreach (Light lamp in lamps.GetComponentsInChildren<Light>(true))
                {
                    _ambient.Add(new Ambient { Kind = Insects, Lamp = lamp, System = CreateInsects(lamp.transform.position) });
                }
            }

            RefreshStory();
        }

        private void OnDestroy()
        {
            if (_host != null)
            {
                _host.Runner.OnGoto -= HandleGoto;
                _host.Runner.OnLineShown -= HandleLineShown;
                _host.Runner.OnSceneEnded -= HandleSceneEnded;
                _host.OnWorldReset -= HandleWorldReset;
            }

            if (_root != null) Destroy(_root.gameObject);
            if (_dotMaterial != null) Destroy(_dotMaterial);
            if (_dotTexture != null) Destroy(_dotTexture);
            foreach (Material material in _radioMaterials) Destroy(material);
            _radioMaterials.Clear();
        }

        private void Update()
        {
            if (_root == null) return;
            _untilRefresh -= Time.deltaTime;
            if (_untilRefresh > 0f) return;
            _untilRefresh = RefreshSeconds;

            int clock = _host.State.GetInt(GameState.Clock);
            for (int i = 0; i < _ambient.Count; i++)
            {
                Ambient ambient = _ambient[i];
                SetPlaying(ambient.System, IsNear(ambient.System.transform.position) && IsOn(ambient, clock));
            }
        }

        private bool IsNear(Vector3 position) =>
            _player == null || (position - _player.position).sqrMagnitude < VisibleDistance * VisibleDistance;

        private static bool IsOn(Ambient ambient, int clock)
        {
            switch (ambient.Kind)
            {
                case Kitchen: return StoryVfx.IsKitchenHot(clock);
                case Dust: return StoryVfx.HasSunbeams(clock);
                case Insects: return ambient.Lamp != null && ambient.Lamp.isActiveAndEnabled;
                default: return true;
            }
        }

        // ---------- Story ----------

        private void HandleGoto(string locationId)
        {
            _location = locationId;
            RefreshStory();
        }

        private void HandleLineShown(DialogueLine line, string text) => RefreshStory();

        private void HandleSceneEnded(string sceneId) => ApplyStory(StoryEffects.None);

        private void HandleWorldReset()
        {
            _location = null;
            ApplyStory(StoryEffects.None);
            for (int i = 0; i < _ambient.Count; i++)
            {
                _ambient[i].System.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        private void RefreshStory()
        {
            if (_root == null) return;
            DialogueRunner runner = _host.Runner;
            ApplyStory(StoryVfx.Evaluate(_host.State, runner.CurrentSceneId, runner.CurrentLine?.LineId, _location));
        }

        private void ApplyStory(StoryEffects effects)
        {
            if (_root == null) return;

            bool leak = (effects & StoryEffects.RoofLeak) != 0;
            if (leak && _leaks == null)
            {
                _leaks = new[] { CreateLeak(LeakOverPillow, 4.5f), CreateLeak(LeakOverOutline, 3f) };
            }
            for (int i = 0; _leaks != null && i < _leaks.Length; i++) SetPlaying(_leaks[i], leak);

            bool dinner = (effects & StoryEffects.DinnerSteam) != 0;
            if (dinner && _dinnerSteam == null)
            {
                _dinnerSteam = CreateSteam("DinnerSteam", DinnerSoup, new Vector3(0.1f, 0.01f, 0.1f), 4f, 0.45f);
            }
            SetPlaying(_dinnerSteam, dinner);

            bool radio = (effects & StoryEffects.Radio) != 0;
            if (radio && _radio == null) BuildRadio();
            if (_radio != null) _radio.SetActive(radio);
            bool music = (effects & StoryEffects.RadioMusic) != 0;
            if (music && _music == null) _music = CreateMusic();
            SetPlaying(_music, music);
        }

        private static void SetPlaying(ParticleSystem system, bool on)
        {
            if (system == null || system.isEmitting == on) return;
            if (on) system.Play(true);
            else system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        // The lamps are switched off by day, and GameObject.Find skips inactive objects
        private static GameObject FindLampRoot()
        {
            GameObject street = GameObject.Find("Zone1_Ngo199");
            Transform lamps = street != null ? street.transform.Find(LampRootName) : null;
            return lamps != null ? lamps.gameObject : null;
        }

        // ---------- Particle systems ----------

        private ParticleSystem Create(string effectName, Vector3 position, Vector3 box, float perSecond, int max)
        {
            var go = new GameObject("Vfx_" + effectName);
            go.SetActive(false); // playOnAwake must be off before the system wakes up
            go.transform.SetParent(_root, false);
            go.transform.position = position;
            var system = go.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.loop = true;
            main.maxParticles = max;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startSpeed = 0f;

            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = perSecond;

            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = box;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = _dotMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            go.SetActive(true);
            return system;
        }

        // All three axes must use the same curve mode, or Unity rejects the module
        private static void Drift(ParticleSystem system, Vector3 min, Vector3 max)
        {
            ParticleSystem.VelocityOverLifetimeModule velocity = system.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = new ParticleSystem.MinMaxCurve(min.x, max.x);
            velocity.y = new ParticleSystem.MinMaxCurve(min.y, max.y);
            velocity.z = new ParticleSystem.MinMaxCurve(min.z, max.z);
        }

        private static void FadeInOut(ParticleSystem system, float peakAlpha)
        {
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(peakAlpha, 0.25f), new GradientAlphaKey(0f, 1f) });
            ParticleSystem.ColorOverLifetimeModule color = system.colorOverLifetime;
            color.enabled = true;
            color.color = new ParticleSystem.MinMaxGradient(gradient);
        }

        private ParticleSystem CreateSteam(string effectName, Vector3 position, Vector3 box, float perSecond, float size = 1f)
        {
            ParticleSystem system = Create(effectName, position, box, perSecond, 24);
            ParticleSystem.MainModule main = system.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.8f, 3f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.18f * size, 0.34f * size);
            main.startColor = new Color(0.93f, 0.92f, 0.9f);
            Drift(system, new Vector3(-0.05f, 0.22f, -0.05f) * size, new Vector3(0.08f, 0.42f, 0.05f) * size);
            FadeInOut(system, 0.16f);

            ParticleSystem.SizeOverLifetimeModule grow = system.sizeOverLifetime;
            grow.enabled = true;
            grow.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.5f, 1f, 1.7f));
            return system;
        }

        private ParticleSystem CreateLeaves()
        {
            ParticleSystem system = Create("BanyanLeaves", BanyanCanopy, new Vector3(3.6f, 0.4f, 4f), 0.7f, 10);
            ParticleSystem.MainModule main = system.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(6f, 7.5f);
            main.startSize3D = true;
            main.startSizeX = new ParticleSystem.MinMaxCurve(0.06f, 0.1f);
            main.startSizeY = new ParticleSystem.MinMaxCurve(0.11f, 0.17f);
            main.startSizeZ = 1f;
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.42f, 0.44f, 0.16f), new Color(0.62f, 0.34f, 0.14f));
            Drift(system, new Vector3(-0.1f, -0.62f, -0.15f), new Vector3(0.3f, -0.5f, 0.15f));
            FadeInOut(system, 0.95f);

            ParticleSystem.RotationOverLifetimeModule spin = system.rotationOverLifetime;
            spin.enabled = true;
            spin.z = new ParticleSystem.MinMaxCurve(-1.6f, 1.6f);
            return system;
        }

        private ParticleSystem CreateDust(string effectName, Vector3 position, Vector3 box, float perSecond)
        {
            ParticleSystem system = Create(effectName, position, box, perSecond, 90);
            ParticleSystem.MainModule main = system.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(4f, 7f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.008f, 0.018f);
            main.startColor = new Color(1f, 0.93f, 0.76f);
            Drift(system, new Vector3(-0.04f, -0.03f, -0.04f), new Vector3(0.04f, 0.03f, 0.04f));
            FadeInOut(system, 0.55f);
            return system;
        }

        private ParticleSystem CreateInsects(Vector3 lamp)
        {
            ParticleSystem system = Create("LampInsects", lamp, new Vector3(0.7f, 0.5f, 0.7f), 5f, 14);
            ParticleSystem.MainModule main = system.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.2f, 2.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.014f, 0.026f);
            main.startColor = new Color(1f, 0.92f, 0.7f);
            FadeInOut(system, 0.85f);

            ParticleSystem.NoiseModule noise = system.noise;
            noise.enabled = true;
            noise.strength = 0.7f;
            noise.frequency = 1.6f;
            noise.quality = ParticleSystemNoiseQuality.Low;
            return system;
        }

        private ParticleSystem CreateLeak(Vector3 ceiling, float dropsPerSecond)
        {
            const float gravity = 9.81f;
            float fallSeconds = Mathf.Sqrt(2f * (ceiling.y - BedTop) / gravity);

            ParticleSystem system = Create("RoofLeak", ceiling, new Vector3(0.03f, 0.01f, 0.03f), dropsPerSecond, 12);
            ParticleSystem.MainModule main = system.main;
            main.startLifetime = fallSeconds;
            main.startSize = 0.028f;
            main.startColor = new Color(0.75f, 0.85f, 0.98f, 0.85f);
            main.gravityModifier = gravity / Mathf.Max(0.1f, -Physics.gravity.y);

            var stretch = system.GetComponent<ParticleSystemRenderer>();
            stretch.renderMode = ParticleSystemRenderMode.Stretch;
            stretch.velocityScale = 0.03f;
            stretch.lengthScale = 1f;

            // A drop dies exactly on the bed, where it bursts into a splash
            ParticleSystem splash = Create("RoofLeakSplash", new Vector3(ceiling.x, BedTop, ceiling.z), Vector3.zero, 0f, 40);
            ParticleSystem.MainModule splashMain = splash.main;
            splashMain.startLifetime = new ParticleSystem.MinMaxCurve(0.18f, 0.32f);
            splashMain.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 1.1f);
            splashMain.startSize = new ParticleSystem.MinMaxCurve(0.012f, 0.022f);
            splashMain.startColor = main.startColor;
            splashMain.gravityModifier = 0.6f;
            splash.transform.SetParent(system.transform, true);
            splash.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);

            ParticleSystem.ShapeModule cone = splash.shape;
            cone.shapeType = ParticleSystemShapeType.Cone;
            cone.angle = 55f;
            cone.radius = 0.01f;
            cone.scale = Vector3.one;
            ParticleSystem.EmissionModule burst = splash.emission;
            burst.SetBursts(new[] { new ParticleSystem.Burst(0f, 4, 6) });

            ParticleSystem.SubEmittersModule sub = system.subEmitters;
            sub.enabled = true;
            sub.AddSubEmitter(splash, ParticleSystemSubEmitterType.Death, ParticleSystemSubEmitterProperties.InheritNothing);
            return system;
        }

        private ParticleSystem CreateMusic()
        {
            ParticleSystem system = Create("RadioMusic", RadioFoot + Vector3.up * 0.26f, new Vector3(0.36f, 0.02f, 0.1f), 5f, 20);
            ParticleSystem.MainModule main = system.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.4f, 2.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.05f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.82f, 0.35f), new Color(1f, 0.55f, 0.3f));
            Drift(system, new Vector3(-0.12f, 0.18f, -0.05f), new Vector3(0.12f, 0.4f, 0.05f));
            FadeInOut(system, 0.9f);
            return system;
        }

        // ---------- Props ----------

        private void BuildRadio()
        {
            _radio = new GameObject("Vfx_Radio403");
            _radio.transform.SetParent(_root, false);
            _radio.transform.position = RadioFoot;
            _radio.transform.rotation = Quaternion.Euler(0f, 35f, 0f); // speakers towards Tùng at the door

            // Borrow a lit shader the scene already uses, so the build keeps it
            var sample = FindAnyObjectByType<MeshRenderer>();
            Shader shader = sample != null && sample.sharedMaterial != null ? sample.sharedMaterial.shader : _dotMaterial.shader;
            Material body = RadioMaterial(shader, new Color(0.16f, 0.16f, 0.18f));
            Material metal = RadioMaterial(shader, new Color(0.7f, 0.71f, 0.73f));
            Material red = RadioMaterial(shader, new Color(0.7f, 0.13f, 0.1f));

            AddPart(PrimitiveType.Cube, new Vector3(0f, 0.115f, 0f), new Vector3(0.42f, 0.23f, 0.12f), Quaternion.identity, body);
            Quaternion facing = Quaternion.Euler(90f, 0f, 0f);
            AddPart(PrimitiveType.Cylinder, new Vector3(-0.135f, 0.1f, -0.061f), new Vector3(0.13f, 0.006f, 0.13f), facing, metal);
            AddPart(PrimitiveType.Cylinder, new Vector3(0.135f, 0.1f, -0.061f), new Vector3(0.13f, 0.006f, 0.13f), facing, metal);
            AddPart(PrimitiveType.Cube, new Vector3(0f, 0.1f, -0.062f), new Vector3(0.11f, 0.075f, 0.008f), Quaternion.identity, metal);
            AddPart(PrimitiveType.Cube, new Vector3(0f, 0.2f, -0.062f), new Vector3(0.36f, 0.018f, 0.008f), Quaternion.identity, red);
        }

        private Material RadioMaterial(Shader shader, Color colour)
        {
            var material = new Material(shader) { color = colour };
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", colour);
            _radioMaterials.Add(material);
            return material;
        }

        private void AddPart(PrimitiveType type, Vector3 position, Vector3 size, Quaternion rotation, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            Collider collider = part.GetComponent<Collider>();
            collider.enabled = false; // Destroy only lands at the end of the frame
            Destroy(collider);
            part.transform.SetParent(_radio.transform, false);
            part.transform.localPosition = position;
            part.transform.localRotation = rotation;
            part.transform.localScale = size;
            part.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static Texture2D CreateSoftDot()
        {
            const int size = 32;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            float centre = (size - 1) * 0.5f;
            for (int i = 0; i < pixels.Length; i++)
            {
                float dx = (i % size - centre) / centre;
                float dy = (i / size - centre) / centre;
                float alpha = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                pixels[i] = new Color32(255, 255, 255, (byte)(Mathf.SmoothStep(0f, 1f, alpha) * 255f));
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }
    }
}
