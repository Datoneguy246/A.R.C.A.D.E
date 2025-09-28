using UnityEngine;

public class ParallaxScroller : MonoBehaviour
{
    public GameObject ship;
    public float scrollerSpeed;
    float localY;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        localY = 170 + (-ship.transform.position.y * scrollerSpeed);
        var yValue = ship.transform.position.y + localY;
        transform.position = Vector3.up * yValue;
        print(yValue);
        print(ship);
    }
    public float GetLocalY()
    {
        return localY;
    }
}
