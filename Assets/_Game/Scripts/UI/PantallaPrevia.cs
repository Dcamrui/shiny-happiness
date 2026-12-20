using UnityEngine;

// Muestra una imagen a pantalla completa al entrar en la escena
// (por ejemplo "Gracias") y, tras unos segundos o al hacer clic /
// pulsar Espacio o Enter, se desvanece y deja ver lo que hay debajo.
// Ponlo en una Image que sea el ÚLTIMO hijo del Canvas.
[RequireComponent(typeof(RectTransform))]
public class PantallaPrevia : MonoBehaviour
{
    [SerializeField] private float duracionEntrada = 0.6f;
    [SerializeField] private float tiempoVisible = 4f;   // 0 = solo con clic
    [SerializeField] private float duracionSalida = 0.8f;
    [SerializeField] private bool permitirSaltar = true;

    private CanvasGroup grupo;
    private float t;
    private bool saliendo;
    private float tSalida;

    private void Awake()
    {
        grupo = GetComponent<CanvasGroup>();
        if (grupo == null) grupo = gameObject.AddComponent<CanvasGroup>();
        grupo.alpha = 0f;
        grupo.blocksRaycasts = true;   // tapa lo de debajo mientras se ve
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;

        if (!saliendo)
        {
            t += dt;
            grupo.alpha = Mathf.Clamp01(t / Mathf.Max(0.01f, duracionEntrada));

            bool pulsado = permitirSaltar && t > duracionEntrada &&
                           (Input.GetMouseButtonDown(0) ||
                            Input.GetKeyDown(KeyCode.Space) ||
                            Input.GetKeyDown(KeyCode.Return));

            bool tiempoAcabado = tiempoVisible > 0f && t >= duracionEntrada + tiempoVisible;

            if (pulsado || tiempoAcabado)
            {
                saliendo = true;
                tSalida = 0f;
            }
        }
        else
        {
            tSalida += dt;
            grupo.alpha = 1f - Mathf.Clamp01(tSalida / Mathf.Max(0.01f, duracionSalida));

            if (tSalida >= duracionSalida)
            {
                grupo.blocksRaycasts = false;
                gameObject.SetActive(false);
            }
        }
    }
}
