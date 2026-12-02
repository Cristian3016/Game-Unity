using System.Collections.Generic;
using UnityEngine;

public class CheckGround : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayer;

    public static bool isGrounded;

    private readonly HashSet<Collider2D> groundContacts = new();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.isTrigger)
            return;

        if ((groundLayer.value & (1 << collision.gameObject.layer)) == 0)
            return;

        groundContacts.Add(collision);

        isGrounded = groundContacts.Count > 0;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        groundContacts.Remove(collision);

        isGrounded = groundContacts.Count > 0;
    }

    private void OnDisable()
    {
        groundContacts.Clear();

        isGrounded = false;
    }
}