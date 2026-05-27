using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    [SerializeField] string sceneToLoad;
    [SerializeField] CollectibleManager collectibleManager;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (collectibleManager != null)
            {
                GameSessionData.collectedFruits = collectibleManager.GetCollectedAmount();
            }

            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
