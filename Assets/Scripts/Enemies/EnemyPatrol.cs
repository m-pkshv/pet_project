using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [SerializeField] private float patrolDistance = 3f;
    [SerializeField] private float patrolSpeed = 1f;
    
    private Vector2 startPosition;
    private int direction = 1;
    
    private void Start()
    {
        startPosition = transform.position;
    }
    
    private void Update()
    {
        transform.Translate(Vector2.right * direction * patrolSpeed * Time.deltaTime);
        
        float distanceFromStart = Vector2.Distance(transform.position, startPosition);
        if (distanceFromStart >= patrolDistance)
        {
            direction *= -1;
            FlipSprite();
        }
    }
    
    private void FlipSprite()
    {
        var spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = direction < 0;
        }
    }
    
    public void SetPatrolDistance(float distance)
    {
        patrolDistance = distance;
    }
}