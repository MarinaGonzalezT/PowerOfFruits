using UnityEngine;

public class PowerUpsManager : MonoBehaviour
{
    [Header("Icons")]
    [SerializeField] GameObject greenPotion;
    [SerializeField] GameObject redPotion;

    [Header("Player")]
    [SerializeField] CharacterController2D playerController;

    [Header("Power Ups")]
    [SerializeField] float extraJump = 2f;

    private void Start()
    {
        greenPotion.SetActive(false);
        redPotion.SetActive(false);
    }

    public void CollectPotion(Collectible.CollectibleType type)
    {
        switch (type)
        {
            case Collectible.CollectibleType.GreenPotion:
                greenPotion.SetActive(true);
                playerController.IncreaseJump(extraJump);
                break;

            case Collectible.CollectibleType.RedPotion:
                redPotion.SetActive(true);
                playerController.SetInstantKill(true);
                break;
        }
    }
}
