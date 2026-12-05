using UnityEngine;
using TMPro;

public class HealthPack : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public SpawnHealth spawnHealth;
    
    void Start()
    {
        playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();
    }

    public void SetSpawner(SpawnHealth spawner)
    {
        spawnHealth = spawner;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            if(playerHealth.health != 100)
            {
                playerHealth.health += 10;
            
                if(playerHealth.health >= 100)
                { 
                    playerHealth.health = 100;
                }
                spawnHealth.HealthPickedUp();
                Destroy(gameObject);
            }
        }

    }
}