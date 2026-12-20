using UnityEngine;

// Opcional, en los niveles: cambia la textura del modelo 3D de Chilly
// por la del personaje elegido (si en el catálogo tiene textura3D).
public class AspectoPersonaje3D : MonoBehaviour
{
    [SerializeField] private Renderer rendererChilly;

    private void Start()
    {
        if (rendererChilly == null)
            rendererChilly = GetComponentInChildren<Renderer>();

        CatalogoPersonajes.Personaje datos = PersonajeActual.Datos;

        if (rendererChilly == null || datos == null || datos.textura3D == null)
            return;

        Material material = rendererChilly.sharedMaterial;

        string propiedad =
            material.HasProperty("_BaseMap") ? "_BaseMap" :
            material.HasProperty("_MainTex") ? "_MainTex" : null;

        if (propiedad == null)
            return;

        MaterialPropertyBlock bloque = new MaterialPropertyBlock();
        rendererChilly.GetPropertyBlock(bloque);
        bloque.SetTexture(propiedad, datos.textura3D);
        rendererChilly.SetPropertyBlock(bloque);
    }
}
