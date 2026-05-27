using UnityEngine;

public class PowerUpInitiate : MonoBehaviour
{
    [SerializeField] GameObject greenPotion;
    [SerializeField] GameObject redPotion;

    private void Start()
    {
        greenPotion.SetActive(GameSessionData.collectedFruits >= 3);
        redPotion.SetActive(GameSessionData.collectedFruits >= 4);
    }
}
