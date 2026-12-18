using UnityEngine;

// Gère les vies du joueur, les dégâts, la mort et le respawn.
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxLives = 3;
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private float invincibilityTime = 1f;

    private int currentLives;
    private float invincibilityTimer;
    private Rigidbody2D rb;
    private PlayerMovement movement;

    //[Header("UI")]
    //[SerializeField] private Image healthBar;

    public int CurrentLives => currentLives;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
    }

    private void Start()
    {
        currentLives = maxLives;
        GameManager.Instance.NotifyLivesChanged(currentLives);
    }

    private void Update()
    {
        if (invincibilityTimer > 0f)
        {
            invincibilityTimer -= Time.deltaTime;
        }
    }

    // Appelé par un ennemi
    public void TakeDamage(int damage)
    {
        if (invincibilityTimer > 0f || currentLives <= 0) return;

        LoseLives(damage);
        invincibilityTimer = invincibilityTime;
    }

    // Appelé par la DeathZone : perd une vie et retourne au point de respawn
    public void Die()
    {
        if (currentLives <= 0)
        {
            Debug.Log("Player death");
            return;
        }

        LoseLives(1);

        if (currentLives > 0)
        {
            Respawn();
        }
    }

    //private void UpdateHealthBar()
    //{
    //    if (healthBar == null) return;

    //    // Attention : (float) obligatoire, sinon 2 / 3 = 0 en division entière !
    //    healthBar.fillAmount = (float)currentLives / maxLives;
    //}


    private void LoseLives(int amount)
    {
        currentLives = Mathf.Max(0, currentLives - amount);
        GameManager.Instance.NotifyLivesChanged(currentLives);

        if (currentLives <= 0)
        {
            movement.SetCanMove(false);
            GameManager.Instance.GameOver();
        }
    }

    private void Respawn()
    {
        transform.position = respawnPoint.position;
        rb.linearVelocity = Vector2.zero;
        invincibilityTimer = invincibilityTime;
    }
}
