using System;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private Brick brickPrefab;
    [SerializeField] private GameObject powerUpPrefab;

    [Header("Cuadrícula")]
    [SerializeField] private float spacingX = 1.32f;
    [SerializeField] private float spacingY = 0.68f;
    [SerializeField] private float topRowY = 3.3f;

    public event Action<int> OnLevelLoaded;
    public event Action OnLevelCleared;
    public event Action OnAllLevelsCleared;

    private int _currentLevelIndex;
    private int _remainingDestructibleBricks;
    private Transform _bricksContainer;

    public int CurrentLevelNumber => _currentLevelIndex + 1;
    public int TotalLevels => Levels.Length;

    // Leyenda: '.' vacío | B azul | G verde | Y amarillo | R rojo | S plata(2HP) | H oro(3HP) | E explosivo | X acero
    private static readonly string[][] Levels =
    {
        // Nivel 1: Muralla Clásica
        new[]
        {
            "RRRRRRRRRRR",
            "YYYYYYYYYYY",
            "GGGGGGGGGGG",
            "BBBBBBBBBBB",
            "..S..E..S.."
        },
        // Nivel 2: Fortalezas Gemelas
        new[]
        {
            ".SSS...SSS.",
            ".SRS...SRS.",
            ".SES.H.SES.",
            ".SSS...SSS.",
            "GGGG.Y.GGGG",
            "BBBB...BBBB"
        },
        // Nivel 3: Núcleo Diamante
        new[]
        {
            ".....H.....",
            "....SRS....",
            "...SGEGS...",
            "..X.YYY.X..",
            "...BBBBB...",
            "....GGG...."
        },
        // Nivel 4: La Bóveda
        new[]
        {
            "H.RRRRRRR.H",
            "S.Y.E.E.Y.S",
            "S.GGGGGGG.S",
            "XXX..B..XXX",
            "..BBBBBBB.."
        },
        // Nivel 5: Matriz Final
        new[]
        {
            "HSHSHSHSHSH",
            "R.E.R.R.E.R",
            "YGYGYGYGYGY",
            "S.X.B.B.X.S",
            "G.E.S.S.E.G",
            "BBBBBBBBBBB"
        }
    };

    private void OnEnable() => Brick.OnBrickDestroyed += HandleBrickDestroyed;
    private void OnDisable() => Brick.OnBrickDestroyed -= HandleBrickDestroyed;

    private void Start()
    {
        LoadLevel(0);
    }

    public void LoadLevel(int index)
    {
        _currentLevelIndex = index;

        if (_bricksContainer != null)
            Destroy(_bricksContainer.gameObject);

        _bricksContainer = new GameObject($"Level_{CurrentLevelNumber}_Bricks").transform;
        _remainingDestructibleBricks = 0;

        string[] layout = Levels[_currentLevelIndex];
        int cols = layout[0].Length;
        float startX = -((cols - 1) * spacingX) * 0.5f;

        for (int row = 0; row < layout.Length; row++)
        {
            string line = layout[row];
            for (int col = 0; col < line.Length; col++)
            {
                if (!TryMapSymbol(line[col], out BrickType type)) continue;

                Vector3 pos = new Vector3(startX + col * spacingX, topRowY - row * spacingY, 0f);
                Brick brick = Instantiate(brickPrefab, pos, Quaternion.identity, _bricksContainer);
                brick.Configure(type, powerUpPrefab);

                if (brick.IsDestructible)
                    _remainingDestructibleBricks++;
            }
        }

        OnLevelLoaded?.Invoke(CurrentLevelNumber);
    }

    private void HandleBrickDestroyed(Brick brick)
    {
        if (!brick.IsDestructible) return;

        _remainingDestructibleBricks--;
        if (_remainingDestructibleBricks <= 0)
        {
            if (_currentLevelIndex + 1 < Levels.Length)
            {
                OnLevelCleared?.Invoke();
                // Temporalmente avanza automático si todavía no hay GameManager
                Invoke(nameof(LoadNextLevel), 1.0f);
            }
            else
            {
                OnAllLevelsCleared?.Invoke();
            }
        }
    }

    public void LoadNextLevel()
    {
        if (_currentLevelIndex + 1 < Levels.Length)
            LoadLevel(_currentLevelIndex + 1);
    }

    private static bool TryMapSymbol(char c, out BrickType type)
    {
        switch (c)
        {
            case 'B': type = BrickType.Blue; return true;
            case 'G': type = BrickType.Green; return true;
            case 'Y': type = BrickType.Yellow; return true;
            case 'R': type = BrickType.Red; return true;
            case 'S': type = BrickType.Reinforced; return true;
            case 'H': type = BrickType.Heavy; return true;
            case 'E': type = BrickType.Explosive; return true;
            case 'X': type = BrickType.Indestructible; return true;
            default:  type = BrickType.Blue; return false;
        }
    }
}