using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class QuitMenuController : MonoBehaviour
{
    public GameObject quitMenuPanel;
    public SceneManagement SceneManagement;
    public static bool isMenuOpen = false;

    void Awake()
    {
        isMenuOpen = false;
        Time.timeScale = 1;
        quitMenuPanel.SetActive(false);
    }

    void Start()
    {
        var panel = quitMenuPanel.transform;
        panel.GetComponentInParent<Canvas>(true).sortingOrder = 40;
        var buttons = panel.GetComponentsInChildren<Button>(true);
        int count = 0;
        foreach (var button in buttons)
            if (button.gameObject.activeSelf) count++;
        float edge = 140 + (count - 1) * 60;
        var card = ReachUI.Panel(panel, "Pause menu", Vector2.zero, new Vector2(632, edge * 2 + 162));
        card.SetAsFirstSibling();
        ReachUI.Label(card, "Paused", "Paused", new Vector2(0, edge - 9),
            new Vector2(560, 102), 76, ReachUI.Gold, true);
        float y = (count - 1) * 60;
        foreach (var button in buttons)
        {
            if (!button.gameObject.activeSelf) continue;
            ReachUI.Sign(button, y);
            y -= 120;
        }
        ReachUI.Label(card, "Resume", "Press <color=#FFC168>Esc</color> to resume",
            new Vector2(0, -edge), new Vector2(560, 78), 38, ReachUI.Cream);
    }

    void OnDestroy()
    {
        // Also clear a pause requested during the frame a new scene loads.
        if (isMenuOpen)
        {
            isMenuOpen = false;
            Time.timeScale = 1;
        }
    }

    void Update()
    {   
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleQuitMenu();
        }
    }

    public void ToggleQuitMenu()
    {
        quitMenuPanel.SetActive(!quitMenuPanel.activeSelf);
        Time.timeScale = quitMenuPanel.activeSelf ? 0 : 1;
        isMenuOpen = quitMenuPanel.activeSelf;
    }

    public void QuitToMainMenu()
    {
        isMenuOpen = false;
        SceneManagement.SaveGameState();
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
    }

    public void QuitGame()
    {
        isMenuOpen = false;
        SceneManagement.SaveGameState();
        Application.Quit();
    }

}
