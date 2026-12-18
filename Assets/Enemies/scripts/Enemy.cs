using UnityEngine;

// Ennemi qui fait des allers-retours entre 2 waypoints et blesse le joueur au contact.
// Pour créer différents ennemis : dupliquer le prefab et changer speed / damage.
[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private int damage = 1;

    [Header("Waypoints (enfants de l'ennemi)")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Transform target;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        // IMPORTANT : on détache les waypoints, sinon ils bougent avec l'ennemi
        // et il n'atteint jamais sa cible.
        pointA.SetParent(null);
        pointB.SetParent(null);

        target = pointB;
    }

    private void FixedUpdate()
    {
        Vector2 newPosition = Vector2.MoveTowards(rb.position, target.position, speed * Time.fixedDeltaTime);
        rb.MovePosition(newPosition);

        // Arrivé au waypoint : on change de cible
        if (Vector2.Distance(newPosition, target.position) < 0.05f)
        {
            target = (target == pointA) ? pointB : pointA;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = target.position.x < transform.position.x;
        }
    }

    // Stay plutôt que Enter : si le joueur reste collé, il reprend des dégâts
    // dès que son invincibilité est terminée.
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerHealth>().TakeDamage(damage);
        }
    }

    private void OnDrawGizmos()
    {
        if (pointA == null || pointB == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(pointA.position, pointB.position);
    }
}
