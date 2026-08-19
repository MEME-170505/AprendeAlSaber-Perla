using UnityEngine;

// -----------------------------------------------------------------
// Poner en un Collider (Is Trigger) sobre cada moneda del mapa.
// -----------------------------------------------------------------
[RequireComponent(typeof(Collider))]
public class Coin : MonoBehaviour
{
    [Tooltip("Cuantas monedas de juego otorga al recogerla")]
    public int value = 5;

    [Tooltip("Opcional: efecto de particulas a instanciar al recogerla")]
    public GameObject pickupEffect;
    [Tooltip("Opcional: sonido a reproducir al recogerla")]
    public AudioClip pickupSound;

    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;

        collected = true;

        if (GameManager.Instance != null)
            GameManager.Instance.AddCoins(value);

        if (pickupEffect != null)
            Instantiate(pickupEffect, transform.position, Quaternion.identity);

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        gameObject.SetActive(false); // se apaga; si quieres que reaparezca luego, cambia esto por logica de respawn
    }
}
