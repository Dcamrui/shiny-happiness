using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Lista de todos los sonidos del juego.
// En el prefab SoundManager se asigna uno o varios clips a cada uno.
public enum Sonido
{
    Boton,
    CambiarMenu,
    Salto,
    Aterrizar,
    DanoJugador,
    UnaVidaRestante,
    JugadorDerrotado,
    JefeDerrotado,
    ObjetivoMinijuego,
    ManzanaAparece,
    ManzanaChoca,
    BolaPinchosChoca,
    Aire,
    Rayos,
    BarrasAparecen,
    Drawcia
}

// Gestor de audio único para todo el juego.
// Se crea solo al arrancar (desde Resources/SoundManager) y sobrevive
// a los cambios de escena. El volumen general ya lo controla
// AjustesController mediante AudioListener.volume.
public class SoundManager : MonoBehaviour
{
    [System.Serializable]
    public class EntradaSonido
    {
        public Sonido sonido;
        public AudioClip[] clips;
        [Range(0f, 1f)] public float volumen = 1f;
    }

    [System.Serializable]
    public class MusicaEscena
    {
        public string escena;
        public AudioClip musica;
    }

    [Header("Efectos")]
    [SerializeField] private EntradaSonido[] sonidos;

    [Header("Música (opcional)")]
    [SerializeField] private MusicaEscena[] musicas;
    [SerializeField, Range(0f, 1f)] private float volumenMusica = 0.5f;

    [Header("Automático")]
    [SerializeField] private bool sonidoEnTodosLosBotones = true;
    [SerializeField] private bool sonidoAlCambiarEscena = true;

    private static SoundManager instancia;

    private AudioSource fuenteEfectos;
    private AudioSource fuenteMusica;
    private readonly Dictionary<Sonido, EntradaSonido> tabla =
        new Dictionary<Sonido, EntradaSonido>();
    private bool primeraEscena = true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CrearAutomaticamente()
    {
        if (instancia != null)
            return;

        SoundManager prefab = Resources.Load<SoundManager>("SoundManager");

        if (prefab == null)
        {
            Debug.LogWarning(
                "SoundManager: no se encuentra el prefab en " +
                "Assets/_Game/Resources/SoundManager.prefab");
            return;
        }

        Instantiate(prefab).name = "SoundManager";
    }

    private void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);

        fuenteEfectos = gameObject.AddComponent<AudioSource>();
        fuenteEfectos.playOnAwake = false;

        fuenteMusica = gameObject.AddComponent<AudioSource>();
        fuenteMusica.playOnAwake = false;
        fuenteMusica.loop = true;
        fuenteMusica.volume = volumenMusica;

        tabla.Clear();
        if (sonidos != null)
        {
            foreach (EntradaSonido entrada in sonidos)
                tabla[entrada.sonido] = entrada;
        }

        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private void OnDestroy()
    {
        if (instancia == this)
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            instancia = null;
        }
    }

    // --------------------------------------------------
    // API PÚBLICA: SoundManager.Reproducir(Sonido.Salto);
    // --------------------------------------------------

    public static void Reproducir(Sonido sonido)
    {
        if (instancia != null)
            instancia.ReproducirInterno(sonido);
    }

    private void ReproducirInterno(Sonido sonido)
    {
        if (!tabla.TryGetValue(sonido, out EntradaSonido entrada))
            return;

        if (entrada.clips == null || entrada.clips.Length == 0)
            return;

        AudioClip clip = entrada.clips[Random.Range(0, entrada.clips.Length)];

        if (clip != null)
            fuenteEfectos.PlayOneShot(clip, entrada.volumen);
    }

    // --------------------------------------------------
    // CAMBIO DE ESCENA
    // --------------------------------------------------

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        if (sonidoAlCambiarEscena && !primeraEscena)
            Reproducir(Sonido.CambiarMenu);

        primeraEscena = false;

        if (sonidoEnTodosLosBotones)
            AnadirSonidoABotones();

        CambiarMusica(escena.name);
    }

    private void AnadirSonidoABotones()
    {
        Button[] botones = FindObjectsByType<Button>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None);

        foreach (Button boton in botones)
            boton.onClick.AddListener(() => Reproducir(Sonido.Boton));
    }

    private void CambiarMusica(string nombreEscena)
    {
        AudioClip nueva = null;

        if (musicas != null)
        {
            foreach (MusicaEscena m in musicas)
            {
                if (m.escena == nombreEscena)
                {
                    nueva = m.musica;
                    break;
                }
            }
        }

        if (nueva == null)
        {
            fuenteMusica.Stop();
            fuenteMusica.clip = null;
            return;
        }

        if (fuenteMusica.clip == nueva && fuenteMusica.isPlaying)
            return;

        fuenteMusica.clip = nueva;
        fuenteMusica.Play();
    }
}
