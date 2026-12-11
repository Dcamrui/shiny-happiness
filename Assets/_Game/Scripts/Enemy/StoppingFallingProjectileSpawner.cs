using System.Collections;
using UnityEngine;

public class StoppingFallingProjectileSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BoxCollider arenaCollider;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private GameObject landingShadowPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 8f;
    [SerializeField] private float initialDelay = 4f;
    [SerializeField] private float warningDuration = 1.5f;
    [SerializeField] private float spawnHeight = 8f;
    [SerializeField] private float edgeMargin = 0.7f;

    private float spawnTimer;
    private bool spawningEnabled = true;

    private Coroutine warningCoroutine;
    private GameObject warningShadow;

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
            SpawnWarning();
            spawnTimer = spawnInterval;
        }
    }

    private void SpawnWarning()
    {
        if (arenaCollider == null ||
            projectilePrefab == null ||
            landingShadowPrefab == null)
        {
            Debug.LogWarning(
                "StoppingFallingProjectileSpawner: faltan referencias."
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
            spawnHeight,
            randomZ
        );

        Ray ray = new Ray(rayOrigin, Vector3.down);

        if (!arenaCollider.Raycast(
            ray,
            out RaycastHit hit,
            spawnHeight + 20f))
        {
            Debug.LogWarning("No se ha encontrado el suelo de la arena.");
            return;
        }

        warningShadow = Instantiate(
            landingShadowPrefab,
            hit.point + Vector3.up * 0.02f,
            Quaternion.identity
        );

        warningCoroutine = StartCoroutine(
            SpawnAfterWarning(rayOrigin, hit.point.y)
        );
    }

    private IEnumerator SpawnAfterWarning(
        Vector3 spawnPosition,
        float groundY)
    {
        yield return new WaitForSeconds(warningDuration);

        if (!spawningEnabled)
            yield break;

        GameObject projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity
        );

        StoppingFallingProjectile projectileScript =
            projectile.GetComponent<StoppingFallingProjectile>();

        if (projectileScript != null)
        {
            projectileScript.Initialize(groundY, warningShadow);
        }

        warningShadow = null;
        warningCoroutine = null;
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
            if (warningCoroutine != null)
            {
                StopCoroutine(warningCoroutine);
                warningCoroutine = null;
            }

            if (warningShadow != null)
            {
                Destroy(warningShadow);
                warningShadow = null;
            }
        }
    }
}
