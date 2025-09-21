using UnityEngine;

namespace MonsterRunner.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class EnhancedPlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float runSpeed = 5f;
        [SerializeField] private float jumpForce = 12f;
        [SerializeField] private bool canDoubleJump = false;
        
        [Header("Ground Detection")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundCheckRadius = 0.2f;
        [SerializeField] private LayerMask groundLayerMask = 1;
        
        [Header("Damage Settings")]
        [SerializeField] private float invulnerabilityDuration = 1.5f;
        [SerializeField] private float knockbackForce = 5f;
        [SerializeField] private bool enableKnockback = true;
        
        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip hurtSound;
        [SerializeField] private AudioClip jumpSound;
        
        // Components
        private Rigidbody2D rb;
        private Animator animator;
        private SpriteRenderer spriteRenderer;
        private SimplePlayerHealth playerHealth;
        
        // State
        private bool isGrounded = false;
        private bool hasDoubleJumped = false;
        private bool isInvulnerable = false;
        private float invulnerabilityTimer = 0f;
        
        // Events
        public System.Action OnPlayerHurt;
        public System.Action OnPlayerJump;
        public System.Action OnPlayerLand;
        
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            playerHealth = GetComponent<SimplePlayerHealth>();
            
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
            
            // Setup audio source
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
                if (audioSource == null)
                {
                    audioSource = gameObject.AddComponent<AudioSource>();
                }
            }
        }
        
        private void Start()
        {
            Debug.Log("Enhanced Player Controller started!");
        }
        
        private void Update()
        {
            if (playerHealth != null && playerHealth.IsDead)
                return; // Don't process input if dead
                
            HandleInput();
            CheckGrounded();
            UpdateInvulnerability();
            UpdateAnimations();
        }
        
        private void FixedUpdate()
        {
            if (playerHealth != null && playerHealth.IsDead)
                return;
                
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
                OnPlayerLand?.Invoke();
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
            
            PlaySound(jumpSound);
            OnPlayerJump?.Invoke();
            Debug.Log("Player jumped");
        }
        
        public void TakeDamageFromEnemy(int damage, Vector2 enemyPosition)
        {
            if (isInvulnerable || (playerHealth != null && playerHealth.IsDead))
                return;
            
            Debug.Log($"Player hit by enemy! Taking {damage} damage");
            
            // Apply damage to health component
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
            
            // Start invulnerability
            StartInvulnerability();
            
            // Apply knockback if enabled
            if (enableKnockback)
            {
                ApplyKnockback(enemyPosition);
            }
            
            // Play hurt sound
            PlaySound(hurtSound);
            
            // Trigger event
            OnPlayerHurt?.Invoke();
        }
        
        private void ApplyKnockback(Vector2 enemyPosition)
        {
            // Calculate knockback direction (away from enemy)
            Vector2 knockbackDirection = ((Vector2)transform.position - enemyPosition).normalized;
            
            // Apply knockback force
            rb.linearVelocity = new Vector2(knockbackDirection.x * knockbackForce, Mathf.Abs(knockbackDirection.y) * knockbackForce + 2f);
            
            Debug.Log($"Applied knockback: {knockbackDirection * knockbackForce}");
        }
        
        private void StartInvulnerability()
        {
            isInvulnerable = true;
            invulnerabilityTimer = invulnerabilityDuration;
            Debug.Log($"Player invulnerable for {invulnerabilityDuration} seconds");
        }
        
        private void UpdateInvulnerability()
        {
            if (isInvulnerable)
            {
                invulnerabilityTimer -= Time.deltaTime;
                
                // Flashing effect
                if (spriteRenderer != null)
                {
                    float alpha = Mathf.PingPong(Time.time * 8f, 1f);
                    Color color = spriteRenderer.color;
                    color.a = alpha * 0.4f + 0.6f; // Between 0.6 and 1.0
                    spriteRenderer.color = color;
                }
                
                if (invulnerabilityTimer <= 0f)
                {
                    isInvulnerable = false;
                    
                    // Restore full alpha
                    if (spriteRenderer != null)
                    {
                        Color color = spriteRenderer.color;
                        color.a = 1f;
                        spriteRenderer.color = color;
                    }
                    
                    Debug.Log("Player invulnerability ended");
                }
            }
        }
        
        private void UpdateAnimations()
        {
            if (animator == null) return;
            
            // Set animation parameters
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetBool("IsRunning", true);
            animator.SetBool("IsInvulnerable", isInvulnerable);
            animator.SetFloat("VelocityY", rb.linearVelocity.y);
        }
        
        private void PlaySound(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
        
        public void SetDoubleJumpEnabled(bool enabled)
        {
            canDoubleJump = enabled;
        }
        
        public void SetRunSpeed(float speed)
        {
            runSpeed = speed;
        }
        
        public void SetInvulnerabilityDuration(float duration)
        {
            invulnerabilityDuration = duration;
        }
        
        public void SetKnockbackEnabled(bool enabled)
        {
            enableKnockback = enabled;
        }
        
        // Properties
        public bool IsGrounded => isGrounded;
        public bool IsInvulnerable => isInvulnerable;
        public Vector2 Velocity => rb.linearVelocity;
        public float RunSpeed => runSpeed;
        
        // Handle collision with enemies and hazards
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))
            {
                var enemy = other.GetComponent<IEnemyDamage>();
                if (enemy != null)
                {
                    TakeDamageFromEnemy(enemy.GetContactDamage(), other.transform.position);
                }
                else
                {
                    // Default damage if enemy doesn't have IEnemyDamage interface
                    TakeDamageFromEnemy(1, other.transform.position);
                }
            }
            else if (other.CompareTag("Hazard"))
            {
                var hazard = other.GetComponent<IHazardDamage>();
                if (hazard != null)
                {
                    TakeDamageFromEnemy(hazard.GetHazardDamage(), other.transform.position);
                }
                else
                {
                    // Default hazard damage
                    TakeDamageFromEnemy(1, other.transform.position);
                }
            }
            else if (other.CompareTag("Collectible"))
            {
                Debug.Log("Collected item!");
                // Handle collectibles - this can be expanded later
            }
        }
        
        // Handle collision-based enemy contact (for non-trigger enemies)
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Enemy"))
            {
                // Check if player is above enemy (stomp mechanic)
                ContactPoint2D contact = collision.contacts[0];
                Vector2 contactDirection = contact.normal;
                
                // If player is above enemy (normal points up)
                if (contactDirection.y > 0.7f && rb.linearVelocity.y <= 0)
                {
                    // Stomp the enemy
                    Debug.Log("Stomped enemy!");
                    var stompable = collision.gameObject.GetComponent<IStompable>();
                    if (stompable != null)
                    {
                        stompable.OnStomp();
                        // Small bounce after stomp
                        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 0.6f);
                    }
                }
                else
                {
                    // Side/bottom collision - take damage
                    var enemy = collision.gameObject.GetComponent<IEnemyDamage>();
                    if (enemy != null)
                    {
                        TakeDamageFromEnemy(enemy.GetContactDamage(), collision.transform.position);
                    }
                    else
                    {
                        TakeDamageFromEnemy(1, collision.transform.position);
                    }
                }
            }
        }
        
        // Draw ground check gizmo
        private void OnDrawGizmosSelected()
        {
            if (groundCheck != null)
            {
                Gizmos.color = isGrounded ? Color.green : Color.red;
                Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
            }
            
            // Draw invulnerability indicator
            if (isInvulnerable)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(transform.position, 1f);
            }
        }
        
        // Testing methods
        [ContextMenu("Test Take Damage")]
        private void TestTakeDamage()
        {
            TakeDamageFromEnemy(1, transform.position + Vector3.left);
        }
        
        [ContextMenu("Test Heavy Damage")]
        private void TestHeavyDamage()
        {
            TakeDamageFromEnemy(2, transform.position + Vector3.left);
        }
    }
}

// Interface for enemies that can damage player on contact
public interface IEnemyDamage
{
    int GetContactDamage();
}

// Interface for hazards that damage player
public interface IHazardDamage
{
    int GetHazardDamage();
}

// Interface for stompable enemies
public interface IStompable
{
    void OnStomp();
}