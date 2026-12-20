using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class StoppingFallingProjectile : MonoBehaviour
{
    [Header("Falling Settings")]
    [SerializeField] private float fallSpeed = 12f;
    [SerializeField] private float projectileRadius = 0.3f;

    [Header("Damage")]
    [SerializeField] private int damage = 1;

    [Header("Sonido")]
    [SerializeField] private bool sonarAlChocar = true;
    [SerializeField] private Sonido sonidoChoque = Sonido.BolaPinchosChoca;

    private float groundY;
    private GameObject landingShadow;

    private bool hasLanded;
    private bool hasHitPlayer;

    public void Initialize(float targetGroundY, GameObject shadow)
    {
        groundY = targetGroundY;
        landingShadow = shadow;
    }

    private void Update()
    {
        // Si ya ha tocado el suelo, permanece quieto.
        if (hasLanded)
            return;

        transform.position +=
            Vector3.down * fallSpeed * Time.deltaTime;

        if (transform.position.y <= groundY + projectileRadius)
        {
            Land();
        }
    }

    private void Land()
    {
        hasLanded = true;

        if (sonarAlChocar)
            SoundManager.Reproducir(sonidoChoque);

        // Ajustar la posición para que quede apoyado en el suelo.
        Vector3 position = transform.position;
        position.y = groundY + projectileRadius;
        transform.position = position;

        // Eliminar la sombra de aviso.
        if (landingShadow != null)
        {
            Destroy(landingShadow);
            landingShadow = null;
        }

        Debug.Log("El proyectil ha aterrizado y permanece en el suelo.");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHitPlayer || !other.CompareTag("Player"))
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

            hasHitPlayer = true;

            Debug.Log("Jugador alcanzado por el proyectil estacionario.");

            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (landingShadow != null)
        {
            Destroy(landingShadow);
        }
    }
}
