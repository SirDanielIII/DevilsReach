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

    private const float HoldThreshold = .18f;
    private float heldTime;
    private bool trackingE;
    private bool releaseOnTap;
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
        HandleInput(Input.GetKeyDown(KeyCode.E), Input.GetKey(KeyCode.E),
            Input.GetKeyUp(KeyCode.E), Input.GetKey(KeyCode.Q), Time.deltaTime);
    }

    internal void HandleInput(bool ePressed, bool eHeld, bool eReleased, bool qHeld, float deltaTime)
    {
        if (ePressed)
        {
            // The press that grabs the light must never release it on key-up.
            releaseOnTap = isConnected;
            heldTime = 0;
            if (!isConnected && InReach)
            {
                joint.connectedBody = connection;
                isConnected = true;
                m_Rigidbody.constraints = RigidbodyConstraints2D.FreezePositionY;
                barrelSlide.Play();
            }
            trackingE = isConnected;
        }

        if (trackingE && eHeld)
            heldTime += deltaTime;

        bool clockwise = trackingE && eHeld && heldTime >= HoldThreshold;
        if (clockwise || qHeld)
            releaseOnTap = false;

        if (eReleased && trackingE)
        {
            if (releaseOnTap)
            {
                joint.connectedBody = null;
                isConnected = false;
                m_Rigidbody.constraints = RigidbodyConstraints2D.FreezeAll;
                barrelSlide.Stop();
            }
            trackingE = false;
        }

        int direction = !isConnected || clockwise == qHeld ? 0 : clockwise ? -1 : 1;
        lamp.Aim(direction, deltaTime);
    }

    private void CancelInput()
    {
        trackingE = false;
        releaseOnTap = false;
        if (lamp != null)
            lamp.Aim(0, 0);
    }

    private void OnDisable() => CancelInput();
}
