using UnityEngine;

public class TextureSwitcher : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Renderer targetRenderer;

    [Header("Textures")]
    [SerializeField] private Texture texture1;
    [SerializeField] private Texture texture2;

    [Header("Settings")]
    [SerializeField] private float switchInterval = 0.3f;

    private float timer;
    private bool usingTexture1 = true;

    private MaterialPropertyBlock propertyBlock;
    private int texturePropertyID;

    private void Start()
    {
        if (targetRenderer == null)
        {
            Debug.LogError("TextureSwitcher: falta asignar Renderer.");
            enabled = false;
            return;
        }

        Material material = targetRenderer.sharedMaterial;

        if (material.HasProperty("_MainTex"))
        {
            texturePropertyID = Shader.PropertyToID("_MainTex");
        }
        else if (material.HasProperty("_BaseMap"))
        {
            texturePropertyID = Shader.PropertyToID("_BaseMap");
        }
        else
        {
            Debug.LogError("El material no tiene una propiedad de textura compatible.");
            enabled = false;
            return;
        }

        propertyBlock = new MaterialPropertyBlock();

        ApplyTexture(texture1);
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= switchInterval)
        {
            timer = 0f;
            usingTexture1 = !usingTexture1;

            ApplyTexture(usingTexture1 ? texture1 : texture2);
        }
    }

    private void ApplyTexture(Texture texture)
    {
        if (texture == null)
            return;

        targetRenderer.GetPropertyBlock(propertyBlock);

        propertyBlock.SetTexture(texturePropertyID, texture);

        targetRenderer.SetPropertyBlock(propertyBlock);
    }
}
