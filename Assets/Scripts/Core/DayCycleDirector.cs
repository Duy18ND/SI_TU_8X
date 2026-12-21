using SiTu8X.Audio;
using SiTu8X.LivingWorld;
using SiTu8X.Narrative;
using SiTu8X.Player;
using SiTu8X.UI;
using UnityEngine;

namespace SiTu8X.Core
{
    /// <summary>
    /// TM8 + TM9: everything that happens because time passes while Tùng is free to walk.
    /// - Runs the 1:5 clock (stops for dialogue, notebook, inspect, pause, menus: all of them lock movement).
    /// - Applies hunger to the player's legs and starts EVT_FAINT / EVT_COLLAPSE when the body gives up.
    /// - Moves Tùng when those scenes go to Cô Tư's or Bà Ba's stall.
    /// Added to the GameStateHost object at runtime, so the scene file needs no wiring.
    /// </summary>
    public sealed class DayCycleDirector : MonoBehaviour
    {
        private const float SecondsFreeBeforeEvent = 1.5f;
        private const string HungryToast = "Bụng réo rồi. Chỉ đi chậm được thôi, kiếm gì ăn đã.";

        // 0 degrees is the alley side of the NPC
        private static readonly float[] OpenStallDistances = { 1.9f, 2.4f, 3.0f };
        private static readonly float[] OpenStallAngles = { 0f, 35f, -35f, 70f, -70f, 110f, -110f, 180f };

        // Cô Tư's glass cabinet hides her from the alley side, so stand past either end of the counter instead
        private static readonly float[] CounterStallDistances = { 3.0f, 3.6f, 2.4f };
        private static readonly float[] CounterStallAngles = { 90f, -90f, 75f, -75f, 45f, -45f, 0f };

        private GameStateHost _host;
        private FirstPersonController _player;
        private CharacterController _playerBody;
        private InGameHudController _hud;
        private StoryClock _clock;
        private AlleyEveningLife _evening;
        private float _freeSeconds;
        private float _freeSinceRescue = float.MaxValue;
        private bool _wasHungry;

        public void Initialize(GameStateHost host)
        {
            _host = host;
            _player = FindAnyObjectByType<FirstPersonController>();
            _playerBody = _player != null ? _player.GetComponent<CharacterController>() : null;
            _hud = FindAnyObjectByType<InGameHudController>();
            _clock = new StoryClock(host.State);
            _evening = new AlleyEveningLife(_player != null ? _player.transform : null);

            host.Runner.OnGoto += HandleGoto;
            host.Runner.OnSceneEnded += HandleSceneEnded;
            host.OnWorldReset += HandleWorldReset;
        }

        private void OnDestroy()
        {
            if (_host == null) return;
            _host.Runner.OnGoto -= HandleGoto;
            _host.Runner.OnSceneEnded -= HandleSceneEnded;
            _host.OnWorldReset -= HandleWorldReset;
        }

        private void Update()
        {
            if (_host == null || _player == null) return;

            GameState state = _host.State;
            ApplyHunger(state);

            bool isFree = Time.timeScale > 0f && !_player.IsMovementLocked && !_host.Runner.IsRunning;
            if (!isFree)
            {
                _freeSeconds = 0f;
                return;
            }

            _clock.Tick(Time.deltaTime);

            string beat = _evening.Tick(state.GetInt(GameState.Clock));
            if (beat != null) ShowToast(beat);
            if (_evening.IsNewsStarting) GameAudio.Play(Sfx.News);

            _freeSeconds += Time.deltaTime;
            if (_freeSinceRescue < float.MaxValue) _freeSinceRescue += Time.deltaTime;
            if (_freeSeconds < SecondsFreeBeforeEvent || _player.IsStumbling) return;

            string sceneId = SurvivalRules.GetPendingScene(state, _freeSinceRescue);
            if (sceneId != null && _host.Database.HasScene(sceneId))
            {
                _host.Runner.StartScene(sceneId);
            }
        }

        private void ApplyHunger(GameState state)
        {
            bool hungry = SurvivalRules.IsTooHungryToRun(state);
            _player.CanSprint = !hungry;
            _player.SpeedMultiplier = hungry ? SurvivalRules.HungrySpeedMultiplier : 1f;

            if (hungry && !_wasHungry && !_player.IsMovementLocked) ShowToast(HungryToast);
            if (!_player.IsMovementLocked || !hungry) _wasHungry = hungry;
        }

        private void HandleWorldReset()
        {
            _clock.Reset();
            _evening.Reset();
            _freeSeconds = 0f;
            _freeSinceRescue = float.MaxValue;
            _wasHungry = false;
            if (_player != null) _player.CancelStumble();
        }

        private void HandleSceneEnded(string sceneId)
        {
            if (SurvivalRules.IsRescueScene(sceneId)) _freeSinceRescue = 0f;
        }

        private void HandleGoto(string locationId)
        {
            switch (locationId)
            {
                case "LOC_BABA": PlacePlayerBeside("NPC_BaBa_TraDa", OpenStallDistances, OpenStallAngles); break;
                case "LOC_COTU": PlacePlayerBeside("NPC_CoTu_QuanCom", CounterStallDistances, CounterStallAngles); break;
            }
        }

        /// <summary>Stands Tùng near an NPC and facing them, at the first spot where his capsule is not inside anything.</summary>
        private void PlacePlayerBeside(string npcName, float[] distances, float[] angles)
        {
            GameObject npc = GameObject.Find(npcName);
            if (npc == null || _player == null || _playerBody == null) return;

            Vector3 npcPos = npc.transform.position;
            Vector3 towardAlley = new Vector3(npcPos.x > 0f ? -1f : 1f, 0f, 0f);
            float floorY = _host.PlayerSpawnPosition.y;

            for (int d = 0; d < distances.Length; d++)
            {
                for (int a = 0; a < angles.Length; a++)
                {
                    Vector3 offset = Quaternion.Euler(0f, angles[a], 0f) * towardAlley * distances[d];
                    Vector3 spot = new Vector3(npcPos.x + offset.x, floorY, npcPos.z + offset.z);
                    if (!IsSpotFree(spot)) continue;

                    _player.Teleport(spot, npcPos);
                    return;
                }
            }

            Debug.LogWarning($"[DayCycle] No free spot beside {npcName}; player stays where they are.", this);
        }

        private bool IsSpotFree(Vector3 feet)
        {
            float radius = _playerBody.radius;
            Vector3 bottom = feet + Vector3.up * (radius + 0.25f);
            Vector3 top = feet + Vector3.up * (_playerBody.height - radius);
            return !Physics.CheckCapsule(bottom, top, radius, ~0, QueryTriggerInteraction.Ignore);
        }

        private void ShowToast(string message)
        {
            if (_hud != null) _hud.ShowFeedbackToast(message);
        }
    }
}
