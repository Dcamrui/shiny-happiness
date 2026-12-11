
using System.Collections;
using UnityEngine;

public class FallingProjectileSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BoxCollider arenaCollider;
    [SerializeField] private GameObject fallingProjectilePrefab;
    [SerializeField] private GameObject landingShadowPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 4f;
    [SerializeField] private float initialDelay = 2f;
    [SerializeField] private float warningDuration = 1.5f;
    [SerializeField] private float spawnHeight = 8f;
    [SerializeField] private float edgeMargin = 0.7f;

    private bool spawningEnabled = true;

    private Coroutine spawnCoroutine;
    private GameObject warningShadow;
    private GameObject activeProjectile;

    private void Start()
    {
        StartSpawning();
    }

    private void StartSpawning()
    {
        if (spawningEnabled && spawnCoroutine == null)
        {
            spawnCoroutine = StartCoroutine(SpawnRoutine());
        }
    }

    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(initialDelay);

        while (spawningEnabled)
        {
            Bounds bounds = arenaCollider.bounds;

            float randomX = Random.Range(
                bounds.min.x + edgeMargin,
                bounds.max.x - edgeMargin
            );

            float randomZ = Random.Range(
                bounds.min.z + edgeMargin,
                bounds.max.z - edgeMargin
            );

            float groundY = bounds.max.y;

            Vector3 landingPosition = new Vector3(
                randomX,
                groundY,
                randomZ
            );

            Vector3 spawnPosition = landingPosition +
                Vector3.up * spawnHeight;

            // Crear la sombra.
            warningShadow = Instantiate(
                landingShadowPrefab,
                landingPosition + Vector3.up * 0.02f,
                Quaternion.identity
            );

            Debug.Log("Aviso de impacto: " + landingPosition);

            // Esperar el tiempo de aviso.
            yield return new WaitForSeconds(warningDuration);

            if (!spawningEnabled)
                break;

            // Crear el proyectil en las mismas X y Z.
            activeProjectile = Instantiate(
                fallingProjectilePrefab,
                spawnPosition,
                Quaternion.identity
            );

            FallingProjectile fallingScript =
                activeProjectile.GetComponent<FallingProjectile>();

            if (fallingScript != null)
            {
                fallingScript.Initialize(
                    landingPosition,
                    warningShadow
                );

                // La sombra ya pertenece al proyectil.
                warningShadow = null;
            }
            else
            {
                Debug.LogError("Falta el script FallingProjectile.");
                Destroy(activeProjectile);
                Destroy(warningShadow);

                activeProjectile = null;
                warningShadow = null;
            }

            // Esperar hasta que el proyectil impacte.
            while (activeProjectile != null && spawningEnabled)
            {
                yield return null;
            }

            activeProjectile = null;

            // Esperar antes del siguiente aviso.
            yield return new WaitForSeconds(spawnInterval);
        }

        spawnCoroutine = null;
    }

    public void SetSpawningEnabled(bool enabled)
    {
        spawningEnabled = enabled;

        if (!enabled)
        {
            if (spawnCoroutine != null)
            {
                StopCoroutine(spawnCoroutine);
                spawnCoroutine = null;
            }

            if (warningShadow != null)
            {
                Destroy(warningShadow);
                warningShadow = null;
            }

            if (activeProjectile != null)
            {
                Destroy(activeProjectile);
                activeProjectile = null;
            }
        }
        else
        {
            StartSpawning();
        }
    }
}
