using TMPro;
using UnityEngine;
using UnityEngine.UI;

// All coordinates are relative to the center of the game's 1920 x 1080 artwork.
public static class ReachUI
{
    public static readonly Color Cream = new Color32(255, 239, 199, 255);
    public static readonly Color Gold = new Color32(255, 193, 93, 255);
    public static readonly Color Ink = new Color32(45, 23, 22, 255);
    public static TMP_FontAsset Body => Resources.Load<TMP_FontAsset>("Fonts & Materials/Poppins-Regular SDF");
    public static TMP_FontAsset Display => Resources.Load<TMP_FontAsset>("Fonts & Materials/ROADSTORE Dafont SDF");

    public static RectTransform Rect(Transform parent, string name, Vector2 center, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.sizeDelta = size;
        rect.anchoredPosition = center;
        return rect;
    }

    public static RectTransform Overlay(string name, int order)
    {
        var root = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        return Rect(root.transform, "Game viewport", Vector2.zero, scaler.referenceResolution);
    }

    public static Image Box(Transform parent, string name, Vector2 center, Vector2 size, Color color)
    {
        var image = Rect(parent, name, center, size).gameObject.AddComponent<Image>();
        image.raycastTarget = false;
        image.color = color;
        return image;
    }

    public static TextMeshProUGUI Label(Transform parent, string name, string text, Vector2 center,
        Vector2 size, float fontSize, Color color, bool heading = false)
    {
        var label = Rect(parent, name, center, size).gameObject.AddComponent<TextMeshProUGUI>();
        label.raycastTarget = false;
        label.font = heading ? Display : Body;
        label.fontSize = fontSize;
        label.color = color;
        label.alignment = TextAlignmentOptions.Center;
        label.text = text;
        return label;
    }

    public static RectTransform Panel(Transform parent, string name, Vector2 center, Vector2 size)
    {
        var rect = Rect(parent, name, center, size);
        rect.gameObject.AddComponent<BrassFrame>().raycastTarget = false;
        return rect;
    }

    public static Button CreateSign(Transform parent, string text, float y)
    {
        var sign = Box(parent, text, Vector2.zero, Vector2.zero, Color.white);
        sign.raycastTarget = true;
        var button = sign.gameObject.AddComponent<Button>();
        button.targetGraphic = sign;
        Label(sign.transform, "Label", text, Vector2.zero, Vector2.zero, 46, Cream, true);
        Sign(button, y);
        return button;
    }

    public static void Sign(Button button, float y)
    {
        var rect = (RectTransform)button.transform;
        rect.localScale = Vector3.one;
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
        rect.sizeDelta = new Vector2(468, 98);
        rect.anchoredPosition = new Vector2(0, y);
        var hover = button.GetComponent<ButtonHoverEffect>();
        if (hover == null) hover = button.gameObject.AddComponent<ButtonHoverEffect>();
        hover.normalSprite = Resources.Load<Sprite>("UI/ui_button_1");
        hover.hoverSprite = Resources.Load<Sprite>("UI/ui_button_1_hover");
        button.image.sprite = hover.normalSprite;
        button.image.color = Color.white;
        var label = button.GetComponentInChildren<TextMeshProUGUI>(true);
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.localScale = Vector3.one;
        label.rectTransform.sizeDelta = Vector2.zero;
        label.rectTransform.anchoredPosition = new Vector2(6, 1);
        label.font = Display;
        label.margin = Vector4.zero;
        label.enableAutoSizing = false;
        label.fontSize = 46;
        label.color = Cream;
        label.alignment = TextAlignmentOptions.Midline;
        label.raycastTarget = false;
    }

    public static RectTransform Key(Transform parent, string text, Vector2 center, float width = 62)
    {
        var size = new Vector2(width, 56);
        var rect = Box(parent, text + " key", center, size, new Color32(166, 98, 44, 255)).rectTransform;
        Box(rect, "Key face", new Vector2(0, 3), size - new Vector2(0, 6), Cream);
        var glyph = Label(rect, "Key label", text, new Vector2(0, 2), size, 32, Ink);
        glyph.fontStyle = FontStyles.Bold;
        return rect;
    }

    public static void Diamond(Transform parent, Vector2 center, float width, Color color)
    {
        var rect = Box(parent, "Diamond", center, Vector2.one * width, color).rectTransform;
        rect.localRotation = Quaternion.Euler(0, 0, 45);
    }
}
