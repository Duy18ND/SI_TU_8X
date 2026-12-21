using SiTu8X.Narrative;
using UnityEngine;

namespace SiTu8X.LivingWorld
{
    /// <summary>
    /// TM9 (STORY_IDEAS E4): Ngõ 199 by the hour. Kids go home at 17:30 (only while the player is not close
    /// enough to see them vanish), then dinner smoke at 18:00 and the news jingle at 19:00.
    /// </summary>
    public sealed class AlleyEveningLife
    {
        private const float HideDistance = 14f;

        private static readonly string[] KidSpotNames =
        {
            "Spot3_TreConDaCau_Ngach12",
            "Spot4_TreConLoCo_OAnQuan_BanBi",
            "Spot5_TreConTronTim_GocBang",
            "Hider_BehindWaterTank"
        };

        private readonly Transform _player;
        private readonly GameObject[] _kidSpots = new GameObject[KidSpotNames.Length];
        private int _lastClock = -1;

        /// <summary>True on the tick that returned the 19:00 news line.</summary>
        public bool IsNewsStarting { get; private set; }

        public AlleyEveningLife(Transform player)
        {
            _player = player;
            for (int i = 0; i < KidSpotNames.Length; i++)
            {
                _kidSpots[i] = GameObject.Find(KidSpotNames[i]);
            }
        }

        public void Reset()
        {
            _lastClock = -1;
            for (int i = 0; i < _kidSpots.Length; i++)
            {
                if (_kidSpots[i] != null) _kidSpots[i].SetActive(true);
            }
        }

        /// <summary>Returns the line to show when a beat has just passed, otherwise null.</summary>
        public string Tick(int clock)
        {
            UpdateKids(AlleyEveningBeats.AreKidsOut(clock));

            IsNewsStarting = false;
            if (clock == _lastClock) return null;
            int beat = _lastClock < 0 ? -1 : AlleyEveningBeats.GetCrossedBeat(_lastClock, clock);
            _lastClock = clock;
            IsNewsStarting = beat == AlleyEveningBeats.NewsHour;

            switch (beat)
            {
                case AlleyEveningBeats.KidsCalledHome: return "Tiếng gọi từ trong ngõ: \"Cu Bi! Về tắm rồi ăn cơm!\"";
                case AlleyEveningBeats.DinnerSmoke: return "Mùi cơm mới lẫn khói bếp than tổ ong.";
                case AlleyEveningBeats.NewsHour: return "Nhạc hiệu thời sự vọng ra từ mấy nhà cùng một lúc.";
                default: return null;
            }
        }

        private void UpdateKids(bool shouldBeOut)
        {
            for (int i = 0; i < _kidSpots.Length; i++)
            {
                GameObject spot = _kidSpots[i];
                if (spot == null || spot.activeSelf == shouldBeOut) continue;

                if (_player != null)
                {
                    Vector3 delta = spot.transform.position - _player.position;
                    delta.y = 0f;
                    if (delta.sqrMagnitude < HideDistance * HideDistance) continue;
                }
                spot.SetActive(shouldBeOut);
            }
        }
    }
}
