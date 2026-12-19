using UnityEngine;
using UnityEngine.SceneManagement;

public class InicioController : MonoBehaviour
{
    [SerializeField] private string escenaDestino = "MenuPrincipal";

    public void Comenzar()
    {
        Time.timeScale = 1f;
        TransicionEscenas.Cargar(escenaDestino);
    }
}