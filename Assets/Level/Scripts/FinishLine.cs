using UnityEngine;

// Point d'arrivée (collider en "Is Trigger") : termine le niveau.
public class FinishLine : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerMovement>().SetCanMove(false);
            GameManager.Instance.LevelComplete();
        }
    }
}
