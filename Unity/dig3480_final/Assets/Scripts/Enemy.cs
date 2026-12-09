using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int enemyHealth = 10;
    public Transform player;
    public float moveSpeed = 1f;
    public int damage = 10;
    private PlayerHealth playerHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        playerHealth = player.GetComponent<PlayerHealth>();
    }

    // Update is called once per frame
    void Update()
    {
        Chase();
        Death();
    }

    private void Chase()
    {
        transform.position = Vector2.MoveTowards(transform.position,player.position, moveSpeed * Time.deltaTime);
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerHealth.health -= damage;
        }
        if (other.CompareTag("Sword"))
        {
            enemyHealth -= 10;
        }
    }

    void Death()
    {
        if (enemyHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}