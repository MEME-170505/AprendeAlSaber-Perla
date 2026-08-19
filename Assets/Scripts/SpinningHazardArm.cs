using UnityEngine;

// -----------------------------------------------------------------
// Poner en el objeto que gira (el "eje central" con el tubo/brazo
// como hijo, que es el que tiene el Collider Trigger que golpea).
// Este objeto rota solo sobre su eje Y local -- el hijo (el tubo)
// va a barrer un circulo alrededor.
// -----------------------------------------------------------------
public class SpinningHazardArm : MonoBehaviour
{
    [Tooltip("Velocidad normal de giro, en grados por segundo")]
    public float rotationSpeed = 90f;

    [HideInInspector]
    public QuestionZoneManager zoneManager;

    private float currentSpeed;

    private void Start()
    {
        currentSpeed = rotationSpeed;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, currentSpeed * Time.deltaTime, Space.Self);
    }

    public void SetSpeed(float speed)
    {
        currentSpeed = speed;
    }

    public void ResetSpeed()
    {
        currentSpeed = rotationSpeed;
    }

    // Poner el Collider (Is Trigger) en el TUBO/BRAZO (hijo de este objeto), no aqui --
    // pero si prefieres ponerlo directo en este mismo objeto tambien funciona.
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (zoneManager != null)
            zoneManager.OnIncorrectAnswerFallDetected();
    }
}
