using System.Collections.Generic;
using UnityEngine;

// -----------------------------------------------------------------
// Igual que QuestionSlot, pero para preguntas de 4 opciones
// (1 correcta + 3 incorrectas). Usalo en la Zona 2 en adelante.
// -----------------------------------------------------------------
public class FourOptionQuestionSlot : MonoBehaviour
{
    [Header("Plataforma de descanso (muestra la pregunta, se rompe con el tiempo)")]
    public RestPlatform restPlatform;
    [Tooltip("Punto exacto donde debe reaparecer el jugador si falla en este slot. Si lo dejas vacio, se usa la posicion de este mismo objeto")]
    public Transform retryPoint;

    [Header("Plataformas de respuesta (4 opciones)")]
    public AnswerPlatform answerA;
    public AnswerPlatform answerB;
    public AnswerPlatform answerC;
    public AnswerPlatform answerD;

    public Transform RetryPointTransform => retryPoint != null ? retryPoint : transform;

    // Activa este slot con una pregunta real: reinicia el descanso y reparte las 4
    // respuestas (mezcladas al azar) entre las 4 plataformas.
    public void Activate(QuestionData question, QuestionZoneManager manager)
    {
        if (restPlatform != null)
        {
            restPlatform.zoneManager = manager;
            restPlatform.ResetPlatform(question.questionText);
        }

        AnswerPlatform[] platforms = { answerA, answerB, answerC, answerD };

        // Mezcla el ORDEN en que las 4 respuestas se reparten entre las 4 plataformas
        List<int> answerIndices = new List<int> { 0, 1, 2, 3 };
        for (int i = answerIndices.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (answerIndices[i], answerIndices[j]) = (answerIndices[j], answerIndices[i]);
        }

        for (int i = 0; i < platforms.Length; i++)
        {
            int answerIndex = answerIndices[i];
            bool isCorrect = answerIndex == question.correctAnswerIndex;
            platforms[i].Setup(question.answers[answerIndex], isCorrect, manager);
        }
    }

    // Solo reactiva visualmente este slot (sin asignar pregunta todavia) -- usado al
    // reiniciar TODA la zona.
    public void ResetVisualState()
    {
        if (restPlatform != null)
            restPlatform.ResetPlatform(restPlatform.questionText != null ? restPlatform.questionText.text : "");

        if (answerA != null) answerA.ReactivateBodyOnly();
        if (answerB != null) answerB.ReactivateBodyOnly();
        if (answerC != null) answerC.ReactivateBodyOnly();
        if (answerD != null) answerD.ReactivateBodyOnly();
    }
}
