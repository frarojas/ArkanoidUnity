using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Rigidbody2D))]
public class BallController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform paddle;

    [Header("Física Arcade")]
    [SerializeField] private float baseSpeed = 8.5f;
    [SerializeField] private float maxSpeed = 13f;
    [SerializeField] private float speedIncrementPerHit = 0.08f;
    [SerializeField] private float maxBounceAngle = 60f;
    [SerializeField] private float minVerticalRatio = 0.22f;
    [SerializeField] private float launchOffsetY = 0.5f;

    private Rigidbody2D _rb;
    private float _currentSpeed;
    private bool _isLaunched;

    public bool IsLaunched => _isLaunched;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _currentSpeed = baseSpeed;
    }

    private void Start()
    {
        // Si no fue lanzada externamente (como en Multi-Ball), inicia pegada a la paleta
        if (!_isLaunched)
            ResetToPaddle();
    }

    private void Update()
    {
        if (Time.timeScale == 0f || _isLaunched) return;
        
        if (_isLaunched) return;

        if (paddle != null)
            transform.position = paddle.position + Vector3.up * launchOffsetY;

        bool launchPressed =
            (Keyboard.current != null && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)) ||
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject());

        if (launchPressed)
            Launch();
    }

    private void FixedUpdate()
    {
        if (!_isLaunched) return;

        // Mantener velocidad constante y evitar rebotes infinitos horizontales
        Vector2 dir = _rb.linearVelocity.normalized;
        if (dir.sqrMagnitude < 0.001f)
            dir = Vector2.up;

        if (Mathf.Abs(dir.y) < minVerticalRatio)
        {
            float signY = dir.y >= 0f ? 1f : -1f;
            float signX = dir.x >= 0f ? 1f : -1f;
            dir = new Vector2(signX * Mathf.Sqrt(1f - minVerticalRatio * minVerticalRatio), signY * minVerticalRatio).normalized;
        }

        _rb.linearVelocity = dir * _currentSpeed;
    }

    public void Launch(Vector2? customDirection = null)
    {
        _isLaunched = true;
        Vector2 dir;
        if (customDirection.HasValue)
        {
            dir = customDirection.Value.normalized;
        }
        else
        {
            float randomAngle = Random.Range(-15f, 15f) * Mathf.Deg2Rad;
            dir = new Vector2(Mathf.Sin(randomAngle), Mathf.Cos(randomAngle)).normalized;
        }

        _rb.linearVelocity = dir * _currentSpeed;
    }

    public void ResetToPaddle()
    {
        _isLaunched = false;
        _currentSpeed = baseSpeed;
        _rb.linearVelocity = Vector2.zero;
        if (paddle != null)
            transform.position = paddle.position + Vector3.up * launchOffsetY;
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        _currentSpeed = Mathf.Clamp(baseSpeed * multiplier, 4f, maxSpeed);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!_isLaunched) return;

        if (collision.collider.CompareTag("Paddle"))
        {
            AudioManager.Instance?.PlayPaddleBounce();
            float halfWidth = collision.collider.bounds.size.x * 0.5f;
            float hitOffset = (transform.position.x - collision.transform.position.x) / halfWidth;
            hitOffset = Mathf.Clamp(hitOffset, -1f, 1f);

            float angleRad = hitOffset * maxBounceAngle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Sin(angleRad), Mathf.Cos(angleRad)).normalized;
            _rb.linearVelocity = dir * _currentSpeed;
        }
        else
        {
            if (collision.gameObject.layer == LayerMask.NameToLayer("Wall"))
                AudioManager.Instance?.PlayWallBounce();
            // Acelera muy ligeramente al golpear bloques/paredes
            _currentSpeed = Mathf.Min(_currentSpeed + speedIncrementPerHit, maxSpeed);
        }
    }
}