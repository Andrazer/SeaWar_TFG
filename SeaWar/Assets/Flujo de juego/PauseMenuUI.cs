using UnityEngine;
using UnityEngine.SceneManagement;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PauseMenuUI : MonoBehaviour
{
    [Header("Paneles de UI")]
    [Tooltip("Panel principal de Pausa (incluye el bloque de controles)")]
    public GameObject pausePanel;
    [Tooltip("Opcional: subpanel de controles si quieres abrirlo/cerrarlo aparte")]
    public GameObject controlsPanel;
    public GameObject hudPanel;

    [Header("Referencias de Estado (para no pausar en menús/final)")]
    public GameObject introPanel;
    public GameObject gameOverPanel;
    public GameObject youWinPanel;
    public GameObject shopPanel;

    [Header("Integración opcional con misiles")]
    public MissileLauncher missileLauncher;

    [Header("Estado")]
    public bool isPaused = false;

    private void Start()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (controlsPanel != null) controlsPanel.SetActive(false);
    }

    private void Update()
    {
        if (WasPauseKeyPressed())
        {
            if (IsAnyBlockingPanelActive()) return;

            // Si está en cámara de misiles y pulsa ESC, salimos de la cámara antes de pausar
            if (!isPaused && IsEscapePressed() &&
                missileLauncher != null && missileLauncher.IsAimModeActive)
            {
                missileLauncher.SetAimMode(false);
                return;
            }

            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    private bool IsEscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            return true;
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Escape))
            return true;
#endif
        return false;
    }

    private bool WasPauseKeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null &&
            (Keyboard.current.escapeKey.wasPressedThisFrame ||
             Keyboard.current.pKey.wasPressedThisFrame))
        {
            return true;
        }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            return true;
        }
#endif
        return false;
    }

    private bool IsAnyBlockingPanelActive()
    {
        if (introPanel != null && introPanel.activeInHierarchy) return true;
        if (gameOverPanel != null && gameOverPanel.activeInHierarchy) return true;
        if (youWinPanel != null && youWinPanel.activeInHierarchy) return true;
        if (!isPaused && shopPanel != null && shopPanel.activeInHierarchy) return true;
        return false;
    }

    public void PauseGame()
    {
        isPaused = true;

        if (shopPanel != null) shopPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(true);
        if (controlsPanel != null) controlsPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(false);

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (controlsPanel != null) controlsPanel.SetActive(false);

        bool canShowHud =
            (introPanel == null || !introPanel.activeInHierarchy) &&
            (gameOverPanel == null || !gameOverPanel.activeInHierarchy) &&
            (youWinPanel == null || !youWinPanel.activeInHierarchy);

        if (hudPanel != null && canShowHud)
            hudPanel.SetActive(true);

        Time.timeScale = 1f;
    }

    public void ToggleControls()
    {
        if (controlsPanel == null) return;
        controlsPanel.SetActive(!controlsPanel.activeSelf);
    }

    public void RestartGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}