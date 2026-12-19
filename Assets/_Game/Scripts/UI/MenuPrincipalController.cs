using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuPrincipalController : MonoBehaviour
{
    [Header("Botones de los niveles")]
    [SerializeField] private Button[] botonesNiveles;

    [Header("Imagenes")]
    [SerializeField] private Sprite[] imagenesNiveles;
    [SerializeField] private Sprite imagenBloqueado;

    [Header("Escenas de niveles")]
    [SerializeField] private string[] escenasNiveles =
    {
        "Jefe 1",
        "Jefe 2",
        "Jefe 3"
    };

    [Header("Otras escenas")]
    [SerializeField] private string escenaInicio = "Escena inicial";
    [SerializeField] private string escenaAjustes = "Menu ajustes";

    private const string CLAVE_PROGRESO = "NivelDesbloqueado";

    private void Start()
    {
        int nivelDesbloqueado = PlayerPrefs.GetInt(CLAVE_PROGRESO, 1);

        for (int i = 0; i < botonesNiveles.Length; i++)
        {
            int indice = i;

            bool desbloqueado = (i + 1 <= nivelDesbloqueado);

            botonesNiveles[i].image.sprite = desbloqueado
                ? imagenesNiveles[i]
                : imagenBloqueado;

            botonesNiveles[i].interactable = desbloqueado;

            botonesNiveles[i].onClick.AddListener(
                () => AbrirNivel(indice)
            );
        }
    }

    private void AbrirNivel(int indice)
    {
        int nivelDesbloqueado = PlayerPrefs.GetInt(CLAVE_PROGRESO, 1);

        if (indice + 1 > nivelDesbloqueado)
            return;

        PlayerPrefs.SetInt("NivelActual", indice + 1);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        TransicionEscenas.Cargar(escenasNiveles[indice]);
    }

    public void AbrirAjustes()
    {
        SceneManager.LoadScene(escenaAjustes);
    }

    public void VolverInicio()
    {
        SceneManager.LoadScene(escenaInicio);
    }
}