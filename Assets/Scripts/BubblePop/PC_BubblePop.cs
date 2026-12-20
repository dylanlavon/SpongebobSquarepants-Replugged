using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PC_BubblePop : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 10f;

    [Header("Playfield Bounds")]
    [SerializeField] private float leftBoundary = -8f;
    [SerializeField] private float rightBoundary = 4f;

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private InputAction moveAction;
    private float moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        moveAction = InputSystem.actions.FindAction("Move");
    }

    private void Update()
    {
        if (moveAction != null)
        {
            moveInput = moveAction.ReadValue<Vector2>().x;
        }
    }

    private void FixedUpdate()
    {
        float halfWidth = boxCollider.bounds.extents.x;
        float minX = leftBoundary + halfWidth;
        float maxX = rightBoundary - halfWidth;

        float nextX = rb.position.x + (moveInput * moveSpeed * Time.fixedDeltaTime);
        float clampedX = Mathf.Clamp(nextX, minX, maxX);

        rb.MovePosition(new Vector2(clampedX, rb.position.y));
    }
}
