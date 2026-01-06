using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerShip : MonoBehaviour
{
    [Header("Physics Configuration")]
    [SerializeField] private float maxSpeed = 5f;
    [SerializeField] private float acceleration = 10f;
    [SerializeField] private float deceleration = 3f;

    private Vector2 _moveInput;
    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        // Zero gravity is required for top-down arcade physics
        _rb.gravityScale = 0f;
        _rb.constraints = RigidbodyConstraints2D.FreezeRotation; 
    }

    // Input System callback
    public void OnMove(InputValue value)
    {
        _moveInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        ApplyInertialMovement();
    }

    private void ApplyInertialMovement()
    {
        // Calculate target velocity based on input state
        Vector2 targetVelocity = _moveInput * maxSpeed;

        // Dynamic acceleration rate: quicker start, slower stop (drift effect)
        float currentRate = _moveInput.magnitude > 0 ? acceleration : deceleration;

        // LinearVelocity ensures compatibility with Unity 6 physics engine
        _rb.linearVelocity = Vector2.MoveTowards(_rb.linearVelocity, targetVelocity, currentRate * Time.fixedDeltaTime);
    }
}