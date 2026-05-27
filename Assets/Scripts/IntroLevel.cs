using UnityEngine;

public class IntroLevel : MonoBehaviour
{
    [SerializeField] GameObject introText;
    [SerializeField] GameObject startButton;
    [SerializeField] GameObject controlsText;

    public void ShowMenu()
    {
        introText.SetActive(false);

        startButton.SetActive(true);
        controlsText.SetActive(true);
    }
}
