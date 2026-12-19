using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AjustesController : MonoBehaviour
{
    [SerializeField] private Slider sliderVolumen;

    private const string CLAVE_VOLUMEN = "VolumenJuego";
    private const string CLAVE_PROGRESO = "NivelDesbloqueado";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CargarVolumen()
    {
        AudioListener.volume = PlayerPrefs.GetFloat(CLAVE_VOLUMEN, 1f);
    }

    private void Start()
    {
        float volumen = PlayerPrefs.GetFloat(CLAVE_VOLUMEN, 1f);

        sliderVolumen.SetValueWithoutNotify(volumen);
        AudioListener.volume = volumen;

        sliderVolumen.onValueChanged.AddListener(CambiarVolumen);
    }

    public void CambiarVolumen(float volumen)
    {
        AudioListener.volume = volumen;

        PlayerPrefs.SetFloat(CLAVE_VOLUMEN, volumen);
        PlayerPrefs.Save();
    }

    public void BorrarPartida()
    {
        PlayerPrefs.SetInt(CLAVE_PROGRESO, 1);
        PlayerPrefs.Save();

        Debug.Log("Progreso de la partida eliminado.");
    }

    public void Volver()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}