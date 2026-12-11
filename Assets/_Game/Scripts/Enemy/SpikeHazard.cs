using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]
public class SpikeHazard : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform spikeVisual;

    [Header("Spike Dimensions")]
    [SerializeField] private float spikeHeight = 3f;
    [SerializeField] private float spikeWidth = 0.8f;
    [SerializeField] private float spikeDepth = 0.8f;

    [Header("Warning")]
    [SerializeField] private float tipHeight = 0.5f;
    [SerializeField] private float warningRiseDuration = 0.4f;
    [SerializeField] private float warningDuration = 1f;

    [Header("Movement")]
    [SerializeField] private float fullRiseDuration = 0.5f;
    [SerializeField] private float activeDuration = 3f;
    [SerializeField] private float retractDuration = 0.6f;

    [Header("Damage")]
    [SerializeField] private int damage = 1;

    private BoxCollider spikeCollider;
    private bool hasDamagedPlayer;

    private void Awake()
    {
        spikeCollider = GetComponent<BoxCollider>();

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        spikeCollider.isTrigger = true;
        spikeCollider.enabled = false;

        ConfigureCollider();

        // El pincho comienza completamente bajo el suelo.
        spikeVisual.localPosition =
            Vector3.down * spikeHeight;
    }

    private void ConfigureCollider()
    {
        spikeCollider.center = new Vector3(
            0f,
            spikeHeight * 0.5f,
            0f
        );

        spikeCollider.size = new Vector3(
            spikeWidth,
            spikeHeight,
            spikeDepth
        );
    }

    public void Initialize()
    {
        StartCoroutine(SpikeSequence());
    }

    private IEnumerator SpikeSequence()
    {
        // FASE 1: ASOMAR SOLO LA PUNTA.
        yield return MoveSpike(
            -spikeHeight,
            -spikeHeight + tipHeight,
            warningRiseDuration
        );

        // FASE 2: AVISO.
        yield return new WaitForSeconds(warningDuration);

        // FASE 3: SALIR COMPLETAMENTE.
        yield return MoveSpike(
            -spikeHeight + tipHeight,
            0f,
            fullRiseDuration
        );

        // Activar la colisión cuando está completamente fuera.
        hasDamagedPlayer = false;
        spikeCollider.enabled = true;

        Debug.Log("¡Pincho activado!");

        // FASE 4: MANTENER EL PINCHO ACTIVO.
        yield return new WaitForSeconds(activeDuration);

        // FASE 5: DESACTIVAR COLISIÓN Y BAJAR.
        spikeCollider.enabled = false;

        yield return MoveSpike(
            0f,
            -spikeHeight,
            retractDuration
        );

        Destroy(gameObject);
    }

    private IEnumerator MoveSpike(
        float startY,
        float endY,
        float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(timer / duration);
            progress = Mathf.SmoothStep(0f, 1f, progress);

            Vector3 position = spikeVisual.localPosition;

            position.y = Mathf.Lerp(
                startY,
                endY,
                progress
            );

            spikeVisual.localPosition = position;

            yield return null;
        }

        Vector3 finalPosition = spikeVisual.localPosition;
        finalPosition.y = endY;
        spikeVisual.localPosition = finalPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!spikeCollider.enabled ||
            hasDamagedPlayer ||
            !other.CompareTag("Player"))
        {
            return;
        }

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
            hasDamagedPlayer = true;

            Debug.Log("Jugador alcanzado por el pincho.");
        }
    }
}
