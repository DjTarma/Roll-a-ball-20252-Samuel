using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    [Header("Referência do jogador")]
    public Transform player; // Objeto da bola

    [Header("Distância e rotação")]
    public float distance = 8f;     // Distância da câmera em relação ao jogador
    public float height = 3f;       // Altura da câmera
    public float rotationSpeed = 100f; // Velocidade de rotação com o mouse

    [Header("Limites de ângulo vertical")]
    public float minYAngle = -20f;
    public float maxYAngle = 60f;

    private float currentX = 0f;
    private float currentY = 20f; // Ângulo inicial da câmera

    void Update()
    {
        // Movimento do mouse
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        currentX += mouseX * rotationSpeed * Time.deltaTime;
        currentY -= mouseY * rotationSpeed * Time.deltaTime;
        currentY = Mathf.Clamp(currentY, minYAngle, maxYAngle);
    }

    void LateUpdate()
    {
        if (player == null) return;

        // Calcula rotação e posição da câmera
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 direction = new Vector3(0, height, -distance);
        Vector3 position = player.position + rotation * direction;

        // Atualiza transform
        transform.position = position;
        transform.LookAt(player.position + Vector3.up * 1f);
    }
void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}