using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class FloatingUI : MonoBehaviour
{
    [SerializeField, Min(0f)] private float amplitude = 10f;
    [SerializeField, Min(0f)] private float speed = 1.5f;

    private RectTransform rectTransform;
    private Vector2 initialPosition;
    private float elapsedTime;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        initialPosition = rectTransform.anchoredPosition;
        elapsedTime = 0f;
    }

    private void Update()
    {
        elapsedTime += Time.unscaledDeltaTime;

        float offset = Mathf.Sin(elapsedTime * speed) * amplitude;

        rectTransform.anchoredPosition =
            initialPosition + Vector2.up * offset;
    }

    private void OnDisable()
    {
        rectTransform.anchoredPosition = initialPosition;
    }
}
