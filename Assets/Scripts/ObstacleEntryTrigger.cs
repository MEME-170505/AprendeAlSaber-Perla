using UnityEngine;

// -----------------------------------------------------------------
// Poner en un Collider (Is Trigger) al inicio del obstaculo, para que
// en cuanto el jugador llegue, arranque la primera pregunta.
// -----------------------------------------------------------------
[RequireComponent(typeof(Collider))]
public class ObstacleEntryTrigger : MonoBehaviour
{
    public QuestionZoneManager zoneManager;
    [Tooltip("Si es false, se puede volver a activar cada vez que el jugador entre (util si el jugador puede salirse y volver a intentar)")]
    public bool onlyOnce = true;

    private bool alreadyTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[ObstacleEntryTrigger] Algo entro al trigger: {other.name} (tag: {other.tag})");

        if (onlyOnce && alreadyTriggered) return;
        if (!other.CompareTag("Player")) return;

        Player player = other.GetComponent<Player>();
        if (player == null)
        {
            Debug.LogWarning("[ObstacleEntryTrigger] El objeto tiene tag Player pero no tiene el componente Player.");
            return;
        }

        alreadyTriggered = true;
        Debug.Log("[ObstacleEntryTrigger] Arrancando obstaculo...");
        zoneManager.BeginObstacle(player);
    }
}