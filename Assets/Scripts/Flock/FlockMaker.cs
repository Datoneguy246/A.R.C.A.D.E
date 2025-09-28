using UnityEngine;

public class FlockMaker : MonoBehaviour
{
    public GameObject prefab;
    public Vector2 unit;
    public int columns;
    public Vector2 velocity;
    public bool flipped = false;
    public bool random = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (random)
        {
            flipped = Random.value > .5f? true : false;
        }

        for (int i = 0; i < columns; i++)
        {
            for (int j = 0; j < i; j++)
            {
                var y = i == 0? 0 : Mathf.Lerp(-unit.y * i, unit.y * i, (float)j / (float)i);
                var position = new Vector3((flipped? -1 : 1) * i * unit.x, y);
                var b = Instantiate(prefab, position, Quaternion.identity);
                b.GetComponent<BasicMovement>().fixedVelocity = new Vector2((flipped ? -1 : 1) * velocity.x, velocity.y);
                b.GetComponent<SpriteRenderer>().flipX = flipped;
                b.transform.SetParent(transform, false);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
