using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float maxLifetime = 5f;

    private void Start()
    {
        // Prevent memory leaks by cleaning up stray projectiles
        Destroy(gameObject, maxLifetime);
    }

    private void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Using TryGetComponent avoids garbage allocation compared to GetComponent
        if (other.TryGetComponent<ShieldSystem>(out var shieldSystem))
        {
            shieldSystem.TakeDamage(transform.position);
            Destroy(gameObject);
        }
    }
}