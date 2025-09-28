using System.Diagnostics.Contracts;
using UnityEngine;

public class EnvPilotTrigger : MonoBehaviour
{
    public static EnvPilotTrigger Instance;
    public AdvancedSpawner advancedSpawner;
    public ParallaxScroller parallaxScroller;
    public ParticleSystem rain;
    public GameObject continueBar;
    void Start()
    {
        Instance = this;
        rain.Stop();
        continueBar.SetActive(false);
        advancedSpawner.enabled = false;
        parallaxScroller.enabled = false;
    }
    public void BeginPilot()
    {
        continueBar.SetActive(true);
        advancedSpawner.enabled = true;
        parallaxScroller.enabled = true;
    }
}
