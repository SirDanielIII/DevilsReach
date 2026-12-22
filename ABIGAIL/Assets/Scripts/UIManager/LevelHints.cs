using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// The original level hints are world-space labels. Keep them at their authored
// landmarks and size the wood behind each one to its wrapped text.
public static class LevelHints
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register()
    {
        SceneManager.sceneLoaded -= StyleHints;
        SceneManager.sceneLoaded += StyleHints;
    }

    static void StyleHints(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "LevelOne" && scene.name != "LevelTwo")
            return;

        var plank = Resources.Load<Sprite>("UI/ui_button_1");
        foreach (var label in Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Exclude))
        {
            if (label.gameObject.scene != scene || label.canvas.renderMode != RenderMode.WorldSpace ||
                string.IsNullOrWhiteSpace(label.text))
                continue;

            StyleHint(label, plank);
        }
    }

    static void StyleHint(TextMeshProUGUI label, Sprite plank)
    {
        label.font = ReachUI.Body;
        label.fontSize = Mathf.Max(.59f, label.fontSize);
        label.fontStyle = FontStyles.Normal;
        label.lineSpacing = -8;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.Normal;
        label.color = ReachUI.Cream;
        label.raycastTarget = false;

        const float width = 8.5f;
        var textSize = label.GetPreferredValues(label.text, width, Mathf.Infinity);
        float height = textSize.y * 1.25f + .68f;
        var center = new Vector2(0, height * .5f - 1.2f);
        var board = ReachUI.Box(label.transform.parent, "Hint board", center,
            new Vector2(10.95f, height), new Color32(189, 173, 171, 255));
        board.sprite = plank;
        board.transform.SetAsFirstSibling();

        // Account for the asymmetric notch in the original plank.
        label.rectTransform.anchoredPosition = center + new Vector2(.27f, .035f * height);
        label.rectTransform.sizeDelta = new Vector2(width, textSize.y + .1f);
    }
}
