using UnityEngine;

// -----------------------------------------------------------------
// Poner al final de la Zona 4, despues de la ultima reliquia. Al
// cruzarlo, hace fade a negro y regresa a la escena de Titulo (el
// juego ya esta completo, con las 4 reliquias juntadas).
//
// Si el jugador intenta cruzarlo SIN haber recogido la ultima
// reliquia, no lo deja pasar y muestra un mensaje en su lugar.
// -----------------------------------------------------------------
[RequireComponent(typeof(Collider))]
public class GameCompleteTrigger : MonoBehaviour
{
    [Tooltip("La reliquia final (de esta zona). Si no la ha recogido, no se deja pasar")]
    public RelicPickup requiredRelic;

    [Tooltip("Texto/UI que se muestra si intenta pasar sin la reliquia")]
    public GameObject blockedMessage;

    private bool triggered = false;

    private void Start()
    {
        if (blockedMessage != null) blockedMessage.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        if (requiredRelic != null && !requiredRelic.HasBeenCollected)
        {
            if (blockedMessage != null) blockedMessage.SetActive(true);
            return;
        }

        triggered = true;
        if (blockedMessage != null) blockedMessage.SetActive(false);

        if (ScreenFader.Instance != null)
            ScreenFader.Instance.FadeOutAndIn(ReturnToTitle);
        else
            ReturnToTitle();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (blockedMessage != null) blockedMessage.SetActive(false);
    }

    private void ReturnToTitle()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReturnToTitle();
        }
        else
        {
            Debug.LogWarning("[GameCompleteTrigger] No hay GameManager.Instance.");
        }
    }
}