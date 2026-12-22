using TMPro;
using UnityEngine;

public static class ControlsPage
{
    private static readonly Color Brass = new Color32(157, 94, 48, 255);

    public static void Build(Transform parent)
    {
        var card = ReachUI.Panel(parent, "Controls", Vector2.zero, new Vector2(1690, 978));
        ReachUI.Label(card, "Title", "Controls", new Vector2(0, 399),
            new Vector2(600, 102), 78, ReachUI.Cream, true);
        foreach (int side in new[] { -1, 1 })
        {
            ReachUI.Diamond(card, new Vector2(side * 283, 399), 15, ReachUI.Gold);
            ReachUI.Box(card, "Rule", new Vector2(side * 540, 399), new Vector2(452, 2), ReachUI.Gold);
        }

        ReachUI.Box(card, "Divider", Vector2.zero, new Vector2(2, 614), Brass);
        var left = ReachUI.Rect(card, "Adventuring", new Vector2(-406, 0), new Vector2(740, 650));
        var right = ReachUI.Rect(card, "Puzzles", new Vector2(406, 0), new Vector2(740, 650));

        Section(left, 310, "Movement");
        Directions(left, 245, "Walk (or use arrow keys)");
        Row(left, 176, "Left Shift", 174, "<color=#FFC15D>Hold</color> to sprint");
        Row(left, 107, "Space", 132, "Jump");
        Row(left, 38, "WASD", 136, "Move in caves (or use arrows)");
        Row(left, -31, "R", 62, "Enter or exit caves, use pads");

        Section(left, -96, "Game");
        Row(left, -151, "Space", 132, "Advance dialogue");
        Row(left, -220, "Esc", 94, "Pause or resume");
        Row(left, -289, "F11", 94, "Toggle fullscreen (or <color=#FFC15D>Alt + Enter</color>)");

        Section(right, 310, "Chapel");
        Row(right, 245, Spotlight.InteractKey.ToString(), 62, "<color=#FFC15D>Tap</color> to grab or release the light");
        Directions(right, 176, "Walk to move the spotlight");
        Row(right, 107, "Q", 62, "<color=#FFC15D>Hold</color> to turn counterclockwise");
        Row(right, 38, "E", 62, "<color=#FFC15D>Hold</color> to turn clockwise");
        Row(right, -31, "R", 62, "Look outside or back inside");

        Section(right, -96, "Saloon");
        Directions(right, -151, "Move one view left or right");
        Row(right, -220, "Click", 114, "Break a bottle from the front");
        Row(right, -289, "Space", 132, "Reset all bottles");
    }

    private static void Section(Transform parent, float y, string title)
    {
        var heading = ReachUI.Label(parent, title, title, new Vector2(-177, y),
            new Vector2(380, 60), 44, ReachUI.Gold, true);
        heading.alignment = TextAlignmentOptions.MidlineLeft;
        ReachUI.Box(parent, "Rule", new Vector2(128, y), new Vector2(472, 2), Brass);
    }

    private static void Directions(Transform parent, float y, string action)
    {
        ReachUI.Key(parent, "A", new Vector2(-319, y));
        ReachUI.Key(parent, "D", new Vector2(-245, y));
        Action(parent, y, action);
    }

    private static void Row(Transform parent, float y, string key, float width, string action)
    {
        ReachUI.Key(parent, key, new Vector2(-282, y), width);
        Action(parent, y, action);
    }

    private static void Action(Transform parent, float y, string action)
    {
        var label = ReachUI.Label(parent, "Action", action, new Vector2(91, y),
            new Vector2(548, 58), 31, ReachUI.Cream);
        label.alignment = TextAlignmentOptions.MidlineLeft;
    }
}
