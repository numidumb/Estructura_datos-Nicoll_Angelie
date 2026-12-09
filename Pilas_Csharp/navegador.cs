using System;

/// <summary>
/// Simulador de navegación con historial Atrás y Adelante usando dos pilas.
/// La página actual NO pertenece a ninguna pila.
/// </summary>
public class Navegador
{
    private string paginaActual = "google.com";
    private readonly Pila pilaAtras = new Pila();
    private readonly Pila pilaAdelante = new Pila();

    /// <summary>
    /// Visita una dirección nueva: guarda la actual en Atrás y descarta Adelante.
    /// </summary>
    public void VisitarPagina(string direccion)
    {
        if (string.IsNullOrWhiteSpace(direccion))
        {
            Console.WriteLine("La dirección no puede estar vacía.");
            return;
        }

        direccion = direccion.Trim();

        if (direccion.Equals(paginaActual, StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Ya estás en esa página. No se modificó el historial.");
            return;
        }

        pilaAtras.Push(paginaActual);   // La actual pasa a Atrás.
        paginaActual = direccion;       // La nueva es la actual.
        pilaAdelante.Clear();           // Se pierde el historial Adelante.
        Console.WriteLine($"Visitando: {paginaActual}");
    }

    /// <summary>
    /// Retrocede: la actual pasa a Adelante y se recupera la cima de Atrás.
    /// </summary>
    public void Retroceder()
    {
        if (pilaAtras.IsEmpty())
        {
            Console.WriteLine("No hay páginas anteriores.");
            return;
        }

        pilaAdelante.Push(paginaActual);
        string? anterior = pilaAtras.Pop();
        if (anterior != null)
        {
            paginaActual = anterior;
        }
        Console.WriteLine($"Retrocediste a: {paginaActual}");
    }

    /// <summary>
    /// Avanza: la actual pasa a Atrás y se recupera la cima de Adelante.
    /// </summary>
    public void Avanzar()
    {
        if (pilaAdelante.IsEmpty())
        {
            Console.WriteLine("No hay páginas posteriores.");
            return;
        }

        pilaAtras.Push(paginaActual);
        string? siguiente = pilaAdelante.Pop();
        if (siguiente != null)
        {
            paginaActual = siguiente;
        }
        Console.WriteLine($"Avanzaste a: {paginaActual}");
    }

    /// <summary>Muestra la página actual.</summary>
    public void MostrarPaginaActual()
    {
        Console.WriteLine($"\nPÁGINA ACTUAL: {paginaActual}");
    }

    /// <summary>Muestra la pila Atrás (de la cima a la base).</summary>
    public void MostrarHistorialAtras()
    {
        Console.WriteLine("\n--- HISTORIAL ATRÁS ---");
        pilaAtras.Mostrar();
    }

    /// <summary>Muestra la pila Adelante (de la cima a la base).</summary>
    public void MostrarHistorialAdelante()
    {
        Console.WriteLine("\n--- HISTORIAL ADELANTE ---");
        pilaAdelante.Mostrar();
    }

    /// <summary>Informa la cantidad de elementos de ambas pilas.</summary>
    public void ContarPaginas()
    {
        Console.WriteLine($"Atrás: {pilaAtras.Count()} | Adelante: {pilaAdelante.Count()}");
    }

    /// <summary>Vacía ambas pilas sin cambiar la página actual.</summary>
    public void LimpiarHistorial()
    {
        pilaAtras.Clear();
        pilaAdelante.Clear();
        Console.WriteLine($"Historial eliminado. Página actual: {paginaActual}");
    }
}