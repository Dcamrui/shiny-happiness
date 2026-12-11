
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RotatingBarsHazard : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform leftBar;
    [SerializeField] private Transform rightBar;

    [Header("Rising")]
    [SerializeField] private float riseHeight = 1.5f;
    [SerializeField] private float riseDuration = 1.2f;
    [SerializeField] private float barHeight = 0.45f;

    [Header("Extension")]
    [SerializeField] private float extensionDuration = 1.2f;
    [SerializeField] private float halfLength = 5.5f;
    [SerializeField] private float barThickness = 0.25f;
    [SerializeField] private float barDepth = 0.35f;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 360f;
    [SerializeField] private int rotations = 3;

    [Header("Damage")]
    [SerializeField] private int damage = 1;

    private BoxCollider leftCollider;
    private BoxCollider rightCollider;

    private bool playerAlreadyHit;

    private void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        leftCollider = leftBar.GetComponent<BoxCollider>();
        rightCollider = rightBar.GetComponent<BoxCollider>();

        leftCollider.isTrigger = true;
        rightCollider.isTrigger = true;

        // Las barras no hacen daño durante el ascenso
        // ni durante su despliegue.
        leftCollider.enabled = false;
        rightCollider.enabled = false;

        SetBarLength(leftBar, 0.1f, -1f);
        SetBarLength(rightBar, 0.1f, 1f);

        StartCoroutine(AttackSequence());
    }

    private IEnumerator AttackSequence()
    {
        Vector3 finalPosition =
            transform.position + Vector3.up * barHeight;

        Vector3 initialPosition =
            finalPosition - Vector3.up * riseHeight;

        transform.position = initialPosition;

        // FASE 1: ASCENSO
        float timer = 0f;

        while (timer < riseDuration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(
                timer / riseDuration
            );

            transform.position = Vector3.Lerp(
                initialPosition,
                finalPosition,
                progress
            );

            yield return null;
        }

        transform.position = finalPosition;

        // FASE 2: EXTENSIÓN DE LAS BARRAS
        timer = 0f;

        while (timer < extensionDuration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(
                timer / extensionDuration
            );

            float currentLength = Mathf.Lerp(
                0.1f,
                halfLength,
                progress
            );

            SetBarLength(leftBar, currentLength, -1f);
            SetBarLength(rightBar, currentLength, 1f);

            yield return null;
        }

        SetBarLength(leftBar, halfLength, -1f);
        SetBarLength(rightBar, halfLength, 1f);

        // Activar las colisiones cuando las barras
        // están completamente extendidas.
        leftCollider.enabled = true;
        rightCollider.enabled = true;

        // FASE 3: ROTACIÓN
        float totalRotation = rotations * 360f;
        float rotated = 0f;

        while (rotated < totalRotation)
        {
            float rotationStep = Mathf.Min(
                rotationSpeed * Time.deltaTime,
                totalRotation - rotated
            );

            transform.Rotate(
                Vector3.up,
                rotationStep,
                Space.World
            );

            rotated += rotationStep;

            yield return null;
        }

        // Finalizar el ataque.
        Destroy(gameObject);
    }

    private void SetBarLength(
        Transform bar,
        float length,
        float direction)
    {
        bar.localScale = new Vector3(
            length,
            barThickness,
            barDepth
        );

        bar.localPosition = new Vector3(
            direction * length * 0.5f,
            0f,
            0f
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (playerAlreadyHit || !other.CompareTag("Player"))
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
            playerAlreadyHit = true;

            Debug.Log("Jugador alcanzado por las barras giratorias.");
        }
    }
}
