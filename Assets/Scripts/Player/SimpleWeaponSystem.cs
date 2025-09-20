using UnityEngine;
using MonsterRunner.Weapons;

namespace MonsterRunner.Player
{
    public class SimpleWeaponSystem : MonoBehaviour
    {
        [Header("Shooting Settings")]
        [SerializeField] private Transform firePoint;
        [SerializeField] private LayerMask enemyLayerMask = 1 << 8;
        
        [Header("Current Weapon")]
        [SerializeField] private WeaponData currentWeapon;
        
        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        
        // State
        private float lastFireTime = 0f;
        private bool isFiring = false;
        
        private void Awake()
        {
            // Setup fire point if not assigned
            if (firePoint == null)
            {
                GameObject firePointObj = new GameObject("FirePoint");
                firePointObj.transform.SetParent(transform);
                firePointObj.transform.localPosition = new Vector3(0.5f, 0f, 0f);
                firePoint = firePointObj.transform;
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
            // Create default weapon if none assigned
            if (currentWeapon == null)
            {
                currentWeapon = WeaponData.CreateDefaultPistol();
            }
            
            Debug.Log($"Weapon System initialized with: {currentWeapon.weaponName}");
        }
        
        private void Update()
        {
            HandleInput();
        }
        
        private void HandleInput()
        {
            bool fireInput = false;
            bool fireHold = false;
            
            // Touch input (right side of screen)
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.position.x >= Screen.width * 0.5f)
                {
                    if (touch.phase == TouchPhase.Began)
                        fireInput = true;
                    if (touch.phase == TouchPhase.Stationary || touch.phase == TouchPhase.Moved)
                        fireHold = true;
                }
            }
            
            // Keyboard input for testing
            if (Input.GetKeyDown(KeyCode.X) || Input.GetKeyDown(KeyCode.LeftControl))
                fireInput = true;
            if (Input.GetKey(KeyCode.X) || Input.GetKey(KeyCode.LeftControl))
                fireHold = true;
            
            // Handle firing
            if (currentWeapon != null)
            {
                if (currentWeapon.isAutomatic)
                {
                    if (fireHold)
                    {
                        TryFire();
                    }
                }
                else
                {
                    if (fireInput)
                    {
                        TryFire();
                    }
                }
            }
        }
        
        public bool TryFire()
        {
            if (Time.time - lastFireTime < 1f / currentWeapon.fireRate) 
                return false;
            
            Fire();
            return true;
        }
        
        private void Fire()
        {
            lastFireTime = Time.time;
            
            // Simple hitscan shooting
            Vector2 fireDirection = firePoint.right;
            RaycastHit2D hit = Physics2D.Raycast(firePoint.position, fireDirection, currentWeapon.range, enemyLayerMask);
            
            if (hit.collider != null)
            {
                Debug.Log($"Hit: {hit.collider.name}");
                
                // Try to damage the enemy
                var enemy = hit.collider.GetComponent<ISimpleDamageable>();
                if (enemy != null)
                {
                    enemy.TakeDamage(currentWeapon.damage);
                }
            }
            
            // Play fire sound
            if (audioSource != null && currentWeapon.fireSound != null)
            {
                audioSource.PlayOneShot(currentWeapon.fireSound);
            }
            
            // Debug line to show shooting
            Debug.DrawRay(firePoint.position, fireDirection * currentWeapon.range, Color.red, 0.1f);
            
            Debug.Log($"Fired {currentWeapon.weaponName}!");
        }
        
        public void ChangeWeapon(WeaponData newWeapon)
        {
            if (newWeapon == null) return;
            
            currentWeapon = newWeapon;
            Debug.Log($"Changed to weapon: {currentWeapon.weaponName}");
        }
        
        // Properties
        public WeaponData CurrentWeapon => currentWeapon;
        public bool HasWeapon => currentWeapon != null;
        
        // Create some test weapons
        [ContextMenu("Create Test Pistol")]
        private void CreateTestPistol()
        {
            currentWeapon = WeaponData.CreateDefaultPistol();
            Debug.Log("Created test pistol");
        }
        
        [ContextMenu("Create Test Shotgun")]
        private void CreateTestShotgun()
        {
            currentWeapon = WeaponData.CreateShotgun();
            Debug.Log("Created test shotgun");
        }
        
        [ContextMenu("Create Test SMG")]
        private void CreateTestSMG()
        {
            currentWeapon = WeaponData.CreateSMG();
            Debug.Log("Created test SMG");
        }
    }
}

// Simple interface for damaging enemies
public interface ISimpleDamageable
{
    void TakeDamage(int damage);
}