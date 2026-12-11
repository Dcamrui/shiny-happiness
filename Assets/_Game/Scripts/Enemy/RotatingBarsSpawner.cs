
using UnityEngine;

public class RotatingBarsSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject rotatingBarsPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 18f;
    [SerializeField] private float initialDelay = 8f;

    private float spawnTimer;
    private bool spawningEnabled = true;

    private GameObject activeHazard;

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
            SpawnHazard();
            spawnTimer = spawnInterval;
        }
    }

    private void SpawnHazard()
    {
        if (spawnPoint == null || rotatingBarsPrefab == null)
        {
            Debug.LogWarning(
                "RotatingBarsSpawner: faltan referencias."
            );
            return;
        }

        activeHazard = Instantiate(
            rotatingBarsPrefab,
            spawnPoint.position,
            Quaternion.identity
        );

        Debug.Log("¡Comienza el ataque de barras giratorias!");
    }

    public void SetSpawningEnabled(bool enabled)
    {
        spawningEnabled = enabled;

        if (enabled)
        {
            spawnTimer = initialDelay;
        }
        else
        {
            if (activeHazard != null)
            {
                Destroy(activeHazard);
                activeHazard = null;
            }
        }
    }
}
