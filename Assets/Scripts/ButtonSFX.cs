using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonSFX : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    Button button;
    void Start()
    {
        button = GetComponent<Button>();
        //button.onClick = () => AudioManager.Play("Menu_Hover", 1f, 1f, false);
        //EventTrigger eventTrigger = gameObject.AddComponent<EventTrigger>();
        //EventTrigger.Entry hoverEntry = new EventTrigger.Entry();
        //EventTrigger.TriggerEvent triggerEvent = new EventTrigger.TriggerEvent();
        //hoverEntry.eventID = EventTriggerType.PointerEnter;
        //triggerEvent.AddListener((s) => AudioManager.Play("Hover_Menu", 1, 1, false));
        //eventTrigger.entr

    }
    public void OnPointerExit(PointerEventData data)
    {

    }
    public void OnPointerClick(PointerEventData data)
    {
        AudioManager.Play("Menu_Click", 3f, 1f, false);
    }
    public void OnPointerEnter(PointerEventData data)
    {
        AudioManager.Play("Menu_Hover", 3f, 1, false);
    }
}
