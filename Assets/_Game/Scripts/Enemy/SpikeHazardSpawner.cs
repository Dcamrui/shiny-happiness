using UnityEngine;

public class SpikeHazardSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BoxCollider arenaCollider;
    [SerializeField] private GameObject spikePrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 10f;
    [SerializeField] private float initialDelay = 5f;
    [SerializeField] private float edgeMargin = 1f;

    [Header("Spawn Height")]
    [SerializeField] private float raycastHeight = 10f;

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
            SpawnSpike();
            spawnTimer = spawnInterval;
        }
    }

    private void SpawnSpike()
    {
        if (arenaCollider == null || spikePrefab == null)
        {
            Debug.LogWarning(
                "SpikeHazardSpawner: faltan referencias."
            );
            return;
        }

        Bounds bounds = arenaCollider.bounds;

        float randomX = Random.Range(
            bounds.min.x + edgeMargin,
            bounds.max.x - edgeMargin
        );

        float randomZ = Random.Range(
            bounds.min.z + edgeMargin,
            bounds.max.z - edgeMargin
        );

        Vector3 rayOrigin = new Vector3(
            randomX,
            bounds.max.y + raycastHeight,
            randomZ
        );

        Ray ray = new Ray(rayOrigin, Vector3.down);

        if (!arenaCollider.Raycast(
            ray,
            out RaycastHit hit,
            raycastHeight + bounds.size.y + 2f))
        {
            Debug.LogWarning(
                "SpikeHazardSpawner: no se encontró el suelo."
            );
            return;
        }

        GameObject spike = Instantiate(
            spikePrefab,
            hit.point,
            Quaternion.identity
        );

        SpikeHazard spikeScript =
            spike.GetComponent<SpikeHazard>();

        if (spikeScript != null)
        {
            spikeScript.Initialize();
        }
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
