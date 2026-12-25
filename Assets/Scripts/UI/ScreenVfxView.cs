using SiTu8X.Core;
using SiTu8X.Narrative;
using UnityEngine;
using UnityEngine.UI;

namespace SiTu8X.UI
{
    /// <summary>
    /// Screen-space story effects: the power cut, one soft lightning flash, calendar scraps and the certificate's confetti.
    /// Lightning is a single dim flash on purpose, to stay safe for photosensitive players.
    /// </summary>
    public sealed class ScreenVfxView : MonoBehaviour
    {
        private const int ScrapCount = 26;
        private const int CalendarScraps = 12;
        private const float Gravity = 900f;
        private const float DarkAlpha = 0.86f;
        private const float DarkPerSecond = 6f;
        private const float FlashAlpha = 0.3f;
        private const float FlashSeconds = 0.5f;

        private static readonly Color Paper = new Color(0.96f, 0.93f, 0.84f);
        private static readonly Color CalendarRed = new Color(0.78f, 0.16f, 0.13f);
        private static readonly Color[] ConfettiColors =
        {
            new Color(0.85f, 0.18f, 0.15f), new Color(0.96f, 0.76f, 0.24f), new Color(0.3f, 0.65f, 0.35f), Paper
        };

        private struct Scrap
        {
            public RectTransform Rect;
            public Image Image;
            public Vector2 Velocity;
            public float Spin;
            public float Life;
        }

        private readonly Scrap[] _scraps = new Scrap[ScrapCount];

        private GameStateHost _host;
        private Canvas _behindCanvas;
        private Canvas _frontCanvas;
        private Image _dark;
        private Image _flash;
        private float _darkTarget;
        private float _flashLeft;
        private bool _scrapsFlying;

        public void Initialize(GameStateHost host)
        {
            _host = host;
            host.Runner.OnLineShown += HandleLineShown;
            host.Runner.OnSceneEnded += HandleSceneEnded;
            host.OnWorldReset += HandleWorldReset;
        }

        private void OnDestroy()
        {
            if (_host == null) return;
            _host.Runner.OnLineShown -= HandleLineShown;
            _host.Runner.OnSceneEnded -= HandleSceneEnded;
            _host.OnWorldReset -= HandleWorldReset;
        }

        private void HandleLineShown(DialogueLine line, string text)
        {
            StoryEffects effects = StoryVfx.Evaluate(_host.State, _host.Runner.CurrentSceneId, line.LineId, null);
            SetDark((effects & StoryEffects.PowerCut) != 0);

            switch (StoryVfx.BurstFor(line.LineId))
            {
                case StoryBurst.Lightning: Flash(); break;
                case StoryBurst.PaperScraps: Throw(CalendarScraps, false); break;
                case StoryBurst.Confetti: Throw(ScrapCount, true); break;
            }
        }

        private void HandleSceneEnded(string sceneId) => SetDark(false);

        private void HandleWorldReset()
        {
            _darkTarget = 0f;
            _flashLeft = 0f;
            _scrapsFlying = false;
            if (_behindCanvas == null) return;
            SetAlpha(_dark, 0f);
            SetAlpha(_flash, 0f);
            for (int i = 0; i < _scraps.Length; i++) _scraps[i].Image.enabled = false;
            _behindCanvas.enabled = false;
            _frontCanvas.enabled = false;
        }

        private void Update()
        {
            if (_behindCanvas == null) return;
            float dt = Time.deltaTime; // stands still with the pause menu

            if (_behindCanvas.enabled)
            {
                float alpha = Mathf.MoveTowards(_dark.color.a, _darkTarget, DarkPerSecond * dt);
                SetAlpha(_dark, alpha);
                _flashLeft = Mathf.Max(0f, _flashLeft - dt);
                float t = _flashLeft / FlashSeconds;
                SetAlpha(_flash, FlashAlpha * t * t);
                if (alpha <= 0f && _darkTarget <= 0f && _flashLeft <= 0f) _behindCanvas.enabled = false;
            }

            if (_scrapsFlying) MoveScraps(dt);
        }

        private void SetDark(bool dark)
        {
            if (!dark && _behindCanvas == null) return;
            EnsureCanvases();
            _darkTarget = dark ? DarkAlpha : 0f;
            if (dark) _behindCanvas.enabled = true;
        }

