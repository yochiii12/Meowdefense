using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI Game Over")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverText;
    public Button restartButton;
    public Button menuButton;
    public Button quitButton;

    [Header("UI HUD (Opcional)")]
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI killCountText;

    [Header("Estadísticas de Partida")]
    public float gameTimer = 0f;
    public int killCount = 0;

    [Header("Sistema de Oleadas")]
    public int currentWave = 1;
    public float waveDuration = 20f;
    public float waveTimer = 0f;

    public event Action OnKillCountChanged;

    private bool isGameOver = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Time.timeScale = 1f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartScene);

        if (menuButton != null)
            menuButton.onClick.AddListener(GoToMenu);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        UpdateHUD();
    }

    private void Update()
    {
        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartScene();
            }
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.M))
            {
                GoToMenu();
            }
            return;
        }

        gameTimer += Time.deltaTime;
        waveTimer += Time.deltaTime;

        if (waveTimer >= waveDuration)
        {
            currentWave++;
            waveTimer = 0f;
        }

        UpdateHUD();
    }

    private void UpdateHUD()
    {
        if (waveText != null)
            waveText.text = "Wave: " + currentWave;

        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(gameTimer / 60f);
            int seconds = Mathf.FloorToInt(gameTimer % 60f);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }

        if (killCountText != null)
            killCountText.text = "Kills: " + killCount;
    }

    public void RegisterKill()
    {
        killCount++;
        OnKillCountChanged?.Invoke();
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (gameOverText != null)
            gameOverText.text = $"GAME OVER\nWave reached: {currentWave} | Kills: {killCount}";

        Time.timeScale = 0f;
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}