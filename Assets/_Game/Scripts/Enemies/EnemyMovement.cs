using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public enum MovementAxis
    {
        Horizontal,
        Vertical
    }

    [SerializeField] private MovementAxis movementAxis = MovementAxis.Vertical;
    [SerializeField] private float distance = 1f;
    [SerializeField] private float speed = 1f;

    private Vector3 startPosition;
    private float elapsedTime;

    private void Awake()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime * speed;

        float movement = Mathf.PingPong(elapsedTime, distance);

        Vector3 direction = movementAxis == MovementAxis.Horizontal
            ? Vector3.right
            : Vector3.up;

        transform.position = startPosition + direction * movement;
    }
}