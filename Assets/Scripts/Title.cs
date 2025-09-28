using UnityEngine;
using UnityEngine.InputSystem;

public class Title : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.spaceKey.isPressed)
            UnityEngine.SceneManagement.SceneManager.LoadScene(2);
    }
}
