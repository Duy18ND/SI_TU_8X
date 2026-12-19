using SiTu8X.Core;
using UnityEngine;

namespace SiTu8X.Interaction
{
    /// <summary>
    /// T23: Makes Room 404's cockroach physically dart to new corners on roach_tries 1 & 2,
    /// then tuck under the bed corner once roach_tries reaches 3 ("Thôi. Coi như bạn cùng phòng.").
    /// Resets cleanly to initial position on GameStateHost.OnWorldReset.
    /// </summary>
    public sealed class RoachFleeBehaviour : MonoBehaviour
    {
        [SerializeField] private GameStateHost gameStateHost;
        [SerializeField] private Vector3 initialPos = new Vector3(9.8f, 0.14f, 39.0f);
        [SerializeField] private Vector3 try1Pos = new Vector3(11.5f, 0.14f, 37.6f);
        [SerializeField] private Vector3 try2Pos = new Vector3(8.9f, 0.14f, 34.6f);
        [SerializeField] private Vector3 settledPos = new Vector3(13.9f, 0.10f, 41.4f);

        private void Awake()
        {
            if (gameStateHost != null)
            {
                gameStateHost.State.OnChanged += HandleStateChanged;
                gameStateHost.OnWorldReset += HandleWorldReset;
            }
        }

        private void OnDestroy()
        {
            if (gameStateHost != null)
            {
                if (gameStateHost.State != null)
                {
                    gameStateHost.State.OnChanged -= HandleStateChanged;
                }
                gameStateHost.OnWorldReset -= HandleWorldReset;
            }
        }

        private void HandleWorldReset()
        {
            transform.localPosition = initialPos;
        }

        private void HandleStateChanged(string _)
        {
            if (gameStateHost == null) return;
            int tries = gameStateHost.State.GetInt("roach_tries");
            if (tries <= 0) transform.localPosition = initialPos;
            else if (tries == 1) transform.localPosition = try1Pos;
            else if (tries == 2) transform.localPosition = try2Pos;
            else transform.localPosition = settledPos;
        }
    }
}
