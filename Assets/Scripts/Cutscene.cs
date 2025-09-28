using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.Video;
using System.Collections;
public class Cutscene : MonoBehaviour
{
    public VideoPlayer vid;
    public RectTransform bar;
    public TextMeshProUGUI text;
    public float timeToSkip;
    public float colorInc;
    float timeElapsed;
    Color color;
    float xScale;
    public bool isCutscene = true;
    bool hasContinued = false;
    void Start()
    {
        color = Color.white;
        xScale = bar.GetComponent<RectTransform>().transform.localScale.x;
        if (isCutscene) StartCoroutine(Video());
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.isPressed)
        {
            timeElapsed += Time.deltaTime;
            color.a += colorInc * Time.deltaTime;
        }
        else
        {
            timeElapsed = 0;
            color.a -= colorInc * Time.deltaTime;
        }
        color.a = Mathf.Clamp(color.a, 0f, 1f);
        if (timeElapsed > timeToSkip)
        {
            Continue();
        }
        var barScale = bar.GetComponent<RectTransform>().transform.localScale;
        barScale.x = xScale * Mathf.Clamp(timeElapsed / timeToSkip, 0f, 1f);
        bar.GetComponent<RectTransform>().transform.localScale = barScale;
        bar.GetComponent<Image>().color = color;
        text.color = color;
    }

    IEnumerator Video()
    {
        yield return new WaitForSeconds((float)vid.length);
        Continue();
    }

    void Continue()
    {
        if (hasContinued) return;
        hasContinued = true;
        
        if (isCutscene)
            SceneManager.LoadScene(1);
        else
            GameManager.EndRun();
    }
}
