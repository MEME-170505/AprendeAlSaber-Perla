using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Referencias")]
    public Transform target;

    [Header("Configuración")]
    public float distance = 3f;
    public float height = 2f;
    public float mouseSensitivity = 150f;

    private float yaw = 0f;
    private float pitch = 20f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        // Movimiento del mouse
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Limitar movimiento vertical
        pitch = Mathf.Clamp(pitch, -20f, 60f);

        // Rotación de la cámara
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);

        // Posición de la cámara
        Vector3 offset = rotation * new Vector3(0, 0, -distance);

        transform.position = target.position + Vector3.up * height + offset;

        // Mirar al jugador
        transform.LookAt(target.position + Vector3.up);
    }
}