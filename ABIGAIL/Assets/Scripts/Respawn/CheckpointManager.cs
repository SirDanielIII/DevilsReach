using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }
    private Vector2 currentRespawnPoint;
    private Abigail.Movement player;
    private Health sideHealth;
    private Health topHealth;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Start()
    {
        // The level owns these objects. The side-view player still holds stamina
        // while inactive in the caves. Restore after Awake, before trigger callbacks.
        var game = GameManager.Instance;
        player = game.sideViewPlayer.GetComponent<Abigail.Movement>();
        sideHealth = game.sideViewPlayer.GetComponent<Health>();
        topHealth = game.topDownPlayer.GetComponent<Health>();
        currentRespawnPoint = player.transform.position;
        LoadPlayerState();
    }

    public void SetRespawnPoint(Vector2 newRespawnPoint)
    {
        currentRespawnPoint = newRespawnPoint;
        SavePlayerStateAtCheckpoint();
    }

    public Vector2 GetRespawnPoint()
    {
        return currentRespawnPoint;
    }

    public void SavePlayerStateAtCheckpoint()
    {
        var healthComponent = GameManager.Instance.isSideView() ? sideHealth : topHealth;

        bool hasKey = LevelManager.Instance != null && LevelManager.Instance.hasKey;        
        PlayerPrefs.SetInt("PlayerHealth", healthComponent.currentHealth);
        PlayerPrefs.SetFloat("PlayerStamina", player.stamina);
        PlayerPrefs.SetInt("HasKey", hasKey ? 1 : 0);
        PlayerPrefs.SetFloat("CheckpointPositionX", currentRespawnPoint.x);
        PlayerPrefs.SetFloat("CheckpointPositionY", currentRespawnPoint.y);
        PlayerPrefs.SetInt("SavedScene", SceneManager.GetActiveScene().buildIndex);
    
        PlayerPrefs.Save();
    }

    public void LoadPlayerState()
    {
        if (PlayerPrefs.GetInt("SavedScene", -1) != gameObject.scene.buildIndex ||
            !PlayerPrefs.HasKey("PlayerHealth"))
            return;

        int health = PlayerPrefs.GetInt("PlayerHealth");
        sideHealth.RestoreHealth(health);
        topHealth.RestoreHealth(health);
        player.stamina = Mathf.Clamp(PlayerPrefs.GetFloat("PlayerStamina", player.staminaTotal),
                                     0f, player.staminaTotal);
        if (PlayerPrefs.HasKey("CheckpointPositionX") && PlayerPrefs.HasKey("CheckpointPositionY"))
        {
            currentRespawnPoint = new Vector2(PlayerPrefs.GetFloat("CheckpointPositionX"),
                                              PlayerPrefs.GetFloat("CheckpointPositionY"));
            player.transform.position = new Vector3(currentRespawnPoint.x, currentRespawnPoint.y,
                                                    player.transform.position.z);
        }

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.hasKey = PlayerPrefs.GetInt("HasKey") == 1;
            if (UIManager.Instance != null)
                UIManager.Instance.UpdateKeyIndicator(LevelManager.Instance.hasKey);
        }
    }
}
