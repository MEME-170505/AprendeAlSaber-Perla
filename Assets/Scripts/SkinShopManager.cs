using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// -----------------------------------------------------------------
// Colocar en el Panel de la tienda de skins (escena de Titulo).
//
// Roles (invertidos a proposito para que no se vea apretado con
// muchas skins):
//  - Flechas Previous/Next: recorren las SKINS del personaje actual,
//    cambiando el color del modelo en la vitrina al instante.
//  - Lista de abajo (SkinListParent): muestra los PERSONAJES
//    disponibles (solo 2 botones), para elegir cual se ve/edita.
// -----------------------------------------------------------------
public class SkinShopManager : MonoBehaviour
{
    [Header("Datos")]
    public CharacterSkinDatabase skinDatabase;

    [Header("Turntable (donde se instancia el modelo a mostrar)")]
    public Transform previewSpawnPoint;
    public float rotationSpeed = 30f;

    [Header("Flechas: recorren las SKINS del personaje actual")]
    public Button previousSkinButton;
    public Button nextSkinButton;
    public TMP_Text characterNameText;
    [Tooltip("Opcional: muestra el nombre de la skin que se esta previsualizando")]
    public TMP_Text skinNameText;

    [Header("Lista de PERSONAJES (ya no de skins)")]
    public Transform characterListParent;   // contenedor con Horizontal/Grid Layout Group
    public GameObject characterButtonPrefab; // reutiliza el prefab SkinButtonUI, uno por personaje

    [Header("Otros")]
    public TMP_Text coinsText;
    public Button closeButton;

    [Header("Boton de confirmar (comprar/equipar la skin que se esta viendo)")]
    public Button confirmButton;
    public TMP_Text confirmButtonText;

    private int currentCharacterIndex = 0;
    private int previewingSkinIndex = 0; // la skin que se esta mostrando en el modelo AHORA (no necesariamente la equipada)
    private GameObject currentPreviewInstance;
    private Renderer[] currentPreviewRenderers;

    private void OnEnable()
    {
        currentCharacterIndex = GameManager.Instance.currentSave.selectedCharacterIndex;
        RefreshShop();

        previousSkinButton.onClick.AddListener(OnPreviousSkin);
        nextSkinButton.onClick.AddListener(OnNextSkin);
        if (closeButton != null) closeButton.onClick.AddListener(() => gameObject.SetActive(false));
        if (confirmButton != null) confirmButton.onClick.AddListener(OnConfirmButtonClicked);
    }

    private void OnDisable()
    {
        previousSkinButton.onClick.RemoveListener(OnPreviousSkin);
        nextSkinButton.onClick.RemoveListener(OnNextSkin);
        if (confirmButton != null) confirmButton.onClick.RemoveListener(OnConfirmButtonClicked);
    }

    private void Update()
    {
        // Gira el modelo de preview para que se vea desde todos los angulos
        if (currentPreviewInstance != null)
        {
            currentPreviewInstance.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        }
    }

    // ---------------- Flechas: recorren skins ----------------

    private void OnPreviousSkin()
    {
        var charSet = skinDatabase.characters[currentCharacterIndex];
        int total = charSet.skins.Count;
        if (total == 0) return;

        previewingSkinIndex--;
        if (previewingSkinIndex < 0) previewingSkinIndex = total - 1;

        ApplyMaterialToPreview(previewingSkinIndex);
        UpdateSkinNameText(charSet);
        UpdateConfirmButton();
    }

    private void OnNextSkin()
    {
        var charSet = skinDatabase.characters[currentCharacterIndex];
        int total = charSet.skins.Count;
        if (total == 0) return;

        previewingSkinIndex++;
        if (previewingSkinIndex >= total) previewingSkinIndex = 0;

        ApplyMaterialToPreview(previewingSkinIndex);
        UpdateSkinNameText(charSet);
        UpdateConfirmButton();
    }

    // ---------------- Lista de personajes ----------------

    private void OnCharacterTabClicked(int characterIndex)
    {
        if (characterIndex == currentCharacterIndex) return;
        currentCharacterIndex = characterIndex;
        RefreshShop();
    }

    private void PopulateCharacterList()
    {
        foreach (Transform child in characterListParent)
            Destroy(child.gameObject);

        for (int i = 0; i < skinDatabase.characters.Count; i++)
        {
            int characterIndex = i; // copia local para el closure del boton
            var charSet = skinDatabase.characters[i];

            GameObject buttonObj = Instantiate(characterButtonPrefab, characterListParent);
            SkinButtonUI buttonUI = buttonObj.GetComponent<SkinButtonUI>();

            bool isCurrent = (characterIndex == currentCharacterIndex);

            buttonUI.Setup(charSet.characterName, isCurrent, charSet.icon, charSet.buttonBackground);
            buttonUI.OnClicked = () => OnCharacterTabClicked(characterIndex);
        }
    }

