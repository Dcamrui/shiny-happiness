using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoriaController : MonoBehaviour
{
    [SerializeField] private string escenaMenu = "MenuPrincipal";

    [SerializeField] private string[] escenasNiveles =
    {
        "Jefe 1",
        "Jefe 2",
        "Jefe 3"
    };

    public void Continuar()
    {
        Time.timeScale = 1f;
        TransicionEscenas.Cargar(escenaMenu);
    }

    public void Reintentar()
    {
        int nivelActual = PlayerPrefs.GetInt("NivelActual", 1);

        Time.timeScale = 1f;
        SceneManager.LoadScene(escenasNiveles[nivelActual - 1]);
    }

    public void IrFinal()
    {
        Time.timeScale = 1f;
        TransicionEscenas.Cargar("Final");
    }
}