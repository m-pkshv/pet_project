using UnityEngine;

namespace MonsterRunner.Hazards
{
    public class Hazard : MonoBehaviour, IHazardDamage
    {
        [Header("Hazard Settings")]
        [SerializeField] private int hazardDamage = 1;
        [SerializeField] private HazardType hazardType = HazardType.Spikes;
        [SerializeField] private bool destroyOnContact = false;
        [SerializeField] private float contactCooldown = 0f; // Время между повторными контактами
        
        [Header("Visual Effects")]
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color activeColor = Color.red;
        [SerializeField] private bool flashOnContact = true;
        [SerializeField] private float flashDuration = 0.2f;
        
        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip contactSound;
        [SerializeField] private AudioClip destroySound;
        
        [Header("Animation (Optional)")]
        [SerializeField] private bool animateHazard = false;
        [SerializeField] private float animationSpeed = 1f;
        [SerializeField] private Vector3 animationOffset = Vector3.up * 0.5f;
        
        // Components
        private SpriteRenderer spriteRenderer;
        private Collider2D col;
        
        // State
        private bool isFlashing = false;
        private float lastContactTime = 0f;
        private Vector3 originalPosition;
        
        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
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
            
            // Ensure collider is trigger for hazards
            if (col != null)
            {
                col.isTrigger = true;
            }
        }
        
        private void Start()
        {
            originalPosition = transform.position;
            
            // Set initial color
            if (spriteRenderer != null)
            {
                spriteRenderer.color = normalColor;
            }
            
            Debug.Log($"Hazard {name} initialized: Type={hazardType}, Damage={hazardDamage}");
        }
        
        private void Update()
        {
            if (animateHazard)
            {
                HandleAnimation();
            }
        }
        
        private void HandleAnimation()
        {
            float offset = Mathf.Sin(Time.time * animationSpeed) * 0.5f + 0.5f; // 0 to 1
            transform.position = originalPosition + animationOffset * offset;
        }
        
        public int GetHazardDamage()
        {
            return hazardDamage;
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                // Check cooldown
                if (Time.time - lastContactTime < contactCooldown)
                    return;
                
                Debug.Log($"Player contacted hazard: {name} (Damage: {hazardDamage})");
                
                // Update last contact time
                lastContactTime = Time.time;
                
                // Visual feedback
                if (flashOnContact)
                {
                    StartFlash();
                }
                
                // Audio feedback
                PlaySound(contactSound);
                
                // The actual damage is handled by the player controller
                // which will call GetHazardDamage() through the IHazardDamage interface
                
                // Destroy if configured
                if (destroyOnContact)
                {
                    DestroyHazard();
                }
            }
        }
        
        private void StartFlash()
        {
            if (isFlashing || spriteRenderer == null) return;
            
            StartCoroutine(FlashCoroutine());
        }
        
        private System.Collections.IEnumerator FlashCoroutine()
        {
            isFlashing = true;
            
            // Flash to active color
            spriteRenderer.color = activeColor;
            
            yield return new WaitForSeconds(flashDuration);
            
            // Return to normal color
            if (spriteRenderer != null) // Check in case object was destroyed
            {
                spriteRenderer.color = normalColor;
            }
            
            isFlashing = false;
        }
        
        private void DestroyHazard()
        {
            Debug.Log($"Hazard {name} destroyed on contact");
            
            // Play destroy sound
            PlaySound(destroySound);
            
            // Disable collider
            if (col != null)
            {
                col.enabled = false;
            }
            
            // You might want to spawn destruction effects here
            
            // Destroy the hazard
            Destroy(gameObject, 0.1f); // Small delay for sound
        }
        
        private void PlaySound(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
        
        // Public setters for runtime modification
        public void SetHazardDamage(int damage)
        {
            hazardDamage = Mathf.Max(0, damage);
            Debug.Log($"Hazard {name} damage set to {hazardDamage}");
        }
        
        public void SetHazardType(HazardType type)
        {
            hazardType = type;
        }
        
        public void SetContactCooldown(float cooldown)
        {
            contactCooldown = Mathf.Max(0f, cooldown);
        }
        
        public void SetDestroyOnContact(bool destroy)
        {
            destroyOnContact = destroy;
        }
        
        // Properties
        public HazardType Type => hazardType;
        public int Damage => hazardDamage;
        public bool DestroyOnContact => destroyOnContact;
        
        // Gizmos for debugging
        private void OnDrawGizmosSelected()
        {
            // Draw hazard info
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(transform.position, Vector3.one * 0.8f);
            
            // Draw animation path if animated
            if (animateHazard)
            {
                Vector3 startPos = Application.isPlaying ? originalPosition : transform.position;
                Vector3 endPos = startPos + animationOffset;
                
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(startPos, endPos);
                Gizmos.DrawWireSphere(endPos, 0.2f);
            }
        }
        
        // Context menu methods for testing
        [ContextMenu("Test Contact")]
        private void TestContact()
        {
            Debug.Log($"Testing hazard contact: {hazardDamage} damage");
            StartFlash();
            PlaySound(contactSound);
        }
        
        [ContextMenu("Set Damage to 1")]
        private void TestSetDamage1()
        {
            SetHazardDamage(1);
        }
        
        [ContextMenu("Set Damage to 2")]
        private void TestSetDamage2()
        {
            SetHazardDamage(2);
        }
        
        [ContextMenu("Set Damage to 3")]
        private void TestSetDamage3()
        {
            SetHazardDamage(3);
        }
        
        [ContextMenu("Toggle Destroy On Contact")]
        private void TestToggleDestroy()
        {
            SetDestroyOnContact(!destroyOnContact);
            Debug.Log($"Destroy on contact: {destroyOnContact}");
        }
    }
    
    [System.Serializable]
    public enum HazardType
    {
        Spikes,
        Fire,
        Electricity,
        Poison,
        Laser,
        Saw,
        Acid,
        Ice,
        Explosion,
        Generic
    }
}