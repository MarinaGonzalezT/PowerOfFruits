using System.Collections;
using UnityEngine;

public class EnemyGenerator : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] float timeBetweenEnemies = 4f;
    [SerializeField] Transform target;

    private void Start()
    {
        StartCoroutine(GenerateEnemies());
    }

    IEnumerator GenerateEnemies()
    {
        while(true)
        {
            yield return new WaitForSeconds(timeBetweenEnemies);
            GameObject newEnemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
            if (newEnemy.tag != "Mushroom")
            {
                newEnemy.GetComponent<AIControl>().SetTarget(target);
            }
        }
    }
}
