using System;
using UnityEngine;

public enum BrickType
{
    Blue,
    Green,
    Yellow,
    Red,
    Reinforced,     // 2 HP (plateado)
    Heavy,          // 3 HP (dorado)
    Explosive,      // 1 HP (explota bloques vecinos)
    Indestructible  // Acero (no se destruye ni cuenta para pasar de nivel)
}

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class Brick : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private float powerUpDropChance = 0.25f;
    [SerializeField] private GameObject powerUpPrefab;
    [SerializeField] private float explosionRadius = 1.6f;

    public static event Action<Brick> OnBrickDestroyed;
    public static event Action<Brick> OnBrickHit;

    private SpriteRenderer _sr;
    private BrickType _type;
    private int _hp;
    private int _maxHp;
    private int _scoreValue;
    private bool _isDestroyed;

    public BrickType Type => _type;
    public bool IsDestructible => _type != BrickType.Indestructible;
    public int ScoreValue => _scoreValue;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
    }

    public void Configure(BrickType type, GameObject dropPrefab = null)
    {
        _type = type;
        if (dropPrefab != null) powerUpPrefab = dropPrefab;

        switch (type)
        {
            case BrickType.Blue:
                _maxHp = 1; _scoreValue = 50;
                _sr.color = new Color(0.25f, 0.65f, 1f);
                break;
            case BrickType.Green:
                _maxHp = 1; _scoreValue = 60;
                _sr.color = new Color(0.25f, 0.88f, 0.45f);
                break;
            case BrickType.Yellow:
                _maxHp = 1; _scoreValue = 80;
                _sr.color = new Color(1f, 0.85f, 0.2f);
                break;
            case BrickType.Red:
                _maxHp = 1; _scoreValue = 100;
                _sr.color = new Color(0.95f, 0.28f, 0.32f);
                break;
            case BrickType.Reinforced:
                _maxHp = 2; _scoreValue = 150;
                _sr.color = new Color(0.82f, 0.86f, 0.92f);
                break;
            case BrickType.Heavy:
                _maxHp = 3; _scoreValue = 250;
                _sr.color = new Color(1f, 0.72f, 0.12f);
                break;
            case BrickType.Explosive:
                _maxHp = 1; _scoreValue = 200;
                _sr.color = new Color(1f, 0.38f, 0.08f);
                break;
            case BrickType.Indestructible:
                _maxHp = 999; _scoreValue = 0;
                _sr.color = new Color(0.38f, 0.42f, 0.48f);
                break;
        }

        _hp = _maxHp;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ball"))
            TakeHit();
    }

    public void TakeHit()
    {
        if (_isDestroyed) return;

        if (!IsDestructible)
        {
            OnBrickHit?.Invoke(this);
            return;
        }

        _hp--;
        if (_hp <= 0)
        {
            DestroyBrick();
        }
        else
        {
            // Oscurece el bloque para indicar daño visual
            float ratio = (float)_hp / _maxHp;
            _sr.color = Color.Lerp(new Color(0.35f, 0.35f, 0.4f), _sr.color, 0.45f + 0.55f * ratio);
            OnBrickHit?.Invoke(this);
        }
    }

    private void DestroyBrick()
    {
        _isDestroyed = true;
        OnBrickDestroyed?.Invoke(this);

        // Si es explosivo, daña bloques vecinos en un radio 3x3
        if (_type == BrickType.Explosive)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius, LayerMask.GetMask("Brick"));
            foreach (var hit in hits)
            {
                if (hit.gameObject != gameObject && hit.TryGetComponent<Brick>(out var neighbor))
                    neighbor.TakeHit();
            }
        }

        // Probabilidad de soltar un Power-Up
        if (powerUpPrefab != null && UnityEngine.Random.value <= powerUpDropChance)
            Instantiate(powerUpPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}