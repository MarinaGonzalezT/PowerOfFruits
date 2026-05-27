using UnityEngine;

public class EnemyDeath : MonoBehaviour
{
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
        ArenaManager arenaManager = FindAnyObjectByType<ArenaManager>();

        if (arenaManager != null)
        {
            arenaManager.AddEnemyKill();
        }

        Destroy(gameObject);
    }
}
