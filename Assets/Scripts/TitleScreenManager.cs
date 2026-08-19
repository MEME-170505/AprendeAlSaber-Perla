using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// -----------------------------------------------------------------
// Colocar en un GameObject de la escena de Titulo (junto al GameManager
// o en un objeto de UI aparte, cualquiera de las dos funciona).
// -----------------------------------------------------------------
public class TitleScreenManager : MonoBehaviour
{
    [Header("Botones principales")]
    public Button continueButton;
    public Button newGameButton;
    public Button skinShopButton;

    [Header("Progreso de la ultima partida")]
    public TMP_Text progressText;         // ej: "Progreso: 2/4 reliquias"
    [Tooltip("Cantidad total de reliquias del juego (zonas)")]
    public int totalRelics = 4;

    [Header("Tabla de records (Top 3)")]
    public Transform recordsTableParent;  // contenedor con un Vertical Layout Group
    public GameObject recordRowPrefab;    // prefab con 3 TMP_Text: posicion, nickname+tiempo, progreso

    [Header("Panel de nickname (Nueva Partida)")]
    public GameObject nicknamePanel;
    public TMP_InputField nicknameInputField;
    public Button confirmNicknameButton;

    [Header("Panel de tienda de skins")]
    public GameObject skinShopPanel;

    private void Start()
    {
        RefreshUI();

        continueButton.onClick.AddListener(OnContinueClicked);
        newGameButton.onClick.AddListener(OnNewGameClicked);
        confirmNicknameButton.onClick.AddListener(OnConfirmNickname);

        if (skinShopButton != null)
            skinShopButton.onClick.AddListener(() => skinShopPanel.SetActive(true));

        if (nicknamePanel != null) nicknamePanel.SetActive(false);
        if (skinShopPanel != null) skinShopPanel.SetActive(false);
    }

    private void RefreshUI()
    {
        bool hasSave = GameManager.Instance.HasSavedGame();
        continueButton.interactable = hasSave;

        UpdateProgressText(hasSave);
        PopulateRecordsTable();
    }

    private void UpdateProgressText(bool hasSave)
    {
        if (progressText == null) return;

        if (!hasSave)
        {
            progressText.text = "Sin partida guardada";
            return;
        }

        var save = GameManager.Instance.currentSave;
        progressText.text = $"{save.nickname} - Progreso: {save.relicsCollected}/{totalRelics} reliquias";
    }

    private void PopulateRecordsTable()
    {
        if (recordsTableParent == null || recordRowPrefab == null) return;

        // Limpiar filas anteriores
        foreach (Transform child in recordsTableParent)
            Destroy(child.gameObject);

        List<RecordEntry> top = GameManager.Instance.GetTopRecords(3);

        for (int i = 0; i < top.Count; i++)
        {
            GameObject row = Instantiate(recordRowPrefab, recordsTableParent);
            RecordRowUI rowUI = row.GetComponent<RecordRowUI>();
            if (rowUI != null)
            {
                rowUI.SetData(i + 1, top[i].nickname, top[i].time, top[i].relicsCollected, totalRelics);
            }
        }

        // Si hay menos de 3 records, se muestran filas vacias como placeholder
        for (int i = top.Count; i < 3; i++)
        {
            GameObject row = Instantiate(recordRowPrefab, recordsTableParent);
            RecordRowUI rowUI = row.GetComponent<RecordRowUI>();
            if (rowUI != null)
            {
                rowUI.SetEmpty(i + 1);
            }
        }
    }

    private void OnContinueClicked()
    {
        GameManager.Instance.ContinueGame();
    }

    private void OnNewGameClicked()
    {
        nicknamePanel.SetActive(true);
    }

    private void OnConfirmNickname()
    {
        string nickname = nicknameInputField.text;
        GameManager.Instance.NewGame(nickname);
    }
}
