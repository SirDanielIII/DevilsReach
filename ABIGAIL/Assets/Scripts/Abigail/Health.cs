using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth;
    public HealthBar healthBar; // This can now be left unassigned/null
    public StaminaBar staminaBar; // This can now be left unassigned/null
    public float fallThreshold = -5f; // The y-coordinate that triggers a respawn if the player falls below it
    public AudioSource damageSound;
    public Abigail.Movement playerMovement;
    
    

    private void Awake()
    {
        currentHealth = maxHealth;
        // Only set max health if healthBar is not null
        if (healthBar != null)
        {
            healthBar.SetMaxHealth(maxHealth);
        }
    }

    public void RestoreHealth(int value)
    {
        currentHealth = Mathf.Clamp(value, 1, maxHealth);
        if (healthBar != null)
            healthBar.SetHealth(currentHealth);
    }

    private void Update()
    {
        if (GameManager.Instance.isSideView() && transform.position.y < fallThreshold)
        {
            Respawn();
        }
    }
    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        damageSound.Play();
        if (healthBar != null)
        {
            healthBar.SetHealth(currentHealth);
        }
        if (currentHealth <= 0)
        {
            Respawn();
        }
    }

    private void Respawn()
    {
        var game = GameManager.Instance;
        if (!game.isSideView())
        {
            currentHealth = maxHealth;
            game.topDownPlayer.SetActive(false);
            game.sideViewPlayer.SetActive(true);
            // A pending perspective switch can re-enable both cameras on the next frame.
            game.sideViewCamera.Priority = 11;
            game.topDownCamera.Priority = 0;
            game.sideViewCamera.enabled = true;
            game.topDownCamera.enabled = false;
            game.isSideViewActive = true;
        }

        // Checkpoints are always on the surface. Run the reset and trap coroutine
        // on the active character even if the lethal hit occurred underground.
        game.sideViewPlayer.GetComponent<Health>().RespawnAtCheckpoint();
    }

    private void RespawnAtCheckpoint()
    {
        currentHealth = maxHealth;
        if (healthBar != null)
        {
            healthBar.SetMaxHealth(maxHealth);
        }
        if (staminaBar != null && playerMovement != null)
        {
            playerMovement.stamina = playerMovement.staminaTotal;
            staminaBar.SetMaxStamina(playerMovement.staminaTotal);
        }
        transform.position = CheckpointManager.Instance.GetRespawnPoint();
        GameManager.Instance.ResetCameraTracking();
        GameObject[] tumbleweeds = GameObject.FindGameObjectsWithTag("Tumbleweed");
        foreach (GameObject tumbleweed in tumbleweeds)
        {
            Destroy(tumbleweed);
        }
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
        TumbleweedSpawner spawner = FindAnyObjectByType<TumbleweedSpawner>();
        if (spawner != null)
        {
            spawner.ResetSpawnPoints();
            spawner.DestroyAllTumbleweeds();
        }
        StartCoroutine(RespawnTraps());
    }

    IEnumerator RespawnTraps()
    {
        yield return new WaitForSeconds(0.5f);
        DynamiteTrapManager.Instance.RespawnAllTraps();
    }
}
