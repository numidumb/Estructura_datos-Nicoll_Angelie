using System;

/// <summary>
/// Administra las solicitudes de impresión y sus estadísticas.
/// Encapsula la cola: Program solo conoce este gestor.
/// </summary>
public class GestorImpresion
{
    private readonly ColaImpresion pendientes = new ColaImpresion();
    private int siguienteCodigo = 1;
    private int trabajosImpresos = 0;
    private int paginasImpresas = 0;

    /// <summary>Genera el código consecutivo y encola la solicitud.</summary>
    public void RegistrarTrabajo(string usuario, string documento, int paginas)
    {
        TrabajoImpresion trabajo = new TrabajoImpresion(siguienteCodigo, usuario, documento, paginas);
        siguienteCodigo++;
        pendientes.Enqueue(trabajo);
        Console.WriteLine($"Trabajo registrado: {trabajo}");
    }

    /// <summary>Retira el primer trabajo y suma sus páginas a las impresas.</summary>
    public void ImprimirSiguiente()
    {
        TrabajoImpresion? trabajo = pendientes.Dequeue();

        if (trabajo == null)
        {
            Console.WriteLine("No hay trabajos pendientes por imprimir.");
            return;
        }

        trabajosImpresos++;
        paginasImpresas += trabajo.Paginas;
        Console.WriteLine($"Imprimiendo: {trabajo}");
    }

    /// <summary>Muestra el primer trabajo sin retirarlo.</summary>
    public void ConsultarProximo()
    {
        TrabajoImpresion? trabajo = pendientes.Peek();
        Console.WriteLine(trabajo == null
            ? "No hay trabajos pendientes."
            : $"Próximo trabajo: {trabajo}");
    }

    /// <summary>Lista los trabajos pendientes en orden FIFO.</summary>
    public void MostrarPendientes()
    {
        pendientes.Mostrar();
    }

    /// <summary>Muestra el número de trabajos pendientes.</summary>
    public void ContarPendientes()
    {
        Console.WriteLine($"Trabajos pendientes: {pendientes.Count()}");
    }

    /// <summary>Muestra la suma de páginas de los trabajos aún en cola.</summary>
    public void TotalPaginasPendientes()
    {
        Console.WriteLine($"Páginas pendientes: {pendientes.TotalPaginas()}");
    }

    /// <summary>Muestra trabajos impresos, páginas impresas y pendientes.</summary>
    public void MostrarEstadisticas()
    {
        Console.WriteLine($"Trabajos impresos: {trabajosImpresos}");
        Console.WriteLine($"Páginas impresas: {paginasImpresas}");
        Console.WriteLine($"Trabajos pendientes: {pendientes.Count()}");
    }

    /// <summary>
    /// Vacía la cola sin alterar las estadísticas de impresión
    /// ni reiniciar el código consecutivo.
    /// </summary>
    public void CancelarPendientes()
    {
        pendientes.Clear();
        Console.WriteLine("Trabajos pendientes cancelados.");
    }
}
