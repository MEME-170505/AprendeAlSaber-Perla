using UnityEngine;

// -----------------------------------------------------------------
// Representa UN tramo del pasillo (una de las 10 preguntas):
// su plataforma de descanso (donde lee la pregunta) + sus 2
// plataformas de respuesta. Ponerlo en un objeto vacio que agrupe
// a los 3 (puede ser el padre de los 3 en la Hierarchy, no es
// obligatorio pero ayuda a mantener el orden).
// -----------------------------------------------------------------
public class QuestionSlot : MonoBehaviour
{
    [Header("Plataforma de descanso (muestra la pregunta, se rompe con el tiempo)")]
    public RestPlatform restPlatform;
    [Tooltip("Punto exacto donde debe reaparecer el jugador si falla en este slot. Si lo dejas vacio, se usa la posicion de este mismo objeto")]
    public Transform retryPoint;

    [Header("Plataformas de respuesta (2 opciones)")]
    public AnswerPlatform answerA;
    public AnswerPlatform answerB;

    public Transform RetryPointTransform => retryPoint != null ? retryPoint : transform;

    // Activa este slot con una pregunta real: reinicia la plataforma de descanso
    // y arma las 2 respuestas (una correcta al azar en A o en B).
    public void Activate(QuestionData question, QuestionZoneManager manager)
    {
        if (restPlatform != null)
        {
            restPlatform.zoneManager = manager;
            restPlatform.ResetPlatform(question.questionText);
        }

        int correctIndex = question.correctAnswerIndex;
        int incorrectIndex = (correctIndex == 0) ? 1 : 0;

        string correctText = question.answers[correctIndex];
        string incorrectText = question.answers[incorrectIndex];

        bool correctIsA = Random.value < 0.5f;

        if (correctIsA)
        {
            answerA.Setup(correctText, true, manager);
            answerB.Setup(incorrectText, false, manager);
        }
        else
        {
            answerA.Setup(incorrectText, false, manager);
            answerB.Setup(correctText, true, manager);
        }
    }

    // Solo reactiva visualmente este slot (sin asignar una pregunta todavia) -- se usa
    // al reiniciar TODA la zona, para los slots que no son el actual (a esos les llega
    // su pregunta real despues, cuando el jugador los alcance).
    public void ResetVisualState()
    {
        if (restPlatform != null)
            restPlatform.ResetPlatform(restPlatform.questionText != null ? restPlatform.questionText.text : "");

        if (answerA != null) answerA.ReactivateBodyOnly();
        if (answerB != null) answerB.ReactivateBodyOnly();
    }
}