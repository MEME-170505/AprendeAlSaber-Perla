using System;
using System.Collections.Generic;
using UnityEngine;

// -----------------------------------------------------------------
// Base de datos de skins. Crea el asset con:
// Click derecho en Project > Create > Game > Character Skin Database
// -----------------------------------------------------------------
[CreateAssetMenu(fileName = "CharacterSkinDatabase", menuName = "Game/Character Skin Database")]
public class CharacterSkinDatabase : ScriptableObject
{
    [Serializable]
    public class SkinOption
    {
        public string skinName;
        [Tooltip("Un Material por cada Renderer definido en 'Renderers To Recolor' del SkinnableCharacter, EN EL MISMO ORDEN. Ej: Element 0 = material del cuerpo, Element 1 = material de la cabeza. Para colores solidos, repite el mismo material en ambos elementos.")]
        public Material[] materials;
        public int price;
        public Sprite icon; // opcional, para mostrar en el boton de la tienda
    }

    [Serializable]
    public class CharacterSkinSet
    {
        public string characterName;
        public Sprite icon; // imagen/foto del personaje (se muestra en el centro del boton)
        public Sprite buttonBackground; // NUEVO: fondo/forma del boton en si (ej: "Circle", "Cuadrado")
        [Tooltip("Prefab usado SOLO para mostrarlo girando en la tienda (turntable)")]
        public GameObject previewPrefab;
        public List<SkinOption> skins = new List<SkinOption>();
    }

    [Tooltip("Debe tener el mismo orden que 'characterModels' en el script Player")]
    public List<CharacterSkinSet> characters = new List<CharacterSkinSet>();
}