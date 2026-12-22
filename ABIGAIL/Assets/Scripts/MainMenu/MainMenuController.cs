using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private Button newGame;
    [SerializeField] private Button continueGame;
    [SerializeField] private Button credits;
    [SerializeField] private Button quit;

    void Start()
    {
        title.color = ReachUI.Ink;
        title.fontSize = 148;
        title.rectTransform.sizeDelta = new Vector2(1180, 190);
        title.rectTransform.anchoredPosition = new Vector2(0, 391);
        title.alignment = TextAlignmentOptions.Midline;
        title.margin = Vector4.zero;
        title.raycastTarget = false;
        for (int side = -1; side <= 1; side += 2)
        {
            ReachUI.Diamond(transform, new Vector2(side * 550, 391), 22, ReachUI.Ink);
            ReachUI.Box(transform, "Rule", new Vector2(side * 633, 391), new Vector2(105, 4), ReachUI.Ink);
        }

        // Keep the original wood signs and their scene-bound actions.
        int saved = PlayerPrefs.GetInt("SavedScene", 0);
        continueGame.gameObject.SetActive(saved > 0 && saved < SceneManager.sceneCountInBuildSettings);
        if (saved == SceneManager.sceneCountInBuildSettings - 1 && PlayerPrefs.GetInt("GameCompleted") == 1)
            continueGame.GetComponentInChildren<TextMeshProUGUI>().text = "Replay ending";
        var controls = ReachUI.CreateSign(transform, "Controls", 0);
        var choices = new[] { continueGame, newGame, controls, credits, quit };
        int count = 0;
        foreach (var button in choices)
            if (button.gameObject.activeSelf) count++;
        // Keep the first sign below the sun and leave the dark footer clear.
        // The five-button Windows layout has the least space to work with.
        float height = 82 + (5 - count) * 6;
        float y = count == 5 ? -54 : count == 4 ? -67 : -86;
        foreach (var button in choices)
        {
            if (!button.gameObject.activeSelf) continue;
            ReachUI.Sign(button, y);
            ((RectTransform)button.transform).sizeDelta = new Vector2(450, height);
            y -= height + 10;
        }
        var version = ReachUI.Label(transform, "Version", "v" + Application.version, new Vector2(853, -486),
            new Vector2(180, 60), 32, ReachUI.Cream);
        credits.GetComponent<CreditsButtonHandler>().Initialize(choices, controls, version.gameObject);
    }

    public void NewGame()
    {
        int startingSceneIndex = 1;
        SceneManagement.ResetPlayerStateForNewLevel();
        PlayerPrefs.DeleteKey("GameCompleted");
        PlayerPrefs.SetInt("SavedScene", startingSceneIndex);
        PlayerPrefs.Save();
        SceneManager.LoadScene(startingSceneIndex, LoadSceneMode.Single);
    }

    public void ContinueGame()
    {
        int sceneToLoad = PlayerPrefs.GetInt("SavedScene", 1);
        // Older builds could save the menu itself when quitting.
        if (sceneToLoad <= 0 || sceneToLoad >= SceneManager.sceneCountInBuildSettings)
            sceneToLoad = 1;
        SceneManager.LoadScene(sceneToLoad, LoadSceneMode.Single);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
