using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameFlowManager : MonoBehaviour
{
    [Header("Paneles UI")]
    public GameObject introPanel;
    public GameObject hudPanel;       // Tu PanelDatos (vidas, munición)
    public GameObject gameOverPanel;

    [Header("Textos de Game Over")]
    public TextMeshProUGUI gameOverTitleText;
    public TextMeshProUGUI gameOverSubtitleText;

    [Header("Referencias del Juego")]
    public ShipStats playerStats;

    private bool gameStarted = false;
    private bool gameEnded = false;
    private int totalEnemies = 0;
    private int defeatedEnemies = 0;

    private void Start()
    {
        Time.timeScale = 0f;
        gameStarted = false;
        gameEnded = false;

        if (introPanel != null) introPanel.SetActive(true);
        if (hudPanel != null) hudPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        RegisterShips();
    }

    private void RegisterShips()
    {
        ShipStats[] allShips = FindObjectsByType<ShipStats>(FindObjectsSortMode.None);
        totalEnemies = 0;
        defeatedEnemies = 0;

        for (int i = 0; i < allShips.Length; i++)
        {
            ShipStats ship = allShips[i];
            if (ship == null) continue;

            if (ship.isPlayer)
            {
                if (playerStats == null) playerStats = ship;
                ship.OnHealthChanged += OnPlayerHealthChanged;
            }
            else
            {
                totalEnemies++;
                ship.OnHealthChanged += (current, max) => OnEnemyHealthChanged(ship, current);
            }
        }
    }

    public void StartGame()
    {
        if (gameStarted) return;

        gameStarted = true;
        Time.timeScale = 1f;

        if (introPanel != null) introPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    private void OnPlayerHealthChanged(float current, float max)
    {
        if (!gameStarted || gameEnded) return;

        if (current <= 0f)
        {
            EndGame(false);
        }
    }

    private void OnEnemyHealthChanged(ShipStats enemy, float current)
    {
        if (!gameStarted || gameEnded) return;

        if (current <= 0f)
        {
            defeatedEnemies++;
            if (totalEnemies > 0 && defeatedEnemies >= totalEnemies)
            {
                EndGame(true);
            }
        }
    }

    public void EndGame(bool victory)
    {
        if (gameEnded) return;

        gameEnded = true;
        Time.timeScale = 0f;

        if (hudPanel != null) hudPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        if (gameOverTitleText != null)
        {
            gameOverTitleText.text = victory ? "¡VICTORIA!" : "GAME OVER";
        }

        if (gameOverSubtitleText != null)
        {
            gameOverSubtitleText.text = victory
                ? "Has hundido toda la flota enemiga."
                : "Tu barco ha sido hundido.";
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}