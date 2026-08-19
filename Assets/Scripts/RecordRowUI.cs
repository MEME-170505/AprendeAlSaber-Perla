using UnityEngine;
using TMPro;

// -----------------------------------------------------------------
// Poner este script en el prefab "RecordRow" (una fila de la tabla).
// El prefab necesita 3 TMP_Text hijos asignados aqui abajo.
// -----------------------------------------------------------------
public class RecordRowUI : MonoBehaviour
{
    public TMP_Text positionText;   // "1.", "2.", "3."
    public TMP_Text nicknameTimeText; // "Juan - 03:24"
    public TMP_Text progressText;   // "4/4"

    public void SetData(int position, string nickname, float timeSeconds, int relics, int totalRelics)
    {
        positionText.text = $"{position}.";
        nicknameTimeText.text = $"{nickname} - {FormatTime(timeSeconds)}";
        progressText.text = $"{relics}/{totalRelics}";
    }

    public void SetEmpty(int position)
    {
        positionText.text = $"{position}.";
        nicknameTimeText.text = "---";
        progressText.text = "---";
    }

    private string FormatTime(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60f);
        int secs = Mathf.FloorToInt(seconds % 60f);
        return $"{minutes:00}:{secs:00}";
    }
}
