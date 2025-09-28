using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("CommandCrate"))
            UnityEngine.SceneManagement.SceneManager.LoadScene(3);
    }
}
