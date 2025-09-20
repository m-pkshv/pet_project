using UnityEngine;
using UnityEngine.Events;

namespace MonsterRunner.Player
{
    public class SimplePlayerHealth : MonoBehaviour
    {
        [Header("Health Settings")]
        [SerializeField] private int maxHealth = 3;
        [SerializeField] private int currentHealth;
        
        [Header("Events")]
        public UnityEvent<int> OnHealthChanged;
        public UnityEvent OnDeath;
        public UnityEvent OnHeal;
        
        // Properties
        public int CurrentHealth => currentHealth;
        public int MaxHealth => maxHealth;
        public bool IsDead => currentHealth <= 0;
        public bool IsFullHealth => currentHealth >= maxHealth;
        public float HealthPercentage => (float)currentHealth / maxHealth;
        
        private void Awake()
        {
            currentHealth = maxHealth;
        }
        
        private void Start()
        {
            OnHealthChanged?.Invoke(currentHealth);
            Debug.Log($"Player health initialized: {currentHealth}/{maxHealth}");
        }
        
        public void TakeDamage(int damage)
        {
            if (IsDead) return;
            
            int oldHealth = currentHealth;
            currentHealth = Mathf.Max(0, currentHealth - damage);
            
            Debug.Log($"Player took {damage} damage. Health: {currentHealth}/{maxHealth}");
            
            OnHealthChanged?.Invoke(currentHealth);
            
            if (IsDead && oldHealth > 0)
            {
                Die();
            }
        }
        
        public void Heal(int healAmount)
        {
            if (IsDead) return;
            
            int oldHealth = currentHealth;
            currentHealth = Mathf.Min(maxHealth, currentHealth + healAmount);
            
            if (currentHealth > oldHealth)
            {
                Debug.Log($"Player healed {healAmount}. Health: {currentHealth}/{maxHealth}");
                OnHealthChanged?.Invoke(currentHealth);
                OnHeal?.Invoke();
            }
        }
        
        public void SetMaxHealth(int newMaxHealth)
        {
            int difference = newMaxHealth - maxHealth;
            maxHealth = newMaxHealth;
            
            if (difference > 0)
            {
                currentHealth += difference;
            }
            else
            {
                currentHealth = Mathf.Min(currentHealth, maxHealth);
            }
            
            Debug.Log($"Max health changed to {maxHealth}. Current: {currentHealth}");
            OnHealthChanged?.Invoke(currentHealth);
        }
        
        public void RestoreFullHealth()
        {
            if (IsDead) return;
            
            currentHealth = maxHealth;
            Debug.Log("Player health fully restored");
            OnHealthChanged?.Invoke(currentHealth);
            OnHeal?.Invoke();
        }
        
        public bool TryRevive()
        {
            if (!IsDead) return false;
            
            currentHealth = 1;
            Debug.Log("Player revived with 1 HP");
            OnHealthChanged?.Invoke(currentHealth);
            return true;
        }
        
        private void Die()
        {
            Debug.Log("Player died!");
            OnDeath?.Invoke();
        }
        
        // Test methods
        [ContextMenu("Take 1 Damage")]
        private void TestTakeDamage()
        {
            TakeDamage(1);
        }
        
        [ContextMenu("Heal 1")]
        private void TestHeal()
        {
            Heal(1);
        }
        
        [ContextMenu("Kill Player")]
        private void TestKill()
        {
            TakeDamage(currentHealth);
        }
        
        [ContextMenu("Full Heal")]
        private void TestFullHeal()
        {
            RestoreFullHealth();
        }
        
        [ContextMenu("Revive")]
        private void TestRevive()
        {
            TryRevive();
        }
    }
}