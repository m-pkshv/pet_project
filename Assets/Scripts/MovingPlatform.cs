using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Vector2 movementPattern;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private AnimationCurve movementCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    private Vector2 startPosition;
    private float time = 0f;
    
    private void Start()
    {
        startPosition = transform.position;
    }
    
    private void Update()
    {
        time += Time.deltaTime * moveSpeed;
        float curveValue = movementCurve.Evaluate(Mathf.PingPong(time, 1f));
        
        Vector2 offset = movementPattern * curveValue;
        transform.position = startPosition + offset;
    }
    
    public void SetMovementPattern(Vector2 pattern)
    {
        movementPattern = pattern;
    }
}