    // ---------------- Refresco general ----------------

    private void RefreshShop()
    {
        GameManager.Instance.SelectCharacter(currentCharacterIndex);

        var charSet = skinDatabase.characters[currentCharacterIndex];
        characterNameText.text = charSet.characterName;

        // Al entrar o cambiar de personaje, se previsualiza la skin que ya tiene equipada
        previewingSkinIndex = GameManager.Instance.currentSave.selectedSkinIndexPerCharacter[currentCharacterIndex];

        SpawnPreview(charSet);
        PopulateCharacterList();
        UpdateSkinNameText(charSet);
        UpdateCoinsText();
        UpdateConfirmButton();
    }

    private void SpawnPreview(CharacterSkinDatabase.CharacterSkinSet charSet)
    {
        if (currentPreviewInstance != null) Destroy(currentPreviewInstance);

        if (charSet.previewPrefab == null) return;

        currentPreviewInstance = Instantiate(charSet.previewPrefab, previewSpawnPoint.position, Quaternion.identity, previewSpawnPoint);
        currentPreviewRenderers = currentPreviewInstance.GetComponentsInChildren<Renderer>();

        ApplyMaterialToPreview(previewingSkinIndex);
    }

    private void ApplyMaterialToPreview(int skinIndex)
    {
        if (currentPreviewInstance == null) return;

        var charSet = skinDatabase.characters[currentCharacterIndex];
        if (skinIndex < 0 || skinIndex >= charSet.skins.Count) return;

        Material[] mats = charSet.skins[skinIndex].materials;

        SkinnableCharacter skinnable = currentPreviewInstance.GetComponentInChildren<SkinnableCharacter>();
        if (skinnable != null && skinnable.renderersToRecolor != null && mats != null)
        {
            for (int i = 0; i < skinnable.renderersToRecolor.Length; i++)
            {
                if (skinnable.renderersToRecolor[i] == null) continue;
                if (i < mats.Length && mats[i] != null)
                {
                    skinnable.renderersToRecolor[i].material = mats[i];
                }
            }
        }
    }

    // Se ejecuta al tocar el boton de Confirmar: compra (si hace falta) y equipa la skin que se esta previsualizando.
    private void OnConfirmButtonClicked()
    {
        var charSet = skinDatabase.characters[currentCharacterIndex];
        var skinOption = charSet.skins[previewingSkinIndex];

        bool unlocked = GameManager.Instance.IsSkinUnlocked(currentCharacterIndex, previewingSkinIndex);

        if (!unlocked)
        {
            bool bought = GameManager.Instance.BuySkin(currentCharacterIndex, previewingSkinIndex, skinOption.price);
            if (!bought)
            {
                Debug.Log("Monedas insuficientes para comprar esta skin.");
                return;
            }
        }

        GameManager.Instance.SelectSkin(currentCharacterIndex, previewingSkinIndex);

        UpdateCoinsText();
        UpdateConfirmButton();
    }

    // Actualiza el texto/estado del boton de Confirmar segun la skin que se esta previsualizando ahora mismo
    private void UpdateConfirmButton()
    {
        if (confirmButton == null || confirmButtonText == null) return;

        var charSet = skinDatabase.characters[currentCharacterIndex];
        var skinOption = charSet.skins[previewingSkinIndex];

        bool unlocked = GameManager.Instance.IsSkinUnlocked(currentCharacterIndex, previewingSkinIndex);
        bool equipped = GameManager.Instance.currentSave.selectedSkinIndexPerCharacter[currentCharacterIndex] == previewingSkinIndex;

        if (equipped)
        {
            confirmButtonText.text = "Equipada";
            confirmButton.interactable = false;
        }
        else if (unlocked)
        {
            confirmButtonText.text = "Equipar";
            confirmButton.interactable = true;
        }
        else
        {
            confirmButtonText.text = $"Comprar ({skinOption.price} monedas)";
            confirmButton.interactable = true;
        }
    }

    private void UpdateSkinNameText(CharacterSkinDatabase.CharacterSkinSet charSet)
    {
        if (skinNameText == null) return;
        if (previewingSkinIndex < 0 || previewingSkinIndex >= charSet.skins.Count) return;

        skinNameText.text = charSet.skins[previewingSkinIndex].skinName;
    }

    private void UpdateCoinsText()
    {
        if (coinsText != null)
            coinsText.text = GameManager.Instance.currentSave.coins.ToString();
    }
}