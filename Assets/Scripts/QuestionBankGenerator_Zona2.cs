#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// -----------------------------------------------------------------
// IMPORTANTE: este archivo debe ir dentro de una carpeta "Editor"
// (ej. Assets/Editor/QuestionBankGenerator_Zona2.cs).
//
// Uso: Tools > Generar Preguntas Zona 2 (4 opciones)
//
// Crea:
//   Assets/Prefabss o models/Preguntas/Zona 2/level1/  (dificultad 1 - ya mas dificil que el level5 de Zona 1)
//   Assets/Prefabss o models/Preguntas/Zona 2/level2/
//   Assets/Prefabss o models/Preguntas/Zona 2/level3/
//   Assets/Prefabss o models/Preguntas/Zona 2/level4/
//   Assets/Prefabss o models/Preguntas/Zona 2/level5/  (dificultad 5 - las mas dificiles del juego)
//   Assets/Prefabss o models/Preguntas/Zona 2/QuestionBank_Zona2.asset
// -----------------------------------------------------------------
public static class QuestionBankGenerator_Zona2
{
    private const string ZonaFolder = "Assets/Prefabss o models/Preguntas/Zona 2";
    private const string BankPath = ZonaFolder + "/QuestionBank_Zona2.asset";

    private class QDef
    {
        public string text;
        public string a, b, c, d;
        public int correct; // 0=a,1=b,2=c,3=d
        public int difficulty;

        public QDef(string text, string a, string b, string c, string d, int correct, int difficulty)
        {
            this.text = text; this.a = a; this.b = b; this.c = c; this.d = d;
            this.correct = correct; this.difficulty = difficulty;
        }
    }

    private static void EnsureFolder(string parent, string folderName)
    {
        string fullPath = $"{parent}/{folderName}";
        if (!AssetDatabase.IsValidFolder(fullPath))
            AssetDatabase.CreateFolder(parent, folderName);
    }

