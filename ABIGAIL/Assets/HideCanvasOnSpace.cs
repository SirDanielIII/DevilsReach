using UnityEngine;

public class HideCanvasOnSpace : MonoBehaviour
{
    public GameObject canvasToHide;

    void Awake()
    {
        // The Chapel still references its old entry prompt. Dialogue now starts on its own.
        if (canvasToHide != null)
            canvasToHide.SetActive(false);
    }
}
