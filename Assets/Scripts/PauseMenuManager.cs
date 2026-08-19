using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Menu de pausa unico y persistente para todo el juego.
/// Va en un GameObject vacio llamado "PauseMenuManager" dentro de la escena de Titulo,
/// junto al GameManager. NO lo dupliques en otras escenas.
///
/// IMPORTANTE: ajusta el nombre real de la escena de Titulo en TITLE_SCENE_NAME,
/// y confirma que GameManager.Instance tiene los metodos SetTimerRunning(bool)
/// y ReturnToTitle() con esos nombres exactos.
/// </summary>
public class PauseMenuManager : MonoBehaviour
{
    public static PauseMenuManager Instance;

    [Header("Nombre real de la escena de Titulo")]
    [SerializeField] private string TITLE_SCENE_NAME = "Tittle"; // nombre real de la escena, confirmado en Build Settings

    [Header("Paneles UI (arrastrar en el Inspector)")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject confirmationPanel;
    [SerializeField] private TMP_Text confirmationText;

    [Header("Botones del menu de pausa")]
    [SerializeField] private GameObject returnToTitleButton; // se oculta en la escena de Titulo

    private bool isPaused = false;
    private bool isShowingConfirmation = false;

    // Guarda que accion confirmar: 0 = ninguna, 1 = volver al titulo, 2 = salir
    private int pendingAction = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);

        SceneManager.sceneLoaded += OnSceneLoaded;
        UpdateReturnToTitleButtonVisibility();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateReturnToTitleButtonVisibility();
    }

    private void UpdateReturnToTitleButtonVisibility()
    {
        if (returnToTitleButton == null) return;
        bool isInTitleScene = SceneManager.GetActiveScene().name == TITLE_SCENE_NAME;
        returnToTitleButton.SetActive(!isInTitleScene);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isShowingConfirmation)
            {
                // ESC en confirmacion: cierra la confirmacion, vuelve a pausa, sigue pausado
                CloseConfirmation();
            }
            else if (isPaused)
            {
                OnContinuePressed();
            }
            else
            {
                OpenPause();
            }
        }
    }

    // ---------- ABRIR / CERRAR PAUSA ----------

    private void OpenPause()
    {
        isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);

        Time.timeScale = 0f;

        // Liberar el cursor para poder hacer click en los botones
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (GameManager.Instance != null)
            GameManager.Instance.SetTimerRunning(false);
    }

    // ---------- BOTON: CONTINUAR ----------

    public void OnContinuePressed()
    {
        isPaused = false;
        isShowingConfirmation = false;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);

        Time.timeScale = 1f;

        // Solo bloquear/ocultar el cursor si estamos en una escena de juego (no en Titulo)
        // Si tu juego es 2D o usa el cursor visible siempre, borra este bloque completo
        bool isInTitleScene = SceneManager.GetActiveScene().name == TITLE_SCENE_NAME;
        if (!isInTitleScene)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (GameManager.Instance != null)
            GameManager.Instance.SetTimerRunning(true);
    }

    // ---------- BOTON: VOLVER AL TITULO ----------

    public void OnReturnToTitlePressed()
    {
        pendingAction = 1;
        ShowConfirmation("¿Estás seguro? Perderás el progreso actual dentro de esta partida.");
    }

    // ---------- BOTON: SALIR DEL JUEGO ----------

    public void OnQuitPressed()
    {
        pendingAction = 2;
        ShowConfirmation("¿Seguro que quieres salir?");
    }

    // ---------- CONFIRMACION ----------

    private void ShowConfirmation(string message)
    {
        isShowingConfirmation = true;
        if (confirmationText != null) confirmationText.text = message;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (confirmationPanel != null) confirmationPanel.SetActive(true);
    }

    private void CloseConfirmation()
    {
        isShowingConfirmation = false;
        pendingAction = 0;
        if (confirmationPanel != null) confirmationPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    // Conectar este metodo al boton "NO" del panel de confirmacion
    public void OnConfirmationNoPressed()
    {
        CloseConfirmation();
    }

    // Conectar este metodo al boton "SI" del panel de confirmacion
    public void OnConfirmationYesPressed()
    {
        if (pendingAction == 1)
        {
            ExecuteReturnToTitle();
        }
        else if (pendingAction == 2)
        {
            ExecuteQuit();
        }
    }

    private void ExecuteReturnToTitle()
    {
        // CRITICO: siempre resetear timeScale a 1 ANTES del fade / cambio de escena
        Time.timeScale = 1f;

        isPaused = false;
        isShowingConfirmation = false;
        pendingAction = 0;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);

        if (ScreenFader.Instance != null)
        {
            ScreenFader.Instance.FadeOutAndIn(() =>
            {
                GameManager.Instance.ReturnToTitle();
            });
        }
        else
        {
            GameManager.Instance.ReturnToTitle();
        }
    }

    private void ExecuteQuit()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}