using System.Collections.Generic;
using SiTu8X.Core;
using SiTu8X.Narrative;
using SiTu8X.Player;
using UnityEngine;

namespace SiTu8X.Audio
{
    public enum Sfx
    {
        Blip,
        Bell,
        HornScooter,
        HornBus,
        Thud,
        Page,
        Coin,
        News
    }

    /// <summary>
    /// T33: every sound of the demo. Added to the GameStateHost object at runtime, so the scene needs no wiring.
    /// Clips are synthesised by Tools/gen_audio.py and loaded from Resources/Audio.
    /// </summary>
    public sealed class GameAudio : MonoBehaviour
    {
        private const float CicadaVolume = 0.16f;
        private const float NightVolume = 0.22f;
        private const float CityVolume = 0.34f;
        private const float FanVolume = 0.32f;
        private const float CassetteVolume = 0.55f;
        private const float NeighboursVolume = 0.6f;
        private const float RainVolume = 0.5f;
        private const float StepLength = 1.9f;
        private const float WallCutoff = 900f;

        // WeekWorldDirector parks Lò Thầy Chín at x = 500: no street outside its walls
        private const float ClassroomMinX = 400f;

        // Behind the wall Room 403 shares with Room 404
        private static readonly Vector3 Room403 = new Vector3(8.6f, 1.2f, 102.6f);

        private static readonly string[] SfxFiles =
            { "blip", "bell", "horn_scooter", "horn_bus", "thud", "page", "coin", "news" };
        private static readonly float[] SfxVolumes = { 0.22f, 0.5f, 0.45f, 0.5f, 0.7f, 0.5f, 0.45f, 0.4f };
        private const float StorySoundVolume = 0.8f;

        private static GameAudio _instance;

        private readonly AudioClip[] _sfx = new AudioClip[SfxFiles.Length];
        private readonly AudioClip[] _steps = new AudioClip[4];
        private readonly AudioSource[] _beds = new AudioSource[7];
        private readonly AmbientFader _fader = new AmbientFader(7);
        private readonly Dictionary<string, AudioClip> _storyClips = new Dictionary<string, AudioClip>();
        // Recorded voice lines by file name; a null entry remembers that no recording exists (no repeated lookups)
        private readonly Dictionary<string, AudioClip> _voiceClips = new Dictionary<string, AudioClip>();

        private GameStateHost _host;
        private DialogueRunner _runner;
        private FirstPersonController _player;
        private AudioSource _cicada;
        private AudioSource _night;
        private AudioSource _city;
        private AudioSource _fan;
        private AudioSource _cassette;
        private AudioSource _neighbours;
        private AudioSource _rain;
        private AudioSource _oneShot;
        private AudioSource _voice;
        private AudioSource _recorded;
        private AudioSource _street;
        private Bounds _room404;
        private bool _hasRoom404;
        private float _walked;
        private int _lastStep;
        private int _lastMoney;
        private int _resetFrame = -1;

        public static void Play(Sfx sfx)
        {
            if (_instance == null) return;
            _instance._oneShot.PlayOneShot(_instance._sfx[(int)sfx], SfxVolumes[(int)sfx]);
        }

        /// <summary>Typing blip of a speaker. Silent while a recorded line of the same slot is speaking.</summary>
        public static void PlayVoice(string speakerId)
        {
            if (_instance == null) return;
            if (_instance._recorded.isPlaying) return;
            _instance._voice.pitch = VoicePitch.For(speakerId) * Random.Range(0.97f, 1.03f);
            _instance._voice.PlayOneShot(_instance._sfx[(int)Sfx.Blip], SfxVolumes[(int)Sfx.Blip]);
        }

        /// <summary>A sound that comes from a place in the street.</summary>
        public static void PlayAt(Sfx sfx, Vector3 position)
        {
            if (_instance == null) return;
            _instance._street.transform.position = position + Vector3.up;
            _instance._street.PlayOneShot(_instance._sfx[(int)sfx], SfxVolumes[(int)sfx]);
        }

