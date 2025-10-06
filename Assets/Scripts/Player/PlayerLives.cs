using UnityEngine;

public class PlayerLives : MonoBehaviour
{
    [Header("Configurações de Vidas")]
    [SerializeField] private int maxLives = 3;
    [SerializeField] private int currentLives;

    [Header("Referências")]
    public GameUIManager uiManager;

    void Start()
    {
        currentLives = maxLives;

        if (uiManager == null)
            uiManager = FindObjectOfType<GameUIManager>();

        UpdateUI();
    }

    public int CurrentLives => currentLives; // ✅ Getter público seguro

    public void LoseLife()
    {
        currentLives--;

        if (currentLives < 0)
            currentLives = 0;

        UpdateUI();
        Debug.Log("💔 Vida perdida! Restam: " + currentLives);
    }

    public void GainLife()
    {
        if (currentLives < maxLives)
            currentLives++;

        UpdateUI();
        Debug.Log("💖 Vida ganha! Total: " + currentLives);
    }

    public void ResetLives()
    {
        currentLives = maxLives;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (uiManager != null)
            uiManager.UpdateLives(currentLives);
    }
}
