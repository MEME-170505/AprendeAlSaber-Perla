using UnityEngine;

// -----------------------------------------------------------------
// Poner este script en la raiz de cada modelo de personaje
// (ej. en "model1", el mismo objeto que ya tiene el Animator).
//
// Sirve para decirle al sistema de skins EXACTAMENTE que partes
// del modelo deben cambiar de material (normalmente el cuerpo),
// dejando otras partes (cabeza, ojos, etc.) siempre con su
// material original si no las agregas aqui.
// -----------------------------------------------------------------
public class SkinnableCharacter : MonoBehaviour
{
    [Tooltip("Arrastra aqui SOLO los Renderers que deben cambiar de color con la skin (ej. Cuerpo1). No arrastres la cabeza/ojos si esos deben quedarse fijos.")]
    public Renderer[] renderersToRecolor;
}
