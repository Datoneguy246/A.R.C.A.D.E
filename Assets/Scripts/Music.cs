using UnityEngine;

public class Music : MonoBehaviour
{
    static Music singleton;
    private AudioSource source1;
    private AudioSource source2;
    private bool source1Active = true;

    [Header("Tracks")]
    [SerializeField] private float crossfadeSpeed = 2f;
    [SerializeField] private AudioClip mainTrack;
    [SerializeField] private AudioClip winTheme;
    [SerializeField] private AudioClip loseTheme;

    void Awake()
    {
        if (singleton != null)
            Destroy(gameObject);
            
        DontDestroyOnLoad(this);
        singleton = this;
        source1 = gameObject.AddComponent<AudioSource>();
        source2 = gameObject.AddComponent<AudioSource>();
        source1.clip = mainTrack;
        source1.Play();
        source1Active = true;
    }

    void Update()
    {
        source1.volume = Mathf.Lerp(source1.volume, source1Active ? 1 : 0, Time.deltaTime * crossfadeSpeed);
        source2.volume = Mathf.Lerp(source2.volume, source1Active ? 0 : 1, Time.deltaTime * crossfadeSpeed);
    }

    public static void CrossfadeToMain()
    {
        singleton.Crossfade(singleton.mainTrack);
    }

    public static void CrossfadeToWin()
    {
        singleton.Crossfade(singleton.winTheme);
    }

    public static void CrossfadeToLose()
    {
        singleton.Crossfade(singleton.loseTheme);
    }

    private void Crossfade(AudioClip to)
    {
        if (source1 == null)
            source1 = GetComponent<AudioSource>();
        if (source2 == null)
            source2 = GetComponent<AudioSource>(); 
        (source1Active ? source2 : source1).clip = to;
        (source1Active ? source2 : source1).Play();
        source1Active = !source1Active;
    }
}
