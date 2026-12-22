using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{

    public SceneManagement SceneManagement;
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
        var choices = new[] { continueGame, newGame, credits, quit };
        int count = 0;
        foreach (var button in choices)
            if (button.gameObject.activeSelf) count++;
        float y = -68 - (4 - count) * 44;
        foreach (var button in choices)
        {
            if (!button.gameObject.activeSelf) continue;
            ReachUI.Sign(button, y);
            y -= 112;
        }
        var version = ReachUI.Label(transform, "Version", "v" + Application.version, new Vector2(853, -486),
            new Vector2(180, 60), 32, ReachUI.Cream);
        credits.GetComponent<CreditsButtonHandler>().VersionLabel = version.gameObject;
    }

    public void NewGame()
    {
        int startingSceneIndex = 1;
        ResetGameState();
        PlayerPrefs.SetInt("SavedScene", startingSceneIndex);
        PlayerPrefs.Save();
        SceneManager.LoadScene(startingSceneIndex, LoadSceneMode.Single);
    }

    private void ResetGameState()
    {
        PlayerPrefs.DeleteKey("PlayerHealth");
        PlayerPrefs.DeleteKey("PlayerStamina");
        PlayerPrefs.DeleteKey("CheckpointPositionX");
        PlayerPrefs.DeleteKey("CheckpointPositionY");
        PlayerPrefs.DeleteKey("HasKey");
        

        PlayerPrefs.Save();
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
