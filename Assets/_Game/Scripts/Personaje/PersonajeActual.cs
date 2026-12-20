using System;
using UnityEngine;

// Guarda qué aspecto de Chilly ha elegido el jugador (en PlayerPrefs)
// y da acceso a sus datos desde cualquier escena.
public static class PersonajeActual
{
    private const string CLAVE = "PersonajeSeleccionado";

    private static CatalogoPersonajes catalogo;

    public static event Action AlCambiar;

    public static CatalogoPersonajes Catalogo
    {
        get
        {
            if (catalogo == null)
                catalogo = Resources.Load<CatalogoPersonajes>("CatalogoPersonajes");

            return catalogo;
        }
    }

    public static int Cantidad =>
        Catalogo != null && Catalogo.personajes != null
            ? Catalogo.personajes.Length
            : 0;

    public static int Indice
    {
        get
        {
            int cantidad = Cantidad;

            if (cantidad == 0)
                return 0;

            return Mathf.Clamp(PlayerPrefs.GetInt(CLAVE, 0), 0, cantidad - 1);
        }
    }

    public static CatalogoPersonajes.Personaje Datos =>
        Cantidad == 0 ? null : Catalogo.personajes[Indice];

    public static void Seleccionar(int indice)
    {
        int cantidad = Cantidad;

        if (cantidad == 0)
            return;

        // Dar la vuelta: después del último vuelve al primero.
        indice = ((indice % cantidad) + cantidad) % cantidad;

        PlayerPrefs.SetInt(CLAVE, indice);
        PlayerPrefs.Save();

        AlCambiar?.Invoke();
    }

    public static void Siguiente() => Seleccionar(Indice + 1);

    public static void Anterior() => Seleccionar(Indice - 1);
}
