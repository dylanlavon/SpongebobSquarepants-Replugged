using Unity.VisualScripting;
using UnityEngine;

public class Jellyfish : MonoBehaviour
{
    public enum PatrolAxis { Horizontal, Vertical};

    [Header("Movement")]
    [SerializeField] private PatrolAxis patrolAxis = PatrolAxis.Horizontal;
    [SerializeField] private float moveSpeed = 2.5f;

    [Header("Jellyfish Sprites")]
    [SerializeField] private Sprite pinkSprite; // 3 HP
    [SerializeField] private Sprite greenSprite; // 2 HP
    [SerializeField] private Sprite orangeSprite; // 1 HP

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 moveDirection;
    private int hitPoints = 3;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (patrolAxis == PatrolAxis.Horizontal)
        {
            moveDirection = Vector2.right;
            rb.constraints = RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
        }
        else
        {
            moveDirection = Vector2.up;
            rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        }

        UpdateSprite();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveDirection * moveSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Hit by the ball
        if (collision.gameObject.TryGetComponent<Ball>(out _))
        {
            TakeHit();
            return;
        }

        // Any other collision
        if(collision.contactCount > 0)
        {
            Vector2 hitNormal = collision.GetContact(0).normal;
            if (Vector2.Dot(hitNormal, moveDirection) < -0.5f)
            {
                moveDirection *= -1;
            }
        }
    }

    public void TakeHit()
    {
        hitPoints--;

        if (hitPoints <= 0)
        {
            Destroy(gameObject);
            return;
        }

        UpdateSprite();
    }

    private void UpdateSprite()
    {
        if (spriteRenderer == null) return;

        switch (hitPoints)
        {
            case 3: 
                if (pinkSprite != null) spriteRenderer.sprite = pinkSprite;
                break;
            case 2:
                if (greenSprite != null) spriteRenderer.sprite = greenSprite;
                break;
            case 1:
                if (orangeSprite != null) spriteRenderer.sprite = orangeSprite;
                break;
            default:
                Debug.Log($"Unexpected value for hitPoints has reached UpdateSprite(): {hitPoints}");
                break;
        }
    }
}
