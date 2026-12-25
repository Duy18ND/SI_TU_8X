using SiTu8X.Core;
using SiTu8X.Narrative;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiTu8X.UI
{
    /// <summary>
    /// Shows the paper a card talks about (father's note, Bà Ba's ledger, the certificate) with the card's words below.
    /// Sits just above the dialogue canvas and takes no input: E / click still advance the dialogue underneath.
    /// </summary>
    public sealed class PaperCardView : MonoBehaviour
    {
        private const float PaperHeight = 760f;
        private const float PaperMaxWidth = 1300f;

        private GameStateHost _host;
        private DialogueRunner _runner;
        private GameObject _canvas;
        private RawImage _paper;
        private TMP_Text _caption;

        public void Initialize(GameStateHost host)
        {
            _host = host;
            _runner = host.Runner;
            _runner.OnLineShown += HandleLineShown;
            _runner.OnSceneEnded += HandleSceneEnded;
            _host.OnWorldReset += Hide;
        }

        private void OnDestroy()
        {
            if (_runner != null)
            {
                _runner.OnLineShown -= HandleLineShown;
                _runner.OnSceneEnded -= HandleSceneEnded;
            }
            if (_host != null) _host.OnWorldReset -= Hide;
        }

        private void HandleSceneEnded(string _) => Hide();

        private void HandleLineShown(DialogueLine line, string text)
        {
            string paper = CardArt.PaperFor(line.LineId);
            Texture2D texture = paper != null ? Resources.Load<Texture2D>(CardArt.PaperFolder + paper) : null;
            if (texture == null)
            {
                Hide(); // no picture: the plain text card underneath is still there
                return;
            }

            if (_canvas == null) Build();
            float scale = Mathf.Min(PaperHeight / texture.height, PaperMaxWidth / texture.width);
            _paper.texture = texture;
            _paper.rectTransform.sizeDelta = new Vector2(texture.width * scale, texture.height * scale);
            _caption.text = text;
            _canvas.SetActive(true);
        }

        private void Hide()
        {
            if (_canvas != null) _canvas.SetActive(false);
        }

        private void Build()
        {
            _canvas = RuntimeUi.CreateCanvas("PaperCardCanvas", transform, 31);
            var center = new Vector2(0.5f, 0.5f);
            Image back = RuntimeUi.CreateImage("Back", _canvas.transform, center, Vector2.zero, Vector2.zero,
                new Color32(0x0E, 0x0C, 0x0A, 0xFF));
            RuntimeUi.Stretch(back.rectTransform);

            RectTransform rect = RuntimeUi.CreateRect("Paper", _canvas.transform, center, new Vector2(0f, 70f), Vector2.zero);
            rect.localRotation = Quaternion.Euler(0f, 0f, -1.2f);
            _paper = rect.gameObject.AddComponent<RawImage>();
            _paper.raycastTarget = false;

            TMP_FontAsset font = RuntimeUi.FindSceneFont();
            _caption = RuntimeUi.CreateText("Caption", _canvas.transform, font, center, new Vector2(0f, -400f),
                new Vector2(1500f, 90f), 32f, RuntimeUi.TextPrimary);
            TMP_Text hint = RuntimeUi.CreateText("Hint", _canvas.transform, font, center, new Vector2(0f, -475f),
                new Vector2(600f, 40f), 20f, RuntimeUi.TextMuted);
            hint.text = "[E] Tiếp";
        }
    }
}
