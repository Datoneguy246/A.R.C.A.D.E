using UnityEngine;

public class CameraController : MonoBehaviour
{
    static CameraController singleton;
    [SerializeField] private GameObject ship;
    [SerializeField] private Vector2 screenOffset;
    [SerializeField] private float cameraZ = -10f;
    [SerializeField] private float moveSpeed = 10f;
    private bool isActive = true;

    void Awake()
    {
        singleton = this;
    }

    private Vector2 GetShipCenter()
    {
        Vector2 center = Vector2.zero;
        BaseShipComponent[] components = ship.GetComponentsInChildren<BaseShipComponent>();
        foreach (BaseShipComponent c in components)
        {
            if (!c.isConnectedToCommand(new System.Collections.Generic.Stack<BaseShipComponent>()) && GameManager.GetGameState() == GameManager.GameState.PILOTTING)
                continue;

            center += (Vector2)c.transform.position;
        }
        return center / (float)components.Length;
    }

    void FixedUpdate()
    {
        if (GameManager.GetGameState() == GameManager.GameState.PILOTTING)
            UpdateCam();
    }

    void Update()
    {
        if (GameManager.GetGameState() == GameManager.GameState.BUILDING)
            UpdateCam();
    }

    void UpdateCam()
    {
        if (!isActive)
            return;
            
        // Get target pos
        Vector2 screenShipPos = Camera.main.WorldToScreenPoint(GetShipCenter());
        Vector2 targetScreenPos = screenShipPos + screenOffset;
        Vector3 targetPos = Camera.main.ScreenToWorldPoint(targetScreenPos);
        targetPos.z = cameraZ;
        targetPos.y = Mathf.Clamp(targetPos.y, Camera.main.orthographicSize - 10, 3350f - Camera.main.orthographicSize);
        float xBound = 26.5f - (Camera.main.orthographicSize - 10) / 2f;
        targetPos.x = Mathf.Clamp(targetPos.x, -xBound, xBound);

        // Apply translation to camera
        Camera.main.transform.position = Vector3.Lerp(transform.position, targetPos, moveSpeed);

        // Apply FOV to camera
        float shipYVel = Mathf.Abs(ship.GetComponentInChildren<Rigidbody2D>().linearVelocityY);
        float targetOrthoSize = Mathf.Min((shipYVel / 10f) * 5 + 5, 10.5f);
        Camera.main.orthographicSize = Mathf.Lerp(Camera.main.orthographicSize, targetOrthoSize, Time.fixedDeltaTime);
    }

    // ENCAPSULATION
    public static void SetScreenOffset(Vector2 offset)
    {
        singleton.screenOffset = offset;
    }

    public static Vector2 GetScreenOffset()
    {
        return singleton.screenOffset;
    }

    public static void Activate(bool i)
    {
        singleton.isActive = i;
    }
}
