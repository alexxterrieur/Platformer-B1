using UnityEngine;
using UnityEngine.UI;

// Health = points de vie de la vie en cours.
// Lives  = nombre de vies (essais) avant le game over.
public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float invincibilityTime = 1f;

    [Header("Vies")]
    [SerializeField] private int maxLives = 3;
    [SerializeField] private Transform respawnPoint;

    //[Header("UI")]
    //[SerializeField] private Image healthBar; // Image en mode "Filled"

    private int currentHealth;
    private int currentLives;
    private float invincibilityTimer;
    private Rigidbody2D rb;
    private PlayerMovement movement;

    public int CurrentHealth => currentHealth;
    public int CurrentLives => currentLives;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
    }

    private void Start()
    {
        currentHealth = maxHealth;
        currentLives = maxLives;

        //UpdateHealthBar();
        GameManager.Instance.NotifyLivesChanged(currentLives);
    }

    private void Update()
    {
        if (invincibilityTimer > 0f)
        {
            invincibilityTimer -= Time.deltaTime;
        }
    }

    // Appelé par un ennemi : enlève de la health
    public void TakeDamage(int damage)
    {
        if (invincibilityTimer > 0f || currentLives <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        Debug.Log($"Player took {damage} damage. Current health: {currentHealth}");

        //UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        invincibilityTimer = invincibilityTime;
    }

    // Plus de health, ou chute dans la DeathZone : on perd une vie
    public void Die()
    {
        if (currentLives <= 0) return;

        currentLives--;
        GameManager.Instance.NotifyLivesChanged(currentLives);

        if (currentLives <= 0)
        {
            GameOver();
            return;
        }

        Respawn();
    }

    private void Respawn()
    {
        transform.position = respawnPoint.position;
        rb.linearVelocity = Vector2.zero;

        currentHealth = maxHealth;
        //UpdateHealthBar();

        invincibilityTimer = invincibilityTime;
    }

    private void GameOver()
    {
        movement.SetCanMove(false);
        GameManager.Instance.GameOver();
    }

    //private void UpdateHealthBar()
    //{
    //    if (healthBar == null) return;

    //    // (float) obligatoire, sinon 2 / 3 = 0 en division entière !
    //    healthBar.fillAmount = (float)currentHealth / maxHealth;
    //}
}