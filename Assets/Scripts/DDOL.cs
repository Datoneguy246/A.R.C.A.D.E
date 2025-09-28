using UnityEngine;

public class DDOL : MonoBehaviour
{
    public int ID = 27;
    void Awake()
    {
        foreach (DDOL d in FindObjectsByType<DDOL>(FindObjectsSortMode.None))
        {
            if (d.ID == ID && d != this)
                Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);   
    }
}
