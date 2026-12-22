using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CameraManager : MonoBehaviour
{
    public Camera mainCamera;
    public Camera leftCamera;
    public Camera rightCamera;
    [SerializeField] private Button dismissButton;
    [SerializeField] private Button continueButton;

    private int view;
    private bool dismissed;
    private RectTransform welcome;
    private RectTransform controls;
    private RectTransform frontHints;
    private RectTransform leftHints;
    private RectTransform rightHints;

    void Start()
    {
        BuildHelp();
        ShowView();
    }

    void Update()
    {
        bool left = Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow);
        bool right = Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow);
        if (left != right)
            Step(left ? -1 : 1);
    }

    public void Step(int direction)
    {
        if (QuitMenuController.isMenuOpen)
            return;

        view = Mathf.Clamp(view + direction, -1, 1);
        ShowView();
    }

    private void ShowView()
    {
        leftCamera.enabled = view < 0;
        mainCamera.enabled = view == 0;
        rightCamera.enabled = view > 0;

        // Keep the instructions opposite the shelves in each side view.
        controls.anchoredPosition = new Vector2(view > 0 ? -700 : 700, 260);
        leftHints.gameObject.SetActive(view < 0);
        frontHints.gameObject.SetActive(view == 0);
        rightHints.gameObject.SetActive(view > 0);
        welcome.gameObject.SetActive(!dismissed && view == 0);
    }

    private void BuildHelp()
    {
        var viewport = ReachUI.Overlay("Saloon", -1);
        var canvas = viewport.GetComponentInParent<Canvas>();
        if (!canvas.TryGetComponent<GraphicRaycaster>(out _))
            canvas.gameObject.AddComponent<GraphicRaycaster>();

        var size = new Vector2(440, 480);
        welcome = ReachUI.Panel(viewport, "Instructions", new Vector2(-700, 260), size);
        Heading(welcome, "The Saloon");
        var goal = ReachUI.Label(welcome, "Goal",
            "Break bottles until each bottle you see from the side matches the colour on its shelf.",
            new Vector2(0, 12), new Vector2(369, 254), 32, ReachUI.Cream);
        goal.lineSpacing = -8;
        PlaceButton(dismissButton, welcome, -167);
        dismissButton.onClick.AddListener(() => {
            dismissed = true;
            welcome.gameObject.SetActive(false);
        });

        controls = ReachUI.Panel(viewport, "Controls", Vector2.zero, size);
        frontHints = ReachUI.Rect(controls, "Front controls", Vector2.zero, size);
        Heading(frontHints, "Front view");
        KeyRow(frontHints, "A", "Look left", 91);
        KeyRow(frontHints, "D", "Look right", 20);
        Note(frontHints, "or use the arrow keys", -43);
        Note(frontHints, "Click a bottle to break it", -104);
        leftHints = SideHints("Left", "D", "Right Arrow");
        rightHints = SideHints("Right", "A", "Left Arrow");
        ReachUI.Key(controls, "Space", new Vector2(-105, -171), 126);
        ReachUI.Label(controls, "Reset", "Reset bottles", new Vector2(76, -171), new Vector2(231, 58), 31, ReachUI.Cream);

        // Keep the puzzle's original control over the Continue button and its click event.
        PlaceButton(continueButton, viewport, -456);
    }

    private RectTransform SideHints(string side, string key, string arrow)
    {
        var hints = ReachUI.Rect(controls, side + " controls", Vector2.zero, controls.sizeDelta);
        Heading(hints, side + " view");
        ReachUI.Label(hints, "Mix", "Each colour is the mix of bottles left on that shelf.",
            new Vector2(0, 58), new Vector2(380, 150), 31, ReachUI.Cream);
        KeyRow(hints, key, "Back to front", -56);
        Note(hints, "or use " + arrow, -114);
        return hints;
    }

    private static void Heading(Transform parent, string text)
    {
        ReachUI.Label(parent, "Title", text, new Vector2(0, 170), new Vector2(390, 70), 48, ReachUI.Gold, true);
    }

    private static void Note(Transform parent, string text, float y)
    {
        ReachUI.Label(parent, "Hint", text, new Vector2(0, y), new Vector2(389, 54), 30, ReachUI.Cream);
    }

    private static void KeyRow(Transform parent, string key, string action, float y)
    {
        ReachUI.Key(parent, key, new Vector2(-131, y));
        var label = ReachUI.Label(parent, action, action, new Vector2(59, y), new Vector2(257, 58), 33, ReachUI.Cream);
        label.alignment = TextAlignmentOptions.Left;
    }

    private static void PlaceButton(Button button, Transform parent, float y)
    {
        var rect = (RectTransform)button.transform;
        rect.SetParent(parent, false);
        rect.localScale = Vector3.one;
        rect.sizeDelta = new Vector2(288, 84);
        rect.anchoredPosition = new Vector2(0, y);
        var label = button.GetComponentInChildren<TextMeshProUGUI>(true);
        label.fontSize = 35;
        label.color = ReachUI.Cream;
        label.alignment = TextAlignmentOptions.Midline;
    }
}
