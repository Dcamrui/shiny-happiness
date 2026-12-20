using UnityEngine;

// Se añade a un prefab (manzana, aire, rayo, barras, pinchos...)
// para que suene cuando aparece en la escena.
public class SonidoAlAparecer : MonoBehaviour
{
    [SerializeField] private Sonido sonido;

    [Tooltip("1 = suena siempre. 0.3 = suena 3 de cada 10 veces.")]
    [SerializeField, Range(0f, 1f)] private float probabilidad = 1f;

    private void Start()
    {
        if (Random.value <= probabilidad)
            SoundManager.Reproducir(sonido);
    }
}
