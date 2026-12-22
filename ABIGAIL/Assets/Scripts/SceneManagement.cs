using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagement : MonoBehaviour
{
    public static SceneManagement Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }
    public void SaveCurrentScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex <= 0)
            return;
        PlayerPrefs.SetInt("SavedScene", currentSceneIndex);
        PlayerPrefs.Save();
    }

    public void LoadNextScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            // Commit the destination and clear the old level's checkpoint together.
            PlayerPrefs.SetInt("SavedScene", nextSceneIndex);
            ResetPlayerStateForNewLevel();
            PlayerPrefs.Save();
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            // Continue can replay the ending, but must never point to the main menu.
            SaveCurrentScene();
            SceneManager.LoadScene(0);
        }
    }

    private static void ResetPlayerStateForNewLevel()
    {
        PlayerPrefs.DeleteKey("PlayerHealth");
        PlayerPrefs.DeleteKey("PlayerStamina");
        PlayerPrefs.DeleteKey("CheckpointPositionX");
        PlayerPrefs.DeleteKey("CheckpointPositionY");
        PlayerPrefs.DeleteKey("HasKey");
    }

    public void SaveGameState()
    {
        if (CheckpointManager.Instance != null)
            CheckpointManager.Instance.SavePlayerStateAtCheckpoint();
        else
            SaveCurrentScene();
    }
}
