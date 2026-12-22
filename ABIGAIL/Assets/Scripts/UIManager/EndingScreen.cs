using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Keep the stable illustration and music behind the final title.
public sealed class EndingScreen : MonoBehaviour
{
    private bool ready;
    private bool returning;

    public static void Show()
    {
        var story = FindAnyObjectByType<Cutscene>();
        story.enabled = false;
        story.animator.gameObject.SetActive(false);
        var pause = FindAnyObjectByType<QuitMenuController>();
        if (pause != null) pause.enabled = false;

        var viewport = ReachUI.Overlay("Ending", 60);
        viewport.parent.gameObject.AddComponent<GraphicRaycaster>();
        viewport.gameObject.AddComponent<EndingScreen>();
    }

    private IEnumerator Start()
    {
        var shade = ReachUI.Box(transform, "Dusk", Vector2.zero, new Vector2(1920, 1080),
            new Color32(24, 11, 21, 199));
        shade.raycastTarget = true;
        var titles = ReachUI.Rect(transform, "Closing titles", Vector2.zero, shade.rectTransform.sizeDelta);
        var group = titles.gameObject.AddComponent<CanvasGroup>();
        group.interactable = false;
        group.alpha = 0;

        ReachUI.Label(titles, "Game", "Devil's Reach", new Vector2(0, 284),
            new Vector2(800, 86), 64, ReachUI.Gold, true);
        foreach (int side in new[] { -1, 1 })
        {
            ReachUI.Diamond(titles, new Vector2(side * 268, 284), 20, ReachUI.Gold);
            ReachUI.Box(titles, "Rule", new Vector2(side * 420, 284), new Vector2(222, 3), ReachUI.Gold);
        }
        ReachUI.Label(titles, "Final title", "The End", new Vector2(0, 89),
            new Vector2(1440, 234), 182, ReachUI.Cream, true);
        ReachUI.Label(titles, "Thanks", "Thank you for playing", new Vector2(0, -80),
            new Vector2(1300, 96), 46, ReachUI.Cream);
        var exit = ReachUI.CreateSign(titles, "Main Menu", -292);
        exit.onClick.AddListener(ReturnToMenu);
        ReachUI.Label(titles, "Return hint", "Press <color=#FFC15D>Space</color> to return",
            new Vector2(0, -394), new Vector2(780, 70), 32, ReachUI.Cream);

        // Ignore the Space press that closed the final line.
        for (float t = 0; t < .75f; t += Time.unscaledDeltaTime)
        {
            shade.color = Color.Lerp(Color.black, new Color32(24, 11, 21, 199), t / .75f);
            group.alpha = Mathf.SmoothStep(0, 1, t / .75f);
            yield return null;
        }
        group.alpha = 1;
        group.interactable = true;
        ready = true;
    }

    private void Update()
    {
        if (ready && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape)))
            ReturnToMenu();
    }

    public void ReturnToMenu()
    {
        if (returning) return;
        returning = true;
        SceneManager.LoadScene(0);
    }
}
