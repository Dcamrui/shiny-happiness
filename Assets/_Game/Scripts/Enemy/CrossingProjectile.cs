using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(Rigidbody))]
public class CrossingProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private int damage = 1;

    private Vector3 direction;
    private float minX;
    private float maxX;
    private bool initialized;
    private bool impacted;

    public void Initialize(
        Vector3 movementDirection,
        float leftLimit,
        float rightLimit)
    {
        direction = movementDirection.normalized;
        minX = leftLimit;
        maxX = rightLimit;
        initialized = true;

        GetComponent<SphereCollider>().isTrigger = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    private void Update()
    {
        if (!initialized || impacted)
            return;

        transform.position +=
            direction * speed * Time.deltaTime;

        if (transform.position.x < minX ||
            transform.position.x > maxX)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (impacted || !other.CompareTag("Player"))
            return;

        PlayerHealth playerHealth =
            other.GetComponent<PlayerHealth>();

        if (playerHealth == null)
        {
            playerHealth =
                other.GetComponentInParent<PlayerHealth>();
        }

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
            Debug.Log("Jugador alcanzado por proyectil horizontal.");
        }

        impacted = true;
        Destroy(gameObject);
    }
}
