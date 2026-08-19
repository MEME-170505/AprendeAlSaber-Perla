using UnityEngine;

// -----------------------------------------------------------------
// Poner junto a un SpriteRenderer (en el mismo objeto). Sirve para
// animar cualquier sprite sheet ya cortado en varios Sprites
// individuales (con el Sprite Editor de Unity, modo "Multiple").
//
// Nota: se recomienda usar un GameObject con SpriteRenderer (no un
// Plane/Quad 3D con Mesh Renderer) porque es mucho mas simple de
// animar por frames -- Unity ya dibuja el "plano" solo con el
// SpriteRenderer, del tamaño exacto del sprite.
// -----------------------------------------------------------------
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteSheetAnimator : MonoBehaviour
{
    [Tooltip("Los frames de la animacion, en orden. Arrastralos todos aqui (los sprites cortados del sprite sheet)")]
    public Sprite[] frames;
    public float framesPerSecond = 10f;
    public bool loop = true;

    private SpriteRenderer spriteRenderer;
    private int currentFrame;
    private float timer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (frames != null && frames.Length > 0)
            spriteRenderer.sprite = frames[0];
    }

    private void Update()
    {
        if (frames == null || frames.Length <= 1) return;

        timer += Time.deltaTime;
        float frameDuration = 1f / Mathf.Max(0.01f, framesPerSecond);

        if (timer >= frameDuration)
        {
            timer -= frameDuration;
            currentFrame++;

            if (currentFrame >= frames.Length)
            {
                currentFrame = loop ? 0 : frames.Length - 1;
            }

            spriteRenderer.sprite = frames[currentFrame];
        }
    }
}
