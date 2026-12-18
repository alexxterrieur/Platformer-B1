using UnityEngine;

// Classe de base de tous les collectibles.
// Elle gère la détection du joueur, le son et la destruction.
// Chaque collectible enfant définit juste ce qui se passe dans OnCollect().
public abstract class Collectible : MonoBehaviour
{
    [SerializeField] protected CollectibleData data;

    private bool isCollected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected || !other.CompareTag("Player")) return;
        isCollected = true;
        Debug.Log($"coin collected + {data.value}");

        OnCollect();

        if (data.pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(data.pickupSound, transform.position);
        }

        Destroy(gameObject);
    }

    protected abstract void OnCollect();
}
