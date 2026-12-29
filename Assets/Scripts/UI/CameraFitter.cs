using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFitter : MonoBehaviour
{
    [SerializeField] private float targetWidth = 16f;
    [SerializeField] private float targetHeight = 10f;

    private Camera _cam;
    private int _lastW, _lastH;

    private void Awake() => _cam = GetComponent<Camera>();

    private void Update()
    {
        if (Screen.width == _lastW && Screen.height == _lastH) return;
        _lastW = Screen.width;
        _lastH = Screen.height;

        float screenAspect = (float)Screen.width / Screen.height;
        float targetAspect = targetWidth / targetHeight;

        _cam.orthographicSize = screenAspect >= targetAspect
            ? targetHeight * 0.5f
            : (targetWidth / screenAspect) * 0.5f;
    }
}