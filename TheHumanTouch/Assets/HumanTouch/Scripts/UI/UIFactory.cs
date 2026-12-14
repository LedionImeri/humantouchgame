using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace HumanTouch
{
    /// <summary>Palette used across UI and world.</summary>
    public static class Palette
    {
        public static readonly Color OffWhite = new Color(0.90f, 0.89f, 0.86f);
        public static readonly Color Paper = new Color(0.93f, 0.92f, 0.88f);
        public static readonly Color Grey = new Color(0.52f, 0.53f, 0.54f);
        public static readonly Color DarkGrey = new Color(0.16f, 0.17f, 0.18f);
        public static readonly Color Ink = new Color(0.09f, 0.10f, 0.11f);
        public static readonly Color PaleBlue = new Color(0.55f, 0.78f, 0.88f);
        public static readonly Color MutedGreen = new Color(0.42f, 0.70f, 0.50f);
        public static readonly Color Navy = new Color(0.06f, 0.09f, 0.16f);
        public static readonly Color Red = new Color(0.78f, 0.12f, 0.10f);
        public static readonly Color Amber = new Color(0.92f, 0.66f, 0.30f);
    }

    /// <summary>Code-only uGUI construction helpers (no prefabs needed).</summary>
    public static class UIFactory
    {
        private static Sprite white, circle, triangle, diamond, ring;

        public static Sprite White => white != null ? white : (white = MakeSprite(8, (x, y, s) => 1f));
        public static Sprite Circle => circle != null ? circle : (circle = MakeSprite(64, (x, y, s) =>
        {
            float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(s / 2f, s / 2f));
            return Mathf.Clamp01(s / 2f - 1f - d);
        }));
        public static Sprite Ring => ring != null ? ring : (ring = MakeSprite(64, (x, y, s) =>
        {
            float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(s / 2f, s / 2f));
            return Mathf.Clamp01(s / 2f - 1f - d) * Mathf.Clamp01(d - (s / 2f - 7f));
        }));
        public static Sprite Triangle => triangle != null ? triangle : (triangle = MakeSprite(64, (x, y, s) =>
        {
            float fx = (x + 0.5f) / s, fy = (y + 0.5f) / s;
            if (fy < 0.08f || fy > 0.94f) return 0f;
            float half = (0.94f - fy) * 0.52f;
            return Mathf.Clamp01((half - Mathf.Abs(fx - 0.5f)) * s);
        }));
        public static Sprite Diamond => diamond != null ? diamond : (diamond = MakeSprite(64, (x, y, s) =>
        {
            float fx = Mathf.Abs((x + 0.5f) / s - 0.5f), fy = Mathf.Abs((y + 0.5f) / s - 0.5f);
            return Mathf.Clamp01((0.46f - (fx + fy)) * s);
        }));

        private static Sprite MakeSprite(int size, Func<int, int, int, float> alpha)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    px[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(alpha(x, y, size)) * 255));
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        public static void EnsureEventSystem()
        {
            if (UnityEngine.Object.FindAnyObjectByType<EventSystem>() != null) return;
            var go = new GameObject("HT_EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>();
        }

        public static Canvas CreateCanvas(string name, int order, Transform parent = null)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            var c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = order;
            var s = go.AddComponent<CanvasScaler>();
            s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            s.referenceResolution = new Vector2(1920, 1080);
            s.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return c;
        }

        public static RectTransform Rect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return rt;
        }

        /// <summary>Rect anchored at a point with a fixed size.</summary>
        public static RectTransform Box(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        public static RectTransform Stretch(Transform parent, string name) =>
            Rect(parent, name, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        public static Image Image(RectTransform rt, Color color, Sprite sprite = null, bool raycast = false)
        {
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite != null ? sprite : White;
            img.color = color;
            img.raycastTarget = raycast;
            return img;
        }

        public static TextMeshProUGUI Text(RectTransform rt, string text, float size, Color color,
            TextAlignmentOptions align = TextAlignmentOptions.Left, FontStyles style = FontStyles.Normal)
        {
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.fontStyle = style;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.overflowMode = TextOverflowModes.Overflow;
            return t;
        }

        public static Button Button(Transform parent, string name, string label, Vector2 size, UnityAction onClick,
            Color bg, Color fg, Color hover, float fontSize = 30f)
        {
            var rt = Box(parent, name, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size);
            var img = Image(rt, bg, null, true);
            var b = rt.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            var cb = b.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = hover;
            cb.selectedColor = Color.white;
            cb.pressedColor = hover * 0.85f;
            cb.colorMultiplier = 1f;
            cb.fadeDuration = 0.08f;
            b.colors = cb;
            var nav = b.navigation; nav.mode = Navigation.Mode.None; b.navigation = nav;
            var lt = Stretch(rt, "Label");
            lt.offsetMin = new Vector2(24, 0);
            lt.offsetMax = new Vector2(-24, 0);
            Text(lt, label, fontSize, fg, TextAlignmentOptions.Left);
            b.onClick.AddListener(() => AudioManager.Instance?.UI(ProceduralAudio.UIClick, 0.8f));
            if (onClick != null) b.onClick.AddListener(onClick);
            rt.gameObject.AddComponent<UIHoverSound>();
            return b;
        }

        public static TextMeshProUGUI Label(Button b) => b.GetComponentInChildren<TextMeshProUGUI>();

        public static Slider Slider(Transform parent, string name, Vector2 size, float min, float max, float value,
            UnityAction<float> onChange, Color track, Color fill)
        {
            var rt = Box(parent, name, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size);
            var bg = Rect(rt, "Background", new Vector2(0, 0.4f), new Vector2(1, 0.6f), Vector2.zero, Vector2.zero);
            Image(bg, track);
            var fillArea = Rect(rt, "Fill Area", new Vector2(0, 0.4f), new Vector2(1, 0.6f), Vector2.zero, Vector2.zero);
            var fillRt = Rect(fillArea, "Fill", Vector2.zero, new Vector2(0, 1), Vector2.zero, Vector2.zero);
            Image(fillRt, fill);
            var handleArea = Rect(rt, "Handle Slide Area", Vector2.zero, Vector2.one, new Vector2(8, 0), new Vector2(-8, 0));
            var handle = Rect(handleArea, "Handle", Vector2.zero, new Vector2(0, 1), new Vector2(-8, 0), new Vector2(8, 0));
            var hImg = Image(handle, fill, null, true);
            var s = rt.gameObject.AddComponent<Slider>();
            s.fillRect = fillRt;
            s.handleRect = handle;
            s.targetGraphic = hImg;
            s.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            s.minValue = min;
            s.maxValue = max;
            s.value = value;
            var nav = s.navigation; nav.mode = Navigation.Mode.None; s.navigation = nav;
            if (onChange != null) s.onValueChanged.AddListener(onChange);
            return s;
        }

        /// <summary>Horizontal layout row with a label on the left.</summary>
        public static RectTransform Row(Transform parent, string label, float y, float width, float labelSize, Color labelColor, out RectTransform right)
        {
            var row = Box(parent, "Row_" + label, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, y), new Vector2(width, 56));
            var l = Rect(row, "Label", new Vector2(0, 0), new Vector2(0.42f, 1), Vector2.zero, Vector2.zero);
            Text(l, label, labelSize, labelColor, TextAlignmentOptions.Left);
            right = Rect(row, "Control", new Vector2(0.44f, 0), new Vector2(1, 1), Vector2.zero, Vector2.zero);
            return row;
        }
    }
}
