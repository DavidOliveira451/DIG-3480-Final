using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int enemyHealth = 10;
    public int damage = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Missile"))
        {
            enemyHealth -= 10;
            Destroy(other.gameObject);

            if (enemyHealth <= 0)
            {
                ScoreManager scoreManager = FindFirstObjectByType<ScoreManager>();

                if (scoreManager != null)
                {
                    scoreManager.AddScore(10);
                }

                Destroy(gameObject);
            }
        }

        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}
