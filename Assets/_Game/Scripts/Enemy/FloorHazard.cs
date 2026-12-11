using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]
public class FloorHazard : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform hazardVisual;

    [Header("Warning")]
    [SerializeField] private float warningDuration = 2f;
    [SerializeField] private int blinkCount = 4;

    [Header("Damage")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float damageInterval = 1.5f;

    private float nextDamageTime;
    private BoxCollider hazardCollider;
    private Renderer[] visualRenderers;

    private void Awake()
    {
        hazardCollider = GetComponent<BoxCollider>();

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        hazardCollider.isTrigger = true;
        hazardCollider.enabled = false;

        if (hazardVisual != null)
        {
            visualRenderers =
                hazardVisual.GetComponentsInChildren<Renderer>(true);
        }
    }

    public void Initialize(
        Bounds floorBounds,
        float duration,
        int damageAmount)
    {
        damage = damageAmount;

        transform.position = new Vector3(
            floorBounds.center.x,
            floorBounds.max.y + 0.02f,
            floorBounds.center.z
        );

        hazardCollider.center = new Vector3(0f, 0.2f, 0f);

        hazardCollider.size = new Vector3(
            floorBounds.size.x,
            0.5f,
            floorBounds.size.z
        );

        if (hazardVisual != null)
        {
            hazardVisual.localPosition =
                new Vector3(0f, 0.03f, 0f);

            hazardVisual.localScale = new Vector3(
                floorBounds.size.x,
                floorBounds.size.z,
                1f
            );
        }

        StartCoroutine(WarningAndActivation(duration));
    }

    private IEnumerator WarningAndActivation(float duration)
    {
        // Durante el aviso el ataque no puede hacer daño.
        hazardCollider.enabled = false;

        float halfBlinkTime =
            warningDuration / (blinkCount * 2f);

        // Parpadeo de aviso.
        for (int i = 0; i < blinkCount; i++)
        {
            SetVisualVisible(true);
            yield return new WaitForSeconds(halfBlinkTime);

            SetVisualVisible(false);
            yield return new WaitForSeconds(halfBlinkTime);
        }

        // Activar visualmente el ataque.
        SetVisualVisible(true);

        // Comienza a hacer daño.
        nextDamageTime = 0f;
        hazardCollider.enabled = true;

        Debug.Log("¡Zona peligrosa activada!");

        // Mantener el ataque activo durante su duración.
        yield return new WaitForSeconds(duration);

        Destroy(gameObject);
    }

    private void SetVisualVisible(bool visible)
    {
        if (visualRenderers == null)
            return;

        foreach (Renderer visualRenderer in visualRenderers)
        {
            visualRenderer.enabled = visible;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (Time.time < nextDamageTime)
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

            nextDamageTime = Time.time + damageInterval;

            Debug.Log("Jugador alcanzado por el ataque de suelo.");
        }
    }
}
