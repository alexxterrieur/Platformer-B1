using UnityEngine;

// Zone sous la map (collider en "Is Trigger") : le joueur qui tombe dedans meurt et respawn.
public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerHealth>().Die();
        }
    }
}
