using UnityEngine;

public class AreaSpawner : MonoBehaviour
{
    public GameObject prefab;
    public Vector2 min;
    public Vector2 max;
    public Vector2 offset;
    public int number;
    void Start()
    {
        for (int i = 0; i < number; i++)
        {
            var obj = Instantiate(prefab, transform, false);
            obj.transform.localPosition = (Vector3)offset + new Vector3(Random.Range(min.x, max.x), Random.Range(min.y, max.y), 0);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
