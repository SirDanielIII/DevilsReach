using TMPro;
using UnityEngine;
using UnityEngine.UI;

internal sealed class ChapelHUD
{
    private readonly RectTransform viewport;
    private readonly RectTransform controls;
    private readonly RectTransform preview;
    private readonly TextMeshProUGUI action;
    private readonly TextMeshProUGUI objective;
    public readonly Image fade;

    public ChapelHUD()
    {
        viewport = ReachUI.Overlay("Chapel", 4);
        controls = ReachUI.Panel(viewport, "Light puzzle", new Vector2(0, -411), new Vector2(1828, 188));
        ReachUI.Label(controls, "Location", "The Chapel", new Vector2(-600, 35), new Vector2(530, 66), 55, ReachUI.Gold, true);
        objective = ReachUI.Label(controls, "Objective", "Aim the beam at the blue window.",
            new Vector2(-600, -29), new Vector2(550, 74), 31, ReachUI.Cream);
        ReachUI.Box(controls, "Divider", new Vector2(-293, 0), new Vector2(2, 118), ReachUI.Gold);
        ReachUI.Diamond(controls, new Vector2(-293, 0), 13, ReachUI.Gold);

        Keys(-151, "A", "D");
        Instruction(-151, "Move");
        Keys(119, Spotlight.InteractKey.ToString());
        action = Instruction(119, "Tap to grab");
        Keys(441, "Q", "E");
        Instruction(441, "Hold to rotate");
        Keys(743, "R");
        Instruction(743, "Look outside");

        preview = ReachUI.Panel(viewport, "Return", new Vector2(0, -428), new Vector2(420, 108));
        ReachUI.Key(preview, "R", new Vector2(-138, 0));
        ReachUI.Label(preview, "Return", "Back inside", new Vector2(36, 0), new Vector2(278, 64), 36, ReachUI.Cream);
        preview.gameObject.SetActive(false);
        fade = ReachUI.Box(viewport, "Window Fade", Vector2.zero, new Vector2(1922, 1082), Color.clear);
    }

    private void Keys(float x, string first, string second = null)
    {
        ReachUI.Key(controls, first, new Vector2(x - (second == null ? 0 : 39), 34));
        if (second != null)
            ReachUI.Key(controls, second, new Vector2(x + 39, 34));
    }

    private TextMeshProUGUI Instruction(float x, string text) =>
        ReachUI.Label(controls, text, text, new Vector2(x, -37), new Vector2(292, 60), 33, ReachUI.Cream);

    public void Refresh(bool inside, Spotlight light)
    {
        controls.gameObject.SetActive(inside && !QuitMenuController.isMenuOpen);
        preview.gameObject.SetActive(!inside && !QuitMenuController.isMenuOpen);
        action.text = light.isConnected ? "Tap to release" : "Tap to grab";
        action.color = light.InReach || light.isConnected ? ReachUI.Gold : ReachUI.Cream;
        objective.text = !light.InReach && !light.isConnected
            ? "Walk up to the spotlight."
            : "Aim the beam at the blue window.";
    }

    public void HideControls()
    {
        controls.gameObject.SetActive(false);
        preview.gameObject.SetActive(false);
    }

    public void ShowCaption()
    {
        ReachUI.Box(viewport, "Upper matte", new Vector2(0, 475), new Vector2(1920, 130), Color.black);
        ReachUI.Box(viewport, "Lower matte", new Vector2(0, -475), new Vector2(1920, 130), Color.black);
        ReachUI.Label(viewport, "Window caption", "Looking out the Window", new Vector2(0, -474),
            new Vector2(1300, 85), 55, ReachUI.Cream, true);
        foreach (int side in new[] { -1, 1 })
        {
            ReachUI.Diamond(viewport, new Vector2(396 * side, -475), 13, ReachUI.Gold);
            ReachUI.Box(viewport, "Rule", new Vector2(500 * side, -475), new Vector2(150, 3), ReachUI.Gold);
        }
        fade.transform.SetAsLastSibling();
    }
}
