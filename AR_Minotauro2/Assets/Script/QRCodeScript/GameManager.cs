using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("HUD")]
    public TextMeshProUGUI txtScore;
    public TextMeshProUGUI txtTime;
    public StaminaBar staminaBar;

    [Header("Config Tempo")]
    public float startTime = 60f;

    [Header("Game Over")]
    public GameObject panelGameOver;   // painel do Game Over (tempo esgotado)
    public GameObject player;          // para desativar o controle

    [Header("PaineisDesativar")]
    public List<GameObject> menus;

    [Header("Score & Coins")]
    [SerializeField] private int score = 0;
    [SerializeField] private int coins = 0;
    public int coinMultiplier = 5; // cada moeda vale X pontos no cálculo final

    private float timeRemaining;
    private bool isGameOver = false;      // marca que o jogo terminou (qualquer fim)
    private bool finishedByPlayer = false; // se terminou por chegar no Senai (finish) — para diferenciar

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
        timeRemaining = startTime;
        UpdateScoreUI();
        UpdateTimeUI();

        if (panelGameOver != null)
            panelGameOver.SetActive(false); // começa escondido
    }

    private void Update()
    {
        if (isGameOver) return;  // se acabou o jogo, não conta mais tempo

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            OnTimeFinished();
        }

        UpdateTimeUI();
    }

    void UpdateScoreUI()
    {
        if (txtScore != null)
            txtScore.text = $"Score:{score.ToString("00")}";
    }

    void UpdateTimeUI()
    {
        if (txtTime != null)
            txtTime.text = $"Time: {Mathf.CeilToInt(timeRemaining).ToString("00")}";
    }

    // ---------- MÉTODOS PÚBLICOS ----------

    public void AddScore(int amount)
    {
        score += amount;
        if (score < 0) score = 0;
        UpdateScoreUI();
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        if (coins < 0) coins = 0;
        UpdateScoreUI();
    }

    public int GetScore() => score;
    public int GetCoins() => coins;

    public void AddTime(float amount)
    {
        timeRemaining += amount;
        if (timeRemaining < 0) timeRemaining = 0;
        UpdateTimeUI();
    }

    public void AddStamina(float amount)
    {
        if (staminaBar != null)
            staminaBar.AddStamina(amount);
    }

    public void RemoveStamina(float amount)
    {
        if (staminaBar != null)
            staminaBar.AddStamina(-amount);
    }

    // calcula a pontuação final que será salva no leaderboard
    public int CalculateFinalScore()
    {
        return score + coins * coinMultiplier;
    }

    // ---------- TERMINAR PARTIDA (chegou no Senai) ----------
    // Este método é chamado quando o jogador termina corretamente (chega no prédio)
    public void FinishGame()
    {
        if (isGameOver) return;

        isGameOver = true;
        finishedByPlayer = true;

        // Pausa o jogo (se preferir não pausar, comente)
        Time.timeScale = 0f;

        // desativa player
        if (player != null)
            player.SetActive(false);

        // esconde menus extras
        if (menus != null && menus.Count > 0)
        {
            foreach (GameObject menu in menus)
            {
                if (menu != null)
                    menu.SetActive(false);
            }
        }

        // CERTIFICA: desativa o painel "Game Over" (tempo esgotado) para não conflitar
        if (panelGameOver != null)
            panelGameOver.SetActive(false);

        int finalScore = CalculateFinalScore();
        Debug.Log($"FinishGame — finalScore: {finalScore}");

        // chama UI de fim de jogo (EndGameUIController) para mostrar ranking/vencedor
        if (EndGameUIController.Instance != null)
        {
            EndGameUIController.Instance.ShowEndScreen(finalScore, score, coins);
        }
        else
        {
            Debug.LogWarning("EndGameUIController não encontrado.");
        }
    }

    // Chamado quando o tempo chega em 0 (perda por tempo)
    void OnTimeFinished()
    {
        // Se já terminou por chegada, ignora
        if (isGameOver) return;

        GameOver();
    }

    // ---------- GAME OVER / RESTART (tempo esgotado) ----------
    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        finishedByPlayer = false;

        Time.timeScale = 0f;

        // desativa player
        if (player != null)
            player.SetActive(false);

        // ativa painel Game Over (aquele de perder)
        if (panelGameOver != null)
            panelGameOver.SetActive(true);

        if (menus != null && menus.Count > 0)
        {
            foreach (GameObject menu in menus)
            {
                if (menu != null)
                    menu.SetActive(false);
            }
        }

        Debug.Log("GAME OVER (tempo esgotado)");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }

    public void ExitToMenu(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
