using UnityEngine;
using UnityEngine.SceneManagement;

public class DerrotaController : MonoBehaviour
{
    [SerializeField] private string escenaMenu = "MenuPrincipal";

    [SerializeField] private string[] escenasNiveles =
    {
        "Jefe 1",
        "Jefe 2",
        "Jefe 3"
    };

    public void Reintentar()
    {
        int nivelActual = PlayerPrefs.GetInt("NivelActual", 1);

        Time.timeScale = 1f;
        SceneManager.LoadScene(escenasNiveles[nivelActual - 1]);
    }

    public void Salir()
    {
        Time.timeScale = 1f;
        TransicionEscenas.Cargar(escenaMenu);
    }
}