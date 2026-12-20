
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class FallingProjectile : MonoBehaviour
{
    [Header("Falling Settings")]
    [SerializeField] private float fallSpeed = 12f;
    [SerializeField] private float projectileRadius = 0.3f;
    [SerializeField] private int damage = 1;

    [Header("Sonido")]
    [SerializeField] private bool sonarAlChocar = true;
    [SerializeField] private Sonido sonidoChoque = Sonido.ManzanaChoca;

    private float groundY;
    private GameObject landingShadow;
    private bool initialized;
    private bool impacted;

    // Recibe Vector3 para mantener la llamada del Spawner original.
    public void Initialize(Vector3 landingPosition, GameObject shadow)
    {
        groundY = landingPosition.y;
        landingShadow = shadow;
        initialized = true;

        SphereCollider sphereCollider = GetComponent<SphereCollider>();
        sphereCollider.isTrigger = true;
    }

    private void Update()
    {
        if (!initialized || impacted)
            return;

        transform.position +=
            Vector3.down * fallSpeed * Time.deltaTime;

        if (transform.position.y <= groundY + projectileRadius)
        {
            Impact();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (impacted || !other.CompareTag("Player"))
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
            playerHealth.TakeDamage(damage);
            Debug.Log("Jugador alcanzado por proyectil descendente.");
        }

        Impact();
    }

    private void Impact()
    {
        if (impacted)
            return;

        impacted = true;

        if (sonarAlChocar)
            SoundManager.Reproducir(sonidoChoque);

        if (landingShadow != null)
        {
            Destroy(landingShadow);
            landingShadow = null;
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (landingShadow != null)
        {
            Destroy(landingShadow);
            landingShadow = null;
        }
    }
}
