using UnityEngine;
using TMPro;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float speed = 8f;
    public float jumpForce = 7f;
    public int maxJumps = 2;

    private int jumpCount = 0;
    private Rigidbody rb;
    private Vector3 spawnPoint;

    [Header("Referências")]
    public Transform cameraTransform;
    public GameUIManager uiManager;       // Arraste o GameUIManager aqui
    public PlayerLives playerLives;       // Arraste o PlayerLives aqui

    [Header("Contador de PickUps")]
    public int count = 0;
    public TextMeshProUGUI countText;     // Arraste o CountText aqui
    public GameObject winTextObject;      // Arraste o WinTextObject aqui

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        spawnPoint = transform.position;

        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;

        if (playerLives == null)
            playerLives = GetComponent<PlayerLives>();

        // Começa invisível
        if (winTextObject != null)
            winTextObject.SetActive(false);

        count = 0;
        SetCountText();
    }

    void Update()
    {
        MovePlayer();
        HandleJump();
    }

    void MovePlayer()
    {
        float moveH = Input.GetAxis("Horizontal");
        float moveV = Input.GetAxis("Vertical");

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        Vector3 moveDir = forward * moveV + right * moveH;
        Vector3 targetVel = moveDir * speed;
        targetVel.y = rb.velocity.y; // mantém gravidade
        rb.velocity = targetVel;
    }

    void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJumps)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpCount++;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            jumpCount = 0;
    }

    void OnTriggerEnter(Collider other)
    {
        // Coleta PickUp
        if (other.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);

            count = count + 1;
            SetCountText();

            if (uiManager != null)
                uiManager.CollectCoin();
            else
                Debug.LogWarning("⚠️ uiManager não atribuído no PlayerController!");

            // Condição de vitória
            if (count >= 12) // Número total de PickUps
            {
                if (winTextObject != null)
                    winTextObject.SetActive(true);
            }
        }
        // Hazard
        else if (other.CompareTag("Hazard"))
        {
            if (playerLives != null)
                playerLives.LoseLife();

            Respawn();
        }
    }

void SetCountText()
{
    if (count < 15)
    {
        if (countText != null)
            countText.text = ""; // não mostra nada enquanto não vence

        if (winTextObject != null)
            winTextObject.SetActive(false);
    }
    else
    {
        if (countText != null)
            countText.text = "You Win!"; // mostrará "You Win!" quando atingir 15 pickups

        if (winTextObject != null)
            winTextObject.SetActive(true);
    }
}


    /// <summary>
    /// Reseta o jogador para o spawn point
    /// </summary>
    public void Respawn()
    {
        rb.velocity = Vector3.zero;
        transform.position = spawnPoint;
    }
}
