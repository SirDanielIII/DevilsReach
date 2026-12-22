using UnityEngine;
using System.Collections;

public class RespawnPad : MonoBehaviour
{
    public Vector3 respawnPosition;

    public bool PlayerIsOnPad { get; private set; }

    void Update()
    {
        if (PlayerIsOnPad && !QuitMenuController.isMenuOpen && Input.GetKeyDown(KeyCode.R))
        {
            RespawnPlayer();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Abigail"))
        {
            PlayerIsOnPad = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Abigail"))
        {
            PlayerIsOnPad = false;
        }
    }

    private void RespawnPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Abigail");
        player.transform.position = respawnPosition;
        GameManager.Instance.ResetCameraTracking();
        GameObject[] tumbleweeds = GameObject.FindGameObjectsWithTag("Tumbleweed");
        foreach (GameObject tumbleweed in tumbleweeds)
        {
            Destroy(tumbleweed);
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
