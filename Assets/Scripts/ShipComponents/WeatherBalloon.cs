using UnityEngine;

[RequireComponent(typeof(SpringJoint2D))]
[RequireComponent(typeof(LineRenderer))]
public class WeatherBalloon : BaseShipComponent
{
    private SpringJoint2D springJoint;
    private LineRenderer lineRenderer;

    [Header("Physics")]
    [SerializeField] private float upwardsForce = 5f;
    [SerializeField] private float rotationalTorque = 2f;
    [SerializeField] private float maxVerticalSpeed = 10f;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();

        // Setup spring joint. Should be only one connection to this object
        springJoint = GetComponent<SpringJoint2D>();
        springJoint.connectedBody = GetConnectedComponents()[0].GetRigidbody2D();

        // Set physics type
        SetPhysicsType(ComponentPhysicsType.STRING);
    }

    void Update()
    {
        // Update line renderer
        lineRenderer.SetPositions(new Vector3[] { transform.position - (Vector3.up * 1.5f), springJoint.connectedBody.transform.position });
        if (health == 1)
            GetComponent<Animator>().SetBool("Damage", true);
    }

    void FixedUpdate()
    {
        // Add upwards force
        rb.AddForce(transform.up * upwardsForce, ForceMode2D.Force);

        // Always attempt to look up
        float deltaAngle = Vector2.SignedAngle(transform.up, Vector2.up);
        float torque = deltaAngle * rotationalTorque;
        rb.AddTorque(torque, ForceMode2D.Impulse);

        // Cap vertical speed at max
        rb.linearVelocityY = Mathf.Max(rb.linearVelocityY, maxVerticalSpeed);
    }
}