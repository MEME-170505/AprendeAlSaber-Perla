using UnityEngine;
using TMPro;

// -----------------------------------------------------------------
// Plataforma de respuesta con su propio tubo giratorio (SpinningHazardArm)
// encima. A diferencia de AnswerPlatform, esta NUNCA se rompe/desaparece
// al pisarla -- el peligro es el tubo, no la caida.
//
// Estructura recomendada:
//   TrueFalseSpinPlatform (este script, con el Trigger de ATERRIZAJE
//     -- un trigger delgado sobre el piso, separado del tubo)
//    ├─ PlatformBody (Mesh + Collider SOLIDO, el piso donde caminas)
//    ├─ AnswerText (TextMeshPro 3D, "Verdadero" / "Falso")
//    └─ EjeCentral (con SpinningHazardArm.cs)
//         └─ Tubo (Mesh + Collider Trigger, el brazo que gira y golpea)
// -----------------------------------------------------------------
public class TrueFalseSpinPlatform : MonoBehaviour
{
    [Tooltip("El piso solido de la plataforma (nunca se desactiva en esta zona)")]
    public GameObject platformBody;
    [Tooltip("Texto donde se muestra 'Verdadero' o 'Falso'")]
    public TMP_Text answerText;
    [Tooltip("El tubo giratorio de ESTA plataforma")]
    public SpinningHazardArm hazardArm;
    [Tooltip("Multiplicador de velocidad cuando el jugador pisa esta plataforma siendo la INCORRECTA")]
    public float wrongAnswerSpeedMultiplier = 6f;

    private bool isCorrect;
    private QuestionZoneManager zoneManager;
    private bool landedTriggered;

    // Llamado por el QuestionSlot cada vez que se plantea una pregunta nueva
    public void Setup(string text, bool correct, QuestionZoneManager manager)
    {
        if (answerText != null) answerText.text = text;
        isCorrect = correct;
        zoneManager = manager;
        landedTriggered = false;

        if (hazardArm != null)
        {
            hazardArm.zoneManager = manager;
            hazardArm.ResetSpeed(); // vuelve a la velocidad normal en cada pregunta nueva
        }

        if (platformBody != null) platformBody.SetActive(true);
    }

    // Reactiva visualmente (usado al reiniciar toda la zona)
    public void ReactivateBodyOnly()
    {
        if (platformBody != null) platformBody.SetActive(true);
        if (hazardArm != null) hazardArm.ResetSpeed();
    }

    // Este trigger es el de ATERRIZAJE (poner sobre la superficie del piso, no en el tubo)
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (isCorrect)
        {
            if (landedTriggered) return; // solo cuenta la primera vez que aterrizas bien
            landedTriggered = true;
            zoneManager.OnCorrectAnswer(null); // null: en esta zona las plataformas nunca se auto-desactivan
        }
        else
        {
            // OJO: no marcamos landedTriggered aqui a proposito -- queremos que la velocidad
            // se siga reafirmando mientras el jugador siga parado/rondando la incorrecta.
            if (hazardArm != null)
                hazardArm.SetSpeed(hazardArm.rotationSpeed * wrongAnswerSpeedMultiplier);
        }
    }
}
