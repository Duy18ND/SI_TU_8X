using SiTu8X.Core;
using SiTu8X.Narrative;
using UnityEngine;

namespace SiTu8X.Interaction
{
    /// <summary>
    /// T16/T19/T21: Physical gate or locked door that opens automatically once a schema condition becomes true
    /// (e.g. GateBlocker opens on 'flag:reached_xomtro'; Door404Blocker opens on 'flag:rented_404').
    /// </summary>
    public sealed class ConditionalBlocker : MonoBehaviour
    {
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private string openCondition;
        [SerializeField] private GameObject targetToDisable;

        private void Awake()
        {
            if (gameStateHost != null)
            {
                gameStateHost.OnWorldReset += Evaluate;
            }
        }

        private void OnDestroy()
        {
            if (gameStateHost != null)
            {
                gameStateHost.OnWorldReset -= Evaluate;
            }
        }

        private void OnEnable()
        {
            if (gameStateHost != null)
            {
                gameStateHost.State.OnChanged += HandleStateChanged;
                Evaluate();
            }
        }

        private void OnDisable()
        {
            if (gameStateHost != null && gameStateHost.State != null)
            {
                gameStateHost.State.OnChanged -= HandleStateChanged;
            }
        }

        private void HandleStateChanged(string _) => Evaluate();

        private void Evaluate()
        {
            if (gameStateHost == null || string.IsNullOrEmpty(openCondition)) return;
            bool isOpen = ConditionEvaluator.Evaluate(openCondition, gameStateHost.State);
            GameObject target = targetToDisable != null ? targetToDisable : gameObject;
            if (target.activeSelf == isOpen)
            {
                target.SetActive(!isOpen);
            }
        }
    }
}
