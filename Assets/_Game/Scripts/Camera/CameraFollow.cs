using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector2 offset = new Vector2(0f, 0.2f);
    [SerializeField, Min(0.01f)] private float smoothTime = 0.15f;

    [SerializeField] private Vector2 minBounds;
    [SerializeField] private Vector2 maxBounds;

    private Camera cameraComponent;
    private Vector3 velocity;

    private void Awake()
    {
        cameraComponent = GetComponent<Camera>();
    }

    private void Start()
    {
        if (target != null)
        {
            transform.position = GetTargetPosition();
        }
    }

    private void LateUpdate()
    {
        if (target == null || Time.timeScale == 0f)
            return;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            GetTargetPosition(),
            ref velocity,
            smoothTime
        );
    }

    private Vector3 GetTargetPosition()
    {
        float halfHeight = cameraComponent.orthographicSize;
        float halfWidth = halfHeight * cameraComponent.aspect;

        float minX = minBounds.x + halfWidth;
        float maxX = maxBounds.x - halfWidth;

        float minY = minBounds.y + halfHeight;
        float maxY = maxBounds.y - halfHeight;

        float x = minX > maxX
            ? (minBounds.x + maxBounds.x) / 2f
            : Mathf.Clamp(target.position.x + offset.x, minX, maxX);

        float y = minY > maxY
            ? (minBounds.y + maxBounds.y) / 2f
            : Mathf.Clamp(target.position.y + offset.y, minY, maxY);

        return new Vector3(x, y, transform.position.z);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Vector3 center = (minBounds + maxBounds) / 2f;
        Vector3 size = maxBounds - minBounds;

        Gizmos.DrawWireCube(center, size);
    }
}