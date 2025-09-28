using UnityEngine;

public class Crate : BaseShipComponent
{
    [SerializeField] private WeatherBalloon DEBUG_WeatherBalloon;

    [Header("Physics")]
    [SerializeField] private float rotationalTorque = 2f;

    void Start()
    {
        SetPhysicsType(ComponentPhysicsType.NAILED);

        // Debug. This would ideally be done in ship building
        if (DEBUG_WeatherBalloon != null)
            AddConnectedComponent(DEBUG_WeatherBalloon);
    }

    void FixedUpdate()
    {
        // Get connected objects that would affect torque of this object
        BaseShipComponent[] stringObjects = GetConnectedComponents().FindAll(
            (x) => x.GetPhysicsType() == ComponentPhysicsType.STRING
        ).ToArray();

        // Apply torque
        foreach (BaseShipComponent str in stringObjects)
        {
            Vector2 direction2Str = str.transform.position - transform.position;
            float deltaAngle = Vector2.SignedAngle(transform.up, direction2Str);
            float torque = deltaAngle * rotationalTorque;
            rb.AddTorque(torque, ForceMode2D.Impulse);
        }
    }
}