        private void Flash()
        {
            EnsureCanvases();
            _flashLeft = FlashSeconds;
            _behindCanvas.enabled = true;
        }

        private void Throw(int count, bool confetti)
        {
            EnsureCanvases();
            for (int i = 0; i < _scraps.Length; i++)
            {
                ref Scrap scrap = ref _scraps[i];
                scrap.Image.enabled = i < count;
                scrap.Life = i < count ? Random.Range(1.6f, 2.4f) : 0f;
                if (i >= count) continue;

                if (confetti)
                {
                    scrap.Rect.anchoredPosition = new Vector2(Random.Range(-700f, 700f), Random.Range(560f, 760f));
                    scrap.Rect.sizeDelta = new Vector2(Random.Range(10f, 18f), Random.Range(16f, 28f));
                    scrap.Velocity = new Vector2(Random.Range(-90f, 90f), Random.Range(-160f, 0f));
                    scrap.Image.color = ConfettiColors[i % ConfettiColors.Length];
                }
                else
                {
                    // Torn off along the top of the page: small bits, one in four from the red band
                    scrap.Rect.anchoredPosition = new Vector2(Random.Range(-260f, 260f), Random.Range(180f, 260f));
                    scrap.Rect.sizeDelta = new Vector2(Random.Range(12f, 34f), Random.Range(8f, 22f));
                    scrap.Velocity = new Vector2(Random.Range(-260f, 260f), Random.Range(120f, 420f));
                    scrap.Image.color = i % 4 == 0 ? CalendarRed : Paper;
                }
                scrap.Spin = Random.Range(-320f, 320f);
                scrap.Rect.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            }
            _scrapsFlying = true;
            _frontCanvas.enabled = true;
        }

        private void MoveScraps(float dt)
        {
            bool any = false;
            for (int i = 0; i < _scraps.Length; i++)
            {
                ref Scrap scrap = ref _scraps[i];
                if (scrap.Life <= 0f) continue;
                scrap.Life -= dt;
                if (scrap.Life <= 0f)
                {
                    scrap.Image.enabled = false;
                    continue;
                }

                any = true;
                scrap.Velocity.y -= Gravity * dt;
                scrap.Velocity *= Mathf.Max(0f, 1f - 1.6f * dt); // paper is light: air slows it
                scrap.Rect.anchoredPosition += scrap.Velocity * dt;
                scrap.Rect.Rotate(0f, 0f, scrap.Spin * dt);
                SetAlpha(scrap.Image, Mathf.Clamp01(scrap.Life * 2.5f));
            }

            if (any) return;
            _scrapsFlying = false;
            _frontCanvas.enabled = false;
        }

        private void EnsureCanvases()
        {
            if (_behindCanvas != null) return;

            // Behind the dialogue canvas (30), over the teleport fade (25)
            GameObject behind = RuntimeUi.CreateCanvas("ScreenVfxBehind", transform, 26);
            _dark = CreateFull("PowerCut", behind.transform, new Color(0.01f, 0.01f, 0.03f, 0f));
            _flash = CreateFull("Lightning", behind.transform, new Color(0.82f, 0.88f, 1f, 0f));

            // Over the dialogue and paper cards (31), under the mini-games (35)
            GameObject front = RuntimeUi.CreateCanvas("ScreenVfxFront", transform, 33);
            for (int i = 0; i < _scraps.Length; i++)
            {
                Image image = RuntimeUi.CreateImage("Scrap", front.transform, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.one, Paper);
                image.enabled = false;
                _scraps[i].Image = image;
                _scraps[i].Rect = image.rectTransform;
            }

            _behindCanvas = behind.GetComponent<Canvas>();
            _frontCanvas = front.GetComponent<Canvas>();
            _behindCanvas.enabled = false;
            _frontCanvas.enabled = false;
        }

        private static Image CreateFull(string objectName, Transform parent, Color color)
        {
            Image image = RuntimeUi.CreateImage(objectName, parent, Vector2.zero, Vector2.zero, Vector2.zero, color);
            RuntimeUi.Stretch(image.rectTransform);
            return image;
        }

        private static void SetAlpha(Graphic graphic, float alpha)
        {
            Color color = graphic.color;
            color.a = alpha;
            graphic.color = color;
        }
    }
}
