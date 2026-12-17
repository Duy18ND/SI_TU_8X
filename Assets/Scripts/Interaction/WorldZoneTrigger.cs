using SiTu8X.Core;
using SiTu8X.Narrative;
using SiTu8X.Player;
using UnityEngine;

namespace SiTu8X.Interaction
{
    /// <summary>
    /// T17: Fires ENTER triggers from triggers_8x.csv when the Player enters a trigger collider (e.g. TRG_GATE).
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class WorldZoneTrigger : MonoBehaviour
    {
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private string triggerId;
        [SerializeField] private float retriggerCooldown = 2.0f;

        private float _nextAllowedTime;

        private void Reset()
        {
            var col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (gameStateHost == null || string.IsNullOrEmpty(triggerId)) return;
            if (Time.unscaledTime < _nextAllowedTime) return;
            if (other.GetComponentInParent<FirstPersonController>() == null) return;

            if (gameStateHost.Triggers.TryFire(triggerId, TriggerInput.EnterZone, gameStateHost.State, gameStateHost.Runner, out _))
            {
                _nextAllowedTime = Time.unscaledTime + retriggerCooldown;
            }
        }
    }
}
