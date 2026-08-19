using UnityEngine;

// -----------------------------------------------------------------
// Poner este script en un GameObject vacio con un Collider marcado
// como "Is Trigger" al inicio de cada zona del mapa. Cuando el
// jugador lo atraviesa, se guarda ese punto como checkpoint.
//
// Tambien sirve como referencia para el "Amuleto de Segunda
// Oportunidad": ese item, en vez de usar este trigger, deberia
// llamar directamente a:
//   GameManager.Instance.SetCheckpoint(player.transform.position,
//                                       player.transform.rotation,
//                                       GameManager.Instance.currentSave.currentZoneIndex);
// en el momento en que el jugador lo use.
// -----------------------------------------------------------------
[RequireComponent(typeof(Collider))]
public class ZoneCheckpoint : MonoBehaviour
{
    [Tooltip("Indice de la zona que empieza aqui (0 = Zona 1, 1 = Zona 2, etc)")]
    public int zoneIndex;

    [Tooltip("Tag que debe tener el jugador")]
    public string playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (GameManager.Instance == null) return;

        GameManager.Instance.SetCheckpoint(transform.position, transform.rotation, zoneIndex);
        Debug.Log($"Checkpoint guardado en Zona {zoneIndex + 1}");
    }
}
