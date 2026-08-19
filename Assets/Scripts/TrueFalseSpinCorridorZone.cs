using System.Collections.Generic;
using UnityEngine;

// -----------------------------------------------------------------
// Igual que TwoOptionCorridorZone, pero para el mecanismo de tubos
// giratorios (Verdadero/Falso). Poner en el objeto manager de la
// Zona 3. Recuerda dejar "Number Of Options" en 2.
// -----------------------------------------------------------------
public class TrueFalseSpinCorridorZone : QuestionZoneManager
{
    [Header("Pasillo de tramos (uno por cada pregunta, EN ORDEN)")]
    public List<TrueFalseSpinQuestionSlot> slots;

    protected override void SetupPlatformsForQuestion(QuestionData question)
    {
        if (currentQuestionIndex < 0 || currentQuestionIndex >= slots.Count)
        {
            Debug.LogWarning("[TrueFalseSpinCorridorZone] No hay un slot para el indice actual.");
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
        foreach (TrueFalseSpinQuestionSlot slot in slots)
        {
            if (slot != null) slot.ResetVisualState();
        }
    }
}
