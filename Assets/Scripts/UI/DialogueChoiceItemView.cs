using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SiTu8X.UI
{
    /// <summary>
    /// Single 2004 notebook-paper CHOICE strip ([1]..[4]) per UNITY_UI_DESIGN.md §4.3 & §5.2.
    /// Hover/focus shifts -6px left over 90ms (unscaled) and reveals the 6px Stamp_Red left accent bar.
    /// </summary>
    public sealed class DialogueChoiceItemView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private static readonly Color32 ColorIdle = new Color32(0xF4, 0xEB, 0xD9, 0xFA);   // Paper_Base
        private static readonly Color32 ColorHover = new Color32(0xFF, 0xF9, 0xEC, 0xFF);  // Paper_Hover
        private static readonly Color32 ColorAccent = new Color32(0xC8, 0x37, 0x2D, 0xFF); // Stamp_Red

        private const float SlideOffsetX = -6f;
        private const float SlideDuration = 0.09f;

        [SerializeField] private Button button;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Image accentBarImage;
        [SerializeField] private RectTransform slideContainer;
        [SerializeField] private TMP_Text labelText;

        private Action<int> _onSelect;
        private int _displayIndex;
        private bool _isHovered;
        private float _hoverProgress;

        private void Awake()
        {
            if (button != null)
            {
                button.onClick.AddListener(HandleClick);
            }
        }

        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(HandleClick);
            }
        }

        private void OnDisable()
        {
            _isHovered = false;
            _hoverProgress = 0f;
            ApplyVisuals(0f);
        }

        private void Update()
        {
            float target = _isHovered ? 1f : 0f;
            if (Mathf.Approximately(_hoverProgress, target))
            {
                return;
            }

            float step = Time.unscaledDeltaTime / SlideDuration;
            _hoverProgress = Mathf.MoveTowards(_hoverProgress, target, step);
            ApplyVisuals(_hoverProgress);
        }

        public void Bind(int displayIndex, string text, Action<int> onSelect)
        {
            _displayIndex = displayIndex;
            _onSelect = onSelect;
            _isHovered = false;
            _hoverProgress = 0f;

            if (labelText != null)
            {
                labelText.text = $"<b>[{displayIndex + 1}]</b>  {text}";
            }

            ApplyVisuals(0f);
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            _onSelect = null;
            gameObject.SetActive(false);
        }

        public void OnPointerEnter(PointerEventData eventData) => _isHovered = true;
        public void OnPointerExit(PointerEventData eventData) => _isHovered = false;

        private void HandleClick()
        {
            _onSelect?.Invoke(_displayIndex);
        }

        private void ApplyVisuals(float t)
        {
            if (backgroundImage != null)
            {
                backgroundImage.color = Color32.Lerp(ColorIdle, ColorHover, t);
            }

            if (accentBarImage != null)
            {
                Color32 c = ColorAccent;
                c.a = (byte)Mathf.RoundToInt(Mathf.Lerp(70f, 255f, t));
                accentBarImage.color = c;
            }

            if (slideContainer != null)
            {
                Vector2 pos = slideContainer.anchoredPosition;
                pos.x = Mathf.Lerp(0f, SlideOffsetX, t);
                slideContainer.anchoredPosition = pos;
            }
        }
    }
}
