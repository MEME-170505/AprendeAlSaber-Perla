using UnityEngine;
using TMPro;

// -----------------------------------------------------------------
// Obstaculo de preguntas con 2 plataformas (una correcta, una
// incorrecta). Poner en un GameObject vacio junto a las 2 plataformas
// y el vacio de abajo.
// -----------------------------------------------------------------
public class TwoOptionQuestionZone : QuestionZoneManager
{
    [Header("Plataformas de este obstaculo (2 opciones)")]
    public AnswerPlatform platformA;
    public AnswerPlatform platformB;

    [Tooltip("Texto grande donde se muestra la pregunta actual (puede ser UI o TextMeshPro 3D)")]
    public TMP_Text questionDisplayText;

    protected override void SetupPlatformsForQuestion(QuestionData question)
    {
        if (questionDisplayText != null)
            questionDisplayText.text = question.questionText;

        int correctIndex = question.correctAnswerIndex;
        int incorrectIndex = (correctIndex == 0) ? 1 : 0;

        string correctText = question.answers[correctIndex];
        string incorrectText = question.answers[incorrectIndex];

        // Al azar, la correcta puede caer en la plataforma A o en la B
        bool correctIsA = Random.value < 0.5f;

        if (correctIsA)
        {
            platformA.Setup(correctText, true, this);
            platformB.Setup(incorrectText, false, this);
        }
        else
        {
            platformA.Setup(incorrectText, false, this);
            platformB.Setup(correctText, true, this);
        }
    }

    // Este obstaculo reutiliza siempre el mismo par de plataformas, asi que "reiniciar todo"
    // es lo mismo que reactivar ese unico par (la proxima pregunta las vuelve a configurar).
    protected override void ResetAllSlots()
    {
        if (platformA != null) platformA.ReactivateBodyOnly();
        if (platformB != null) platformB.ReactivateBodyOnly();
    }
}