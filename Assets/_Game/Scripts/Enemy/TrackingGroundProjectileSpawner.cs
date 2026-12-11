using UnityEngine;

public class TrackingGroundProjectileSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform[] pictureSpawnPoints;
    [SerializeField] private Transform platformTarget;
    [SerializeField] private Collider platformCollider;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject projectilePrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 10f;
    [SerializeField] private float initialDelay = 5f;

    [Header("Height Settings")]
    [SerializeField] private float heightAbovePlatform = 0.25f;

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
        if (pictureSpawnPoints == null ||
            pictureSpawnPoints.Length == 0 ||
            platformTarget == null ||
            platformCollider == null ||
            player == null ||
            projectilePrefab == null)
        {
            Debug.LogWarning(
                "TrackingGroundProjectileSpawner: faltan referencias."
            );
            return;
        }

        // Elegir aleatoriamente uno de los cuadros.
        int index = Random.Range(0, pictureSpawnPoints.Length);

        Transform selectedPoint = pictureSpawnPoints[index];

        if (selectedPoint == null)
            return;

        // Buscar la altura de la superficie de la plataforma.
        Bounds bounds = platformCollider.bounds;

        Vector3 rayOrigin = new Vector3(
            platformTarget.position.x,
            bounds.max.y + 20f,
            platformTarget.position.z
        );

        Ray ray = new Ray(rayOrigin, Vector3.down);

        if (!platformCollider.Raycast(
            ray,
            out RaycastHit hit,
            40f))
        {
            Debug.LogWarning(
                "No se ha encontrado el suelo de la plataforma."
            );
            return;
        }

        // Calcular la altura a la que se mantendrá el proyectil.
        // Se resta el radio porque el proyectil ya lo añade
        // internamente en TrackingGroundProjectile.
        float targetHeight =
            hit.point.y + heightAbovePlatform - 0.25f;

        // Calcular dirección horizontal hacia la plataforma.
        Vector3 direction =
            platformTarget.position - selectedPoint.position;

        direction.y = 0f;
        direction.Normalize();

        // Crear el proyectil.
        GameObject projectile = Instantiate(
            projectilePrefab,
            selectedPoint.position,
            Quaternion.LookRotation(direction)
        );

        TrackingGroundProjectile projectileScript =
            projectile.GetComponent<TrackingGroundProjectile>();

        if (projectileScript != null)
        {
            projectileScript.Initialize(
                direction,
                targetHeight,
                player
            );
        }
        else
        {
            Debug.LogWarning(
                "El prefab no tiene TrackingGroundProjectile."
            );
        }

        Debug.Log(
            "Proyectil disparado desde: " + selectedPoint.name +
            " | Altura sobre plataforma: " + heightAbovePlatform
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
