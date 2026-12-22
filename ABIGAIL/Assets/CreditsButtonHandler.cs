using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CreditsButtonHandler : MonoBehaviour
{
    public GameObject creditsPanel;
    public GameObject VersionLabel { get; private set; }
    public GameObject ControlsPanel { get; private set; }
    private Button[] menuButtons;
    private Button controlsButton;
    private Button creditsBack;
    private Button controlsBack;

    public void Initialize(Button[] choices, Button controls, GameObject version)
    {
        menuButtons = choices;
        VersionLabel = version;
        controlsButton = controls;
        controlsButton.onClick.AddListener(ToggleControls);
        creditsPanel.SetActive(false);
        var shade = ReachUI.Box(transform.parent, "Controls page", Vector2.zero, Vector2.zero,
            new Color32(27, 12, 23, 195));
        shade.raycastTarget = true;
        shade.rectTransform.anchorMin = Vector2.zero;
        shade.rectTransform.anchorMax = Vector2.one;
        ControlsPanel = shade.gameObject;
        ControlsPanel.SetActive(false);
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (creditsPanel.activeSelf) ToggleCredits();
        else if (ControlsPanel.activeSelf) ToggleControls();
    }

    public void ToggleControls()
    {
        if (controlsBack == null)
        {
            ControlsPage.Build(ControlsPanel.transform);
            controlsBack = ReachUI.CreateSign(ControlsPanel.transform, "Back", -393);
            controlsBack.onClick.AddListener(ToggleControls);
        }
        TogglePage(ControlsPanel, controlsBack, controlsButton.gameObject);
    }

    public void ToggleCredits()
    {
        if (creditsBack == null)
        {
            BuildCredits();
            creditsBack = ReachUI.CreateSign(creditsPanel.transform, "Back", -393);
            creditsBack.onClick.AddListener(ToggleCredits);
        }
        TogglePage(creditsPanel, creditsBack, gameObject);
    }

    private void TogglePage(GameObject page, Button back, GameObject opener)
    {
        bool opening = !page.activeSelf;
        foreach (var button in menuButtons)
            button.interactable = !opening;
        VersionLabel.SetActive(!opening);
        page.SetActive(opening);
        EventSystem.current.SetSelectedGameObject(opening ? back.gameObject : opener);
    }

    private void BuildCredits()
    {
        foreach (Transform legacy in creditsPanel.transform)
            legacy.gameObject.SetActive(false);
        creditsPanel.transform.SetAsLastSibling();
        var shade = creditsPanel.GetComponent<Image>();
        shade.sprite = null;
        shade.color = new Color32(27, 12, 23, 195);
        shade.raycastTarget = true;
        var card = ReachUI.Panel(shade.transform, "Credits", Vector2.zero, new Vector2(1690, 978));
        ReachUI.Label(card, "Title", "Credits", new Vector2(0, 390),
            new Vector2(600, 102), 78, ReachUI.Cream, true);
        foreach (int side in new[] { -1, 1 })
        {
            ReachUI.Diamond(card, new Vector2(side * 241, 390), 15, ReachUI.Gold);
            ReachUI.Box(card, "Rule", new Vector2(side * 505, 390), new Vector2(468, 2), ReachUI.Gold);
        }

        Credit(card, -392, 272, "Joel Mills",
            "Game design, programming, platforming,\nenemies, saves and game flow");
        Credit(card, 392, 272, "Ethan Goldberg",
            "Game design, programming, platforming,\npuzzles, cutscenes and writing");
        Credit(card, -392, 76, "Daniel Zhuo", "Game design, art and programming");
        Credit(card, 392, 76, "Daniel Frankel", "Game design, sound effects and music");

        ReachUI.Box(card, "Rule", new Vector2(0, -43), new Vector2(1460, 2), new Color32(169, 101, 50, 255));
        ReachUI.Label(card, "Programming fixes", "Additional programming fixes for v1.0.2 by Daniel Zhuo and Codex",
            new Vector2(0, -92), new Vector2(1560, 62), 33, ReachUI.Cream);
        ReachUI.Label(card, "Artwork", "Characters and obstacles by Aleeza Balbas     /     Backgrounds by DALL-E",
            new Vector2(0, -146), new Vector2(1560, 62), 33, ReachUI.Cream);
        ReachUI.Label(card, "Sources", "Music, sound and fonts", new Vector2(0, -222),
            new Vector2(1300, 62), 40, ReachUI.Gold, true);
        Link(card, -610, 270, "Fesliyan Studios", "https://www.fesliyanstudios.com/royalty-free-music/downloads-c/western-music/29");
        Link(card, -345, 170, "Uppbeat", "https://uppbeat.io/music/theme/western");
        Link(card, -135, 160, "Pixabay", "https://pixabay.com/music/search/western/");
        Link(card, 142, 334, "Free Music Archive", "https://freemusicarchive.org/genre/Country__Western/");
        Link(card, 452, 246, "Motion Array", "https://motionarray.com/learn/royalty-free-music/royalty-free-western-music/");
        Link(card, 680, 155, "DaFont", "https://www.dafont.com/");

    }

    private static void Credit(Transform parent, float x, float y, string name, string role)
    {
        ReachUI.Label(parent, "Name", name, new Vector2(x, y), new Vector2(730, 68), 46, ReachUI.Gold, true);
        var text = ReachUI.Label(parent, "Role", role, new Vector2(x, y - 90), new Vector2(735, 104), 33, ReachUI.Cream);
        text.alignment = TextAlignmentOptions.Top;
    }

    private static void Link(Transform parent, float x, float width, string text, string url)
    {
        var label = ReachUI.Label(parent, "Source", text, new Vector2(x, -282), new Vector2(width, 65), 31, Color.white);
        label.fontStyle = FontStyles.Underline;
        label.raycastTarget = true;
        var link = label.gameObject.AddComponent<Button>();
        link.targetGraphic = label;
        var colors = link.colors;
        colors.normalColor = ReachUI.Cream;
        colors.highlightedColor = colors.selectedColor = ReachUI.Gold;
        link.colors = colors;
        link.onClick.AddListener(() => Application.OpenURL(url));
    }
}
