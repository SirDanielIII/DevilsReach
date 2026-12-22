using System.Collections;
using Abigail;
using UnityEngine;
using UnityEngine.UI;

public class CameraChange : MonoBehaviour
{
    public Camera churchCam;
    public Camera unsolvedCam;
    public Camera solvedCam;
    public GameObject lamplight_object;
    public GameObject playerObject;

    private Movement movement;
    private Spotlight spotlight;
    private LampLight beam;
    private ChapelHUD hud;
    private bool revealing;

    private void Start()
    {
        movement = playerObject.GetComponent<Movement>();
        beam = lamplight_object.GetComponent<LampLight>();
        spotlight = lamplight_object.GetComponentInParent<Spotlight>();
        hud = new ChapelHUD();
        Show(churchCam);
    }

    private void Show(Camera active)
    {
        churchCam.enabled = active == churchCam;
        unsolvedCam.enabled = active == unsolvedCam;
        solvedCam.enabled = active == solvedCam;
        movement.enabled = churchCam.enabled;
        spotlight.enabled = churchCam.enabled;
        if (!movement.enabled)
            playerObject.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
    }

    private void LateUpdate()
    {
        // Check the result after this frame's ray has been traced.
        if (solvedCam.rect != churchCam.rect)
            solvedCam.rect = unsolvedCam.rect = churchCam.rect;
        if (revealing)
            return;

        if (beam.isSolved && !QuitMenuController.isMenuOpen)
        {
            StartCoroutine(RevealWindow());
            return;
        }

        if (!QuitMenuController.isMenuOpen && Input.GetKeyDown(KeyCode.R))
            Show(churchCam.enabled ? unsolvedCam : churchCam);
        hud.Refresh(churchCam.enabled, spotlight);
    }

    private IEnumerator RevealWindow()
    {
        revealing = true;
        // Don't allow a pause or another input to interrupt the scene change.
        var pause = FindAnyObjectByType<QuitMenuController>();
        if (pause != null)
            pause.enabled = false;
        spotlight.enabled = false;
        movement.enabled = false;
        hud.HideControls();
        yield return new WaitForSeconds(.3f);
        yield return Fade(hud.fade, 0, 1, .36f);
        Show(solvedCam);
        hud.ShowCaption();
        yield return Fade(hud.fade, 1, 0, .55f);
        yield return new WaitForSeconds(1.95f);
        yield return Fade(hud.fade, 0, 1, .75f);
        SceneManagement.Instance.LoadNextScene();
    }

    private static IEnumerator Fade(Image image, float from, float to, float duration)
    {
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            image.color = new Color(0, 0, 0, Mathf.SmoothStep(from, to, t / duration));
            yield return null;
        }
        image.color = new Color(0, 0, 0, to);
    }
}