    [MenuItem("Tools/Generar Preguntas Zona 2 (4 opciones)")]
    public static void GenerateQuestions()
    {
        EnsureFolder("Assets", "Prefabss o models");
        EnsureFolder("Assets/Prefabss o models", "Preguntas");
        EnsureFolder("Assets/Prefabss o models/Preguntas", "Zona 2");
        for (int lvl = 1; lvl <= 5; lvl++)
            EnsureFolder(ZonaFolder, $"level{lvl}");

        List<QDef> defs = new List<QDef>
        {
            // Dificultad 1 (ya mas dificil que el nivel 5 de Zona 1)
            new QDef("¿En qué año cayó el Muro de Berlín?", "1989", "1991", "1987", "1993", 0, 1),
            new QDef("¿Cuál es el elemento químico más abundante en el universo?", "Hidrógeno", "Helio", "Oxígeno", "Carbono", 0, 1),
            new QDef("¿Quién escribió \"Cien años de soledad\"?", "Gabriel García Márquez", "Mario Vargas Llosa", "Julio Cortázar", "Pablo Neruda", 0, 1),
            new QDef("¿Cuál es la capital de Canadá?", "Ottawa", "Toronto", "Vancouver", "Montreal", 0, 1),
            new QDef("¿En qué órgano se produce la insulina?", "Páncreas", "Hígado", "Riñón", "Bazo", 0, 1),
            new QDef("¿Cuál es el idioma oficial de Brasil?", "Portugués", "Español", "Inglés", "Francés", 0, 1),

            // Dificultad 2
            new QDef("¿Quién pintó \"La noche estrellada\"?", "Vincent van Gogh", "Claude Monet", "Salvador Dalí", "Edvard Munch", 0, 2),
            new QDef("¿Cuál es el río más largo de Asia?", "Yangtsé", "Ganges", "Mekong", "Río Amarillo", 0, 2),
            new QDef("¿En qué año se fundó la ONU?", "1945", "1939", "1950", "1919", 0, 2),
            new QDef("¿Cuál es la moneda oficial de Suiza?", "Franco suizo", "Euro", "Dólar", "Corona", 0, 2),
            new QDef("¿Quién propuso la teoría de la evolución por selección natural?", "Charles Darwin", "Gregor Mendel", "Louis Pasteur", "Alfred Wallace", 0, 2),
            new QDef("¿Cuál es el hueso más pequeño del cuerpo humano?", "Estribo", "Martillo", "Yunque", "Rótula", 0, 2),

            // Dificultad 3
            new QDef("¿En qué batalla fue derrotado Napoleón definitivamente?", "Waterloo", "Austerlitz", "Trafalgar", "Leipzig", 0, 3),
            new QDef("¿Cuál es la velocidad de escape aproximada de la Tierra?", "11.2 km/s", "7.9 km/s", "15 km/s", "9.8 km/s", 0, 3),
            new QDef("¿Quién compuso la Novena Sinfonía?", "Ludwig van Beethoven", "Wolfgang Amadeus Mozart", "Johann Sebastian Bach", "Franz Schubert", 0, 3),
            new QDef("¿Qué país tiene más husos horarios (contando sus territorios)?", "Francia", "Rusia", "Estados Unidos", "Reino Unido", 0, 3),
            new QDef("¿Qué filósofo escribió \"Así habló Zaratustra\"?", "Friedrich Nietzsche", "Immanuel Kant", "Arthur Schopenhauer", "Georg Hegel", 0, 3),
            new QDef("¿Cuál es el metal más abundante en la corteza terrestre?", "Aluminio", "Hierro", "Cobre", "Calcio", 0, 3),

            // Dificultad 4
            new QDef("¿En qué año se firmó el Tratado de Versalles?", "1919", "1918", "1920", "1917", 0, 4),
            new QDef("¿Cuál es la partícula subatómica sin carga eléctrica?", "Neutrón", "Protón", "Electrón", "Positrón", 0, 4),
            new QDef("¿Quién descubrió la penicilina?", "Alexander Fleming", "Louis Pasteur", "Robert Koch", "Joseph Lister", 0, 4),
            new QDef("¿Cuál es la cordillera más larga del mundo, contando la submarina?", "Dorsal Mesoatlántica", "Andes", "Himalaya", "Montañas Rocosas", 0, 4),
            new QDef("¿Qué tratado puso fin a la Guerra de los Treinta Años?", "Paz de Westfalia", "Tratado de Utrecht", "Paz de Augsburgo", "Tratado de Tordesillas", 0, 4),
            new QDef("¿Cuál es la capital de Kazajistán?", "Astaná", "Almaty", "Bishkek", "Taskent", 0, 4),

            // Dificultad 5 (las mas dificiles)
            new QDef("¿Cuál es el número atómico del uranio?", "92", "88", "94", "90", 0, 5),
            new QDef("¿Quién fue el primer emperador romano?", "Augusto", "Julio César", "Nerón", "Trajano", 0, 5),
            new QDef("¿En qué año ocurrió el Cisma de Oriente y Occidente?", "1054", "1204", "1517", "800", 0, 5),
            new QDef("¿Cómo se llama la capa de la Tierra entre el núcleo y la corteza?", "Manto", "Litosfera", "Astenosfera", "Mesosfera", 0, 5),
            new QDef("¿Quién escribió \"Crítica de la razón pura\"?", "Immanuel Kant", "Georg Hegel", "Friedrich Nietzsche", "David Hume", 0, 5),
            new QDef("¿Quién formuló el principio de incertidumbre en mecánica cuántica?", "Werner Heisenberg", "Niels Bohr", "Max Planck", "Erwin Schrödinger", 0, 5),
        };

        List<QuestionData> createdAssets = new List<QuestionData>();
        Dictionary<int, int> countPerLevel = new Dictionary<int, int> { {1,0}, {2,0}, {3,0}, {4,0}, {5,0} };

        foreach (QDef d in defs)
        {
            QuestionData asset = ScriptableObject.CreateInstance<QuestionData>();
            asset.questionText = d.text;
            asset.answers = new List<string> { d.a, d.b, d.c, d.d };
            asset.correctAnswerIndex = d.correct;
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

        Debug.Log($"Se generaron {createdAssets.Count} preguntas (4 opciones) en '{ZonaFolder}', y se agregaron a '{BankPath}'.");
    }
}
#endif
