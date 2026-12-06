using UnityEngine;

public class FruitCollected : MonoBehaviour
{
    private bool isCollected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected || !collision.CompareTag("Player"))
            return;

        FruitManager fruitManager = GetComponentInParent<FruitManager>();

        if (fruitManager == null)
        {
            Debug.LogWarning("FruitManager no encontrado.");
            return;
        }

        isCollected = true;

        GetComponent<Collider2D>().enabled = false;
        GetComponent<SpriteRenderer>().enabled = false;

        if (transform.childCount > 0)
        {
            transform.GetChild(0).gameObject.SetActive(true);
        }

        fruitManager.AllFruitsColleted(transform.position);

        Destroy(gameObject, 0.5f);
    }
}