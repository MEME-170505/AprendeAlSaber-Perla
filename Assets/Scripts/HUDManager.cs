using UnityEngine;
using UnityEngine.UI;
using TMPro;

// -----------------------------------------------------------------
// Poner en un objeto dentro del Canvas del HUD, en tu escena de Mapa
// (NO en la escena de Titulo).
// -----------------------------------------------------------------
public class HUDManager : MonoBehaviour
{
    [Header("Monedas")]
    public TMP_Text coinsText;

    [Header("Temporizador de la partida")]
    public TMP_Text timerText;

    [Header("Progreso de reliquias (del juego completo)")]
    [Tooltip("Image con Image Type = Filled, para la barra de reliquias")]
    public Image relicsProgressFill;
    [Tooltip("Opcional: texto tipo '2/4'")]
    public TMP_Text relicsProgressText;

    [Header("Progreso de preguntas (del obstaculo actual)")]
    [Tooltip("Image con Image Type = Filled, para la barra de preguntas del obstaculo actual")]
    public Image questionsProgressFill;
    [Tooltip("Opcional: texto tipo '6/10'")]
    public TMP_Text questionsProgressText;

    [Header("Errores (X que se van rellenando)")]
    [Tooltip("Arrastra las 3 X 'rellenas' (una por cada error posible). Se activan/desactivan segun los errores actuales")]
    public GameObject[] mistakeFilledIcons;

    private void OnEnable()
    {
        QuestionZoneManager.OnQuestionProgressChanged += HandleQuestionProgressChanged;
        QuestionZoneManager.OnMistakeCountChanged += HandleMistakeCountChanged;
    }

    private void OnDisable()
    {
        QuestionZoneManager.OnQuestionProgressChanged -= HandleQuestionProgressChanged;
        QuestionZoneManager.OnMistakeCountChanged -= HandleMistakeCountChanged;
    }

    private void Update()
    {
        if (GameManager.Instance == null) return;

        var save = GameManager.Instance.currentSave;

        if (coinsText != null)
            coinsText.text = save.coins.ToString();

        if (timerText != null)
            timerText.text = FormatTime(save.totalElapsedTime);

        if (relicsProgressFill != null)
        {
            int total = Mathf.Max(1, GameManager.Instance.totalZones);
            relicsProgressFill.fillAmount = (float)save.relicsCollected / total;
        }

        if (relicsProgressText != null)
            relicsProgressText.text = $"{save.relicsCollected}/{GameManager.Instance.totalZones}";
    }

    private void HandleQuestionProgressChanged(int current, int total)
    {
        if (questionsProgressFill != null)
            questionsProgressFill.fillAmount = total > 0 ? (float)current / total : 0f;

        if (questionsProgressText != null)
            questionsProgressText.text = $"{current}/{total}";
    }

    private void HandleMistakeCountChanged(int current, int max)
    {
        if (mistakeFilledIcons == null) return;

        for (int i = 0; i < mistakeFilledIcons.Length; i++)
        {
            if (mistakeFilledIcons[i] != null)
                mistakeFilledIcons[i].SetActive(i < current);
        }
    }

    private string FormatTime(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60f);
        int secs = Mathf.FloorToInt(seconds % 60f);
        return $"{minutes:00}:{secs:00}";
    }
}