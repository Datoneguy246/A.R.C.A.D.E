using UnityEngine;

public class BasicRotation : MonoBehaviour
{
    public float rotationDegrees;
    public float rotationTime;
    public bool isGlobal = true;
    void Start()
    {
        
    }
    void Update()
    {
        if (isGlobal) transform.eulerAngles += Vector3.forward * rotationDegrees * Time.deltaTime / rotationTime;
        else transform.localEulerAngles += Vector3.forward * rotationDegrees * Time.deltaTime / rotationTime;
    }
}
