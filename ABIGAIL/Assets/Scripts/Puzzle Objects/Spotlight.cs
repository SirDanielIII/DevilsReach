using UnityEngine;

public class Spotlight : MonoBehaviour
{
    public Vector2 size = Vector2.one;
    public Rigidbody2D m_Rigidbody;
    public Rigidbody2D connection;
    public Joint2D joint;
    public GameObject Player;
    public bool isConnected;
    public GameObject groundObject;
    public AudioSource barrelSlide;

    public const KeyCode InteractKey = KeyCode.F;
    private Lamp lamp;

    public bool InReach => Vector2.Distance(transform.position, connection.transform.position) <= 1.5f;

    private void OnValidate() => Resize();

    private void Start()
    {
        Resize();
        joint.connectedBody = null;
        lamp = GetComponentInChildren<Lamp>();
    }

    private void Resize() => transform.localScale = new Vector3(size.x, size.y, transform.localScale.z);

    private void Update()
    {
        if (QuitMenuController.isMenuOpen)
        {
            CancelInput();
            return;
        }
        HandleInput(Input.GetKeyDown(InteractKey), Input.GetKey(KeyCode.E),
            Input.GetKey(KeyCode.Q), Time.deltaTime);
    }

    internal void HandleInput(bool fPressed, bool eHeld, bool qHeld, float deltaTime)
    {
        if (fPressed)
        {
            if (isConnected)
            {
                joint.connectedBody = null;
                isConnected = false;
                m_Rigidbody.constraints = RigidbodyConstraints2D.FreezeAll;
                barrelSlide.Stop();
            }
            else if (InReach)
            {
                joint.connectedBody = connection;
                isConnected = true;
                m_Rigidbody.constraints = RigidbodyConstraints2D.FreezePositionY;
                barrelSlide.Play();
            }
        }

        int direction = !isConnected || eHeld == qHeld ? 0 : eHeld ? -1 : 1;
        lamp.Aim(direction, deltaTime);
    }

    private void CancelInput()
    {
        if (lamp != null)
            lamp.Aim(0, 0);
    }

    private void OnDisable() => CancelInput();
}
