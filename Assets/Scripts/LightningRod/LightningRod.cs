using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

public class LightningRod : MonoBehaviour
{
    public static List<LightningRod> rods = new List<LightningRod>();
    public int warningFlashes;
    public float warningTime;
    public float effectTime;
    public float shakeTime;
    public float spawnRangeX;
    public float startShakeRadius = 2;
    SpriteRenderer rodSprite;
    GameObject arrow;
    float shakeRadius;
    Vector3 position; 
    void Start()
    {
        rods.Add(this);
        arrow = transform.Find("Arrow").gameObject;
        rodSprite = transform.Find("Rod").GetComponent<SpriteRenderer>();
        arrow.SetActive(true);
        position = transform.localPosition = Vector3.right * Random.Range(-spawnRangeX, spawnRangeX);
        shakeRadius = startShakeRadius;
        StartCoroutine(StartProcess());
    }
    public IEnumerator StartProcess()
    {
        for (int i = 0; i < warningFlashes; i++)
        {
            arrow.SetActive(true);
            yield return new WaitForSeconds(warningTime / (2 * warningFlashes));
            arrow.SetActive(false);
            yield return new WaitForSeconds(warningTime / (2 * warningFlashes));
        }
        LeanTween.alpha(rodSprite.gameObject, 0, effectTime).setEaseInCubic();
        LeanTween.value(gameObject, (s) => shakeRadius = s, shakeRadius, 0, effectTime).setEaseOutCirc();

        // Only spawn the object if the lightning is close enough to the player.
        if (Mathf.Abs(GameObject.Find("Main Camera").transform.position.x - transform.position.x) <= 14)
            AudioManager.Play("Thunder", 1, 1, false);

        rodSprite.gameObject.SetActive(true);
        int shakes = (int)(effectTime / shakeTime);

        for (int i = 0; i < shakes; i++)
        {
            float rad = Random.value * Mathf.PI * 2;
            //transform.position = position + (shakeRadius * new Vector3(Mathf.Cos(rad), Mathf.Sin(rad)));
            transform.localPosition = position + (shakeRadius * (i % 2 == 0? Vector3.right : Vector3.left));
            yield return new WaitForSeconds(shakeTime);
        }
        Destroy(gameObject);
    }
    public static void Clear()
    {
        foreach (var e in rods)
            if (e != null)
                Destroy(e.gameObject);
        rods = new List<LightningRod>();
    }
}
