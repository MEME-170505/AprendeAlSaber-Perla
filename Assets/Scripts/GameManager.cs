using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// -----------------------------------------------------------------
// GameManager
// Vive durante todo el juego (DontDestroyOnLoad). Se encarga de:
//  - Guardar / cargar la partida (checkpoint, reliquias, skins, coins)
//  - Guardar / cargar la tabla de records (top 3)
//  - Cambiar de escena al iniciar/continuar partida
//
// Colocalo en un GameObject vacio en la escena de Titulo (solo ahi).
// -----------------------------------------------------------------
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Config del juego")]
    [Tooltip("Nombre de la escena de cada zona, EN ORDEN (Element 0 = Zona 1, etc). Cada zona es su propia escena")]
    public string[] zoneSceneNames = new string[] { "Zona1", "Zona2", "Zona3", "Zona4" };
    [Tooltip("Cantidad total de zonas (para saber cuando el juego esta completo)")]
    public int totalZones = 4;
    public string titleSceneName = "Titulo";
    [Tooltip("Referencia de skins disponibles por personaje (usada para saber cuantas skins tiene cada uno)")]
    public CharacterSkinDatabase skinDatabase;

    [Header("Estado actual (solo lectura en Inspector)")]
    public GameSaveData currentSave = new GameSaveData();
    public RecordsWrapper recordsData = new RecordsWrapper();

    private bool timerRunning = false;

    private string SavePath => Path.Combine(Application.persistentDataPath, "save.json");
    private string RecordsPath => Path.Combine(Application.persistentDataPath, "records.json");

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadGame();
        LoadRecords();
    }

    private void Update()
    {
        if (timerRunning)
        {
            currentSave.totalElapsedTime += Time.deltaTime;
        }
    }

    // ---------------- PARTIDA (Continuar / Nueva) ----------------

    public bool HasSavedGame()
    {
        return currentSave != null && currentSave.hasSave;
    }

    public void NewGame(string nickname)
    {
        // Se conservan monedas y skins desbloqueadas (son progreso permanente del jugador,
        // no de la run). Si prefieres que una partida nueva tambien resetee eso, borralo aqui.
        int savedCoins = currentSave.coins;
        var savedUnlocks = currentSave.unlockedSkinsPerCharacter;
        var savedSkinChoice = currentSave.selectedSkinIndexPerCharacter;
        int savedCharacter = currentSave.selectedCharacterIndex;

        currentSave = new GameSaveData
        {
            hasSave = true,
            nickname = string.IsNullOrEmpty(nickname) ? "Jugador" : nickname,
            currentZoneIndex = 0,
            relicsCollected = 0,
            totalElapsedTime = 0f,
            checkpointSet = false, // sin checkpoint todavia -> el Player usara el spawn inicial del mapa
            checkpointPosX = 0f,
            checkpointPosY = 0f,
            checkpointPosZ = 0f,
            checkpointRotY = 0f,
            coins = savedCoins,
            unlockedSkinsPerCharacter = savedUnlocks,
            selectedSkinIndexPerCharacter = savedSkinChoice,
            selectedCharacterIndex = savedCharacter
        };

        EnsureUnlockListsMatchDatabase();
        SaveGame();

        timerRunning = true;
        SceneManager.LoadScene(zoneSceneNames[0]);
    }

    public void ContinueGame()
    {
        if (!HasSavedGame())
        {
            Debug.LogWarning("No hay partida guardada, no se puede continuar.");
            return;
        }

        int zoneIndex = Mathf.Clamp(currentSave.currentZoneIndex, 0, zoneSceneNames.Length - 1);
        timerRunning = true;
        SceneManager.LoadScene(zoneSceneNames[zoneIndex]);
    }

    public void ReturnToTitle()
    {
        timerRunning = false;
        SceneManager.LoadScene(titleSceneName);
    }

    public void SetTimerRunning(bool running)
    {
        timerRunning = running;
    }

    // ---------------- CHECKPOINTS ----------------

    // Llamar esto:
    //  1) automaticamente al entrar a una zona nueva (checkpoint = inicio de la zona)
    //  2) cuando el jugador usa el "Amuleto de Segunda Oportunidad" (checkpoint = posicion actual)
    public void SetCheckpoint(Vector3 position, Quaternion rotation, int zoneIndex)
    {
        currentSave.checkpointSet = true;
        currentSave.checkpointPosX = position.x;
        currentSave.checkpointPosY = position.y;
        currentSave.checkpointPosZ = position.z;
        currentSave.checkpointRotY = rotation.eulerAngles.y;
        currentSave.currentZoneIndex = zoneIndex;
        SaveGame();
    }

    public Vector3 GetCheckpointPosition()
    {
        return new Vector3(currentSave.checkpointPosX, currentSave.checkpointPosY, currentSave.checkpointPosZ);
    }

    public Quaternion GetCheckpointRotation()
    {
        return Quaternion.Euler(0f, currentSave.checkpointRotY, 0f);
    }

    // ---------------- RELIQUIAS / PROGRESO ----------------

    // Llamar cuando el jugador obtiene la Reliquia al terminar una zona.
    public bool CollectRelic()
    {
        currentSave.relicsCollected++;

        bool juegoCompleto = currentSave.relicsCollected >= totalZones;
        if (juegoCompleto)
        {
            RegisterRecord();
            timerRunning = false;
        }

        SaveGame();
        return juegoCompleto;
    }

    // Llamalo desde el ZoneTransitionTrigger al pasar a la siguiente zona (escena nueva).
    // Limpia el checkpoint anterior (ya no aplica, es de otra escena) y carga la escena de la zona nueva.
    public void AdvanceToZone(int zoneIndex)
    {
        currentSave.currentZoneIndex = zoneIndex;
        currentSave.checkpointSet = false; // el checkpoint viejo era de otra escena, ya no sirve
        SaveGame();

        if (zoneIndex >= 0 && zoneIndex < zoneSceneNames.Length)
        {
            SceneManager.LoadScene(zoneSceneNames[zoneIndex]);
        }
    }

    // ---------------- PERSONAJE / SKINS ----------------

    public void SelectCharacter(int characterIndex)
    {
        currentSave.selectedCharacterIndex = characterIndex;
        SaveGame();
    }

    public void SelectSkin(int characterIndex, int skinIndex)
    {
        if (!IsSkinUnlocked(characterIndex, skinIndex)) return;
        currentSave.selectedSkinIndexPerCharacter[characterIndex] = skinIndex;
        SaveGame();
    }

    public bool IsSkinUnlocked(int characterIndex, int skinIndex)
    {
        EnsureUnlockListsMatchDatabase();
        if (characterIndex < 0 || characterIndex >= currentSave.unlockedSkinsPerCharacter.Count) return false;
        var list = currentSave.unlockedSkinsPerCharacter[characterIndex].unlockedSkins;
        if (skinIndex < 0 || skinIndex >= list.Count) return false;
        return list[skinIndex];
    }

    // Devuelve true si la compra fue exitosa (monedas suficientes)
    public bool BuySkin(int characterIndex, int skinIndex, int price)
    {
        if (IsSkinUnlocked(characterIndex, skinIndex)) return true; // ya la tiene
        if (currentSave.coins < price) return false;

        currentSave.coins -= price;
        currentSave.unlockedSkinsPerCharacter[characterIndex].unlockedSkins[skinIndex] = true;
        SaveGame();
        return true;
    }

    public void AddCoins(int amount)
    {
        currentSave.coins += amount;
        SaveGame();
    }

    // La primera skin (indice 0) de cada personaje siempre esta desbloqueada por defecto.
    private void EnsureUnlockListsMatchDatabase()
    {
        if (skinDatabase == null) return;

        while (currentSave.unlockedSkinsPerCharacter.Count < skinDatabase.characters.Count)
            currentSave.unlockedSkinsPerCharacter.Add(new SkinUnlockData());

        while (currentSave.selectedSkinIndexPerCharacter.Count < skinDatabase.characters.Count)
            currentSave.selectedSkinIndexPerCharacter.Add(0);

        for (int c = 0; c < skinDatabase.characters.Count; c++)
        {
            var unlockList = currentSave.unlockedSkinsPerCharacter[c].unlockedSkins;
            int totalSkins = skinDatabase.characters[c].skins.Count;

            while (unlockList.Count < totalSkins)
                unlockList.Add(unlockList.Count == 0); // la skin 0 arranca desbloqueada
        }
    }

    // ---------------- RECORDS (TOP 3) ----------------

    private void RegisterRecord()
    {
        recordsData.records.Add(new RecordEntry
        {
            nickname = currentSave.nickname,
            time = currentSave.totalElapsedTime,
            relicsCollected = currentSave.relicsCollected
        });

        // Se ordena por mas progreso primero, y a igual progreso, menor tiempo primero.
        recordsData.records = recordsData.records
            .OrderByDescending(r => r.relicsCollected)
            .ThenBy(r => r.time)
            .ToList();

        SaveRecords();
        Debug.Log($"[GameManager] RegisterRecord: ahora hay {recordsData.records.Count} records guardados. Ruta: {RecordsPath}");
    }

    public List<RecordEntry> GetTopRecords(int count = 3)
    {
        Debug.Log($"[GameManager] GetTopRecords: hay {recordsData.records.Count} records en memoria ahorita.");
        return recordsData.records.Take(count).ToList();
    }

    // ---------------- ARCHIVOS (JSON) ----------------

    public void SaveGame()
    {
        try
        {
            string json = JsonUtility.ToJson(currentSave, true);
            File.WriteAllText(SavePath, json);
        }
        catch (System.Exception e)
        {
            Debug.LogError("No se pudo guardar la partida: " + e.Message);
        }
    }

    private void LoadGame()
    {
        if (File.Exists(SavePath))
        {
            try
            {
                string json = File.ReadAllText(SavePath);
                currentSave = JsonUtility.FromJson<GameSaveData>(json);
            }
            catch (System.Exception e)
            {
                Debug.LogError("No se pudo cargar la partida: " + e.Message);
                currentSave = new GameSaveData();
            }
        }
        else
        {
            currentSave = new GameSaveData();
        }

        EnsureUnlockListsMatchDatabase();
    }

    private void SaveRecords()
    {
        try
        {
            string json = JsonUtility.ToJson(recordsData, true);
            File.WriteAllText(RecordsPath, json);
        }
        catch (System.Exception e)
        {
            Debug.LogError("No se pudieron guardar los records: " + e.Message);
        }
    }

    private void LoadRecords()
    {
        if (File.Exists(RecordsPath))
        {
            try
            {
                string json = File.ReadAllText(RecordsPath);
                recordsData = JsonUtility.FromJson<RecordsWrapper>(json);
            }
            catch (System.Exception e)
            {
                Debug.LogError("No se pudieron cargar los records: " + e.Message);
                recordsData = new RecordsWrapper();
            }
        }
        else
        {
            recordsData = new RecordsWrapper();
        }
    }
}