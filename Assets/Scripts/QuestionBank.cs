using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// -----------------------------------------------------------------
// El banco de todas las preguntas del juego. Un solo asset, crealo con:
// Click derecho en Project > Create > Game > Question Bank
// Arrastra ahi TODAS tus preguntas (de 2 opciones, 4 opciones, etc,
// todas revueltas en la misma lista, el filtro se hace por codigo).
// -----------------------------------------------------------------
[CreateAssetMenu(fileName = "QuestionBank", menuName = "Game/Question Bank")]
public class QuestionBank : ScriptableObject
{
    public List<QuestionData> questions = new List<QuestionData>();

    // Arma una secuencia de 'count' preguntas con 'numOptions' respuestas cada una,
    // ordenadas de mas facil a mas dificil en general, pero elegidas al azar dentro
    // de cada tramo de dificultad -- asi cada partida es distinta (rejugable) pero
    // siempre va de menos a mas dificil.
    public List<QuestionData> GetProgressiveQuestionSequence(int numOptions, int count)
    {
        List<QuestionData> pool = questions
            .Where(q => q.answers.Count == numOptions)
            .OrderBy(q => q.difficulty)
            .ToList();

        if (pool.Count == 0)
        {
            Debug.LogWarning($"QuestionBank: no hay preguntas con {numOptions} opciones.");
            return new List<QuestionData>();
        }

        List<QuestionData> result = new List<QuestionData>();
        int chunkSize = Mathf.Max(1, pool.Count / count);

        for (int i = 0; i < count; i++)
        {
            int chunkStart = Mathf.Min(i * chunkSize, pool.Count - 1);
            int chunkEnd = (i == count - 1) ? pool.Count : Mathf.Min(chunkStart + chunkSize, pool.Count);
            if (chunkEnd <= chunkStart) chunkEnd = Mathf.Min(chunkStart + 1, pool.Count);

            List<QuestionData> chunk = pool.GetRange(chunkStart, chunkEnd - chunkStart);
            QuestionData picked = chunk[Random.Range(0, chunk.Count)];
            result.Add(picked);
        }

        return result;
    }

    // Cuando el jugador falla una pregunta y hay que darle otra en su lugar
    // (para que no sea solo memorizar en que plataforma estaba la correcta).
    // Intenta mantener una dificultad similar a la que fallo.
    public QuestionData GetReplacementQuestion(int numOptions, QuestionData failedQuestion, List<QuestionData> currentSequence)
    {
        List<QuestionData> pool = questions
            .Where(q => q.answers.Count == numOptions && q != failedQuestion && !currentSequence.Contains(q))
            .ToList();

        if (pool.Count == 0)
        {
            // No hay otra pregunta disponible distinta -- se repite la misma para no romper el flujo.
            return failedQuestion;
        }

        List<QuestionData> sameDifficulty = pool.Where(q => q.difficulty == failedQuestion.difficulty).ToList();
        List<QuestionData> finalPool = sameDifficulty.Count > 0 ? sameDifficulty : pool;

        return finalPool[Random.Range(0, finalPool.Count)];
    }
}
