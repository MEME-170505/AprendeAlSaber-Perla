#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// -----------------------------------------------------------------
// IMPORTANTE: este archivo debe ir dentro de una carpeta "Editor".
// Uso: Tools > Generar Preguntas Zona 4 (Final)
//
// Genera 3 bancos NUEVOS (no reutiliza preguntas de otras zonas),
// con la dificultad mas alta de todo el juego:
//
//   Zona 4/DosOpciones/level1..5      -> QuestionBank_Zona4_DosOpciones
//   Zona 4/CuatroOpciones/level1..5   -> QuestionBank_Zona4_CuatroOpciones
//   Zona 4/VerdaderoFalso/level1..5   -> QuestionBank_Zona4_VerdaderoFalso
// -----------------------------------------------------------------
public static class QuestionBankGenerator_Zona4
{
    private const string BaseFolder = "Assets/Prefabss o models/Preguntas/Zona 4";

    private static void EnsureFolder(string parent, string folderName)
    {
        string fullPath = $"{parent}/{folderName}";
        if (!AssetDatabase.IsValidFolder(fullPath))
            AssetDatabase.CreateFolder(parent, folderName);
    }

    private class QDef2
    {
        public string text; public string a, b; public int correct; public int difficulty;
        public QDef2(string text, string a, string b, int correct, int difficulty)
        { this.text = text; this.a = a; this.b = b; this.correct = correct; this.difficulty = difficulty; }
    }

    private class QDef4
    {
        public string text; public string a, b, c, d; public int correct; public int difficulty;
        public QDef4(string text, string a, string b, string c, string d, int correct, int difficulty)
        { this.text = text; this.a = a; this.b = b; this.c = c; this.d = d; this.correct = correct; this.difficulty = difficulty; }
    }

    private class QDefVF
    {
        public string statement; public bool isTrue; public int difficulty;
        public QDefVF(string statement, bool isTrue, int difficulty)
        { this.statement = statement; this.isTrue = isTrue; this.difficulty = difficulty; }
    }

    [MenuItem("Tools/Generar Preguntas Zona 4 (Final)")]
    public static void GenerateAll()
    {
        EnsureFolder("Assets", "Prefabss o models");
        EnsureFolder("Assets/Prefabss o models", "Preguntas");
        EnsureFolder("Assets/Prefabss o models/Preguntas", "Zona 4");

        GenerateTwoOption();
        GenerateFourOption();
        GenerateTrueFalse();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Zona 4: se generaron los 3 bancos de preguntas (2 opciones, 4 opciones, Verdadero/Falso).");
    }

