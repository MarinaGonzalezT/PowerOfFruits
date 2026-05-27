using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class VictoryMenu : MonoBehaviour
{
    [SerializeField] GameObject victoryPanel;

    public void QuitGame()
    {
        SceneManager.LoadScene("InitLevel");
    }
}
