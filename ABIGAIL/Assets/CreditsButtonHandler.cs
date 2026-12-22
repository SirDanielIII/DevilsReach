using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CreditsButtonHandler : MonoBehaviour
{
    public GameObject creditsPanel;
    public GameObject VersionLabel { get; set; }
    private Button[] menuButtons;
    private Button back;

    void Start()
    {
        creditsPanel.SetActive(false);
        menuButtons = transform.parent.GetComponentsInChildren<Button>(true);
    }

    void Update()
    {
        if (creditsPanel.activeSelf && Input.GetKeyDown(KeyCode.Escape))
            ToggleCredits();
    }

    public void ToggleCredits()
    {
        bool opening = !creditsPanel.activeSelf;
        if (opening && back == null) BuildCredits();
        foreach (var button in menuButtons)
            button.interactable = !opening;
        VersionLabel.SetActive(!opening);
        creditsPanel.SetActive(opening);
        EventSystem.current.SetSelectedGameObject(opening ? back.gameObject : gameObject);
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

        ReachUI.Box(card, "Rule", new Vector2(0, -55), new Vector2(1460, 2), new Color32(169, 101, 50, 255));
        ReachUI.Label(card, "Artwork", "Characters and obstacles by Aleeza Balbas     /     Backgrounds by DALL-E",
            new Vector2(0, -113), new Vector2(1560, 65), 33, ReachUI.Cream);
        ReachUI.Label(card, "Sources", "Music, sound and fonts", new Vector2(0, -201),
            new Vector2(1300, 62), 40, ReachUI.Gold, true);
        Link(card, -610, 270, "Fesliyan Studios", "https://www.fesliyanstudios.com/royalty-free-music/downloads-c/western-music/29");
        Link(card, -345, 170, "Uppbeat", "https://uppbeat.io/music/theme/western");
        Link(card, -135, 160, "Pixabay", "https://pixabay.com/music/search/western/");
        Link(card, 142, 334, "Free Music Archive", "https://freemusicarchive.org/genre/Country__Western/");
        Link(card, 452, 246, "Motion Array", "https://motionarray.com/learn/royalty-free-music/royalty-free-western-music/");
        Link(card, 680, 155, "DaFont", "https://www.dafont.com/");

        var sign = ReachUI.Box(card, "Back", Vector2.zero, Vector2.zero, Color.white);
        sign.raycastTarget = true;
        back = sign.gameObject.AddComponent<Button>();
        back.targetGraphic = sign;
        ReachUI.Label(sign.transform, "Label", "Back", Vector2.zero, Vector2.zero, 46, ReachUI.Cream, true);
        ReachUI.Sign(back, -393);
        back.onClick.AddListener(ToggleCredits);
    }

    private static void Credit(Transform parent, float x, float y, string name, string role)
    {
        ReachUI.Label(parent, "Name", name, new Vector2(x, y), new Vector2(730, 68), 46, ReachUI.Gold, true);
        var text = ReachUI.Label(parent, "Role", role, new Vector2(x, y - 90), new Vector2(735, 104), 33, ReachUI.Cream);
        text.alignment = TextAlignmentOptions.Top;
    }

    private static void Link(Transform parent, float x, float width, string text, string url)
    {
        var label = ReachUI.Label(parent, "Source", text, new Vector2(x, -268), new Vector2(width, 65), 31, Color.white);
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
