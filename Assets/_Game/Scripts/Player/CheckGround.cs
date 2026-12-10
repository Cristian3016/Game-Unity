using UnityEngine;

public class CheckGround : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayer;

    [SerializeField, Range(0.1f, 1f)]
    private float minimumGroundNormal = 0.75f;

    public static bool isGrounded;

    private Rigidbody2D rb2D;

    private readonly ContactPoint2D[] contacts =
        new ContactPoint2D[32];

    private void Awake()
    {
        rb2D = GetComponentInParent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        isGrounded = false;

        if (rb2D == null || rb2D.linearVelocity.y > 0.05f)
            return;

        ContactFilter2D filter = new ContactFilter2D();

        filter.SetLayerMask(groundLayer);
        filter.useTriggers = false;

        int count = rb2D.GetContacts(filter, contacts);

        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y >= minimumGroundNormal)
            {
                isGrounded = true;
                break;
            }
        }
    }

    private void OnDisable()
    {
        isGrounded = false;
    }
}