using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Arena Bounds")]
    [SerializeField] private float minX = -5.5f;
    [SerializeField] private float maxX = 5.5f;
    [SerializeField] private float minZ = -3f;
    [SerializeField] private float maxZ = 3f;

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = -20f;

    [Header("Sonido")]
    [Tooltip("Segundos en el aire para que suene el aterrizaje.")]
    [SerializeField] private float tiempoMinimoEnAire = 0.2f;

    private CharacterController controller;
    private float verticalVelocity;
    private float tiempoEnAire;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        bool grounded = controller.isGrounded;

        // Sonido de aterrizaje después de un salto o una caída.
        if (grounded)
        {
            if (tiempoEnAire >= tiempoMinimoEnAire)
                SoundManager.Reproducir(Sonido.Aterrizar);

            tiempoEnAire = 0f;
        }
        else
        {
            tiempoEnAire += Time.deltaTime;
        }

        if (grounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (grounded && Input.GetKeyDown(KeyCode.Space))
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            SoundManager.Reproducir(Sonido.Salto);
        }

        verticalVelocity += gravity * Time.deltaTime;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 inputDirection = new Vector3(horizontal, 0f, vertical).normalized;

        Vector3 forward = cameraTransform != null
            ? cameraTransform.forward
            : Vector3.forward;

        Vector3 right = cameraTransform != null
            ? cameraTransform.right
            : Vector3.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 movementDirection =
            forward * inputDirection.z +
            right * inputDirection.x;

        Vector3 horizontalMovement = movementDirection * moveSpeed;

        Vector3 velocity = horizontalMovement + Vector3.up * verticalVelocity;

        Vector3 currentPosition = transform.position;
        Vector3 targetPosition = currentPosition + velocity * Time.deltaTime;

        targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
        targetPosition.z = Mathf.Clamp(targetPosition.z, minZ, maxZ);

        controller.Move(targetPosition - currentPosition);
    }
}
