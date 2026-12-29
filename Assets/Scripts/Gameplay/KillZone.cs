using System;
using UnityEngine;

public class KillZone : MonoBehaviour
{
    public static event Action OnLastBallLost;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball")) return;

        var balls = FindObjectsByType<BallController>(FindObjectsSortMode.None);
        if (balls.Length > 1)
        {
            // Todavía quedan pelotas activas (Multi-Ball): solo destruye esta
            Destroy(other.gameObject);
        }
        else
        {
            // Era la última pelota: la devuelve a la paleta y avisa
            if (other.TryGetComponent<BallController>(out var ball))
                ball.ResetToPaddle();

            OnLastBallLost?.Invoke();
        }
    }
}