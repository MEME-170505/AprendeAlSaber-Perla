using System.Collections.Generic;
using UnityEngine;

// -----------------------------------------------------------------
// Obstaculo de preguntas como PASILLO FISICO: una lista de
// QuestionSlot, uno por cada pregunta, en el orden en que el
// jugador los recorre caminando/saltando de verdad por el mapa.
//
// El tamaño de 'slots' debe coincidir con 'questionsToComplete'
// (10 elementos para 10 preguntas).
// -----------------------------------------------------------------
public class TwoOptionCorridorZone : QuestionZoneManager
{
    [Header("Pasillo de tramos (uno por cada pregunta, EN ORDEN)")]
    public List<QuestionSlot> slots;

    protected override void SetupPlatformsForQuestion(QuestionData question)
    {
        if (currentQuestionIndex < 0 || currentQuestionIndex >= slots.Count)
        {
            Debug.LogWarning("[TwoOptionCorridorZone] No hay un QuestionSlot para el indice actual. Revisa que 'slots' tenga tantos elementos como 'questionsToComplete'.");
            return;
        }

        slots[currentQuestionIndex].Activate(question, this);
    }

    protected override Transform GetRetryPoint()
    {
        if (currentQuestionIndex < 0 || currentQuestionIndex >= slots.Count) return retryPoint;
        return slots[currentQuestionIndex].RetryPointTransform;
    }

    protected override void ResetAllSlots()
    {
        foreach (QuestionSlot slot in slots)
        {
            if (slot != null) slot.ResetVisualState();
        }
    }
}
