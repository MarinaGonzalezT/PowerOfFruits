using UnityEngine;
using UnityEngine.SceneManagement;

public class BackLevelToDie : MonoBehaviour
{
    [SerializeField] string sceneToLoad = "Level1";

    Life life;

    private void Awake()
    {
        life = GetComponent<Life>();
    }

    private void OnEnable()
    {
        life.onLifeDepleted.AddListener(OnDeath);
    }

    private void OnDisable()
    {
        life.onLifeDepleted.RemoveListener(OnDeath);
    }

    private void OnDeath(float maxLife)
    {
        SceneManager.LoadScene(sceneToLoad);
    }
}
