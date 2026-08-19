using UnityEngine;
using TMPro;

// -----------------------------------------------------------------
// Poner este script en un Trigger (Collider marcado Is Trigger) que
// cubra la superficie de la plataforma, un poco arriba del piso solido.
//
// Estructura recomendada de cada plataforma:
//   AnswerPlatform (este objeto, con el Trigger para detectar al jugador)
//    └─ PlatformBody (el Mesh + Collider SOLIDO donde el jugador para)
//    └─ AnswerText (TextMeshPro 3D, flotando sobre la plataforma)
//
// Si la respuesta es incorrecta, se desactiva "PlatformBody" de inmediato
// (el jugador cae al vacio de abajo). Si es correcta, se queda activa
// hasta que el jugador pise el SIGUIENTE descanso (RestPlatform) --
// el QuestionZoneManager se encarga de avisarle cuando debe apagarse.
// -----------------------------------------------------------------
public class AnswerPlatform : MonoBehaviour
{
    [Tooltip("El objeto con el Mesh + Collider solido de la plataforma. Se apaga si la respuesta es incorrecta")]
    public GameObject platformBody;
    [Tooltip("Texto (TextMeshPro) donde se muestra la respuesta de esta plataforma")]
    public TMP_Text answerText;

    private bool isCorrect;
    private QuestionZoneManager zoneManager;
    private bool triggered;
    private Vector3 bodyOriginalLocalPos;

    private void Awake()
    {
        if (platformBody != null)
            bodyOriginalLocalPos = platformBody.transform.localPosition;
    }

    // Llamado por el QuestionSlot cada vez que se plantea una pregunta nueva
    public void Setup(string text, bool correct, QuestionZoneManager manager)
    {
        if (answerText != null) answerText.text = text;
        isCorrect = correct;
        zoneManager = manager;
        triggered = false;

        ReactivateBodyOnly();
    }

    // Solo vuelve a activar el cuerpo fisico, sin tocar texto/correctitud (usado al reiniciar
    // toda la zona, antes de que le llegue su turno real con Setup()).
    public void ReactivateBodyOnly()
    {
        if (platformBody != null)
        {
            platformBody.transform.localPosition = bodyOriginalLocalPos;
            platformBody.SetActive(true);
        }
    }

    // La apaga de inmediato (la llama el QuestionZoneManager cuando el jugador
    // ya piso el siguiente descanso, para que esta deje de poder pisarse/verse).
    public void ForceDisableBody()
    {
        if (platformBody != null) platformBody.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;

        if (isCorrect)
        {
            zoneManager.OnCorrectAnswer(this);
        }
        else
        {
            if (platformBody != null) platformBody.SetActive(false); // deja caer al jugador de inmediato
        }
    }
}