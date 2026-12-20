#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Menú: Canvas Revenge > Crear viñetas de la historieta
// Con la escena Historieta abierta, crea una Image a pantalla completa
// por cada sprite "vineta_XX" de Assets/_Game/UI/Historieta y, si en la
// escena hay un HistorietaController, le asigna las viñetas en orden
// (vineta_01, vineta_02...). El orden se puede cambiar después a mano.
public static class CrearVinetasHistorieta
{
    private const string CARPETA = "Assets/_Game/UI/Historieta";

    [MenuItem("Canvas Revenge/Crear viñetas de la historieta")]
    private static void Crear()
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();

        if (canvas == null)
        {
            EditorUtility.DisplayDialog("Historieta",
                "No hi ha cap Canvas a l'escena. Crea'n un primer (UI > Canvas).", "D'acord");
            return;
        }

        List<Sprite> sprites = AssetDatabase.FindAssets("t:Sprite vineta_", new[] { CARPETA })
            .Select(g => AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(g)))
            .Where(s => s != null && s.name.StartsWith("vineta_"))
            .OrderBy(s => s.name)
            .ToList();

        if (sprites.Count == 0)
        {
            EditorUtility.DisplayDialog("Historieta",
                "No trobe cap sprite vineta_XX a " + CARPETA +
                ".\nComprova que són Sprite (2D and UI) i Single.", "D'acord");
            return;
        }

        List<RectTransform> creadas = new List<RectTransform>();

        foreach (Sprite sprite in sprites)
        {
            GameObject go = new GameObject(sprite.name, typeof(RectTransform), typeof(Image));
            Undo.RegisterCreatedObjectUndo(go, "Crear viñetas");
            go.transform.SetParent(canvas.transform, false);

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;

            creadas.Add(rt);
        }

        HistorietaController controlador = Object.FindFirstObjectByType<HistorietaController>();
        string extra = "";

        if (controlador != null)
        {
            SerializedObject so = new SerializedObject(controlador);
            SerializedProperty lista = so.FindProperty("vinetas");
            lista.arraySize = creadas.Count;
            for (int i = 0; i < creadas.Count; i++)
                lista.GetArrayElementAtIndex(i).objectReferenceValue = creadas[i];
            so.ApplyModifiedProperties();
            extra = "\n\nTambé les he posat al HistorietaController, en ordre 01, 02, 03...";
        }

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);

        EditorUtility.DisplayDialog("Historieta",
            "He creat " + creadas.Count + " vinyetes dins del Canvas." + extra +
            "\n\nRecorda guardar l'escena (Ctrl+S).", "D'acord");
    }
}
#endif