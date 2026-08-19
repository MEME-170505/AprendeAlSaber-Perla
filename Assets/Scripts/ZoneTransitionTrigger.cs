using UnityEngine;

// -----------------------------------------------------------------
// Poner en un Collider (Is Trigger) despues de recoger la reliquia,
// como punto de salida de la zona actual. Al cruzarlo, hace fade a
// negro y carga la escena de la siguiente zona.
//
// Si el jugador intenta cruzarlo SIN haber recogido la reliquia de
// esta zona, no lo deja pasar y muestra un mensaje en su lugar.
// -----------------------------------------------------------------
[RequireComponent(typeof(Collider))]
public class ZoneTransitionTrigger : MonoBehaviour
{
    [Tooltip("Indice de la zona a la que se avanza (0 = Zona 1, 1 = Zona 2, etc). Debe coincidir con la posicion en 'Zone Scene Names' del GameManager")]
    public int nextZoneIndex;

    [Tooltip("La reliquia de ESTA zona. Si no la ha recogido, no se deja pasar")]
    public RelicPickup requiredRelic;

    [Tooltip("Texto/UI que se muestra si intenta pasar sin la reliquia. Ej: 'Toma la reliquia para pasar a la siguiente zona'")]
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
            ScreenFader.Instance.FadeOutAndIn(LoadNextZone);
        else
            LoadNextZone();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (blockedMessage != null) blockedMessage.SetActive(false);
    }

    private void LoadNextZone()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AdvanceToZone(nextZoneIndex); // esto ya carga la escena internamente
        }
        else
        {
            Debug.LogWarning("[ZoneTransitionTrigger] No hay GameManager.Instance -- no se puede cambiar de escena. Prueba desde la escena de Titulo.");
        }
    }
}