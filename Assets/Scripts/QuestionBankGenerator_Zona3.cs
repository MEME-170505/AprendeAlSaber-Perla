#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// -----------------------------------------------------------------
// IMPORTANTE: este archivo debe ir dentro de una carpeta "Editor".
// Uso: Tools > Generar Preguntas Zona 3 (Verdadero/Falso)
// -----------------------------------------------------------------
public static class QuestionBankGenerator_Zona3
{
    private const string ZonaFolder = "Assets/Prefabss o models/Preguntas/Zona 3";
    private const string BankPath = ZonaFolder + "/QuestionBank_Zona3.asset";

    private class QDef
    {
        public string statement;
        public bool isTrue;
        public int difficulty;

        public QDef(string statement, bool isTrue, int difficulty)
        {
            this.statement = statement; this.isTrue = isTrue; this.difficulty = difficulty;
        }
    }

    private static void EnsureFolder(string parent, string folderName)
    {
        string fullPath = $"{parent}/{folderName}";
        if (!AssetDatabase.IsValidFolder(fullPath))
            AssetDatabase.CreateFolder(parent, folderName);
    }

    [MenuItem("Tools/Generar Preguntas Zona 3 (Verdadero-Falso)")]
    public static void GenerateQuestions()
    {
        EnsureFolder("Assets", "Prefabss o models");
        EnsureFolder("Assets/Prefabss o models", "Preguntas");
        EnsureFolder("Assets/Prefabss o models/Preguntas", "Zona 3");
        for (int lvl = 1; lvl <= 5; lvl++)
            EnsureFolder(ZonaFolder, $"level{lvl}");

        List<QDef> defs = new List<QDef>
        {
            // Dificultad 1
            new QDef("El sol es una estrella.", true, 1),
            new QDef("Los peces pueden respirar fuera del agua sin ayuda.", false, 1),
            new QDef("La Tierra es el tercer planeta desde el Sol.", true, 1),
            new QDef("El agua hierve a 100°C al nivel del mar.", true, 1),
            new QDef("Los humanos tienen 3 pulmones.", false, 1),
            new QDef("Una semana tiene 8 días.", false, 1),

            // Dificultad 2
            new QDef("La Torre Eiffel está en Londres.", false, 2),
            new QDef("El chocolate se hace del cacao.", true, 2),
            new QDef("Los pingüinos pueden volar.", false, 2),
            new QDef("El corazón humano tiene 4 cámaras.", true, 2),
            new QDef("Marte es conocido como el planeta rojo.", true, 2),
            new QDef("El monte Everest está en Sudamérica.", false, 2),

            // Dificultad 3
            new QDef("La Gran Muralla China es visible a simple vista desde el espacio.", false, 3),
            new QDef("Einstein ganó el Premio Nobel por la teoría de la relatividad.", false, 3),
            new QDef("El ADN tiene forma de doble hélice.", true, 3),
            new QDef("Napoleón Bonaparte era excepcionalmente bajo para su época.", false, 3),
            new QDef("El Titanic se hundió en 1912.", true, 3),
            new QDef("Los murciélagos son ciegos.", false, 3),

            // Dificultad 4
            new QDef("La sangre humana es azul dentro del cuerpo.", false, 4),
            new QDef("El vidrio es un líquido que fluye muy lentamente.", false, 4),
            new QDef("El primer hombre en el espacio fue Yuri Gagarin.", true, 4),
            new QDef("Los camaleones cambian de color principalmente para camuflarse.", false, 4),
            new QDef("La Segunda Guerra Mundial terminó en 1945.", true, 4),
            new QDef("El cerebro humano usa solo el 10% de su capacidad.", false, 4),

            // Dificultad 5 (mas dificiles / contraintuitivas)
            new QDef("Cleopatra vivió más cerca en el tiempo de la llegada del hombre a la Luna que de la construcción de las pirámides de Guiza.", true, 5),
            new QDef("El Imperio Bizantino cayó en 1453.", true, 5),
            new QDef("La Revolución Francesa comenzó en 1789.", true, 5),
            new QDef("El átomo es la partícula más pequeña que existe y no se puede dividir.", false, 5),
            new QDef("Groenlandia es más grande que África en área real.", false, 5),
            new QDef("El sonido viaja más rápido en el agua que en el aire.", true, 5),
        };

        List<QuestionData> createdAssets = new List<QuestionData>();
        Dictionary<int, int> countPerLevel = new Dictionary<int, int> { {1,0}, {2,0}, {3,0}, {4,0}, {5,0} };

        foreach (QDef d in defs)
        {
            QuestionData asset = ScriptableObject.CreateInstance<QuestionData>();
            asset.questionText = d.statement;
            asset.answers = new List<string> { "Verdadero", "Falso" };
            asset.correctAnswerIndex = d.isTrue ? 0 : 1;
            asset.difficulty = d.difficulty;

            countPerLevel[d.difficulty]++;
            string safeName = $"Q{countPerLevel[d.difficulty]:00}_Nivel{d.difficulty}";
            string path = AssetDatabase.GenerateUniqueAssetPath($"{ZonaFolder}/level{d.difficulty}/{safeName}.asset");

            AssetDatabase.CreateAsset(asset, path);
            createdAssets.Add(asset);
        }

        QuestionBank bank = AssetDatabase.LoadAssetAtPath<QuestionBank>(BankPath);
        if (bank == null)
        {
            bank = ScriptableObject.CreateInstance<QuestionBank>();
            AssetDatabase.CreateAsset(bank, BankPath);
        }

        bank.questions = createdAssets;
        EditorUtility.SetDirty(bank);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"Se generaron {createdAssets.Count} preguntas Verdadero/Falso en '{ZonaFolder}', y se agregaron a '{BankPath}'.");
    }
}
#endif
