using UnityEngine;

public class BasicAnimation : MonoBehaviour
{
    public int FPS;
    public Sprite[] sprites;
    SpriteRenderer spriteRenderer;
    float t;
    int i = 0;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprites[0];
    }

    // Update is called once per frame
    void Update()
    {
        if (t > (float)1 / (float)FPS)
        {
            i++;
            if (i >= sprites.Length)
            {
                i = 0;
            }
            spriteRenderer.sprite = sprites[i];
            t = 0;
        }
        t += Time.deltaTime;
    }
}
