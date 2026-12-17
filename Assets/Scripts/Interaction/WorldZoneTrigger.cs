using SiTu8X.Core;
using SiTu8X.Narrative;
using UnityEngine;

namespace SiTu8X.Interaction
{
    /// <summary>
    /// T17: Trigger volume (Collider.isTrigger = true) that fires TriggerInput.EnterZone in triggers_8x.csv
    /// when the Player walks into the zone (e.g. TRG_INTRO, TRG_GATE).
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class WorldZoneTrigger : MonoBehaviour
    {
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private string triggerId;
        [SerializeField] private float cooldownSeconds = 1.5f;

        private float _nextAllowedTime;

        private void OnTriggerEnter(Collider other)
        {
            if (gameStateHost == null || string.IsNullOrEmpty(triggerId)) return;
            if (Time.unscaledTime < _nextAllowedTime) return;
            if (other.GetComponent<CharacterController>() == null && other.GetComponentInParent<CharacterController>() == null)
            {
                return;
            }

            if (gameStateHost.Triggers.TryExecute(triggerId, TriggerInput.EnterZone, gameStateHost.Runner, out _))
            {
                _nextAllowedTime = Time.unscaledTime + cooldownSeconds;
            }
        }
    }
}
