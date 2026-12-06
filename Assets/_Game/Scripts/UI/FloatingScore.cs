using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshPro))]
public class FloatingScore : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 0.8f;
    [SerializeField] private float lifetime = 2f;

    private TextMeshPro scoreText;
    private Color initialColor;
    private float elapsedTime;

    private void Awake()
    {
        scoreText = GetComponent<TextMeshPro>();
        initialColor = scoreText.color;

        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();

        meshRenderer.sortingLayerName = "Default";
        meshRenderer.sortingOrder = 100;
    }

    public void Initialize(int points)
    {
        scoreText.text = $"+{points}";
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;

        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        Color color = initialColor;
        color.a = initialColor.a * (1f - Mathf.Clamp01(elapsedTime / lifetime));
        scoreText.color = color;

        if (elapsedTime >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}