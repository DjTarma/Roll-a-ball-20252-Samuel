using UnityEngine;

public class VictoryManager : MonoBehaviour
{
    [Header("Referências")]
    public GameUIManager uiManager;  // arraste o GameUIManager
    public int requiredScore = 10;   // mínimo de pontos para vitória

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (uiManager != null)
            {
                int playerScore = uiManager.GetCurrentScore(); // <- chama o método correto

                if (playerScore >= requiredScore)
                {
                    Debug.Log("🎉 Vitória!");
                    uiManager.ShowVictory();
                }
                else
                {
                    Debug.Log("💀 Derrota!");
                    uiManager.ShowGameOver();
                }
            }
            else
            {
                Debug.LogWarning("⚠️ GameUIManager não atribuído no VictoryManager!");
            }
        }
    }
}
