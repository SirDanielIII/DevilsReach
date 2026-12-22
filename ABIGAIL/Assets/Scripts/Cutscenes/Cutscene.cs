using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Cutscene : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public Animator animator;
    public CharacterDialogue[] characterDialogues;
    public Image characterImage;
    public SceneManagement sceneManager;

    private int currentCharacterIndex;
    private int currentSentenceIndex = -1;
    private bool changingScene;
    private int openingFrame;

    void Start()
    {
        ConfigureDialogueBox();
        openingFrame = Time.frameCount;
        animator.SetBool("IsOpen", true);
        Advance();
    }

    void Update()
    {
        // Do not consume the key that loaded this scene as a second action.
        if (Time.frameCount != openingFrame && Input.GetKeyDown(KeyCode.Space))
            Advance();
    }

    public void Advance()
    {
        if (changingScene || QuitMenuController.isMenuOpen)
            return;

        currentSentenceIndex++;
        while (currentCharacterIndex < characterDialogues.Length)
        {
            var speaker = characterDialogues[currentCharacterIndex];
            if (currentSentenceIndex < speaker.sentences.Length)
            {
                nameText.text = speaker.name;
                characterImage.sprite = speaker.characterSprite;
                dialogueText.text = speaker.sentences[currentSentenceIndex];
                return;
            }

            // Keep the panel open when the next line belongs to another speaker.
            currentCharacterIndex++;
            currentSentenceIndex = 0;
        }

        changingScene = true;
        sceneManager.LoadNextScene();
    }

    void ConfigureDialogueBox()
    {
        // The original slide animation positions the board in a 1920 x 1080 canvas.
        // Grow it upwards, with space for three lines above the curved bottom edge.
        var board = animator.GetComponent<Image>();
        var panel = board.rectTransform;
        panel.sizeDelta = new Vector2(1770, 304);
        panel.pivot = new Vector2(.5f, .44f);
        board.color = new Color32(189, 173, 171, 255);

        var portrait = characterImage.rectTransform;
        portrait.anchorMin = portrait.anchorMax = new Vector2(.5f, 1);
        portrait.pivot = new Vector2(.5f, 0);
        portrait.anchoredPosition = new Vector2(portrait.anchoredPosition.x, -8);

        // Keep the prefab's ROADSTORE heading and its original character illustrations.
        PlaceText(nameText, 230, 31, 900, 60);
        nameText.alignment = TextAlignmentOptions.MidlineLeft;
        nameText.fontSize = 48;
        nameText.color = new Color32(255, 198, 104, 255);

        PlaceText(dialogueText, 230, 91, 1425, 164);
        dialogueText.font = ReachUI.Body;
        dialogueText.alignment = TextAlignmentOptions.TopLeft;
        dialogueText.color = new Color32(255, 244, 218, 255);
        dialogueText.textWrappingMode = TextWrappingModes.Normal;
        dialogueText.lineSpacing = -8;
        dialogueText.fontSizeMin = 32;
        dialogueText.fontSizeMax = 40;
        dialogueText.enableAutoSizing = true;

        var hint = Instantiate(dialogueText, panel);
        hint.name = "Continue hint";
        PlaceText(hint, 1155, 31, 500, 60);
        hint.alignment = TextAlignmentOptions.MidlineRight;
        hint.text = "Press <color=#FFC668>Space</color> to continue";
        hint.fontSize = 30;
        hint.lineSpacing = 0;
    }

    static void PlaceText(TextMeshProUGUI label, float left, float top, float width, float height)
    {
        var rect = label.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
        rect.anchoredPosition = new Vector2(left, -top);
        rect.sizeDelta = new Vector2(width, height);
        label.margin = Vector4.zero;
        label.enableAutoSizing = false;
        label.characterSpacing = 0;
        label.raycastTarget = false;
    }
}


[System.Serializable]
public class CharacterDialogue
{
    public string name;
    public Sprite characterSprite;
    [TextArea(3,10)]
    public string[] sentences;
}
