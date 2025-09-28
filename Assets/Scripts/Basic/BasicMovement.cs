using UnityEngine;

public class BasicMovement : MonoBehaviour
{
    public Vector2 fixedVelocity;
    public bool isGlobal = true;
    void Update()
    {
        if (isGlobal) transform.position += (Vector3)fixedVelocity * Time.deltaTime;
        else transform.localPosition += (Vector3)fixedVelocity * Time.deltaTime;
    }
}