    // ---------------- 2 OPCIONES ----------------
    private static void GenerateTwoOption()
    {
        string folder = $"{BaseFolder}/DosOpciones";
        string bankPath = $"{folder}/QuestionBank_Zona4_DosOpciones.asset";
        EnsureFolder(BaseFolder, "DosOpciones");
        for (int lvl = 1; lvl <= 5; lvl++) EnsureFolder(folder, $"level{lvl}");

        List<QDef2> defs = new List<QDef2>
        {
            new QDef2("¿Cuál es la capital de Mongolia?", "Ulán Bator", "Astaná", 0, 1),
            new QDef2("¿Quién escribió \"El origen de las especies\"?", "Charles Darwin", "Alfred Wallace", 0, 1),
            new QDef2("¿En qué año se independizó India?", "1947", "1950", 0, 1),
            new QDef2("¿Cuál es el hueso más largo del brazo?", "Húmero", "Radio", 0, 1),
            new QDef2("¿Qué gas es el más abundante en la atmósfera terrestre?", "Nitrógeno", "Oxígeno", 0, 1),
            new QDef2("¿Cuál es la capital de Nueva Zelanda?", "Wellington", "Auckland", 0, 1),

            new QDef2("¿Quién pintó \"Guernica\"?", "Pablo Picasso", "Salvador Dalí", 0, 2),
            new QDef2("¿En qué año explotó el reactor de Chernóbil?", "1986", "1979", 0, 2),
            new QDef2("¿Cuál es el desierto más grande del mundo, contando los polares?", "Antártida", "Sahara", 0, 2),
            new QDef2("¿Qué civilización construyó Machu Picchu?", "Inca", "Maya", 0, 2),
            new QDef2("¿Cuál es la unidad de medida de la frecuencia?", "Hertz", "Watt", 0, 2),
            new QDef2("¿Quién escribió \"1984\"?", "George Orwell", "Aldous Huxley", 0, 2),

            new QDef2("¿En qué año cayó Constantinopla ante los otomanos?", "1453", "1493", 0, 3),
            new QDef2("¿Qué planeta tiene más lunas confirmadas?", "Saturno", "Júpiter", 0, 3),
            new QDef2("¿Quién formuló las leyes del movimiento planetario?", "Johannes Kepler", "Galileo Galilei", 0, 3),
            new QDef2("¿Cuál es la moneda oficial de la India?", "Rupia", "Rial", 0, 3),
            new QDef2("¿Qué tratado dividió las tierras del Nuevo Mundo entre España y Portugal?", "Tratado de Tordesillas", "Tratado de Utrecht", 0, 3),
            new QDef2("¿Cuál es el elemento radiactivo más pesado presente en cantidades significativas en la naturaleza?", "Uranio", "Plutonio", 0, 3),

            new QDef2("¿En qué guerra Aníbal cruzó los Alpes con elefantes?", "Segunda Guerra Púnica", "Primera Guerra Púnica", 0, 4),
            new QDef2("¿Quién descubrió la estructura del ADN junto a Watson?", "Francis Crick", "Rosalind Franklin", 0, 4),
            new QDef2("¿Cuál es la capital de Sri Lanka?", "Sri Jayawardenapura Kotte", "Colombo", 0, 4),
            new QDef2("¿Qué dinastía gobernó China durante la construcción de la Ciudad Prohibida?", "Ming", "Qing", 0, 4),
            new QDef2("¿Qué partícula media la fuerza electromagnética?", "Fotón", "Gluón", 0, 4),
            new QDef2("¿Quién escribió \"La Divina Comedia\"?", "Dante Alighieri", "Francesco Petrarca", 0, 4),

            new QDef2("¿En qué año se promulgó la Carta Magna?", "1215", "1265", 0, 5),
            new QDef2("¿Cuál es la capital de Kirguistán?", "Bishkek", "Almaty", 0, 5),
            new QDef2("¿Quién fue la última gobernante activa del Antiguo Egipto?", "Cleopatra VII", "Ptolomeo XV", 0, 5),
            new QDef2("¿Qué científico propuso la existencia del bosón de Higgs?", "Peter Higgs", "Stephen Hawking", 0, 5),
            new QDef2("¿En qué año se firmó el Tratado de Maastricht?", "1992", "1989", 0, 5),
            new QDef2("¿Cuál es la capital de Bután?", "Timbu", "Katmandú", 0, 5),
        };

        List<QuestionData> created = new List<QuestionData>();
        Dictionary<int,int> count = new Dictionary<int,int>{{1,0},{2,0},{3,0},{4,0},{5,0}};

        foreach (var d in defs)
        {
            QuestionData asset = ScriptableObject.CreateInstance<QuestionData>();
            asset.questionText = d.text;
            asset.answers = new List<string> { d.a, d.b };
            asset.correctAnswerIndex = d.correct;
            asset.difficulty = d.difficulty;

            count[d.difficulty]++;
            string path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/level{d.difficulty}/Q{count[d.difficulty]:00}_Nivel{d.difficulty}.asset");
            AssetDatabase.CreateAsset(asset, path);
            created.Add(asset);
        }

        SaveBank(bankPath, created);
    }

