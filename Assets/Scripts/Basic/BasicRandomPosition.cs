using UnityEngine;

public class BasicRandomPosition : MonoBehaviour
{
    public Vector2 origin;
    public Vector2 minRange;
    public Vector2 maxRange;
    public bool isGlobal = true;
    public bool originIsSelf = false;
    
    void Start()
    {
        var position = (originIsSelf? transform.position : origin) + new Vector2(Random.Range(minRange.x, maxRange.x), Random.Range(minRange.y, maxRange.y));
        if (isGlobal) transform.position = position;
        else transform.localPosition = position;
    }
}
