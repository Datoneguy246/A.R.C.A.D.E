using Unity.VisualScripting;
using UnityEngine;

public class BasicSpawner : MonoBehaviour
{
    public GameObject prefab;
    public float spawnInterval;
    public bool isParent;
    public bool setPosition = false;
    float t;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        t += Time.deltaTime;
        if (t >= spawnInterval)
        {
            var p = Instantiate(prefab);
            if (isParent)
            {
                p.transform.SetParent(transform, false);
            }
            if (setPosition)
            {
                p.transform.position = transform.position;
            }
            t = 0;
        }
    }
}
