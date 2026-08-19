using UnityEngine;

// -----------------------------------------------------------------
// Poner en un Collider grande marcado "Is Trigger", debajo de las
// plataformas de un obstaculo de preguntas. Al Game Object ponle el
// Tag "Error" (create el tag si no existe, igual que hiciste con
// InitialSpawnPoint).
// -----------------------------------------------------------------
[RequireComponent(typeof(Collider))]
public class ErrorVoidTrigger : MonoBehaviour
{
    [Tooltip("El QuestionZoneManager (o su clase hija, ej. TwoOptionQuestionZone) al que le avisa esta caida")]
    public QuestionZoneManager zoneManager;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[ErrorVoidTrigger] Detecto: {other.name} (tag: {other.tag})");

        if (!other.CompareTag("Player")) return;
        if (zoneManager == null)
        {
            Debug.LogWarning("[ErrorVoidTrigger] zoneManager es NULL, revisa el campo en el Inspector.");
            return;
        }

        Debug.Log("[ErrorVoidTrigger] Llamando OnIncorrectAnswerFallDetected...");
        zoneManager.OnIncorrectAnswerFallDetected();
    }
}