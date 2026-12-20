using System.Collections;
using UnityEngine;
using TMPro;

// Escena "Historieta": las viñetas aparecen una a una, bajando un poco
// y con fundido. Clic o espacio = mostrar la siguiente ya.
// Al terminar, clic para ir al menú principal.
public class HistorietaController : MonoBehaviour
{
    [Header("Viñetas (en orden de lectura)")]
    [SerializeField] private RectTransform[] vinetas;

    [Header("Animación")]
    [Tooltip("Píxeles desde los que baja cada viñeta.")]
    [SerializeField] private float desplazamiento = 60f;
    [SerializeField] private float duracionAparicion = 0.6f;
    [Tooltip("Segundos entre viñetas si el jugador no pulsa nada.")]
    [SerializeField] private float tiempoEntreVinetas = 1.5f;

    [Header("Final")]
    [SerializeField] private string escenaSiguiente = "MenuPrincipal";
    [Tooltip("Texto tipo 'Pulsa para continuar' (empieza oculto).")]
    [SerializeField] private TMP_Text textoContinuar;

    private CanvasGroup[] grupos;
    private Vector2[] posicionesFinales;
    private int siguiente;
    private float temporizador;
    private bool terminado;
    private bool saliendo;

    private void Start()
    {
        Time.timeScale = 1f;

        grupos = new CanvasGroup[vinetas.Length];
        posicionesFinales = new Vector2[vinetas.Length];

        for (int i = 0; i < vinetas.Length; i++)
        {
            posicionesFinales[i] = vinetas[i].anchoredPosition;

            grupos[i] = vinetas[i].GetComponent<CanvasGroup>();
            if (grupos[i] == null)
                grupos[i] = vinetas[i].gameObject.AddComponent<CanvasGroup>();

            grupos[i].alpha = 0f;
        }

        if (textoContinuar != null)
            textoContinuar.gameObject.SetActive(false);

        // La primera sale casi enseguida.
        temporizador = tiempoEntreVinetas - 0.3f;
    }

    private void Update()
    {
        bool pulsado = Input.GetMouseButtonDown(0) ||
                       Input.GetKeyDown(KeyCode.Space) ||
                       Input.GetKeyDown(KeyCode.Return);

        if (terminado)
        {
            if (pulsado)
                Salir();
            return;
        }

        temporizador += Time.deltaTime;

        if (pulsado || temporizador >= tiempoEntreVinetas)
            MostrarSiguiente();
    }

    private void MostrarSiguiente()
    {
        temporizador = 0f;

        if (siguiente >= vinetas.Length)
        {
            terminado = true;

            if (textoContinuar != null)
                textoContinuar.gameObject.SetActive(true);

            return;
        }

        StartCoroutine(Aparecer(siguiente));
        siguiente++;
    }

    private IEnumerator Aparecer(int i)
    {
        RectTransform vineta = vinetas[i];
        CanvasGroup grupo = grupos[i];
        Vector2 destino = posicionesFinales[i];
        Vector2 origen = destino + Vector2.up * desplazamiento;

        float t = 0f;

        while (t < duracionAparicion)
        {
            t += Time.deltaTime;

            // Ease-out: rápido al principio, suave al final.
            float k = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / duracionAparicion), 3f);

            vineta.anchoredPosition = Vector2.LerpUnclamped(origen, destino, k);
            grupo.alpha = k;

            yield return null;
        }

        vineta.anchoredPosition = destino;
        grupo.alpha = 1f;
    }

    // Para un botón "Saltar" (opcional).
    public void Saltar()
    {
        Salir();
    }

    private void Salir()
    {
        if (saliendo)
            return;

        saliendo = true;
        TransicionEscenas.Cargar(escenaSiguiente);
    }
}
