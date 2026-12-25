using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiTu8X.UI
{
    /// <summary>Small helpers for uGUI built from code, with the colour tokens of UNITY_UI_DESIGN.md §2.</summary>
    public static class RuntimeUi
    {
        public static readonly Color32 Backplate = new Color32(0x14, 0x16, 0x1C, 0xEB);
        public static readonly Color32 Border = new Color32(0xC7, 0x9B, 0x4B, 0xFF);
        public static readonly Color32 TextPrimary = new Color32(0xFA, 0xF5, 0xEB, 0xFF);
        public static readonly Color32 TextMuted = new Color32(0xB8, 0xAF, 0xA2, 0xFF);
        public static readonly Color32 Gold = new Color32(0xF2, 0xC1, 0x4E, 0xFF);
        public static readonly Color32 Warning = new Color32(0xD9, 0x48, 0x3B, 0xFF);
        public static readonly Color32 Good = new Color32(0x48, 0xC7, 0x64, 0xFF);
        public static readonly Color32 Track = new Color32(0x2A, 0x2E, 0x38, 0xFF);

        /// <summary>The project's own TMP font (it has Vietnamese), borrowed from any text already in the scene.</summary>
        public static TMP_FontAsset FindSceneFont()
        {
            TMP_Text[] texts = Resources.FindObjectsOfTypeAll<TMP_Text>(); // includes inactive ones
            TMP_FontAsset fallback = null;
            for (int i = 0; i < texts.Length; i++)
            {
                TMP_FontAsset font = texts[i].font;
                if (font == null) continue;
                if (!font.name.StartsWith("LiberationSans", System.StringComparison.Ordinal)) return font;
                fallback = font;
            }
            return fallback;
        }

        public static GameObject CreateCanvas(string name, Transform parent, int sortingOrder)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            return go;
        }

        /// <summary>A rect anchored and pivoted on one point of its parent.</summary>
        public static RectTransform CreateRect(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        public static Image CreateImage(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color color)
        {
            var image = CreateRect(name, parent, anchor, position, size).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        public static TMP_Text CreateText(string name, Transform parent, TMP_FontAsset font, Vector2 anchor, Vector2 position,
            Vector2 size, float fontSize, Color color)
        {
            var text = CreateRect(name, parent, anchor, position, size).gameObject.AddComponent<TextMeshProUGUI>();
            if (font != null) text.font = font;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            return text;
        }
    }
}
