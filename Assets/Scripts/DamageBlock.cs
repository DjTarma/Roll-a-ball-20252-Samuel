using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DamageBlock : MonoBehaviour
{
    [Header("Referência ao Player")]
    public PlayerLives playerLives; // Arraste o Player ou GameObject com PlayerLives aqui

    void Start()
    {
        // Certifica que o Collider está como Trigger
        Collider col = GetComponent<Collider>();
        if (!col.isTrigger)
            col.isTrigger = true;

        // Tenta encontrar o PlayerLives automaticamente, se não estiver arrastado
        if (playerLives == null)
            playerLives = FindObjectOfType<PlayerLives>();
    }

    void OnTriggerEnter(Collider other)
    {
        // Só afeta o jogador
        if (other.CompareTag("Player"))
        {
            if (playerLives != null)
                playerLives.LoseLife(); // Deduz uma vida e atualiza a UI
            else
                Debug.LogWarning("⚠️ PlayerLives não atribuído no DamageBlock!");
        }
    }
}
