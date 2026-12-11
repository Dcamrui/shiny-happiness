using UnityEngine;

public class FloorHazardSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Collider leftTowerFloor;
    [SerializeField] private Collider rightTowerFloor;
    [SerializeField] private GameObject floorHazardPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 15f;
    [SerializeField] private float initialDelay = 8f;
    [SerializeField] private float hazardDuration = 5f;
    [SerializeField] private int damage = 1;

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
        if (leftTowerFloor == null ||
            rightTowerFloor == null ||
            floorHazardPrefab == null)
        {
            Debug.LogWarning(
                "FloorHazardSpawner: faltan referencias."
            );
            return;
        }

        // Elegir una de las dos torres.
        Collider selectedFloor = Random.value < 0.5f
            ? leftTowerFloor
            : rightTowerFloor;

        Bounds floorBounds = selectedFloor.bounds;

        activeHazard = Instantiate(
            floorHazardPrefab,
            floorBounds.center,
            Quaternion.identity
        );

        FloorHazard hazard =
            activeHazard.GetComponent<FloorHazard>();

        if (hazard != null)
        {
            hazard.Initialize(
                floorBounds,
                hazardDuration,
                damage
            );
        }

        Debug.Log(
            "Ataque de suelo en: " + selectedFloor.name
        );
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
