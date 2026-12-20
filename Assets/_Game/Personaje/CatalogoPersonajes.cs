using UnityEngine;

// Lista de aspectos de Chilly que se pueden elegir en el menú principal.
// Crear con: clic derecho en Assets/_Game/Resources >
// Create > Canvas Revenge > Catálogo de personajes
// (el archivo se tiene que llamar exactamente "CatalogoPersonajes").
[CreateAssetMenu(
    fileName = "CatalogoPersonajes",
    menuName = "Canvas Revenge/Catálogo de personajes")]
public class CatalogoPersonajes : ScriptableObject
{
    [System.Serializable]
    public class Personaje
    {
        public string nombre = "Chilly";

        [Tooltip("Imagen para el menú, la victoria y la derrota.")]
        public Sprite sprite;

        [Tooltip("Opcional: textura del modelo 3D en los niveles.")]
        public Texture textura3D;
    }

    public Personaje[] personajes;
}
