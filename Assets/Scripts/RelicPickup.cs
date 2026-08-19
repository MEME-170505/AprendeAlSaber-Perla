using UnityEngine;

// -----------------------------------------------------------------
// Poner en el objeto 3D de la reliquia, con un Collider marcado
// "Is Trigger" (puede ser mas grande que el modelo, como area de
// interaccion). Colocarla despues de la ultima plataforma de
// preguntas de la zona.
// -----------------------------------------------------------------
[RequireComponent(typeof(Collider))]
public class RelicPickup : MonoBehaviour
{
    [Tooltip("Cuantas preguntas tiene la SIGUIENTE zona (para resetear bien la barra del HUD). Ej: 10")]
    public int nextZoneQuestionCount = 10;

    [Tooltip("Opcional: UI o texto tipo 'Presiona E' que se muestra mientras el jugador esta cerca")]
    public GameObject interactPrompt;

    [Tooltip("Opcional: efecto de particulas al recogerla")]
    public GameObject pickupEffect;
    [Tooltip("Opcional: sonido al recogerla")]
    public AudioClip pickupSound;

    private bool playerInRange = false;
    private bool collected = false;

    public bool HasBeenCollected => collected;

    private void Start()
    {
        if (interactPrompt != null) interactPrompt.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;

        playerInRange = true;
        if (interactPrompt != null) interactPrompt.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = false;
        if (interactPrompt != null) interactPrompt.SetActive(false);
    }

    private void Update()
    {
        if (collected || !playerInRange) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            Collect();
        }
    }

    private void Collect()
    {
        collected = true;

        if (interactPrompt != null) interactPrompt.SetActive(false);

        if (GameManager.Instance != null)
        {
            bool juegoCompleto = GameManager.Instance.CollectRelic();
            if (juegoCompleto)
                Debug.Log("[RelicPickup] Juego completado -- record deberia haberse registrado.");
        }
        else
        {
            Debug.LogWarning("[RelicPickup] GameManager.Instance es NULL -- esta reliquia NO se registro de verdad. " +
                              "Prueba el flujo completo dandole Play desde la escena de Titulo, no directo en esta escena.");
        }

        // Resetea la barra de progreso de preguntas del HUD para la siguiente zona
        QuestionZoneManager.ResetQuestionProgressDisplay(nextZoneQuestionCount);

        if (pickupEffect != null)
            Instantiate(pickupEffect, transform.position, Quaternion.identity);

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        gameObject.SetActive(false);
    }
}