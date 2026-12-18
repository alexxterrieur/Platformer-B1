using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Gère l'état de la partie : pièces, timer speedrun, victoire, game over.
// Singleton simple : accessible partout avec GameManager.Instance
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private float restartDelay = 2f;

    //// Events pour la future UI : elle n'aura qu'à s'abonner
    //public event Action<int> OnCoinsChanged;
    //public event Action<int> OnLivesChanged;
    //public event Action<float> OnLevelComplete;   // envoie le temps final

    public int Coins { get; private set; }
    public float ElapsedTime { get; private set; }

    private bool isTimerRunning;
    private bool isLevelOver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        isTimerRunning = true;
    }

    private void Update()
    {
        if (isTimerRunning)
        {
            ElapsedTime += Time.deltaTime;
        }
    }

    public void AddCoins(int amount)
    {
        Coins += amount;
        Debug.Log($"Total coins: {Coins}");
        //OnCoinsChanged?.Invoke(Coins);
    }

    public void NotifyLivesChanged(int lives)
    {
        //OnLivesChanged?.Invoke(lives);
    }

    public void LevelComplete()
    {
        if (isLevelOver) return;
        isLevelOver = true;

        isTimerRunning = false;
        Debug.Log($"Niveau terminé en {FormatTime(ElapsedTime)} avec {Coins} pièce(s) !");
        //OnLevelComplete?.Invoke(ElapsedTime);
    }

    public void GameOver()
    {
        if (isLevelOver) return;
        isLevelOver = true;

        isTimerRunning = false;
        Debug.Log("Game Over");
        StartCoroutine(RestartAfterDelay());
    }

    private IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(restartDelay);
        RestartLevel();
    }

    // Public pour pouvoir le brancher plus tard sur un bouton "Rejouer"
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Format speedrun : 01:23.456
    public static string FormatTime(float time)
    {
        int minutes = (int)(time / 60f);
        int seconds = (int)(time % 60f);
        int milliseconds = (int)((time * 1000f) % 1000f);
        return $"{minutes:00}:{seconds:00}.{milliseconds:000}";
    }
}
