using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

// -----------------------------------------------------------------
// La plataforma de "descanso" de cada QuestionSlot. El jugador
// aterriza aqui, lee la pregunta, y tiene pocos segundos antes de
// que se rompa (si sigue parado encima cuando se rompe, cae -- el
// ErrorVoidTrigger de abajo ya lo detecta como fallo, no hace falta
// logica extra para eso).
//
// En vez de temblar, en los ultimos segundos antes de romperse el
// color del "Platform Body" cambia gradualmente hacia rojo, como
// advertencia visual.
//
// Estructura recomendada (igual que AnswerPlatform):
//   RestPlatform (este script, con el Collider Trigger)
//    └─ PlatformBody (Mesh + Collider SOLIDO -- puede ser cualquier
//       prefab, ej. una piedra, no importa cuantos materiales tenga)
//    └─ QuestionText (TextMeshPro 3D)
// -----------------------------------------------------------------
[RequireComponent(typeof(Collider))]
public class RestPlatform : MonoBehaviour
{
    [Tooltip("El objeto con el Mesh + Collider solido de esta plataforma (puede tener uno o varios Renderers, ej. una piedra)")]
    public GameObject platformBody;
    [Tooltip("Texto donde se muestra la pregunta mientras el jugador esta parado aqui")]
    public TMP_Text questionText;
    [Tooltip("Segundos totales que dura la plataforma desde que el jugador la pisa hasta que se rompe")]
    public float breakDelay = 3f;
    [Tooltip("En los ultimos X segundos antes de romperse, el color empieza a cambiar hacia rojo como advertencia")]
    public float warningTime = 1f;
    [Tooltip("Color de advertencia hacia el que cambia gradualmente")]
    public Color warningColor = Color.red;

    [HideInInspector]
    public QuestionZoneManager zoneManager;

    private bool triggeredThisActivation;
    private Coroutine breakRoutine;

    private Renderer[] renderers;
    private Color[] originalColors;

    private void Awake()
    {
        CacheRenderersAndColors();
    }

    private void CacheRenderersAndColors()
    {
        if (platformBody == null) return;

        renderers = platformBody.GetComponentsInChildren<Renderer>();
        originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            originalColors[i] = renderers[i].material.color;
        }
    }

    // Llamalo cada vez que este slot se (re)activa: nueva pregunta, reintento, o reset de zona.
    public void ResetPlatform(string text)
    {
        if (questionText != null) questionText.text = text;

        if (breakRoutine != null)
        {
            StopCoroutine(breakRoutine);
            breakRoutine = null;
        }

        if (platformBody != null)
        {
            platformBody.SetActive(true);
        }

        RestoreOriginalColors();
        triggeredThisActivation = false;
    }

    private void RestoreOriginalColors()
    {
        if (renderers == null) return;

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
                renderers[i].material.color = originalColors[i];
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggeredThisActivation) return;
        if (!other.CompareTag("Player")) return;

        triggeredThisActivation = true;

        if (zoneManager != null)
            zoneManager.OnPlayerReachedRestPlatform();

        breakRoutine = StartCoroutine(WarnThenBreak());
    }

    private IEnumerator WarnThenBreak()
    {
        float waitBeforeWarning = Mathf.Max(0f, breakDelay - warningTime);
        if (waitBeforeWarning > 0f)
            yield return new WaitForSeconds(waitBeforeWarning);

        float elapsed = 0f;
        while (elapsed < warningTime)
        {
            float t = elapsed / warningTime;

            if (renderers != null)
            {
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] != null)
                        renderers[i].material.color = Color.Lerp(originalColors[i], warningColor, t);
                }
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (platformBody != null)
        {
            platformBody.SetActive(false); // si el jugador sigue aqui, cae (ErrorVoidTrigger lo detecta)
        }

        breakRoutine = null;
    }
}