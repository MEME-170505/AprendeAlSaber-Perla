using UnityEngine;

// -----------------------------------------------------------------
// Poner en el mismo objeto que el SpriteRenderer de la moneda (o
// cualquier objeto que deba "mirar" siempre hacia el jugador).
// -----------------------------------------------------------------
public class Billboard : MonoBehaviour
{
    [Tooltip("A que debe mirar. Si lo dejas vacio, busca automaticamente al Player en la escena")]
    public Transform target;

    [Tooltip("Si esta activo, solo rota en el eje Y (no se inclina hacia arriba/abajo aunque el jugador salte)")]
    public bool lockYAxisOnly = true;

    [Tooltip("Si el sprite se ve 'al reves', prueba cambiando esto a 180")]
    public float rotationOffsetY = 0f;

    private void Start()
    {
        if (target == null)
        {
            Player player = FindFirstObjectByType<Player>();
            if (player != null) target = player.transform;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 lookPos = target.position;
        if (lockYAxisOnly) lookPos.y = transform.position.y;

        Vector3 direction = lookPos - transform.position;
        if (direction.sqrMagnitude < 0.0001f) return;

        transform.rotation = Quaternion.LookRotation(direction);
        transform.Rotate(0f, rotationOffsetY, 0f);
    }
}
