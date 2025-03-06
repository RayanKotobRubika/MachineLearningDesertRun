using System.Collections;
using UnityEngine;

public class PlayerCube : MonoBehaviour
{
    [SerializeField] private float _movementSpeed = 5f;
    [SerializeField] private float _jumpForce = 10f;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private float _coyoteTime = 0.05f;
    private SpriteRenderer _spriteRenderer; 
    private Agent _agent;
    private float _coyoteTimeCounter; 
    private Rigidbody2D _rb;
    private bool _isGrounded;
    private bool _jumped;
    
    public float PlayerInput { get; set; }

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _agent = GetComponent<Agent>();
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Move();
    }

    private void Update()
    {
        if (WallHit())
            Die();
        

        if (_isGrounded)
            _coyoteTimeCounter = _coyoteTime; 
        else
            _coyoteTimeCounter -= Time.deltaTime;
        
        Move();
    }

    private void FixedUpdate()
    {
        bool wasGrounded = _isGrounded;
        _isGrounded = Physics2D.BoxCast(transform.position - Vector3.up * 0.5f, new Vector2(1f, 0.1f), 0f, Vector2.zero, 0.1f, _groundLayer);

        if (!wasGrounded && _isGrounded)
            _jumped = false;
    }

    private void Move()
    {
        _rb.linearVelocity = new Vector2(_movementSpeed, _rb.linearVelocity.y);

        if (PlayerInput < 0.5f && !Input.GetKeyDown(KeyCode.Space)) return;

        if (_coyoteTimeCounter > 0 && !_jumped)
            Jump();
    }

    private void Jump()
    {
        _jumped = true;
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumpForce);
        _coyoteTimeCounter = 0;
    }

    private bool WallHit()
    {
        return Physics2D.Raycast(transform.position, Vector2.right, 0.55f, _groundLayer) && _rb.linearVelocityX < 0.01f;
    }
    
    public void Die()
    {
        _rb.linearVelocity = Vector2.zero;
        _spriteRenderer.enabled = false;
        enabled = false;
    }

    public void Reset()
    {
        transform.rotation = Quaternion.identity;
        _spriteRenderer.enabled = true;
        _rb.linearVelocity = Vector3.zero;
        
        Move();
    }
}
