using UnityEngine;
using UnityEngine.SceneManagement;

public class Lava : MonoBehaviour
{
    // Called when the lava's collider is solid (Is Trigger OFF) and the player touches it.
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
            KillPlayer();
    }

    // Called when the lava's collider has Is Trigger ON and the player enters it
    // (the player sinks into the lava instead of standing on it).
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            KillPlayer();
    }

    void KillPlayer()
    {
        // Same as Spike: the player dies and we go back to the menu (scene 0).
        SceneManager.LoadScene(0);
    }
}
