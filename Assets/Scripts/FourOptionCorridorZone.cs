using System.Collections.Generic;
using UnityEngine;

// -----------------------------------------------------------------
// Igual que TwoOptionCorridorZone, pero para preguntas de 4 opciones.
// Poner en el objeto manager de la Zona 2 (y las que sigan usando
// 4 opciones). Recuerda poner "Number Of Options" en 4 en el
// Inspector (campo heredado de QuestionZoneManager).
// -----------------------------------------------------------------
public class FourOptionCorridorZone : QuestionZoneManager
{
    [Header("Pasillo de tramos (uno por cada pregunta, EN ORDEN)")]
    public List<FourOptionQuestionSlot> slots;

    protected override void SetupPlatformsForQuestion(QuestionData question)
    {
        if (currentQuestionIndex < 0 || currentQuestionIndex >= slots.Count)
        {
            Debug.LogWarning("[FourOptionCorridorZone] No hay un FourOptionQuestionSlot para el indice actual. Revisa que 'slots' tenga tantos elementos como 'questionsToComplete'.");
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
        foreach (FourOptionQuestionSlot slot in slots)
        {
            if (slot != null) slot.ResetVisualState();
        }
    }
}
