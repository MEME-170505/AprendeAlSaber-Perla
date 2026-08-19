#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// -----------------------------------------------------------------
// IMPORTANTE: este archivo debe ir dentro de una carpeta llamada
// "Editor" (ej. Assets/Editor/QuestionBankGenerator.cs), si no,
// Unity va a intentar compilarlo en el build final y dara error.
//
// Uso: en la barra de Unity, ve a Tools > Generar Preguntas de Ejemplo.
//
// Esto crea la siguiente estructura de carpetas (si no existe) y
// reparte cada pregunta en la carpeta de su nivel de dificultad:
//
//   Assets/Prefabss o models/Preguntas/Zona 1/level1/  (dificultad 1)
//   Assets/Prefabss o models/Preguntas/Zona 1/level2/  (dificultad 2)
//   Assets/Prefabss o models/Preguntas/Zona 1/level3/  (dificultad 3)
//   Assets/Prefabss o models/Preguntas/Zona 1/level4/  (dificultad 4)
//   Assets/Prefabss o models/Preguntas/Zona 1/level5/  (dificultad 5)
//
// Y crea el QuestionBank en:
//   Assets/Prefabss o models/Preguntas/Zona 1/QuestionBank_Zona1.asset
// con las 30 preguntas ya cargadas dentro.
// -----------------------------------------------------------------
public static class QuestionBankGenerator
{
    private const string ZonaFolder = "Assets/Prefabss o models/Preguntas/Zona 1";
    private const string BankPath = ZonaFolder + "/QuestionBank_Zona1.asset";

    private class QDef
    {
        public string text;
        public string a;
        public string b;
        public int correct; // 0 = a, 1 = b
        public int difficulty;

        public QDef(string text, string a, string b, int correct, int difficulty)
        {
            this.text = text;
            this.a = a;
            this.b = b;
            this.correct = correct;
            this.difficulty = difficulty;
        }
    }

    // Crea la carpeta hija dentro de "parent" si no existe todavia. "parent" debe existir ya.
    private static void EnsureFolder(string parent, string folderName)
    {
        string fullPath = $"{parent}/{folderName}";
        if (!AssetDatabase.IsValidFolder(fullPath))
        {
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }

    [MenuItem("Tools/Generar Preguntas de Ejemplo (2 opciones)")]
    public static void GenerateQuestions()
    {
        // Crea toda la ruta de carpetas paso a paso (cada nivel debe existir antes del siguiente)
        EnsureFolder("Assets", "Prefabss o models");
        EnsureFolder("Assets/Prefabss o models", "Preguntas");
        EnsureFolder("Assets/Prefabss o models/Preguntas", "Zona 1");
        for (int lvl = 1; lvl <= 5; lvl++)
        {
            EnsureFolder(ZonaFolder, $"level{lvl}");
        }

        List<QDef> defs = new List<QDef>
        {
            // Dificultad 1
            new QDef("¿Cuántos días tiene una semana?", "7", "8", 0, 1),
            new QDef("¿De qué color es el cielo en un día despejado?", "Azul", "Verde", 0, 1),
            new QDef("¿En qué planeta vivimos?", "Tierra", "Marte", 0, 1),
            new QDef("¿Cuántas patas tiene un perro?", "4", "2", 0, 1),
            new QDef("¿Qué astro nos da luz de día?", "El Sol", "La Luna", 0, 1),
            new QDef("¿Cuántos meses tiene un año?", "12", "10", 0, 1),

            // Dificultad 2
            new QDef("¿Cuál es la capital de México?", "Ciudad de México", "Guadalajara", 0, 2),
            new QDef("¿Cuál es el océano más grande del mundo?", "Pacífico", "Atlántico", 0, 2),
            new QDef("¿Cuál es el río más largo de Sudamérica?", "Amazonas", "Nilo", 0, 2),
            new QDef("¿En qué país está la Torre Eiffel?", "Francia", "Italia", 0, 2),
            new QDef("¿Cuál es el animal terrestre más grande?", "Elefante", "León", 0, 2),
            new QDef("¿Cuántos lados tiene un triángulo?", "3", "4", 0, 2),

            // Dificultad 3
            new QDef("¿Quién pintó la Mona Lisa?", "Leonardo da Vinci", "Pablo Picasso", 0, 3),
            new QDef("¿Qué metal es líquido a temperatura ambiente?", "Mercurio", "Hierro", 0, 3),
            new QDef("¿En qué año llegó el hombre a la Luna?", "1969", "1959", 0, 3),
            new QDef("¿Cuál es la moneda oficial de Japón?", "Yen", "Won", 0, 3),
            new QDef("¿Cuál es el hueso más largo del cuerpo humano?", "Fémur", "Húmero", 0, 3),
            new QDef("¿Qué gas necesitamos principalmente para respirar?", "Oxígeno", "Nitrógeno", 0, 3),

            // Dificultad 4
            new QDef("¿Quién escribió \"Don Quijote de la Mancha\"?", "Miguel de Cervantes", "Lope de Vega", 0, 4),
            new QDef("¿Cuál es el símbolo químico del hierro?", "Fe", "F", 0, 4),
            new QDef("¿En qué continente está Egipto?", "África", "Asia", 0, 4),
            new QDef("¿Cuál es la velocidad aproximada de la luz?", "300,000 km/s", "300,000 m/s", 0, 4),
            new QDef("¿Qué imperio construyó Machu Picchu?", "Inca", "Azteca", 0, 4),
            new QDef("¿Cuál es el idioma con más hablantes nativos del mundo?", "Mandarín", "Inglés", 0, 4),

            // Dificultad 5
            new QDef("¿En qué año comenzó la Segunda Guerra Mundial?", "1939", "1941", 0, 5),
            new QDef("¿Cuál es la capital de Australia?", "Canberra", "Sídney", 0, 5),
            new QDef("¿Quién formuló la teoría de la relatividad?", "Albert Einstein", "Isaac Newton", 0, 5),
            new QDef("¿Cuál es el desierto no polar más grande del mundo?", "Sahara", "Gobi", 0, 5),
            new QDef("¿Cuántos huesos tiene el cuerpo humano adulto?", "206", "300", 0, 5),
            new QDef("¿Cuál es el punto más profundo del océano?", "Fosa de las Marianas", "Fosa de Puerto Rico", 0, 5),
        };

        List<QuestionData> createdAssets = new List<QuestionData>();

        // Contador por nivel, para numerar Q01, Q02... dentro de cada carpeta de nivel
        Dictionary<int, int> countPerLevel = new Dictionary<int, int> { {1,0}, {2,0}, {3,0}, {4,0}, {5,0} };

        foreach (QDef d in defs)
        {
            QuestionData asset = ScriptableObject.CreateInstance<QuestionData>();
            asset.questionText = d.text;
            asset.answers = new List<string> { d.a, d.b };
            asset.correctAnswerIndex = d.correct;
            asset.difficulty = d.difficulty;

            countPerLevel[d.difficulty]++;
            string safeName = $"Q{countPerLevel[d.difficulty]:00}_Nivel{d.difficulty}";
            string path = $"{ZonaFolder}/level{d.difficulty}/{safeName}.asset";
            path = AssetDatabase.GenerateUniqueAssetPath(path);

            AssetDatabase.CreateAsset(asset, path);
            createdAssets.Add(asset);
        }

        // Crea (o reutiliza si ya existe) el QuestionBank y le mete todas las preguntas generadas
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

        Debug.Log($"Se generaron {createdAssets.Count} preguntas repartidas en level1..level5 dentro de '{ZonaFolder}', y se agregaron a '{BankPath}'.");
    }
}
#endif
