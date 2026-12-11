using UnityEngine;

public class BouncingProjectileSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform[] pictureSpawnPoints;
    [SerializeField] private Transform platformTarget;
    [SerializeField] private Collider platformCollider;
    [SerializeField] private GameObject projectilePrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 8f;
    [SerializeField] private float initialDelay = 4f;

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
            projectilePrefab == null)
        {
            Debug.LogWarning(
                "BouncingProjectileSpawner: faltan referencias."
            );
            return;
        }

        // Elegir un cuadro aleatorio.
        int index = Random.Range(
            0,
            pictureSpawnPoints.Length
        );

        Transform selectedPoint = pictureSpawnPoints[index];

        if (selectedPoint == null)
            return;

        // Calcular la dirección horizontal hacia la plataforma.
        Vector3 direction =
            platformTarget.position - selectedPoint.position;

        direction.y = 0f;
        direction.Normalize();

        // Buscar la altura del suelo de la plataforma.
        Vector3 rayOrigin = platformTarget.position +
                            Vector3.up * 20f;

        Ray ray = new Ray(rayOrigin, Vector3.down);

        if (!platformCollider.Raycast(
            ray,
            out RaycastHit hit,
            40f))
        {
            Debug.LogWarning(
                "No se ha encontrado la superficie de la plataforma."
            );
            return;
        }

        // Crear el proyectil.
        GameObject projectile = Instantiate(
            projectilePrefab,
            selectedPoint.position,
            Quaternion.identity
        );

        BouncingProjectile projectileScript =
            projectile.GetComponent<BouncingProjectile>();

        if (projectileScript != null)
        {
            projectileScript.Initialize(
                direction,
                hit.point.y
            );
        }

        Debug.Log(
            "Proyectil rebotador disparado desde: " +
            selectedPoint.name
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
