using UnityEngine;

public class Lamp : MonoBehaviour
{
    public float RotationAmount;
    public AudioSource lampRotate;

    private const float StepTime = .05f;
    private int lastDirection;
    private float untilStep;

    internal void Aim(int direction, float deltaTime)
    {
        if (direction != lastDirection)
        {
            lastDirection = direction;
            untilStep = 0;
            if (direction == 0)
                lampRotate.Stop();
            else
                lampRotate.Play();
        }
        if (direction == 0)
            return;

        untilStep -= deltaTime;
        if (untilStep <= 0)
        {
            // Take one visible step at a time so a slow frame cannot skip the window.
            transform.Rotate(0, 0, direction * RotationAmount);
            untilStep = Mathf.Max(0, untilStep + StepTime);
        }
    }
}
