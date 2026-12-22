using UnityEngine;

public class TransitionZone : MonoBehaviour
{
    private Collider2D occupant;
    public bool PlayerIsInside => occupant != null && occupant.isActiveAndEnabled;
    public AudioSource transitionSound;
    public bool musicPlaying = false;

    void Update()
    {
        // Changing perspectives disables the old player and can skip a trigger exit.
        bool playerIsInside = PlayerIsInside;
        if (!playerIsInside)
            occupant = null;

        if (playerIsInside && !musicPlaying)
        {
            transitionSound.Play();
            musicPlaying = true;
        }
        if (!playerIsInside && musicPlaying)
        {
            transitionSound.Stop();
            musicPlaying = false;
        }
        
        // Check if the player is inside the transition zone and presses "R"
        if (playerIsInside && Time.timeScale > 0 && Input.GetKeyDown(KeyCode.R))
        {
            GameManager.Instance.SwitchPerspective(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Abigail"))
        {
            occupant = other;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other == occupant)
        {
            occupant = null;
        }
    }
}
