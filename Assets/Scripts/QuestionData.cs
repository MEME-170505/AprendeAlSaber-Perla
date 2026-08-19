using System.Collections.Generic;
using UnityEngine;

// -----------------------------------------------------------------
// Una pregunta individual. Crea un asset por cada pregunta con:
// Click derecho en Project > Create > Game > Question
// -----------------------------------------------------------------
[CreateAssetMenu(fileName = "Question", menuName = "Game/Question")]
public class QuestionData : ScriptableObject
{
    [TextArea(2, 4)]
    public string questionText;

    [Tooltip("Lista de respuestas. La cantidad de elementos define para que tipo de obstaculo sirve (2 = obstaculo de 2 opciones, 4 = obstaculo de 4 opciones, etc)")]
    public List<string> answers = new List<string>();

    [Tooltip("Indice (dentro de 'answers') de cual es la respuesta correcta")]
    public int correctAnswerIndex = 0;

    [Range(1, 5)]
    [Tooltip("1 = mas facil, 5 = mas dificil. Se usa para ordenar las preguntas de menos a mas dificiles dentro de una zona")]
    public int difficulty = 1;
}
