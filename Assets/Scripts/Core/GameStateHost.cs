using UnityEngine;

namespace SiTu8X.Core
{
    /// <summary>
    /// Thin scene host that owns the plain C# GameHudState instance and exposes it via serialized references.
    /// </summary>
    public sealed class GameStateHost : MonoBehaviour
    {
        [Header("Initial M1 Defaults (variables_8x.csv)")]
        [SerializeField] private int initialMoney = 450000;
        [SerializeField, Range(0, 100)] private int initialHunger = 60;
        [SerializeField, Range(0, 100)] private int initialSpirit = 70;
        [SerializeField] private int initialClockMinutes = 930; // 15:30
        [SerializeField] private int deadlineMinutes = 1020;    // 17:00
        [SerializeField] private bool showDeadline = true;
        [SerializeField] private string initialObjective = "Hỏi đường Bà Ba Trà Đá";

        private GameHudState _hudState;

        public GameHudState HudState
        {
            get
            {
                if (_hudState == null)
                {
                    _hudState = new GameHudState(
                        initialMoney,
                        initialHunger,
                        initialSpirit,
                        initialClockMinutes,
                        deadlineMinutes,
                        showDeadline,
                        initialObjective);
                }
                return _hudState;
            }
        }

        private void Awake()
        {
            _ = HudState;
        }
    }
}
