using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class InitLevel : MonoBehaviour
{
    [SerializeField] string sceneToLoad = "Level1";

    public void StartGame()
    {
        SceneManager.LoadScene(sceneToLoad);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
