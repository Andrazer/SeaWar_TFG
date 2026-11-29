using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlowManager : MonoBehaviour
{
    [Header("Paneles de UI")]
    public GameObject introPanel;
    public GameObject hudPanel;
    public GameObject gameOverPanel;
    public GameObject youWinPanel;

    [Header("Barcos Clave")]
    [Tooltip("ShipStats de UserShip para detectar derrota")]
    public ShipStats playerStats;
    [Tooltip("ShipStats del Jefe para detectar victoria")]
    public ShipStats bossStats;

    [Header("Ajustes de Victoria")]
    [Tooltip("Segundos de espera tras derrotar al Jefe para ver cómo se hunde antes de mostrar You Win")]
    public float winDelay = 2f;

    private bool isGameEnded = false;

    private void Awake()
    {
        // Si no se asignan en el Inspector, intentamos localizar jugador y jefe automáticamente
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

        // Estado inicial: mostramos IntroPanel, ocultamos HUD y paneles finales, y pausamos el tiempo
        if (introPanel != null) introPanel.SetActive(true);
        if (hudPanel != null) hudPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (youWinPanel != null) youWinPanel.SetActive(false);

        Time.timeScale = 0f;
    }

    /// <summary>
    /// Conectar este método al evento OnClick del botón Jugar en IntroPanel.
    /// </summary>
    public void StartGame()
    {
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

    /// <summary>
    /// Conectar este método al evento OnClick de los botones Reiniciar en GameOverPanel y YouWinPanel.
    /// </summary>
    public void RestartGame()
    {
        CancelInvoke();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}