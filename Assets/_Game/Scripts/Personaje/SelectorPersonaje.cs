using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Menú principal (esquina superior derecha): muestra el sprite y el
// nombre del personaje elegido. Al pulsar el sprite pasa al siguiente.
public class SelectorPersonaje : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Image imagenPersonaje;
    [SerializeField] private TMP_Text textoNombre;

    [Tooltip("Botón que cambia al siguiente. Si está vacío, usa el Button de este objeto.")]
    [SerializeField] private Button botonSiguiente;

    [Tooltip("Opcional: botón para volver al anterior.")]
    [SerializeField] private Button botonAnterior;

    [Header("Animación al cambiar")]
    [SerializeField] private float escalaRebote = 1.15f;
    [SerializeField] private float duracionRebote = 0.15f;

    private Vector3 escalaOriginal;

    private void Awake()
    {
        if (botonSiguiente == null)
            botonSiguiente = GetComponent<Button>();

        if (imagenPersonaje != null)
        {
            escalaOriginal = imagenPersonaje.transform.localScale;
            imagenPersonaje.preserveAspect = true;
        }
    }

    private void OnEnable()
    {
        if (botonSiguiente != null)
            botonSiguiente.onClick.AddListener(PersonajeActual.Siguiente);

        if (botonAnterior != null)
            botonAnterior.onClick.AddListener(PersonajeActual.Anterior);

        PersonajeActual.AlCambiar += AlCambiarPersonaje;

        Actualizar();
    }

    private void OnDisable()
    {
        if (botonSiguiente != null)
            botonSiguiente.onClick.RemoveListener(PersonajeActual.Siguiente);

        if (botonAnterior != null)
            botonAnterior.onClick.RemoveListener(PersonajeActual.Anterior);

        PersonajeActual.AlCambiar -= AlCambiarPersonaje;
    }

    private void AlCambiarPersonaje()
    {
        Actualizar();

        if (imagenPersonaje != null && isActiveAndEnabled)
        {
            StopAllCoroutines();
            StartCoroutine(Rebote());
        }
    }

    private void Actualizar()
    {
        CatalogoPersonajes.Personaje datos = PersonajeActual.Datos;

        if (datos == null)
        {
            Debug.LogWarning(
                "SelectorPersonaje: falta Assets/_Game/Resources/CatalogoPersonajes " +
                "o no tiene personajes.");
            return;
        }

        if (imagenPersonaje != null && datos.sprite != null)
            imagenPersonaje.sprite = datos.sprite;

        if (textoNombre != null)
            textoNombre.text = datos.nombre;
    }

    private IEnumerator Rebote()
    {
        Transform t = imagenPersonaje.transform;
        float tiempo = 0f;

        while (tiempo < duracionRebote)
        {
            tiempo += Time.unscaledDeltaTime;

            // Sube y baja: 0 -> 1 -> 0
            float k = Mathf.Sin(Mathf.Clamp01(tiempo / duracionRebote) * Mathf.PI);
            t.localScale = escalaOriginal * Mathf.Lerp(1f, escalaRebote, k);

            yield return null;
        }

        t.localScale = escalaOriginal;
    }
}
