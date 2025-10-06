using UnityEngine;
using TMPro;

public class GameUIManager : MonoBehaviour
{
    [Header("Referências de UI")]
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;
    public GameObject victoryPanel;

    private int coins = 0;
    private int score = 0;

    [Header("Referência de Player")]
    public PlayerLives playerLives;

    void Start()
    {
        if (playerLives == null)
            playerLives = FindObjectOfType<PlayerLives>();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        UpdateCoinsText();
        UpdateLivesText();
        UpdateScoreText();
    }

    public void CollectCoin()
    {
        coins++;
        score += 10;
        UpdateCoinsText();
        UpdateScoreText();
    }

    public void UpdateCoinsText()
    {
        if (coinText != null)
            coinText.text = "Coins: " + coins.ToString();
    }

    public void UpdateLivesText()
    {
        if (livesText != null && playerLives != null)
            livesText.text = "Lives: " + playerLives.CurrentLives.ToString();
    }

    public void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score.ToString();
    }

    public void UpdateLives(int value)
    {
        if (livesText != null)
            livesText.text = "Lives: " + value.ToString();
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void ShowVictory()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(true);
    }

    public void ResetScoreAndCoins()
    {
        coins = 0;
        score = 0;
        UpdateCoinsText();
        UpdateScoreText();
    }

    public int GetCurrentScore()
    {
        return score;
    }
}
