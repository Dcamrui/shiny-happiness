using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(Rigidbody))]
public class TrackingGroundProjectile : MonoBehaviour
{
    private enum ProjectileState
    {
        Approaching,
        Aiming,
        Moving
    }

    [Header("Initial Movement")]
    [SerializeField] private float approachSpeed = 7f;
    [SerializeField] private float gravity = 18f;
    [SerializeField] private float projectileRadius = 0.25f;

    [Header("Player Tracking")]
    [SerializeField] private float aimDuration = 0.8f;
    [SerializeField] private float rotationSpeed = 240f;
    [SerializeField] private float groundSpeed = 5f;
    [SerializeField] private float moveDuration = 1.5f;
    [SerializeField] private int maxMoves = 4;

    [Header("Damage")]
    [SerializeField] private int damage = 1;

    private Transform player;
    private float groundY;

    private ProjectileState currentState;

    private Vector3 direction;
    private float verticalVelocity;
    private float stateTimer;
    private int moveCount;

    private bool initialized;
    private bool hasHitPlayer;

    public void Initialize(
        Vector3 launchDirection,
        float targetGroundY,
        Transform playerTransform)
    {
        direction = launchDirection;
        direction.y = 0f;
        direction.Normalize();

        groundY = targetGroundY;
        player = playerTransform;

        currentState = ProjectileState.Approaching;
        verticalVelocity = 0f;

        initialized = true;
    }

    private void Update()
    {
        if (!initialized)
            return;

        switch (currentState)
        {
            case ProjectileState.Approaching:
                UpdateApproach();
                break;

            case ProjectileState.Aiming:
                UpdateAiming();
                break;

            case ProjectileState.Moving:
                UpdateMoving();
                break;
        }
    }

    // Se aproxima al suelo sin poder atravesarlo.
    private void UpdateApproach()
    {
        Vector3 position = transform.position;

        position += direction * approachSpeed * Time.deltaTime;

        verticalVelocity -= gravity * Time.deltaTime;
        position.y += verticalVelocity * Time.deltaTime;

        // Altura mínima: nunca puede bajar del suelo.
        float minimumHeight = groundY + projectileRadius;

        if (position.y <= minimumHeight)
        {
            position.y = minimumHeight;
            verticalVelocity = 0f;

            transform.position = position;

            StartAiming();
            return;
        }

        transform.position = position;
    }

    // Se detiene y gira para mirar al jugador.
    private void UpdateAiming()
    {
        stateTimer += Time.deltaTime;

        if (player != null)
        {
            Vector3 targetDirection =
                player.position - transform.position;

            targetDirection.y = 0f;

            if (targetDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation =
                    Quaternion.LookRotation(targetDirection);

                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
            }
        }

        if (stateTimer >= aimDuration)
        {
            currentState = ProjectileState.Moving;
            stateTimer = 0f;

            direction = transform.forward;
            direction.y = 0f;
            direction.Normalize();
        }
    }

    // Avanza sin límites, incluso fuera de la plataforma.
    private void UpdateMoving()
    {
        stateTimer += Time.deltaTime;

        Vector3 nextPosition = transform.position +
            direction * groundSpeed * Time.deltaTime;

        // Mantener siempre la altura del suelo.
        nextPosition.y = groundY + projectileRadius;

        transform.position = nextPosition;

        if (stateTimer >= moveDuration)
        {
            moveCount++;

            if (moveCount >= maxMoves)
            {
                Destroy(gameObject);
                return;
            }

            StartAiming();
        }
    }

    private void StartAiming()
    {
        currentState = ProjectileState.Aiming;
        stateTimer = 0f;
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

            Debug.Log("Jugador alcanzado por el proyectil perseguidor.");

            Destroy(gameObject);
        }
    }
}
