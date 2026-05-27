using UnityEngine;
using UnityEngine.Events;

public class CollectibleManager : MonoBehaviour
{
    [Header("Empty Icons")]
    [SerializeField] GameObject appleEmpty;
    [SerializeField] GameObject pearEmpty;
    [SerializeField] GameObject bananaEmpty;
    [SerializeField] GameObject berryEmpty;

    [Header("Color Icons")]
    [SerializeField] GameObject appleColor;
    [SerializeField] GameObject pearColor;
    [SerializeField] GameObject bananaColor;
    [SerializeField] GameObject berryColor;

    int collectedAmount = 0;

    private void Start()
    {
        appleColor.SetActive(false);
        pearColor.SetActive(false);
        bananaColor.SetActive(false);
        berryColor.SetActive(false);
    }

    public void CollectFruit(Collectible.CollectibleType type)
    {
        switch (type)
        {
            case Collectible.CollectibleType.Apple:
                appleEmpty.SetActive(false);
                appleColor.SetActive(true);
                break;

            case Collectible.CollectibleType.Pear:
                pearEmpty.SetActive(false);
                pearColor.SetActive(true);
                break;

            case Collectible.CollectibleType.Banana:
                bananaEmpty.SetActive(false);
                bananaColor.SetActive(true);
                break;

            case Collectible.CollectibleType.Berry:
                berryEmpty.SetActive(false);
                berryColor.SetActive(true);
                break;
        }

        collectedAmount++;
    }

    public int GetCollectedAmount()
    {
        return collectedAmount;
    }
}
