using UnityEngine;
using UnityEngine.SceneManagement;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GameFlowManager : MonoBehaviour
{
    [Header("Paneles de UI")]
    public GameObject introPanel;
    public GameObject hudPanel;
    public GameObject gameOverPanel;
    public GameObject youWinPanel;

    [Header("Inicio por Teclado / Táctil")]
    [Tooltip("Permite iniciar con Intro/Enter o Espacio mientras IntroPanel esté visible")]
    public bool startWithEnterKey = true;
    [Tooltip("Opcional: también permite iniciar con un toque en pantalla (útil si pruebas en móvil)")]
    public bool startWithTouch = false;

    [Header("Barcos Clave")]
    [Tooltip("ShipStats de UserShip para detectar derrota")]
    public ShipStats playerStats;
    [Tooltip("ShipStats del Jefe para detectar victoria")]
    public ShipStats bossStats;

    [Header("Ajustes de Victoria")]
    [Tooltip("Segundos de espera tras derrotar al Jefe para ver cómo se hunde antes de mostrar You Win")]
    public float winDelay = 2f;

    private bool isGameEnded = false;
    private bool hasStarted = false;

    private void Awake()
    {
        if (playerStats == null || bossStats == null)
        {
            ShipStats[] allShips = FindObjectsByType<ShipStats>(FindObjectsSortMode.None);
            foreach (ShipStats ship in allShips)
            {
                if (ship == null) continue;

                if (playerStats == null && ship.isPlayer)
                {
                    playerStats = ship;
                }
                else if (bossStats == null && !ship.isPlayer && ship.gameObject.name.ToLower().Contains("jefe"))
                {
                    bossStats = ship;
                }
            }
        }
    }

    private void OnEnable()
    {
        if (playerStats != null)
            playerStats.OnShipDestroyed += HandlePlayerDefeated;

        if (bossStats != null)
            bossStats.OnShipDestroyed += HandleBossDefeated;
    }

    private void OnDisable()
    {
        if (playerStats != null)
            playerStats.OnShipDestroyed -= HandlePlayerDefeated;

        if (bossStats != null)
            bossStats.OnShipDestroyed -= HandleBossDefeated;
    }

    private void Start()
    {
        isGameEnded = false;
        hasStarted = false;

        if (introPanel != null) introPanel.SetActive(true);
        if (hudPanel != null) hudPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (youWinPanel != null) youWinPanel.SetActive(false);

        Time.timeScale = 0f;
    }

    private void Update()
    {
        if (hasStarted || isGameEnded) return;
        if (introPanel == null || !introPanel.activeInHierarchy) return;

        if (startWithEnterKey && WasStartKeyPressed())
        {
            StartGame();
            return;
        }

        if (startWithTouch && WasScreenTouched())
        {
            StartGame();
        }
    }

    private bool WasStartKeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null &&
            (Keyboard.current.enterKey.wasPressedThisFrame ||
             Keyboard.current.numpadEnterKey.wasPressedThisFrame))
        {
            return true;
        }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            return true;
        }
#endif
        return false;
    }

    private bool WasScreenTouched()
    {
#if ENABLE_INPUT_SYSTEM
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            return true;
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            return true;
#endif
        return false;
    }

    /// <summary>
    /// Se puede llamar desde Intro/Enter o desde el evento OnClick del botón Jugar.
    /// </summary>
    public void StartGame()
    {
        if (hasStarted) return;
        hasStarted = true;

        if (introPanel != null) introPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (youWinPanel != null) youWinPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    private void HandlePlayerDefeated(ShipStats deadPlayer)
    {
        if (isGameEnded) return;
        isGameEnded = true;

        CancelInvoke(nameof(ShowYouWin));
        ShowGameOver();
    }

    private void HandleBossDefeated(ShipStats deadBoss)
    {
        if (isGameEnded) return;
        isGameEnded = true;

        if (winDelay > 0f)
        {
            Invoke(nameof(ShowYouWin), winDelay);
        }
        else
        {
            ShowYouWin();
        }
    }

    public void ShowGameOver()
    {
        if (hudPanel != null) hudPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void ShowYouWin()
    {
        if (hudPanel != null) hudPanel.SetActive(false);
        if (youWinPanel != null) youWinPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        CancelInvoke();
        hasStarted = false;
        isGameEnded = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}