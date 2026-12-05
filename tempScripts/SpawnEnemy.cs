using UnityEngine;
using System.Collections;

public class SpawnEnemy : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnRangeX;
    public float spawnRangeY;
    public float spawnTime = 3f;

    public bool isSpawning = true;

    void Start()
    {
        StartCoroutine(SpawnEnemyNow());
    }

    IEnumerator SpawnEnemyNow()
    {
        while(true)
        {
            if(isSpawning == true)
            {
                Spawn();
                yield return new WaitForSeconds(spawnTime);
            }
            else
            {
                yield return null;
            }
        }
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }
}