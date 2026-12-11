using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(Rigidbody))]
public class BouncingProjectile : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float horizontalSpeed = 7f;
    [SerializeField] private float gravity = 18f;
    [SerializeField] private float bounceForce = 8f;
    [SerializeField] private float projectileRadius = 0.25f;

    [Header("Bounces")]
    [SerializeField] private int maxBounces = 4;

    [Header("Damage")]
    [SerializeField] private int damage = 1;

    private Vector3 direction;
    private float groundY;
    private float verticalVelocity;

    private int bounceCount;
    private bool hasStarted;
    private bool hasHitPlayer;

    public void Initialize(Vector3 launchDirection, float targetGroundY)
    {
        direction = launchDirection;
        direction.y = 0f;
        direction.Normalize();

        groundY = targetGroundY;
        hasStarted = true;
    }

    private void Update()
    {
        if (!hasStarted)
            return;

        // Avance horizontal constante.
        transform.position +=
            direction * horizontalSpeed * Time.deltaTime;

        // Movimiento vertical mediante gravedad.
        verticalVelocity -= gravity * Time.deltaTime;

        Vector3 position = transform.position;
        position.y += verticalVelocity * Time.deltaTime;

        // Detectar el contacto con el suelo.
        if (position.y <= groundY + projectileRadius &&
            verticalVelocity < 0f)
        {
            position.y = groundY + projectileRadius;

            bounceCount++;

            if (bounceCount >= maxBounces)
            {
                Destroy(gameObject);
                return;
            }

            // Iniciar el siguiente rebote.
            verticalVelocity = bounceForce;
        }

        transform.position = position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHitPlayer || !other.CompareTag("Player"))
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
            hasHitPlayer = true;
            playerHealth.TakeDamage(damage);

            Debug.Log("Jugador alcanzado por el proyectil rebotador.");

            Destroy(gameObject);
        }
    }
}
