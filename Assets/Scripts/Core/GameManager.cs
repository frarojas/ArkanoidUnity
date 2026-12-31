using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum GameState
{
    Playing,
    Paused,
    GameOver,
    Victory
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Referencias")]
    [SerializeField] private LevelManager levelManager;

    [Header("Reglas")]
    [SerializeField] private int startingLives = 3;
    [SerializeField] private int maxLives = 5;

    public event Action<int, int> OnScoreChanged;       // (score, highScore)
    public event Action<int> OnLivesChanged;            // (lives)
    public event Action<int, int> OnLevelChanged;       // (current, total)
    public event Action<GameState> OnStateChanged;      // (state)

    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public int Lives { get; private set; }
    public GameState State { get; private set; } = GameState.Playing;

    private void Awake()
    {
        Instance = this;
        HighScore = PlayerPrefs.GetInt("HighScore", 0);
        Lives = startingLives;
        Time.timeScale = 1f;
    }

    private void OnEnable()
    {
        Brick.OnBrickDestroyed += HandleBrickDestroyed;
        PowerUpPickup.OnPowerUpCollected += HandlePowerUpCollected;
        KillZone.OnLastBallLost += HandleLastBallLost;

        if (levelManager != null)
        {
            levelManager.OnLevelLoaded += HandleLevelLoaded;
            levelManager.OnLevelCleared += HandleLevelCleared;
            levelManager.OnAllLevelsCleared += HandleAllLevelsCleared;
        }
    }

    private void OnDisable()
    {
        Brick.OnBrickDestroyed -= HandleBrickDestroyed;
        PowerUpPickup.OnPowerUpCollected -= HandlePowerUpCollected;
        KillZone.OnLastBallLost -= HandleLastBallLost;

        if (levelManager != null)
        {
            levelManager.OnLevelLoaded -= HandleLevelLoaded;
            levelManager.OnLevelCleared -= HandleLevelCleared;
            levelManager.OnAllLevelsCleared -= HandleAllLevelsCleared;
        }
    }

    private void Start()
    {
        OnScoreChanged?.Invoke(Score, HighScore);
        OnLivesChanged?.Invoke(Lives);
        if (levelManager != null)
            OnLevelChanged?.Invoke(levelManager.CurrentLevelNumber, levelManager.TotalLevels);
        OnStateChanged?.Invoke(State);
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.pKey.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (State == GameState.Playing || State == GameState.Paused)
                TogglePause();
        }
        else if (Keyboard.current.rKey.wasPressedThisFrame && (State == GameState.GameOver || State == GameState.Victory))
        {
            RestartGame();
        }
    }

    private void HandleBrickDestroyed(Brick brick)
    {
        if (State != GameState.Playing) return;

        Score += brick.ScoreValue;
        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt("HighScore", HighScore);
            PlayerPrefs.Save();
        }
        OnScoreChanged?.Invoke(Score, HighScore);
    }

    private void HandlePowerUpCollected(PowerUpType type)
    {
        if (type == PowerUpType.ExtraLife && Lives < maxLives)
        {
            Lives++;
            OnLivesChanged?.Invoke(Lives);
        }
    }

    private void HandleLastBallLost()
    {
        if (State != GameState.Playing) return;

        Lives--;
        OnLivesChanged?.Invoke(Lives);

        if (Lives <= 0)
        {
            SetState(GameState.GameOver);
            AudioManager.Instance?.PlayGameOver();
        }
    }

    private void HandleLevelLoaded(int levelNumber)
    {
        ResetBallsToSingleOnPaddle();
        OnLevelChanged?.Invoke(levelNumber, levelManager.TotalLevels);
    }

    private void HandleLevelCleared()
    {
        AudioManager.Instance?.PlayVictory();
        ResetBallsToSingleOnPaddle();
    }

    private void HandleAllLevelsCleared()
    {
        AudioManager.Instance?.PlayVictory();
        SetState(GameState.Victory);
    }

    private void ResetBallsToSingleOnPaddle()
    {
        var balls = FindObjectsByType<BallController>(FindObjectsSortMode.None);
        for (int i = 0; i < balls.Length; i++)
        {
            if (i == 0) balls[i].ResetToPaddle();
            else Destroy(balls[i].gameObject);
        }
    }

    public void TogglePause()
    {
        if (State == GameState.Playing) SetState(GameState.Paused);
        else if (State == GameState.Paused) SetState(GameState.Playing);
    }

    private void SetState(GameState newState)
    {
        State = newState;
        Time.timeScale = (State == GameState.Playing) ? 1f : 0f;
        OnStateChanged?.Invoke(State);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PlayUIClick();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PlayUIClick();
        SceneManager.LoadScene("MainMenu");
    }
}