        public void Initialize(GameStateHost host)
        {
            _host = host;
            _runner = host.Runner;
            _player = FindAnyObjectByType<FirstPersonController>();
            _instance = this;
            AudioListener.pause = false;

            for (int i = 0; i < SfxFiles.Length; i++) _sfx[i] = LoadClip(SfxFiles[i]);
            for (int i = 0; i < _steps.Length; i++) _steps[i] = LoadClip("step_" + (i + 1));
            foreach (string sound in StorySounds.Names) _storyClips[sound] = LoadClip(sound);

            _cicada = CreateLoop("amb_cicada");
            _night = CreateLoop("amb_night");
            _city = CreateLoop("amb_city");
            _rain = CreateLoop("amb_rain");

            GameObject fanProp = GameObject.Find("Use_FanCoc");
            Vector3 fanPosition = fanProp != null ? fanProp.transform.position : Room403;
            _fan = CreatePlaced("fan", fanPosition, 1.2f, 9f);
            _cassette = CreatePlaced("cassette", Room403, 2f, 20f);
            _neighbours = CreatePlaced("neighbours", Room403, 1.5f, 9f);
            MuffleThroughWall(_cassette);
            MuffleThroughWall(_neighbours);
            _beds[0] = _cicada;
            _beds[1] = _night;
            _beds[2] = _city;
            _beds[3] = _fan;
            _beds[4] = _cassette;
            _beds[5] = _neighbours;
            _beds[6] = _rain;

            _oneShot = CreateSource("OneShot");
            _voice = CreateSource("Voice");
            _recorded = CreateSource("RecordedVoice");
            _street = CreateSource("Street");
            MakeSpatial(_street, 4f, 40f);

            GameObject ceiling = GameObject.Find("Room404_Ceiling260");
            if (ceiling != null && ceiling.TryGetComponent(out Renderer ceilingRenderer))
            {
                _room404 = ceilingRenderer.bounds;
                _hasRoom404 = true;
            }

            _lastMoney = host.State.GetInt(GameState.Money);
            host.State.OnChanged += HandleStateChanged;
            host.OnWorldReset += HandleWorldReset;
            _runner.OnLineShown += HandleLineShown;
            _runner.OnSceneEnded += HandleSceneEnded;
        }

        private void OnDestroy()
        {
            if (_host != null)
            {
                _host.State.OnChanged -= HandleStateChanged;
                _host.OnWorldReset -= HandleWorldReset;
            }
            if (_runner != null)
            {
                _runner.OnLineShown -= HandleLineShown;
                _runner.OnSceneEnded -= HandleSceneEnded;
            }
            if (_instance == this) _instance = null;
            AudioListener.pause = false;
        }

        private void Update()
        {
            if (_host == null || _player == null) return;

            AudioListener.pause = Time.timeScale <= 0f;

            GameState state = _host.State;
            Vector3 position = _player.transform.position;
            int clock = state.GetInt(GameState.Clock);
            bool inOpening = _host.Runner.IsRunning && _host.Runner.CurrentSceneId == GameStateHost.OpeningSceneId;
            bool inClass = position.x > ClassroomMinX;
            SoundMix mix = inOpening ? SoundMix.Opening : SoundMix.At(clock, position.z, inClass || IsInRoom404(position));

            Fade(0, mix.Cicada * CicadaVolume);
            Fade(1, mix.Night * NightVolume);
            Fade(2, inClass ? 0f : mix.City * CityVolume);
            Fade(3, !inOpening && state.HasItem("item_fan") ? FanVolume : 0f);

            bool neighboursAwake = !inOpening && SoundMix.AreNeighboursAwake(clock);
            StoryEffects effects = StoryVfx.Evaluate(state, _runner.CurrentSceneId, _runner.CurrentLine?.LineId, WeekCast.LocationRoom404);
            bool cassettePlays = neighboursAwake && (effects & (StoryEffects.RadioSilent | StoryEffects.PowerCut)) == 0;
            Fade(4, cassettePlays ? CassetteVolume : 0f);
            Fade(5, neighboursAwake ? NeighboursVolume : 0f);

            Fade(6, (effects & StoryEffects.RoofLeak) != 0 ? RainVolume : 0f);

            UpdateSteps();
        }

        private void UpdateSteps()
        {
            float speed = _player.PlanarVelocity.magnitude;
            if (speed < 0.1f)
            {
                _walked = StepLength * 0.6f; // first step lands soon after setting off
                return;
            }

            _walked += speed * Time.deltaTime;
            if (_walked < StepLength) return;

            _walked -= StepLength;
            _lastStep = (_lastStep + Random.Range(1, _steps.Length)) % _steps.Length;
            _oneShot.PlayOneShot(_steps[_lastStep], Random.Range(0.28f, 0.36f));
        }

