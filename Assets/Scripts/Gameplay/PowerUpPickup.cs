using System;
using UnityEngine;

public enum PowerUpType
{
    Expand,
    MultiBall,
    Slow,
    ExtraLife
}

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(Rigidbody2D))]
public class PowerUpPickup : MonoBehaviour
{
    [SerializeField] private float fallSpeed = 3.2f;
    [SerializeField] private GameObject ballPrefab;

    public static event Action<PowerUpType> OnPowerUpCollected;

    private PowerUpType _type;
    private SpriteRenderer _sr;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        PickRandomType();
    }

    private void PickRandomType()
    {
        // Pesos: Expand (35%), MultiBall (30%), Slow (25%), ExtraLife (10%)
        float roll = UnityEngine.Random.value;
        if (roll < 0.35f)      { _type = PowerUpType.Expand;    _sr.color = new Color(0.2f, 0.7f, 1f); }
        else if (roll < 0.65f) { _type = PowerUpType.MultiBall; _sr.color = new Color(0.25f, 0.95f, 0.45f); }
        else if (roll < 0.90f) { _type = PowerUpType.Slow;      _sr.color = new Color(0.75f, 0.45f, 1f); }
        else                   { _type = PowerUpType.ExtraLife; _sr.color = new Color(1f, 0.35f, 0.65f); }
    }

    private void Update()
    {
        transform.Translate(Vector2.down * (fallSpeed * Time.deltaTime));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Paddle"))
        {
            ApplyEffect(other.GetComponent<PaddleController>());
            OnPowerUpCollected?.Invoke(_type);
            Destroy(gameObject);
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("KillZone"))
        {
            Destroy(gameObject);
        }
    }

    private void ApplyEffect(PaddleController paddle)
    {
        switch (_type)
        {
            case PowerUpType.Expand:
                if (paddle != null) paddle.ActivateExpand(1.45f, 12f);
                break;

            case PowerUpType.MultiBall:
                SpawnExtraBalls();
                break;

            case PowerUpType.Slow:
                foreach (var b in FindObjectsByType<BallController>(FindObjectsSortMode.None))
                    b.SetSpeedMultiplier(0.75f);
                break;

            case PowerUpType.ExtraLife:
                // Lo escuchará GameManager en Fase 4 vía OnPowerUpCollected
                break;
        }
    }

    private void SpawnExtraBalls()
    {
        if (ballPrefab == null) return;

        var existingBalls = FindObjectsByType<BallController>(FindObjectsSortMode.None);
        if (existingBalls.Length == 0) return;

        BallController source = existingBalls[0];
        Vector3 pos = source.transform.position;

        float[] angles = { -28f, 28f };
        foreach (float deg in angles)
        {
            GameObject go = Instantiate(ballPrefab, pos, Quaternion.identity);
            if (go.TryGetComponent<BallController>(out var newBall))
            {
                float rad = deg * Mathf.Deg2Rad;
                newBall.Launch(new Vector2(Mathf.Sin(rad), Mathf.Cos(rad)));
            }
        }
    }
}