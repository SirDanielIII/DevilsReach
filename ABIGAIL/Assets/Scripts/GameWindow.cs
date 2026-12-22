using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(-100)]
public sealed class GameWindow : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded -= FitScreenCanvases;
        SceneManager.sceneLoaded += FitScreenCanvases;

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        var window = new GameObject(nameof(GameWindow));
        DontDestroyOnLoad(window);
        window.AddComponent<GameWindow>();
#endif
    }

    private static void FitScreenCanvases(Scene scene, LoadSceneMode mode)
    {
        // Keep the original 16:9 menu and cutscene artwork visible in wider windows.
        foreach (var scaler in FindObjectsByType<CanvasScaler>(FindObjectsInactive.Include))
        {
            if (scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize &&
                scaler.referenceResolution == new Vector2(1920, 1080) &&
                scaler.GetComponent<Canvas>().renderMode != RenderMode.WorldSpace)
            {
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            }
        }
    }

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    private Vector2Int windowedSize = new Vector2Int(1280, 720);
    private EventSystem pausedNavigation;

    private void Awake()
    {
        // Unity may restore fullscreen from a previous launch, including the old build.
        var area = Screen.mainWindowDisplayInfo.workArea;
        if (!Screen.fullScreen && Screen.width < area.width && Screen.height < area.height)
            return;

        float scale = Mathf.Min(1f, 0.9f * Mathf.Min(
            (float)area.width / windowedSize.x, (float)area.height / windowedSize.y));
        if (scale > 0)
            windowedSize = Vector2Int.RoundToInt((Vector2)windowedSize * scale);

        Screen.SetResolution(windowedSize.x, windowedSize.y, FullScreenMode.Windowed);
    }

    private void Update()
    {
        bool altEnter = (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt)) &&
                        (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter));
        if (!altEnter && !Input.GetKeyDown(KeyCode.F11))
            return;

        // Enter is also bound to Submit. Don't activate a selected menu item on this frame.
        var events = EventSystem.current;
        if (altEnter && events != null && events.sendNavigationEvents)
        {
            pausedNavigation = events;
            events.sendNavigationEvents = false;
        }

        if (Screen.fullScreen)
        {
            Screen.SetResolution(windowedSize.x, windowedSize.y, FullScreenMode.Windowed);
        }
        else
        {
            windowedSize = new Vector2Int(Screen.width, Screen.height);
            var display = Screen.mainWindowDisplayInfo;
            Screen.SetResolution(display.width, display.height, FullScreenMode.FullScreenWindow);
        }
    }

    private void LateUpdate()
    {
        if (pausedNavigation != null)
        {
            pausedNavigation.sendNavigationEvents = true;
            pausedNavigation = null;
        }
    }
#endif
}
