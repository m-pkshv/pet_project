using UnityEngine;

public class SimpleEnemy : MonoBehaviour, ISimpleDamageable
{
    [SerializeField] private int health = 1;
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log($"Enemy {name} took {damage} damage. Health: {health}");
        
        // Мигание при уроне
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.white;
            Invoke(nameof(ResetColor), 0.1f);
        }
        
        if (health <= 0)
        {
            Debug.Log($"Enemy {name} died!");
            Destroy(gameObject);
        }
    }
    
    private void ResetColor()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = Color.red;
    }
}