using UnityEngine;

public class ArenaManager : MonoBehaviour
{
    [SerializeField] int enemiesToWin = 15;

    [SerializeField] GameObject victoryPanel;

    int defeatedEnemies;

    private void Start()
    {
        victoryPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void AddEnemyKill()
    {
        defeatedEnemies++;

        if (defeatedEnemies >= enemiesToWin)
        {
            Win();
        }
    }

    private void Win()
    {
        victoryPanel.SetActive(true);

        Time.timeScale = 0f;
    }
}