        private void HandleLineShown(DialogueLine line, string text)
        {
            // The next line replaces whatever recorded voice was still speaking
            _recorded.Stop();

            if (StorySounds.TryGetSound(line.LineId, out string sound) &&
                _storyClips.TryGetValue(sound, out AudioClip clip) && clip != null)
            {
                _oneShot.PlayOneShot(clip, StorySoundVolume);
            }

            if (!string.IsNullOrEmpty(line.VoiceFile))
            {
                AudioClip voice = LoadVoiceClip(line.VoiceFile);
                if (voice != null)
                {
                    _recorded.clip = voice;
                    _recorded.Play();
                }
            }
        }

        private void HandleSceneEnded(string sceneId) => _recorded.Stop();

        private AudioClip LoadVoiceClip(string file)
        {
            if (!_voiceClips.TryGetValue(file, out AudioClip clip))
            {
                // Recordings are optional and not all written yet: a missing one is not an error
                clip = Resources.Load<AudioClip>("Voice/" + file);
                _voiceClips[file] = clip;
            }
            return clip;
        }

        private void HandleStateChanged(string id)
        {
            // "*" is a whole-state reset: the wallet is being set up for a new game, nobody is paying
            if (id == "*") _resetFrame = Time.frameCount;

            int money = _host.State.GetInt(GameState.Money);
            if (money == _lastMoney) return;
            _lastMoney = money;
            bool isSetup = Time.frameCount == _resetFrame || _host.Runner.CurrentSceneId == GameStateHost.OpeningSceneId;
            if (!isSetup) Play(Sfx.Coin);
        }

        /// <summary>
        /// New game / Restart (also from the pause menu, where sounds sit paused): drop every queued horn, bell and
        /// voice blip, unpause the listener and start the beds from silence instead of last game's levels.
        /// </summary>
        private void HandleWorldReset()
        {
            AudioListener.pause = false;
            _oneShot.Stop();
            _voice.Stop();
            _recorded.Stop();
            _street.Stop();

            _fader.Silence();
            for (int i = 0; i < _beds.Length; i++)
            {
                _beds[i].volume = 0f;
                _beds[i].Stop();
            }

            _walked = StepLength * 0.6f;
            _lastMoney = _host.State.GetInt(GameState.Money);
        }

        private bool IsInRoom404(Vector3 position) =>
            _hasRoom404 &&
            position.x > _room404.min.x && position.x < _room404.max.x &&
            position.z > _room404.min.z && position.z < _room404.max.z;

        private void Fade(int bed, float target)
        {
            AudioSource source = _beds[bed];
            source.volume = _fader.Step(bed, target, Time.deltaTime);
            bool shouldPlay = source.volume > 0.001f;
            if (shouldPlay && !source.isPlaying) source.Play();
            else if (!shouldPlay && source.isPlaying) source.Pause();
        }

        private AudioSource CreateLoop(string file)
        {
            AudioSource source = CreateSource(file);
            source.clip = LoadClip(file);
            source.loop = true;
            source.volume = 0f;
            return source;
        }

        private AudioSource CreatePlaced(string file, Vector3 position, float minDistance, float maxDistance)
        {
            AudioSource source = CreateLoop(file);
            source.transform.position = position;
            MakeSpatial(source, minDistance, maxDistance);
            return source;
        }

        private AudioSource CreateSource(string sourceName)
        {
            var child = new GameObject("Audio_" + sourceName);
            child.transform.SetParent(transform, worldPositionStays: false);
            AudioSource source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            return source;
        }

        private static void MakeSpatial(AudioSource source, float minDistance, float maxDistance)
        {
            source.spatialBlend = 1f;
            source.dopplerLevel = 0f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = minDistance;
            source.maxDistance = maxDistance;
        }

        private static void MuffleThroughWall(AudioSource source) =>
            source.gameObject.AddComponent<AudioLowPassFilter>().cutoffFrequency = WallCutoff;

        private static AudioClip LoadClip(string file)
        {
            var clip = Resources.Load<AudioClip>("Audio/" + file);
            if (clip == null) Debug.LogError($"[Audio] Missing Resources/Audio/{file}.wav");
            return clip;
        }
    }
}
