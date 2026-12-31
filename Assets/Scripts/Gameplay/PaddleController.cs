using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SpriteRenderer))]
public class PaddleController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 12f;
    [SerializeField] private float minX = -7.5f; // Borde interior de WallLeft
    [SerializeField] private float maxX = 7.5f;  // Borde interior de WallRight

    private SpriteRenderer _sr;
    private Camera _cam;
    private bool _usingMouse;
    private Vector3 _baseScale;
    private Coroutine _expandRoutine;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _cam = Camera.main;
        _baseScale = transform.localScale;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        
        float targetX = transform.position.x;

        // 1. Leer teclado (A/D o Flechas)
        float kbInput = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                kbInput -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                kbInput += 1f;
        }

        if (Mathf.Abs(kbInput) > 0.01f)
        {
            _usingMouse = false;
            targetX += kbInput * moveSpeed * Time.deltaTime;
        }
        else if (Mouse.current != null)
        {
            // Si el mouse se movió, cambia a control por mouse
            if (Mouse.current.delta.ReadValue().sqrMagnitude > 0.5f)
                _usingMouse = true;

            if (_usingMouse && _cam != null)
            {
                Vector2 mouseScreen = Mouse.current.position.ReadValue();
                Vector3 mouseWorld = _cam.ScreenToWorldPoint(new Vector3(mouseScreen.x, mouseScreen.y, 0f));
                targetX = mouseWorld.x;
            }
        }

        // 2. Limitar dentro de las paredes usando el ancho actual (funciona con Expand)
        float halfWidth = _sr.bounds.extents.x;
        targetX = Mathf.Clamp(targetX, minX + halfWidth, maxX - halfWidth);

        transform.position = new Vector3(targetX, transform.position.y, transform.position.z);
    }

    // Listo para usar en la Fase 3 con el power-up Expand
    public void ActivateExpand(float multiplier = 1.45f, float duration = 12f)
    {
        if (_expandRoutine != null) StopCoroutine(_expandRoutine);
        _expandRoutine = StartCoroutine(ExpandCoroutine(multiplier, duration));
    }

    private IEnumerator ExpandCoroutine(float multiplier, float duration)
    {
        transform.localScale = new Vector3(_baseScale.x * multiplier, _baseScale.y, _baseScale.z);
        yield return new WaitForSeconds(duration);
        transform.localScale = _baseScale;
        _expandRoutine = null;
    }
}