    // ---------------- 4 OPCIONES ----------------
    private static void GenerateFourOption()
    {
        string folder = $"{BaseFolder}/CuatroOpciones";
        string bankPath = $"{folder}/QuestionBank_Zona4_CuatroOpciones.asset";
        EnsureFolder(BaseFolder, "CuatroOpciones");
        for (int lvl = 1; lvl <= 5; lvl++) EnsureFolder(folder, $"level{lvl}");

        List<QDef4> defs = new List<QDef4>
        {
            new QDef4("¿En qué año comenzó la Guerra de los Cien Años?", "1337", "1400", "1315", "1250", 0, 1),
            new QDef4("¿Cuál es el símbolo químico del wolframio?", "W", "Wo", "Tu", "Wf", 0, 1),
            new QDef4("¿Quién compuso \"El Mesías\"?", "Georg Friedrich Händel", "Johann Sebastian Bach", "Antonio Vivaldi", "Joseph Haydn", 0, 1),
            new QDef4("¿Cuál es la capital de Uzbekistán?", "Taskent", "Almaty", "Bishkek", "Dusambé", 0, 1),
            new QDef4("¿Qué imperio fue derrotado en la batalla de Lepanto (1571)?", "Imperio Otomano", "Imperio Persa", "Imperio Mongol", "Imperio Bizantino", 0, 1),
            new QDef4("¿Cuál es la unidad de medida de la capacitancia eléctrica?", "Faradio", "Henrio", "Ohmio", "Culombio", 0, 1),

            new QDef4("¿Quién escribió \"Los hermanos Karamázov\"?", "Fiódor Dostoyevski", "León Tolstói", "Antón Chéjov", "Nikolái Gógol", 0, 2),
            new QDef4("¿Cuál es el punto más alto de África?", "Kilimanjaro", "Monte Kenia", "Ruwenzori", "Monte Meru", 0, 2),
            new QDef4("¿En qué año se produjo el Cisma de Occidente (papas rivales)?", "1378", "1054", "1517", "1417", 0, 2),
            new QDef4("¿Cuál es la capital de Etiopía?", "Adís Abeba", "Nairobi", "Jartum", "Asmara", 0, 2),
            new QDef4("¿Qué compuesto es responsable del color verde en las plantas?", "Clorofila", "Caroteno", "Xantofila", "Antocianina", 0, 2),
            new QDef4("¿Quién lideró la Larga Marcha en China?", "Mao Zedong", "Chiang Kai-shek", "Sun Yat-sen", "Deng Xiaoping", 0, 2),

            new QDef4("¿Cuántos huesos tiene la mano humana, incluyendo la muñeca?", "27", "25", "30", "22", 0, 3),
            new QDef4("¿En qué guerra se libró la Batalla de Stalingrado?", "Segunda Guerra Mundial", "Primera Guerra Mundial", "Guerra Civil Rusa", "Guerra Fría", 0, 3),
            new QDef4("¿Quién escribió \"El Príncipe\"?", "Nicolás Maquiavelo", "Tomás Moro", "Erasmo de Róterdam", "Baldassare Castiglione", 0, 3),
            new QDef4("¿Cuál es la capital de Azerbaiyán?", "Bakú", "Ereván", "Tiflis", "Grozni", 0, 3),
            new QDef4("¿Qué tratado estableció la Unión Europea?", "Tratado de Maastricht", "Tratado de Roma", "Tratado de Lisboa", "Tratado de Ámsterdam", 0, 3),
            new QDef4("¿Cómo se llama el proceso por el que las plantas pierden agua por las hojas?", "Transpiración", "Fotosíntesis", "Respiración", "Ósmosis", 0, 3),

            new QDef4("¿Quién descubrió el electrón?", "J.J. Thomson", "Ernest Rutherford", "Niels Bohr", "James Chadwick", 0, 4),
            new QDef4("¿Cuál es la dinastía china más antigua con evidencia arqueológica solida?", "Shang", "Zhou", "Xia", "Han", 0, 4),
            new QDef4("¿En qué año se produjo la Rebelión de los Cipayos en la India?", "1857", "1900", "1820", "1877", 0, 4),
            new QDef4("¿Cuál es la capital de Turkmenistán?", "Asjabad", "Dusambé", "Bishkek", "Taskent", 0, 4),
            new QDef4("¿Quién pintó \"El nacimiento de Venus\"?", "Sandro Botticelli", "Rafael Sanzio", "Miguel Ángel", "Leonardo da Vinci", 0, 4),
            new QDef4("¿Qué partícula es portadora de la fuerza nuclear fuerte?", "Gluón", "Fotón", "Bosón W", "Bosón Z", 0, 4),

            new QDef4("¿En qué año se firmó la Paz de Westfalia?", "1648", "1618", "1701", "1555", 0, 5),
            new QDef4("¿Quién fue el arquitecto original de la Basílica de San Pedro?", "Donato Bramante", "Miguel Ángel", "Rafael Sanzio", "Gian Lorenzo Bernini", 0, 5),
            new QDef4("¿Cuál es la capital de Yibuti?", "Yibuti", "Asmara", "Mogadiscio", "Adén", 0, 5),
            new QDef4("¿Qué filósofo escribió \"El contrato social\"?", "Jean-Jacques Rousseau", "Voltaire", "Montesquieu", "John Locke", 0, 5),
            new QDef4("¿Cómo se llama el bosón descubierto en el LHC en 2012?", "Bosón de Higgs", "Bosón W", "Bosón Z", "Gravitón", 0, 5),
            new QDef4("¿En qué año se fragmentó el Imperio Mongol en kanatos separados?", "1259", "1300", "1206", "1368", 0, 5),
        };

        List<QuestionData> created = new List<QuestionData>();
        Dictionary<int,int> count = new Dictionary<int,int>{{1,0},{2,0},{3,0},{4,0},{5,0}};

        foreach (var d in defs)
        {
            QuestionData asset = ScriptableObject.CreateInstance<QuestionData>();
            asset.questionText = d.text;
            asset.answers = new List<string> { d.a, d.b, d.c, d.d };
            asset.correctAnswerIndex = d.correct;
            asset.difficulty = d.difficulty;

            count[d.difficulty]++;
            string path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/level{d.difficulty}/Q{count[d.difficulty]:00}_Nivel{d.difficulty}.asset");
            AssetDatabase.CreateAsset(asset, path);
            created.Add(asset);
        }

        SaveBank(bankPath, created);
    }

