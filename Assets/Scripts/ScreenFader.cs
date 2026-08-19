using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get; private set; }

    [Tooltip("Duración del fade a negro")]
    public float fadeOutDuration = 0.4f;
    [Tooltip("Duración del fade de regreso")]
    public float fadeInDuration = 0.4f;

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        // Singleton simple
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
    }

    /// <summary>
    /// Hace fade a negro, ejecuta onBlackScreen (aquí haces el teleport/reset),
    /// y luego hace fade de regreso.
    /// </summary>
    public void FadeOutAndIn(Action onBlackScreen)
    {
        StartCoroutine(FadeRoutine(onBlackScreen));
    }

    private IEnumerator FadeRoutine(Action onBlackScreen)
    {
        canvasGroup.blocksRaycasts = true;

        // Fade out (a negro)
        yield return Fade(0f, 1f, fadeOutDuration);

        // Aquí la pantalla ya está totalmente negra
        onBlackScreen?.Invoke();

        // Pequeño frame de margen para asegurar que el teleport ya se aplicó
        yield return null;

        // Fade in (de regreso al juego)
        yield return Fade(1f, 0f, fadeInDuration);

        canvasGroup.blocksRaycasts = false;
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        canvasGroup.alpha = from;
        while (t < duration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        canvasGroup.alpha = to;
    }
}