using UnityEngine;
using UnityEngine.SceneManagement;

public class PausaController : MonoBehaviour
{
    [SerializeField] private GameObject panelPausa;
    [SerializeField] private GameObject botonPausa;

    private bool pausado;
    private float escalaAnterior = 1f;

    private void Start()
    {
        panelPausa.SetActive(false);
    }

    private void Update()
    {
        botonPausa.SetActive(!pausado && Time.timeScale > 0f);
    }

    public void AbrirPausa()
    {
        if (pausado || Time.timeScale <= 0f)
            return;

        escalaAnterior = Time.timeScale;

        pausado = true;
        Time.timeScale = 0f;

        panelPausa.SetActive(true);
        botonPausa.SetActive(false);
    }

    public void Reanudar()
    {
        pausado = false;

        panelPausa.SetActive(false);
        Time.timeScale = escalaAnterior;

        botonPausa.SetActive(true);
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Salir()
    {
        Time.timeScale = 1f;
        TransicionEscenas.Cargar("MenuPrincipal");
    }
}