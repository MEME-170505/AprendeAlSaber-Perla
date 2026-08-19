using System.Collections.Generic;
using UnityEngine;

// -----------------------------------------------------------------
// Zona 4 (final): combina los 3 mecanismos anteriores en un solo
// obstaculo de 10 preguntas:
//   - 3 tramos de 2 opciones (QuestionSlot, como Zona 1)
//   - 4 tramos de 4 opciones (FourOptionQuestionSlot, como Zona 2)
//   - 3 tramos de Verdadero/Falso con tubos (TrueFalseSpinQuestionSlot, como Zona 3)
// en ESE orden (indices 0-2, 3-6, 7-9).
//
// Usa 3 bancos de preguntas distintos (puedes reusar los mismos
// QuestionBank de las Zonas 1, 2 y 3).
// -----------------------------------------------------------------
public class MixedCorridorZone : QuestionZoneManager
{
    [Header("Tramos de 2 opciones (los primeros 3)")]
    public QuestionBank twoOptionBank;
    public List<QuestionSlot> twoOptionSlots; // tamaño 3

    [Header("Tramos de 4 opciones (los siguientes 4)")]
    public QuestionBank fourOptionBank;
    public List<FourOptionQuestionSlot> fourOptionSlots; // tamaño 4

    [Header("Tramos de Verdadero/Falso (los ultimos 3)")]
    public QuestionBank trueFalseBank;
    public List<TrueFalseSpinQuestionSlot> trueFalseSlots; // tamaño 3

    private int TwoOptionCount => twoOptionSlots?.Count ?? 0;
    private int FourOptionCount => fourOptionSlots?.Count ?? 0;
    private int TrueFalseCount => trueFalseSlots?.Count ?? 0;

    protected override void BuildNewQuestionSequence()
    {
        questionSequence = new List<QuestionData>();
        questionSequence.AddRange(twoOptionBank.GetProgressiveQuestionSequence(2, TwoOptionCount));
        questionSequence.AddRange(fourOptionBank.GetProgressiveQuestionSequence(4, FourOptionCount));
        questionSequence.AddRange(trueFalseBank.GetProgressiveQuestionSequence(2, TrueFalseCount));

        currentQuestionIndex = 0;
        mistakeCount = 0;
        obstacleCompleted = false;
        RaiseMistakeCountChanged(mistakeCount, maxMistakes);
    }

    protected override void SetupPlatformsForQuestion(QuestionData question)
    {
        int i = currentQuestionIndex;

        if (i < TwoOptionCount)
        {
            twoOptionSlots[i].Activate(question, this);
        }
        else if (i < TwoOptionCount + FourOptionCount)
        {
            fourOptionSlots[i - TwoOptionCount].Activate(question, this);
        }
        else if (i < TwoOptionCount + FourOptionCount + TrueFalseCount)
        {
            trueFalseSlots[i - TwoOptionCount - FourOptionCount].Activate(question, this);
        }
        else
        {
            Debug.LogWarning("[MixedCorridorZone] Indice fuera de rango, revisa que las listas sumen 10 tramos en total.");
        }
    }

    protected override Transform GetRetryPoint()
    {
        int i = currentQuestionIndex;

        if (i < TwoOptionCount)
            return twoOptionSlots[i].RetryPointTransform;
        if (i < TwoOptionCount + FourOptionCount)
            return fourOptionSlots[i - TwoOptionCount].RetryPointTransform;
        if (i < TwoOptionCount + FourOptionCount + TrueFalseCount)
            return trueFalseSlots[i - TwoOptionCount - FourOptionCount].RetryPointTransform;

        return retryPoint;
    }

    protected override QuestionData GetReplacementQuestionForCurrentSlot()
    {
        int i = currentQuestionIndex;
        QuestionData failed = questionSequence[i];

        if (i < TwoOptionCount)
            return twoOptionBank.GetReplacementQuestion(2, failed, questionSequence);
        if (i < TwoOptionCount + FourOptionCount)
            return fourOptionBank.GetReplacementQuestion(4, failed, questionSequence);

        return trueFalseBank.GetReplacementQuestion(2, failed, questionSequence);
    }

    protected override void ResetAllSlots()
    {
        foreach (QuestionSlot slot in twoOptionSlots)
            if (slot != null) slot.ResetVisualState();

        foreach (FourOptionQuestionSlot slot in fourOptionSlots)
            if (slot != null) slot.ResetVisualState();

        foreach (TrueFalseSpinQuestionSlot slot in trueFalseSlots)
            if (slot != null) slot.ResetVisualState();
    }
}
