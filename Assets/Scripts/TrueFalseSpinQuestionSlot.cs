using UnityEngine;

// -----------------------------------------------------------------
// Igual que QuestionSlot, pero para el mecanismo de tubos giratorios
// (Verdadero/Falso). Usalo en la Zona 3.
// -----------------------------------------------------------------
public class TrueFalseSpinQuestionSlot : MonoBehaviour
{
    [Header("Plataforma de descanso (muestra la pregunta, se rompe con el tiempo)")]
    public RestPlatform restPlatform;
    [Tooltip("Punto exacto donde debe reaparecer el jugador si falla en este slot. Si lo dejas vacio, se usa la posicion de este mismo objeto")]
    public Transform retryPoint;

    [Header("Plataformas de respuesta (Verdadero / Falso, con tubo giratorio)")]
    public TrueFalseSpinPlatform platformVerdadero;
    public TrueFalseSpinPlatform platformFalso;

    public Transform RetryPointTransform => retryPoint != null ? retryPoint : transform;

    // La pregunta debe tener exactamente 2 respuestas: answers[0] y answers[1] son los
    // textos a mostrar (normalmente "Verdadero" y "Falso"), y correctAnswerIndex dice cual es.
    public void Activate(QuestionData question, QuestionZoneManager manager)
    {
        if (restPlatform != null)
        {
            restPlatform.zoneManager = manager;
            restPlatform.ResetPlatform(question.questionText);
        }

        bool verdaderoEsCorrecta = question.correctAnswerIndex == 0;

        platformVerdadero.Setup(question.answers[0], verdaderoEsCorrecta, manager);
        platformFalso.Setup(question.answers[1], !verdaderoEsCorrecta, manager);
    }

    public void ResetVisualState()
    {
        if (restPlatform != null)
            restPlatform.ResetPlatform(restPlatform.questionText != null ? restPlatform.questionText.text : "");

        if (platformVerdadero != null) platformVerdadero.ReactivateBodyOnly();
        if (platformFalso != null) platformFalso.ReactivateBodyOnly();
    }
}
