using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class TransicionEscenas : MonoBehaviour
{
    private static bool enTransicion = false;
    private Image imagenNegra;
    private float duracion = 0.5f;

    public static void Cargar(string nombreEscena)
    {
        if (enTransicion) return;

        if (!Application.CanStreamedLevelBeLoaded(nombreEscena))
        {
            Debug.LogError("No se encuentra la escena: " + nombreEscena);
            return;
        }

        enTransicion = true;

        GameObject objeto = new GameObject("TransicionEscenas");

        DontDestroyOnLoad(objeto);

        TransicionEscenas transicion =
            objeto.AddComponent<TransicionEscenas>();

        transicion.CrearCanvas();

        transicion.StartCoroutine(
            transicion.RealizarTransicion(nombreEscena));
    }

    private void CrearCanvas()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32767;

        gameObject.AddComponent<GraphicRaycaster>();

        GameObject panel = new GameObject("FundidoNegro");

        panel.transform.SetParent(transform, false);

        imagenNegra = panel.AddComponent<Image>();
        imagenNegra.color = new Color(0, 0, 0, 0);

        RectTransform rect = imagenNegra.rectTransform;

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private IEnumerator RealizarTransicion(string nombreEscena)
    {
        yield return Fundido(0f, 1f);

        yield return SceneManager.LoadSceneAsync(nombreEscena);

        yield return Fundido(1f, 0f);

        enTransicion = false;

        Destroy(gameObject);
    }

    private IEnumerator Fundido(float inicio, float fin)
    {
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;

            float alpha = Mathf.Lerp(
                inicio, fin, tiempo / duracion);

            imagenNegra.color = new Color(0, 0, 0, alpha);

            yield return null;
        }

        imagenNegra.color = new Color(0, 0, 0, fin);
    }
}