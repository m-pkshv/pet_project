using UnityEngine;

namespace MonsterRunner.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class SimplePlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float runSpeed = 5f;
        [SerializeField] private float jumpForce = 12f;
        [SerializeField] private bool canDoubleJump = false;
        
        [Header("Ground Detection")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundCheckRadius = 0.2f;
        [SerializeField] private LayerMask groundLayerMask = 1;
        
        // Components
        private Rigidbody2D rb;
        private Animator animator;
        
        // State
        private bool isGrounded = false;
        private bool hasDoubleJumped = false;
        
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            
            rb.freezeRotation = true;
            rb.gravityScale = 3f;
            
            // Create ground check if not assigned
            if (groundCheck == null)
            {
                GameObject groundCheckObj = new GameObject("GroundCheck");
                groundCheckObj.transform.SetParent(transform);
                groundCheckObj.transform.localPosition = new Vector3(0, -0.5f, 0);
                groundCheck = groundCheckObj.transform;
            }
        }
        
        private void Start()
        {
            Debug.Log("Player started successfully!");
        }
        
        private void Update()
        {
            HandleInput();
            CheckGrounded();
            UpdateAnimations();
        }
        
        private void FixedUpdate()
        {
            // Maintain constant running speed
            rb.linearVelocity = new Vector2(runSpeed, rb.linearVelocity.y);
        }
        
        private void HandleInput()
        {
            bool jumpInput = false;
            
            // Touch input
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    // Left side of screen = jump
                    if (touch.position.x < Screen.width * 0.5f)
                    {
                        jumpInput = true;
                    }
                }
            }
            
            // Keyboard input for testing
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                jumpInput = true;
            }
            
            if (jumpInput)
            {
                TryJump();
            }
        }
        
        private void CheckGrounded()
        {
            bool wasGrounded = isGrounded;
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayerMask);
            
            // Reset double jump when landing
            if (isGrounded && !wasGrounded)
            {
                hasDoubleJumped = false;
                Debug.Log("Player landed");
            }
        }
        
        private void TryJump()
        {
            if (isGrounded)
            {
                // Regular jump
                PerformJump();
            }
            else if (canDoubleJump && !hasDoubleJumped)
            {
                // Double jump
                hasDoubleJumped = true;
                PerformJump();
            }
        }
        
        private void PerformJump()
        {
            // Reset Y velocity for consistent jump height
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            
            Debug.Log("Player jumped");
        }
        
        private void UpdateAnimations()
        {
            if (animator == null) return;
            
            // Set animation parameters
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetBool("IsRunning", true);
            animator.SetFloat("VelocityY", rb.linearVelocity.y);
        }
        
        public void SetDoubleJumpEnabled(bool enabled)
        {
            canDoubleJump = enabled;
        }
        
        public void SetRunSpeed(float speed)
        {
            runSpeed = speed;
        }
        
        // Properties
        public bool IsGrounded => isGrounded;
        public Vector2 Velocity => rb.linearVelocity;
        public float RunSpeed => runSpeed;
        
        // Draw ground check gizmo
        private void OnDrawGizmosSelected()
        {
            if (groundCheck != null)
            {
                Gizmos.color = isGrounded ? Color.green : Color.red;
                Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
            }
        }
        
        // Simple collision detection
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))
            {
                Debug.Log("Hit enemy!");
                // Handle enemy collision
            }
            else if (other.CompareTag("Collectible"))
            {
                Debug.Log("Collected item!");
                // Handle collectible
            }
        }
    }
}