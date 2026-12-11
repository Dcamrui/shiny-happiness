using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Transform player;

    [Header("Shooting Settings")]
    [SerializeField] private float fireInterval = 2.5f;
    [SerializeField] private float initialDelay = 1.5f;

    private float shootTimer;
    private bool shootingEnabled = true;

    private void Start()
    {
        shootTimer = initialDelay;
    }

    private void Update()
    {
        if (!shootingEnabled)
            return;

        shootTimer -= Time.deltaTime;

        if (shootTimer <= 0f)
        {
            Shoot();
            shootTimer = fireInterval;
        }
    }

    public void SetShootingEnabled(bool enabled)
    {
        shootingEnabled = enabled;

        if (enabled)
        {
            shootTimer = fireInterval;
        }
    }

    private void Shoot()
    {
        if (projectilePrefab == null ||
            firePoint == null ||
            player == null)
        {
            Debug.LogWarning("EnemyShooter: faltan referencias.");
            return;
        }

        GameObject projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        Projectile projectileScript =
            projectile.GetComponent<Projectile>();

        if (projectileScript != null)
        {
            projectileScript.Initialize(player.position);
        }
    }
}
