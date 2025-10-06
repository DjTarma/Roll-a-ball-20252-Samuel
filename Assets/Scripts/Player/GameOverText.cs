using UnityEngine;
using TMPro;

public class GameOverText : MonoBehaviour
{
    public GameObject gameOverText;
    public PlayerLives playerLives;

    void Start()
    {
        if (gameOverText != null)
            gameOverText.SetActive(false);

        if (playerLives == null)
            playerLives = FindObjectOfType<PlayerLives>();
    }

    void Update()
    {
        if (playerLives != null && playerLives.CurrentLives <= 0)
        {
            if (gameOverText != null)
                gameOverText.SetActive(true);
        }
    }
}
