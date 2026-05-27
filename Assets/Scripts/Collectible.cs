using UnityEngine;
using UnityEngine.Events;

public class Collectible : MonoBehaviour
{
    public enum CollectibleType
    {
        Apple,
        Pear,
        Banana,
        Berry,
        GreenPotion,
        RedPotion
    }

    public CollectibleType collectibleType;

    public UnityEvent<CollectibleType> onCollected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            onCollected.Invoke(collectibleType);
            Destroy(gameObject);
        }
    }
}
