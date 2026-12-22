using UnityEngine;
using UnityEngine.InputSystem;

public class Ball : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerTransform;

    [Header("Ball Settings")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float maxBounceAngle = 60f;
    [SerializeField] private float minVerticalVelocity = 1.5f;
    [SerializeField] private Vector2 launchOffset = new Vector2(0f, 0.2f);

    private Rigidbody2D rb;
    private bool isLaunched;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (!isLaunched)
        {
            // Keep the ball docked above the player's head
            if (playerTransform != null)
            {
                transform.position = (Vector2)playerTransform.position + launchOffset;
            }

            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Launch();
            }
        }
    }

    private void FixedUpdate()
    {
        if (!isLaunched) return;

        // Lock speed so collisions don't effect the speed over time
        Vector2 velocity = rb.linearVelocity;

        // Prevent infinite horizontal bouncing between walls
        if (Mathf.Abs(velocity.y) < minVerticalVelocity)
        {
            float signY = velocity.y >= 0 ? 1 : -1;
            velocity.y = signY * minVerticalVelocity;
        }

        rb.linearVelocity = velocity.normalized * speed;
    }

    public void Launch()
    {
        isLaunched = true;

        // Slight random X offset so it doesn't just bounce straight up and down.
        Vector2 launchDir = new Vector2(Random.Range(-0.35f, 0.35f), 1f).normalized;
        rb.linearVelocity = launchDir * speed;
    }

    public void ResetBall()
    {
        isLaunched = false;
        rb.linearVelocity = Vector2.zero;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isLaunched) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            BounceOffPaddle(collision);
        }
    }

    private void BounceOffPaddle(Collision2D collision)
    {
        float paddleCenterX = collision.transform.position.x;
        float paddleHalfWidth = collision.collider.bounds.extents.x;

        // Normalized hit position: -1 (far left), 1 (far right)
        float hitOffset = (transform.position.x - paddleCenterX) / paddleHalfWidth;
        hitOffset = Mathf.Clamp(hitOffset, -1f, 1f);

        // Convert hit offset to radians (0 = straight up)
        float bounceAngleRad = hitOffset * maxBounceAngle * Mathf.Deg2Rad;

        Vector2 newDirection = new Vector2(Mathf.Sin(bounceAngleRad), Mathf.Cos(bounceAngleRad));
        rb.linearVelocity = newDirection.normalized * speed;
    }
}
