using System;
using System.Collections.Generic;
using UnityEngine;

// -----------------------------------------------------------------
// Clase base para cualquier obstaculo de preguntas (2 opciones,
// 4 opciones, verdadero/falso, un pasillo mixto...). Maneja TODA
// la logica compartida:
//  - Armar la secuencia de preguntas (rejugable, dificultad progresiva)
//  - Contar respuestas correctas / errores
//  - Reintentar la MISMA pregunta-slot con OTRA pregunta si falla
//  - Reiniciar la zona completa si llega al maximo de errores
//  - Entregar la reliquia al completar
//  - Avisar al HUD el progreso actual (para la barra de preguntas)
//
// Cada variante concreta hereda de esta clase e implementa:
//  - SetupPlatformsForQuestion(): como arma SUS plataformas para la pregunta actual
//  - ResetAllSlots(): como reactiva TODAS sus plataformas (usado al reiniciar la zona)
//  - GetRetryPoint() (opcional): a donde regresa el jugador si falla UNA pregunta.
//  - BuildNewQuestionSequence() (opcional): por defecto usa 'questionBank' +
//    'numberOfOptions'; sobreescribela si necesitas combinar varios bancos
//    (ej. la Zona 4, que mezcla 2 opciones + 4 opciones + verdadero/falso).
//  - GetReplacementQuestionForCurrentSlot() (opcional): igual que arriba, pero
//    para cuando hay que reemplazar UNA pregunta tras fallarla.
// -----------------------------------------------------------------
public abstract class QuestionZoneManager : MonoBehaviour
{
    // El HUD se suscribe a esto para actualizar su barra de progreso de preguntas.
    public static event Action<int, int> OnQuestionProgressChanged;
    // El HUD se suscribe a esto para las "X" de errores.
    public static event Action<int, int> OnMistakeCountChanged;

    [Header("Configuracion general")]
    [Tooltip("Banco de preguntas POR DEFECTO (usado solo si no se sobreescribe BuildNewQuestionSequence)")]
    public QuestionBank questionBank;
    [Tooltip("Cuantas preguntas debe responder bien el jugador para pasar este obstaculo")]
    public int questionsToComplete = 10;
    [Tooltip("Cuantos errores TOTALES (en todo el obstaculo) permite antes de reiniciar la zona completa")]
    public int maxMistakes = 3;
    [Tooltip("Cuantas opciones tiene cada pregunta POR DEFECTO (usado solo si no se sobreescribe)")]
    public int numberOfOptions = 2;

    [Header("Puntos de teleport")]
    public Transform retryPoint;
    public Transform zoneResetPoint;
    public Transform postCompletionRespawnPoint;

    protected List<QuestionData> questionSequence;
    protected int currentQuestionIndex = 0;
    protected int mistakeCount = 0;
    protected Player currentPlayer;
    protected bool obstacleCompleted = false;
    private AnswerPlatform lastCorrectPlatform;

    protected virtual void Start()
    {
        BuildNewQuestionSequence();
    }

    // Arma 'questionSequence' desde cero. Por defecto usa un solo banco + numberOfOptions.
    // Sobreescribela para combinar varios bancos (ej. Zona 4).
    protected virtual void BuildNewQuestionSequence()
    {
        questionSequence = questionBank.GetProgressiveQuestionSequence(numberOfOptions, questionsToComplete);
        currentQuestionIndex = 0;
        mistakeCount = 0;
        obstacleCompleted = false;
        RaiseMistakeCountChanged(mistakeCount, maxMistakes);
    }

    public void BeginObstacle(Player player)
    {
        currentPlayer = player;
        ShowCurrentQuestion();
    }

    private void ShowCurrentQuestion()
    {
        RaiseQuestionProgressChanged(Mathf.Min(currentQuestionIndex, questionsToComplete), questionsToComplete);

        if (currentQuestionIndex >= questionSequence.Count)
        {
            CompleteObstacle();
            return;
        }

        QuestionData question = questionSequence[currentQuestionIndex];
        SetupPlatformsForQuestion(question);
    }

    protected abstract void SetupPlatformsForQuestion(QuestionData question);
    protected abstract void ResetAllSlots();
    protected virtual Transform GetRetryPoint() => retryPoint;

    // Que pregunta usar cuando el jugador falla el slot actual. Por defecto pide un
    // reemplazo al banco unico; sobreescribela si tienes varios bancos combinados.
    protected virtual QuestionData GetReplacementQuestionForCurrentSlot()
    {
        return questionBank.GetReplacementQuestion(numberOfOptions, questionSequence[currentQuestionIndex], questionSequence);
    }

    public void OnCorrectAnswer(AnswerPlatform platformPisada)
    {
        lastCorrectPlatform = platformPisada;
        currentQuestionIndex++;
        ShowCurrentQuestion();
    }

    public void OnPlayerReachedRestPlatform()
    {
        if (lastCorrectPlatform != null)
        {
            lastCorrectPlatform.ForceDisableBody();
            lastCorrectPlatform = null;
        }
    }

    public void OnIncorrectAnswerFallDetected()
    {
        if (obstacleCompleted)
        {
            RunWithFade(() =>
            {
                if (currentPlayer != null && postCompletionRespawnPoint != null)
                    currentPlayer.TeleportTo(postCompletionRespawnPoint.position, postCompletionRespawnPoint.rotation);
            });
            return;
        }

        mistakeCount++;
        RaiseMistakeCountChanged(mistakeCount, maxMistakes);

        if (mistakeCount >= maxMistakes)
        {
            RunWithFade(DoZoneReset);
        }
        else
        {
            RunWithFade(DoRetrySameQuestionSlot);
        }
    }

    private void RunWithFade(Action action)
    {
        if (ScreenFader.Instance != null)
            ScreenFader.Instance.FadeOutAndIn(action);
        else
            action?.Invoke();
    }

    private void DoRetrySameQuestionSlot()
    {
        questionSequence[currentQuestionIndex] = GetReplacementQuestionForCurrentSlot();

        Transform destination = GetRetryPoint();
        if (currentPlayer != null && destination != null)
            currentPlayer.TeleportTo(destination.position, destination.rotation);

        ShowCurrentQuestion();
    }

    private void DoZoneReset()
    {
        BuildNewQuestionSequence();
        ResetAllSlots();
        lastCorrectPlatform = null;

        if (currentPlayer != null && zoneResetPoint != null)
            currentPlayer.TeleportTo(zoneResetPoint.position, zoneResetPoint.rotation);

        ShowCurrentQuestion();
    }

    protected virtual void CompleteObstacle()
    {
        obstacleCompleted = true;
        // La reliquia es un objeto fisico (ver RelicPickup.cs), ya no se entrega aqui.
    }

    protected static void RaiseMistakeCountChanged(int current, int max) => OnMistakeCountChanged?.Invoke(current, max);
    protected static void RaiseQuestionProgressChanged(int current, int total) => OnQuestionProgressChanged?.Invoke(current, total);

    public static void ResetQuestionProgressDisplay(int totalDeLaSiguienteZona)
    {
        OnQuestionProgressChanged?.Invoke(0, totalDeLaSiguienteZona);
    }
}