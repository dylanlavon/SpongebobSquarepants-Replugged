using UnityEngine;

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Ball>(out Ball ball))
        {
            GameManager.Instance.LoseLife();

            if (GameManager.Instance.IsGameOver)
            {
                ball.gameObject.SetActive(false);
            }
            else
            {
                ball.ResetBall();
            }
        }
    }
}
