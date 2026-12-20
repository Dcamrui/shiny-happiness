using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Mini animación del Chilly en las pantallas de Victoria y Derrota.
// Va en el mismo objeto que ImagenPersonaje: anima el sprite que haya,
// así que siempre usa el color de personalización elegido.
// Funciona con tiempo real (no le afecta Time.timeScale).
[RequireComponent(typeof(RectTransform))]
public class AnimacionChilly : MonoBehaviour
{
    public enum TipoAnimacion { Victoria, Derrota }

    [SerializeField] private TipoAnimacion tipo = TipoAnimacion.Victoria;

    [Header("Estrellas (opcional, p. ej. vida_llena)")]
    [SerializeField] private Sprite estrella;
    [SerializeField] private float tamanoEstrella = 40f;

    [Header("Victoria")]
    [SerializeField] private float duracionSalto = 0.9f;
    [SerializeField] private float alturaSalto = 0.35f;     // proporción de la altura del Chilly
    [SerializeField] private int vueltaCadaNSaltos = 3;      // 0 = nunca da la vuelta
    [SerializeField] private int estrellasPorAterrizaje = 5;

    [Header("Derrota")]
    [SerializeField] private float alturaCaida = 1.2f;       // proporción de la altura del Chilly
    [SerializeField] private float duracionCaida = 0.5f;
    [SerializeField] private float inclinacion = -14f;
    [SerializeField] private Color colorDerrota = new Color(0.75f, 0.8f, 1f, 1f);
    [SerializeField] private int estrellasMareo = 3;

    private RectTransform rt;
    private Image imagen;
    private Vector2 posBase;
    private Vector3 escalaBase;
    private Color colorBase;
    private float altura;
    private float tiempo;
    private int ultimoSalto = -1;
    private bool listo;

    private readonly List<RectTransform> estrellasMareoRT = new List<RectTransform>();

    private class Particula
    {
        public RectTransform rt;
        public Image img;
        public Vector2 velocidad;
        public float vida;
        public float giro;
    }
    private readonly List<Particula> particulas = new List<Particula>();

    private void Start()
    {
        rt = GetComponent<RectTransform>();
        imagen = GetComponent<Image>();
        posBase = rt.anchoredPosition;
        escalaBase = rt.localScale;
        colorBase = imagen != null ? imagen.color : Color.white;
        altura = Mathf.Max(50f, rt.rect.height);
        tiempo = 0f;
        listo = true;

        if (tipo == TipoAnimacion.Derrota && estrella != null)
        {
            for (int i = 0; i < estrellasMareo; i++)
                estrellasMareoRT.Add(CrearEstrella(tamanoEstrella * 0.7f).rectTransform);
        }
    }

    private void Update()
    {
        if (!listo) return;

        float dt = Time.unscaledDeltaTime;
        tiempo += dt;

        if (tipo == TipoAnimacion.Victoria) AnimarVictoria();
        else AnimarDerrota();

        ActualizarParticulas(dt);
    }

    // --------------------------------------------------
    // VICTORIA: saltitos con estiramiento, voltereta y estrellas
    // --------------------------------------------------
    private void AnimarVictoria()
    {
        int salto = Mathf.FloorToInt(tiempo / duracionSalto);
        float p = (tiempo % duracionSalto) / duracionSalto;

        float y = 0f, sx = 1f, sy = 1f, rot = 0f;
        const float aire = 0.7f;

        if (p < aire)
        {
            float q = p / aire;
            y = alturaSalto * altura * 4f * q * (1f - q);
            float estirar = Mathf.Sin(q * Mathf.PI) * 0.08f;
            sx = 1f - estirar;
            sy = 1f + estirar;

            if (vueltaCadaNSaltos > 0 && salto % vueltaCadaNSaltos == vueltaCadaNSaltos - 1)
                rot = -360f * Mathf.SmoothStep(0f, 1f, q);
        }
        else
        {
            float r = (p - aire) / (1f - aire);
            float aplastar = Mathf.Sin(r * Mathf.PI) * 0.18f;
            sx = 1f + aplastar;
            sy = 1f - aplastar;

            if (salto != ultimoSalto)
            {
                ultimoSalto = salto;
                LanzarEstrellas();
            }
        }

        rt.anchoredPosition = posBase + new Vector2(0f, y);
        rt.localScale = new Vector3(escalaBase.x * sx, escalaBase.y * sy, escalaBase.z);
        rt.localEulerAngles = new Vector3(0f, 0f, rot);
    }

