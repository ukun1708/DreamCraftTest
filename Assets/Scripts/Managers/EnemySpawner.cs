using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyData[] allEnemies;
    [SerializeField] private float spawnRate = 2f;

    private GameObject[] enemyInstances;
    private Transform player;

    private void Start()
    {
        enemyInstances = new GameObject[allEnemies.Length];
        player = PlayerController.instance.transform;

        StartCoroutine(SpawnEnemies());
    }

    private IEnumerator SpawnEnemies()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnRate);
            SpawnEnemyCircular();
        }
    }

    void SpawnEnemyCircular()
    {
        float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;

        float spawnRadius = 10f;

        Vector2 spawnPosition = new Vector3(player.position.x + Mathf.Cos(randomAngle) * spawnRadius, 0f, player.position.z + Mathf.Sin(randomAngle) * spawnRadius);

        int randEnemy = Random.Range(0, allEnemies.Length);

        if (allEnemies[randEnemy].enemyPrefab != null)
        {
            enemyInstances[randEnemy] = Instantiate(allEnemies[randEnemy].enemyPrefab, spawnPosition, Quaternion.identity);
            enemyInstances[randEnemy].GetComponent<Enemy>().Init(allEnemies[randEnemy]);
        }
    }
}
