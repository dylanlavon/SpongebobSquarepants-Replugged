using UnityEngine;

public class Bubble : MonoBehaviour
{
    [SerializeField] int hitPoints = 1;
    [SerializeField] int scoreValue = 5;
    [SerializeField] bool isIndestructable = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<Ball>(out _))
        {
            OnHit();
        }
    }

    private void OnHit()
    {
        if (isIndestructable) return;

        hitPoints--;

        if (hitPoints <= 0)
        {
            Pop();
        }
    }

    private void Pop()
    {
        // TODO: Add score, spawn pop particles, roll for bonus / powerups
        Debug.Log($"Popped {gameObject.name} for {scoreValue} points.");
        Destroy(gameObject);
    }
}


