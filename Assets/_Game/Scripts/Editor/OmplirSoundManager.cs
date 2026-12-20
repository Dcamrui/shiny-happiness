#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Menú: Canvas Revenge > Omplir SoundManager
// Rellena automáticamente las listas Sonidos y Musicas del prefab
// Assets/_Game/Resources/SoundManager buscando los audios por nombre.
// Se puede ejecutar varias veces: sobrescribe las dos listas.
public static class OmplirSoundManager
{
    private const string RUTA_PREFAB = "Assets/_Game/Resources/SoundManager.prefab";

    // Sonido -> nombres de archivo (sin extensión)
    private static readonly (Sonido sonido, string[] clips)[] EFECTOS =
    {
        (Sonido.Boton,             new[] { "botones", "botones (2)", "botones (3)" }),
        (Sonido.CambiarMenu,       new[] { "cambiar menu" }),
        (Sonido.Salto,             new[] { "salto" }),
        (Sonido.Aterrizar,         new[] { "aterrizar" }),
        (Sonido.DanoJugador,       new[] { "daño_jugador" }),
        (Sonido.UnaVidaRestante,   new[] { "1 vida restante" }),
        (Sonido.JugadorDerrotado,  new[] { "jugador derrotado" }),
        (Sonido.JefeDerrotado,     new[] { "jefe derrotado", "jefe derrotado (2)" }),
        (Sonido.ObjetivoMinijuego, new[] { "objetivo de minijuego alcanzado" }),
        (Sonido.ManzanaAparece,    new[] { "manzana o bola de pinchos apareciendo" }),
        (Sonido.ManzanaChoca,      new[] { "manzana chocando" }),
        (Sonido.BolaPinchosChoca,  new[] { "bola de pinchos chocando" }),
        (Sonido.Aire,              new[] { "aire" }),
        (Sonido.Rayos,             new[] { "rayos" }),
        (Sonido.BarrasAparecen,    new[] { "barras apareciendo" }),
        (Sonido.Drawcia,           new[] { "drawcia (1)", "drawcia (2)", "drawcia (3)" }),
    };

    // Escena -> nombre de archivo de la canción
    private static readonly (string escena, string clip)[] MUSICAS =
    {
        ("Escena inicial", "titulo"),
        ("Historieta",     "intro_resto" ),
        ("MenuPrincipal",  "seleccion_op1"),
        ("Menu ajustes",   "ajustes_op1"),
        ("Jefe 1",         "jefe1_op1"),
        ("Jefe 2",         "jefe2_op1"),
        ("Jefe 3",         "jefe3_op1"),
        ("Victoria",       "victoria"),
        ("VictoriaFinal",  "victoria"),
        ("Derrota",        "derrota"),
        ("Final",          "intro_inicio"),
    };

    [MenuItem("Canvas Revenge/Omplir SoundManager")]
    private static void Omplir()
    {
        GameObject raiz = PrefabUtility.LoadPrefabContents(RUTA_PREFAB);

        if (raiz == null)
        {
            EditorUtility.DisplayDialog("Omplir SoundManager",
                "No trobe " + RUTA_PREFAB, "D'acord");
            return;
        }

        SoundManager manager = raiz.GetComponent<SoundManager>();

        if (manager == null)
        {
            PrefabUtility.UnloadPrefabContents(raiz);
            EditorUtility.DisplayDialog("Omplir SoundManager",
                "El prefab no té el component SoundManager.", "D'acord");
            return;
        }

        Dictionary<string, AudioClip> clipsPorNombre = BuscarClips();
        List<string> noTrobats = new List<string>();

        SerializedObject so = new SerializedObject(manager);

        // ---- Efectos ----
        SerializedProperty sonidos = so.FindProperty("sonidos");
        sonidos.arraySize = EFECTOS.Length;

        for (int i = 0; i < EFECTOS.Length; i++)
        {
            SerializedProperty entrada = sonidos.GetArrayElementAtIndex(i);
            entrada.FindPropertyRelative("sonido").enumValueIndex = (int)EFECTOS[i].sonido;
            entrada.FindPropertyRelative("volumen").floatValue = 1f;

            List<AudioClip> encontrados = new List<AudioClip>();
            foreach (string nombre in EFECTOS[i].clips)
            {
                if (clipsPorNombre.TryGetValue(nombre.ToLowerInvariant(), out AudioClip clip))
                    encontrados.Add(clip);
                else
                    noTrobats.Add(nombre);
            }

            SerializedProperty clips = entrada.FindPropertyRelative("clips");
            clips.arraySize = encontrados.Count;
            for (int c = 0; c < encontrados.Count; c++)
                clips.GetArrayElementAtIndex(c).objectReferenceValue = encontrados[c];
        }

        // ---- Música ----
        SerializedProperty musicas = so.FindProperty("musicas");
        musicas.arraySize = MUSICAS.Length;

        for (int i = 0; i < MUSICAS.Length; i++)
        {
            SerializedProperty entrada = musicas.GetArrayElementAtIndex(i);
            entrada.FindPropertyRelative("escena").stringValue = MUSICAS[i].escena;

            clipsPorNombre.TryGetValue(MUSICAS[i].clip.ToLowerInvariant(), out AudioClip clip);
            entrada.FindPropertyRelative("musica").objectReferenceValue = clip;

            if (clip == null)
                noTrobats.Add(MUSICAS[i].clip);
        }

        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(raiz, RUTA_PREFAB);
        PrefabUtility.UnloadPrefabContents(raiz);

        string missatge = noTrobats.Count == 0
            ? "Fet! Tots els sons i cançons estan assignats."
            : "Fet, però no he trobat aquests àudios dins d'Assets:\n\n- " +
              string.Join("\n- ", noTrobats) +
              "\n\nComprova el nom del fitxer o assigna'ls a mà.";

        EditorUtility.DisplayDialog("Omplir SoundManager", missatge, "D'acord");
    }

    private static Dictionary<string, AudioClip> BuscarClips()
    {
        Dictionary<string, AudioClip> resultado = new Dictionary<string, AudioClip>();

        foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets" }))
        {
            string ruta = AssetDatabase.GUIDToAssetPath(guid);
            string nombre = System.IO.Path.GetFileNameWithoutExtension(ruta).ToLowerInvariant();

            if (!resultado.ContainsKey(nombre))
                resultado[nombre] = AssetDatabase.LoadAssetAtPath<AudioClip>(ruta);
        }

        return resultado;
    }
}
#endif