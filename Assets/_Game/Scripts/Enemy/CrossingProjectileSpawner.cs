using UnityEngine;

public class CrossingProjectileSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BoxCollider arenaCollider;
    [SerializeField] private GameObject projectilePrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private float initialDelay = 3f;
    [SerializeField] private float projectileHeight = 1f;
    [SerializeField] private float edgeMargin = 0.7f;
    [SerializeField] private float spawnOffset = 1f;

    private float spawnTimer;
    private bool spawningEnabled = true;

    private void Start()
    {
        spawnTimer = initialDelay;
    }

    private void Update()
    {
        if (!spawningEnabled)
            return;

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnProjectile();
            spawnTimer = spawnInterval;
        }
    }

    private void SpawnProjectile()
    {
        if (arenaCollider == null || projectilePrefab == null)
        {
            Debug.LogWarning(
                "CrossingProjectileSpawner: faltan referencias."
            );
            return;
        }

        Bounds bounds = arenaCollider.bounds;

        // Elegir aleatoriamente el sentido de desplazamiento.
        bool movingRight = Random.value > 0.5f;

        Vector3 direction = movingRight
            ? Vector3.right
            : Vector3.left;

        // Elegir una trayectoria dentro de la zona del jugador.
        float randomZ = Random.Range(
            bounds.min.z + edgeMargin,
            bounds.max.z - edgeMargin
        );

        // Punto de aparición fuera de la arena.
        float spawnX = movingRight
            ? bounds.min.x - spawnOffset
            : bounds.max.x + spawnOffset;

        Vector3 spawnPosition = new Vector3(
            spawnX,
            bounds.max.y + projectileHeight,
            randomZ
        );

        GameObject projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity
        );

        CrossingProjectile projectileScript =
            projectile.GetComponent<CrossingProjectile>();

        if (projectileScript != null)
        {
            projectileScript.Initialize(
                direction,
                bounds.min.x - spawnOffset,
                bounds.max.x + spawnOffset
            );
        }

        Debug.Log(
            "Proyectil horizontal creado. Dirección: " +
            (movingRight ? "Derecha" : "Izquierda")
        );
    }

    public void SetSpawningEnabled(bool enabled)
    {
        spawningEnabled = enabled;

        if (enabled)
        {
            spawnTimer = initialDelay;
        }
    }
}
