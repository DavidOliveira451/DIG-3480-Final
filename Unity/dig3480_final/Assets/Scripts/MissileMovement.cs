using UnityEngine;

public class MissileMovement : MonoBehaviour
{
    public float speed = 8f;
    public float destroyTime = 3f;

    void Start()
    {
        Destroy(gameObject, destroyTime);
    }

    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }
}