    private void LanzarEstrellas()
    {
        if (estrella == null) return;

        for (int i = 0; i < estrellasPorAterrizaje; i++)
        {
            Image img = CrearEstrella(tamanoEstrella * Random.Range(0.6f, 1f));
            float ang = Random.Range(20f, 160f) * Mathf.Deg2Rad;
            float vel = Random.Range(250f, 450f);

            img.rectTransform.anchoredPosition = posBase + new Vector2(0f, -altura * 0.35f);

            particulas.Add(new Particula
            {
                rt = img.rectTransform,
                img = img,
                velocidad = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * vel,
                vida = 0.8f,
                giro = Random.Range(-360f, 360f)
            });
        }
    }

    private void ActualizarParticulas(float dt)
    {
        for (int i = particulas.Count - 1; i >= 0; i--)
        {
            Particula pa = particulas[i];
            pa.vida -= dt;

            if (pa.vida <= 0f)
            {
                Destroy(pa.rt.gameObject);
                particulas.RemoveAt(i);
                continue;
            }

            pa.velocidad += new Vector2(0f, -900f) * dt;
            pa.rt.anchoredPosition += pa.velocidad * dt;
            pa.rt.localEulerAngles += new Vector3(0f, 0f, pa.giro * dt);

            Color c = pa.img.color;
            c.a = Mathf.Clamp01(pa.vida / 0.4f);
            pa.img.color = c;
        }
    }

    // --------------------------------------------------
    // DERROTA: cae, se aplasta, se queda torcido, triste y mareado
    // --------------------------------------------------
    private void AnimarDerrota()
    {
        float y = 0f, sx = 1f, sy = 1f, rot = 0f, x = 0f;
        float t = tiempo;
        float rebote = 0.35f;

        if (t < duracionCaida)
        {
            float q = t / duracionCaida;
            y = alturaCaida * altura * (1f - q * q);
        }
        else if (t < duracionCaida + rebote)
        {
            float r = (t - duracionCaida) / rebote;
            float aplastar = Mathf.Sin(r * Mathf.PI) * 0.28f;
            sx = 1f + aplastar;
            sy = 1f - aplastar;
        }
        else
        {
            float l = t - duracionCaida - rebote;

            // Se va inclinando poco a poco.
            rot = inclinacion * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(l / 0.6f));

            // Respiración triste.
            float resp = 0.5f - 0.5f * Mathf.Cos(l * Mathf.PI * 2f / 2.2f);
            sy = 1f - 0.05f * resp;
            sx = 1f + 0.03f * resp;

            // Escalofrío cada 2.5 s.
            float ciclo = l % 2.5f;
            if (ciclo < 0.3f)
                x = Mathf.Sin(ciclo * 70f) * 6f * (1f - ciclo / 0.3f);
        }

        // Se vuelve un poco más frío/apagado.
        if (imagen != null)
        {
            float k = Mathf.Clamp01((t - duracionCaida) / 0.8f);
            imagen.color = Color.Lerp(colorBase, colorBase * colorDerrota, k);
        }

        rt.anchoredPosition = posBase + new Vector2(x, y);
        rt.localScale = new Vector3(escalaBase.x * sx, escalaBase.y * sy, escalaBase.z);
        rt.localEulerAngles = new Vector3(0f, 0f, rot);

        // Estrellas de mareo girando sobre la cabeza.
        bool visibles = t > duracionCaida + rebote;
        for (int i = 0; i < estrellasMareoRT.Count; i++)
        {
            RectTransform e = estrellasMareoRT[i];
            e.gameObject.SetActive(visibles);
            if (!visibles) continue;

            float a = tiempo * 3f + i * Mathf.PI * 2f / estrellasMareoRT.Count;
            Vector2 centro = posBase + new Vector2(0f, altura * 0.5f);
            e.anchoredPosition = centro + new Vector2(Mathf.Cos(a) * altura * 0.3f, Mathf.Sin(a) * altura * 0.08f);
            e.localEulerAngles = new Vector3(0f, 0f, tiempo * 200f);
        }
    }

    // --------------------------------------------------
    // UTILIDADES
    // --------------------------------------------------
    private Image CrearEstrella(float tamano)
    {
        GameObject go = new GameObject("EstrellaChilly", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(rt.parent, false);
        go.transform.SetSiblingIndex(rt.GetSiblingIndex() + 1);

        RectTransform ert = go.GetComponent<RectTransform>();
        ert.anchorMin = rt.anchorMin;
        ert.anchorMax = rt.anchorMax;
        ert.pivot = new Vector2(0.5f, 0.5f);
        ert.sizeDelta = new Vector2(tamano, tamano);
        ert.anchoredPosition = posBase;

        Image img = go.GetComponent<Image>();
        img.sprite = estrella;
        img.preserveAspect = true;
        img.raycastTarget = false;
        return img;
    }

    private void OnDisable()
    {
        if (!listo) return;
        rt.anchoredPosition = posBase;
        rt.localScale = escalaBase;
        rt.localEulerAngles = Vector3.zero;
        if (imagen != null) imagen.color = colorBase;
    }
}
