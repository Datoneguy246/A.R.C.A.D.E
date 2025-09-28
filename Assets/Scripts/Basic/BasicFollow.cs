using UnityEngine;

public class BasicFollow : MonoBehaviour
{
    public GameObject target;
    public Vector2 offset;
    public bool keepZ = false;
    public bool keepX = true;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var pos = target.transform.position + (Vector3)offset;
        pos.z = keepZ? pos.z : 0;
        pos.x = keepX ? pos.x : 0;
        transform.position = pos;
        
    }
}
