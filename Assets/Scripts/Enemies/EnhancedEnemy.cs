using UnityEngine;

namespace MonsterRunner.Enemies
{
    public class EnhancedEnemy : MonoBehaviour, ISimpleDamageable, IEnemyDamage, IStompable
    {
        [Header("Health Settings")]
        [SerializeField] private int maxHealth = 1;
        [SerializeField] private int currentHealth;
        
        [Header("Damage Settings")]
        [SerializeField] private int contactDamage = 1;
        [SerializeField] private bool canBeStomped = true;
        [SerializeField] private bool diesOnStomp = true;
        
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 0f; // 0 = stationary
        [SerializeField] private bool moveLeft = true;
        [SerializeField] private bool patrolling = false;
        [SerializeField] private float patrolDistance = 3f;
        
        [Header("Visual Settings")]
        [SerializeField] private Color normalColor = Color.red;
        [SerializeField] private Color hurtColor = Color.white;
        [SerializeField] private float hurtFlashDuration = 0.1f;
        
        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip hurtSound;
        [SerializeField] private AudioClip deathSound;
        [SerializeField] private AudioClip stompSound;
        
        [Header("Effects")]
        [SerializeField] private GameObject deathEffectPrefab;
        [SerializeField] private GameObject stompEffectPrefab;
        
        // Components
        private SpriteRenderer spriteRenderer;
        private Rigidbody2D rb;
        private Collider2D col;
        
        // Movement state
        private Vector3 startPosition;
        private bool movingRight = false;
        
        // Visual state
        private bool isFlashing = false;
        
        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<Collider2D>();
            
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
            currentHealth = maxHealth;
            startPosition = transform.position;
            
            // Set initial color
            if (spriteRenderer != null)
            {
                spriteRenderer.color = normalColor;
            }
            
            // Setup movement direction
            movingRight = !moveLeft;
            
            Debug.Log($"Enemy {name} initialized: Health={currentHealth}, ContactDamage={contactDamage}");
        }
        
        private void Update()
        {
            HandleMovement();
        }
        
        private void HandleMovement()
        {
            if (moveSpeed <= 0f) return;
            
            if (patrolling)
            {
                HandlePatrolMovement();
            }
            else
            {
                HandleDirectionalMovement();
            }
        }
        
        private void HandleDirectionalMovement()
        {
            float direction = movingRight ? 1f : -1f;
            Vector2 movement = new Vector2(direction * moveSpeed * Time.deltaTime, 0f);
            
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
            }
            else
            {
                transform.Translate(movement);
            }
        }
        
        private void HandlePatrolMovement()
        {
            float distanceFromStart = Vector3.Distance(transform.position, startPosition);
            
            // Check if we should turn around
            if (distanceFromStart >= patrolDistance)
            {
                Vector3 directionFromStart = (transform.position - startPosition).normalized;
                float dotProduct = Vector3.Dot(directionFromStart, movingRight ? Vector3.right : Vector3.left);
                
                if (dotProduct > 0.5f) // Moving away from start
                {
                    movingRight = !movingRight;
                }
            }
            
            HandleDirectionalMovement();
        }
        
        public void TakeDamage(int damage)
        {
            if (currentHealth <= 0) return;
            
            currentHealth -= damage;
            Debug.Log($"Enemy {name} took {damage} damage. Health: {currentHealth}/{maxHealth}");
            
            // Visual feedback
            StartFlash();
            
            // Audio feedback
            PlaySound(hurtSound);
            
            // Check if dead
            if (currentHealth <= 0)
            {
                Die();
            }
        }
        
        public int GetContactDamage()
        {
            return contactDamage;
        }
        
        public void OnStomp()
        {
            if (!canBeStomped) return;
            
            Debug.Log($"Enemy {name} was stomped!");
            
            // Spawn stomp effect
            if (stompEffectPrefab != null)
            {
                Instantiate(stompEffectPrefab, transform.position, Quaternion.identity);
            }
            
            // Play stomp sound
            PlaySound(stompSound);
            
            // Die if configured to
            if (diesOnStomp)
            {
                currentHealth = 0;
                Die();
            }
            else
            {
                // Just take damage
                TakeDamage(1);
            }
        }
        
        private void Die()
        {
            Debug.Log($"Enemy {name} died!");
            
            // Spawn death effect
            if (deathEffectPrefab != null)
            {
                Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
            }
            
            // Play death sound
            PlaySound(deathSound);
            
            // Disable collider to prevent further interactions
            if (col != null)
            {
                col.enabled = false;
            }
            
            // You might want to add score, drop items, etc. here
            
            // Destroy the enemy
            Destroy(gameObject, 0.1f); // Small delay to let sound play
        }
        
        private void StartFlash()
        {
            if (isFlashing || spriteRenderer == null) return;
            
            StartCoroutine(FlashCoroutine());
        }
        
        private System.Collections.IEnumerator FlashCoroutine()
        {
            isFlashing = true;
            
            // Flash to hurt color
            spriteRenderer.color = hurtColor;
            
            yield return new WaitForSeconds(hurtFlashDuration);
            
            // Return to normal color
            spriteRenderer.color = normalColor;
            
            isFlashing = false;
        }
        
        private void PlaySound(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
        
        // Public setters for runtime modification
        public void SetContactDamage(int damage)
        {
            contactDamage = Mathf.Max(0, damage);
            Debug.Log($"Enemy {name} contact damage set to {contactDamage}");
        }
        
        public void SetHealth(int health)
        {
            maxHealth = Mathf.Max(1, health);
            currentHealth = maxHealth;
            Debug.Log($"Enemy {name} health set to {currentHealth}/{maxHealth}");
        }
        
        public void SetMoveSpeed(float speed)
        {
            moveSpeed = Mathf.Max(0f, speed);
        }
        
        public void SetCanBeStomped(bool canStomp)
        {
            canBeStomped = canStomp;
        }
        
        // Properties
        public int CurrentHealth => currentHealth;
        public int MaxHealth => maxHealth;
        public int ContactDamage => contactDamage;
        public bool CanBeStomped => canBeStomped;
        public bool IsAlive => currentHealth > 0;
        
        // Gizmos for debugging
        private void OnDrawGizmosSelected()
        {
            // Draw patrol area if patrolling
            if (patrolling)
            {
                Vector3 center = Application.isPlaying ? startPosition : transform.position;
                
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(center, patrolDistance);
                
                // Draw patrol line
                Gizmos.color = Color.green;
                Gizmos.DrawLine(center + Vector3.left * patrolDistance, center + Vector3.right * patrolDistance);
            }
            
            // Draw damage info
            if (Application.isPlaying)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireCube(transform.position + Vector3.up * 2f, Vector3.one * 0.5f);
            }
        }
        
        // Context menu methods for testing
        [ContextMenu("Take 1 Damage")]
        private void TestTakeDamage()
        {
            TakeDamage(1);
        }
        
        [ContextMenu("Stomp Enemy")]
        private void TestStomp()
        {
            OnStomp();
        }
        
        [ContextMenu("Kill Enemy")]
        private void TestKill()
        {
            TakeDamage(currentHealth);
        }
        
        [ContextMenu("Set Damage to 2")]
        private void TestSetDamage2()
        {
            SetContactDamage(2);
        }
        
        [ContextMenu("Set Damage to 3")]
        private void TestSetDamage3()
        {
            SetContactDamage(3);
        }
    }
}