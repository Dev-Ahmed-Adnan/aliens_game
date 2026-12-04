using UnityEngine;

public class Lava : MonoBehaviour
{
    // Called when the lava's collider is solid (Is Trigger OFF) and the player touches it.
    void OnCollisionEnter2D(Collision2D collision)
    {
        var player = collision.collider.GetComponent<Player>();
        if (player != null)
            player.TakeDamage(transform.position);
    }

    // Called when the lava's collider has Is Trigger ON and the player enters it
    // (the player sinks into the lava instead of standing on it).
    void OnTriggerEnter2D(Collider2D collision)
    {
        var player = collision.GetComponent<Player>();
        if (player != null)
            player.TakeDamage(transform.position);
    }
}
