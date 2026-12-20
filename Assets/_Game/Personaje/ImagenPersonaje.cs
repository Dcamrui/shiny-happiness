using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Victoria, derrota, victoria final...: pone en una Image el sprite
// del personaje que ha elegido el jugador.
[RequireComponent(typeof(Image))]
public class ImagenPersonaje : MonoBehaviour
{
    [Tooltip("Opcional: texto donde poner el nombre del personaje.")]
    [SerializeField] private TMP_Text textoNombre;

    private void Start()
    {
        CatalogoPersonajes.Personaje datos = PersonajeActual.Datos;

        if (datos == null)
            return;

        Image imagen = GetComponent<Image>();
        imagen.preserveAspect = true;

        if (datos.sprite != null)
            imagen.sprite = datos.sprite;

        if (textoNombre != null)
            textoNombre.text = datos.nombre;
    }
}
