using System.Collections;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class AdvancedSpawner : MonoBehaviour
{
    public GameObject lightningSpawner;
    public ParticleSystem rain;
    public float sunnyInterval;
    public float stormInterval;
    public GameObject background;
    public Camera cam;
    public GameObject target;
    public GameObject planePrefab;
    public GameObject flockPrefab;
    public GameObject asteroidPrefab;
    public SpriteRenderer backgroundSpr;
    public float minY;
    public float maxY;
    public float spawnInterval;
    public float asteroidSpeed;
    float timeElapsed;
    Vector3 lastPos;
    bool isStorm;
    ParallaxScroller parallax;
    bool runPlayingSpaceMusic = false;

    Area area = Area.Sky;
    public enum Area
    {
        Sky,
        Space
    }
    void Start()
    {
        parallax = FindAnyObjectByType<ParallaxScroller>();
        lastPos = target.transform.position;
        StartCoroutine(Process());
    }
    void Update()
    {
        backgroundSpr.color = Color.Lerp(backgroundSpr.color, isStorm ? new Color(140f / 255f, 140f / 255f, 140f / 255f, 1) : Color.white, Time.deltaTime * 2f);
        if (!runPlayingSpaceMusic && area == Area.Space)
        {
            runPlayingSpaceMusic = true;
            Music.CrossfadeToWin();
        }

        if (isStorm) return;

        area = parallax.GetLocalY() < -60 ? Area.Space : Area.Sky;
        float cameraLength = cam.orthographicSize * 4f / 3f;
        timeElapsed += Time.deltaTime;

        if (timeElapsed < spawnInterval)
        {
            lastPos = target.transform.position;
            return;
        }

        timeElapsed = 0;

        if (area == Area.Space)
        {   
            // Asteroid
            var aPos = target.transform.position + new Vector3(Random.Range(-cameraLength, cameraLength), Random.Range(minY, maxY));
            aPos.z = 0;
            var a = Instantiate(asteroidPrefab, aPos, Quaternion.identity);
            a.GetComponent<BasicMovement>().fixedVelocity = new Vector3(Random.Range(-1, 1), Random.Range(0, 2)) * asteroidSpeed;
            a.GetComponent<BasicRotation>().rotationTime *= Random.Range(0.5f, 1f);
            return;
        }

        var diff = Mathf.Abs(lastPos.y - target.transform.position.y) / Time.deltaTime;
        var randomValue = Random.value;
        int direction = Random.value < .5f ? -1 : 1;
        float size = randomValue > 0.66f ? cam.orthographicSize : cam.orthographicSize * 4f / 3f;
        var position = target.transform.position + (direction * Vector3.right * size) + (Vector3.up * Random.Range(minY,maxY));
        position.z = 0;
        if (randomValue > 0.5f)
        {
            // Flock
            var f = Instantiate(flockPrefab, position, Quaternion.identity).GetComponent<FlockMaker>();
            f.columns = Random.Range(3, 7);
            f.flipped = direction < 0;
            //f.velocity += (Vector2.up * diff);
        }
        else
        {
            // Plane
            var p = Instantiate(planePrefab, position, Quaternion.identity).GetComponent<BasicMovement>();
            p.fixedVelocity = (direction * p.fixedVelocity);
            p.GetComponent<SpriteRenderer>().flipX = direction < 0;
        }
        lastPos = target.transform.position;
    }
    // Switches between storm phase and sunny phase.
    IEnumerator Process()
    {
        while (true)
        {
            
            isStorm = false;
            rain.Stop();
            lightningSpawner.SetActive(false);
            LightningRod.Clear(); // get rid of all residual lightning rods.
            yield return new WaitForSeconds(sunnyInterval);

            if (area != Area.Space)
            {
                lightningSpawner.SetActive(true);
                rain.Play();
                isStorm = true;
                yield return new WaitForSeconds(stormInterval);
            }
        }
    }
}