    // ---------------- VERDADERO / FALSO ----------------
    private static void GenerateTrueFalse()
    {
        string folder = $"{BaseFolder}/VerdaderoFalso";
        string bankPath = $"{folder}/QuestionBank_Zona4_VerdaderoFalso.asset";
        EnsureFolder(BaseFolder, "VerdaderoFalso");
        for (int lvl = 1; lvl <= 5; lvl++) EnsureFolder(folder, $"level{lvl}");

        List<QDefVF> defs = new List<QDefVF>
        {
            new QDefVF("El Imperio Romano de Occidente cayó en el año 476.", true, 1),
            new QDefVF("La Revolución Industrial comenzó en Alemania.", false, 1),
            new QDefVF("El descubrimiento del oxígeno se atribuye únicamente a Antoine Lavoisier.", false, 1),
            new QDefVF("La Guerra Fría terminó con la caída de la URSS en 1991.", true, 1),
            new QDefVF("El Coliseo Romano se construyó en el siglo I d.C.", true, 1),
            new QDefVF("Los vikingos llegaron a América antes que Colón.", true, 1),

            new QDefVF("La dinastía Ming precedió a la dinastía Qing en China.", true, 2),
            new QDefVF("El Renacimiento comenzó en Francia.", false, 2),
            new QDefVF("La Torre de Pisa se inclina debido a un terremoto.", false, 2),
            new QDefVF("El Imperio Otomano duró más de 600 años.", true, 2),
            new QDefVF("Juana de Arco fue quemada en la hoguera.", true, 2),
            new QDefVF("La Peste Negra ocurrió en el siglo XV.", false, 2),

            new QDefVF("El Tratado de Versalles puso fin oficialmente a la Primera Guerra Mundial.", true, 3),
            new QDefVF("Alejandro Magno murió en batalla.", false, 3),
            new QDefVF("La Gran Depresión comenzó en 1929.", true, 3),
            new QDefVF("El Imperio Austrohúngaro se disolvió después de la Primera Guerra Mundial.", true, 3),
            new QDefVF("Carlomagno fue coronado emperador en el año 900.", false, 3),
            new QDefVF("La Revolución Rusa ocurrió en 1917.", true, 3),

            new QDefVF("El descubrimiento de la penicilina fue accidental.", true, 4),
            new QDefVF("El Concilio de Nicea se celebró en el siglo IV.", true, 4),
            new QDefVF("Simón Bolívar liberó a México.", false, 4),
            new QDefVF("La dinastía Han sucedió inmediatamente a la dinastía Qin en China.", true, 4),
            new QDefVF("El movimiento renacentista italiano se centró principalmente en Florencia.", true, 4),
            new QDefVF("La Guerra de los Cien Años duró exactamente 100 años.", false, 4),

            new QDefVF("El Cisma de 1054 dividió a la Iglesia en católica y ortodoxa.", true, 5),
            new QDefVF("El Tratado de Tordesillas se firmó antes del primer viaje de Colón a América.", false, 5),
            new QDefVF("La dinastía Song fue derrocada por los mongoles.", true, 5),
            new QDefVF("El Sacro Imperio Romano Germánico terminó en el siglo XVIII.", false, 5),
            new QDefVF("Justiniano I intentó reconquistar el Imperio Romano de Occidente.", true, 5),
            new QDefVF("La batalla de Hastings ocurrió en el año 1066.", true, 5),
        };

        List<QuestionData> created = new List<QuestionData>();
        Dictionary<int,int> count = new Dictionary<int,int>{{1,0},{2,0},{3,0},{4,0},{5,0}};

        foreach (var d in defs)
        {
            QuestionData asset = ScriptableObject.CreateInstance<QuestionData>();
            asset.questionText = d.statement;
            asset.answers = new List<string> { "Verdadero", "Falso" };
            asset.correctAnswerIndex = d.isTrue ? 0 : 1;
            asset.difficulty = d.difficulty;

            count[d.difficulty]++;
            string path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/level{d.difficulty}/Q{count[d.difficulty]:00}_Nivel{d.difficulty}.asset");
            AssetDatabase.CreateAsset(asset, path);
            created.Add(asset);
        }

        SaveBank(bankPath, created);
    }

    private static void SaveBank(string bankPath, List<QuestionData> questions)
    {
        QuestionBank bank = AssetDatabase.LoadAssetAtPath<QuestionBank>(bankPath);
        if (bank == null)
        {
            bank = ScriptableObject.CreateInstance<QuestionBank>();
            AssetDatabase.CreateAsset(bank, bankPath);
        }

        bank.questions = questions;
        EditorUtility.SetDirty(bank);
    }
}
#endif
