using System;
using System.Collections.Generic;
using UnityEngine;

// -----------------------------------------------------------------
// Contiene las clases serializables que se guardan en disco (JSON).
// -----------------------------------------------------------------

[Serializable]
public class SkinUnlockData
{
    // Un bool por cada skin de ese personaje (true = desbloqueada).
    public List<bool> unlockedSkins = new List<bool>();
}

[Serializable]
public class GameSaveData
{
    public bool hasSave = false;          // false = todavia no existe partida guardada
    public string nickname = "Jugador";

    // Progreso general
    public int currentZoneIndex = 0;      // 0 = Zona 1, 1 = Zona 2, etc.
    public int relicsCollected = 0;       // cantidad de Reliquias (llaves) obtenidas
    public float totalElapsedTime = 0f;   // tiempo acumulado de la partida (para records)

    // Checkpoint (posicion/rotacion exacta donde debe reaparecer el jugador, dentro del mapa unico)
    public bool checkpointSet = false; // false = todavia no paso por ningun checkpoint (usa el spawn inicial)
    public float checkpointPosX, checkpointPosY, checkpointPosZ;
    public float checkpointRotY;

    // Personaje / Skins
    public int selectedCharacterIndex = 0;                  // 0 o 1 (cual de los 2 modelos)
    public List<int> selectedSkinIndexPerCharacter = new List<int> { 0, 0 };
    public List<SkinUnlockData> unlockedSkinsPerCharacter = new List<SkinUnlockData>();

    // Economia
    public int coins = 0;
}

[Serializable]
public class RecordEntry
{
    public string nickname;
    public float time;             // tiempo total en segundos
    public int relicsCollected;    // progreso alcanzado en esa run (0-4)
}

// JsonUtility no soporta listas en el nivel raiz, por eso se envuelve en una clase.
[Serializable]
public class RecordsWrapper
{
    public List<RecordEntry> records = new List<RecordEntry>();
}