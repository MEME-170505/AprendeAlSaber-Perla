using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// -----------------------------------------------------------------
// Poner este script en el prefab "SkinButton" (usado ahora para
// mostrar la lista de PERSONAJES en la tienda). Muestra el nombre,
// el icono/foto del personaje, el fondo del boton (Circle/Cuadrado)
// y resalta cual esta seleccionado.
// -----------------------------------------------------------------
public class SkinButtonUI : MonoBehaviour
{
    public Button button;
    public TMP_Text nameText;
    [Tooltip("Image hijo dentro del boton, donde se muestra la foto del personaje")]
    public Image iconImage;
    [Tooltip("El Image del FONDO del boton mismo (la forma Circle/Cuadrado). Normalmente es el mismo Image que usa el componente Button para su Target Graphic.")]
    public Image backgroundImage;
    [Tooltip("Opcional: borde/fondo que indica cual personaje esta seleccionado ahorita")]
    public GameObject selectedOutline;

    public Action OnClicked;

    private void Awake()
    {
        button.onClick.AddListener(() => OnClicked?.Invoke());
    }

    public void Setup(string displayName, bool selected, Sprite icon = null, Sprite background = null)
    {
        nameText.text = displayName;

        if (selectedOutline != null)
            selectedOutline.SetActive(selected);

        if (iconImage != null)
            iconImage.sprite = icon; // si icon es null, el campo Source Image queda vacio

        if (backgroundImage != null && background != null)
            backgroundImage.sprite = background; // si background es null, se deja el sprite que ya tenga el prefab
    }
}