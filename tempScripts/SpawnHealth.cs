using UnityEngine;
using System.Collections;

public class SpawnHealth : MonoBehaviour
{
    public GameObject healthPrefab;
    public float spawnRangeX;
    public float spawnRangeY;
    public float spawnTime = 10f;

    public bool isSpawning = true;

    void Start()
    {
        StartCoroutine(SpawnHealthNow());
    }

    IEnumerator SpawnHealthNow()
    {
        while(true)
        {
            if(isSpawning == true)
            {
                yield return new WaitForSeconds(spawnTime);
        
                Spawn();
                isSpawning = false;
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

        Vector3 spawnPosition = new Vector3(randomX, randomY, 0f);

        GameObject health = Instantiate(healthPrefab, spawnPosition, Quaternion.identity);

        health.GetComponent<HealthPack>().SetSpawner(this);
    }

    public void HealthPickedUp()
    {
        isSpawning = true;
    }
}