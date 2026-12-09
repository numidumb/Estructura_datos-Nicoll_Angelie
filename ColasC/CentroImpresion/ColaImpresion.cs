using System;

/// <summary>
/// Cola FIFO dinámica de trabajos de impresión mediante nodos enlazados.
/// Invariantes:
///  - Cola vacía: frente == null, final == null y cantidad == 0.
///  - Un solo nodo: frente y final referencian el mismo objeto.
///  - final.Siguiente siempre es null.
/// </summary>
public class ColaImpresion
{
    private Nodo? frente;  // Primer trabajo (el próximo en imprimirse).
    private Nodo? final;   // Último trabajo (el más reciente).
    private int cantidad;  // Número de trabajos pendientes.

    public ColaImpresion()
    {
        frente = null;
        final = null;
        cantidad = 0;
    }

    /// <summary>Indica si no hay trabajos en la cola.</summary>
    public bool IsEmpty()
    {
        return frente == null;
    }

    /// <summary>Número de trabajos pendientes, en O(1).</summary>
    public int Count()
    {
        return cantidad;
    }

    /// <summary>Agrega un trabajo al final de la cola.</summary>
    public void Enqueue(TrabajoImpresion trabajo)
    {
        Nodo nuevo = new Nodo(trabajo);

        if (final == null)
        {
            frente = nuevo;          // Cola vacía: el nuevo es también el frente.
        }
        else
        {
            final.Siguiente = nuevo; // Enlazar el último con el nuevo.
        }

        final = nuevo;               // El nuevo pasa a ser el final.
        cantidad++;
    }

    /// <summary>Retira y devuelve el primer trabajo; null si la cola está vacía.</summary>
    public TrabajoImpresion? Dequeue()
    {
        if (frente == null)
        {
            return null;
        }

        TrabajoImpresion dato = frente.Dato; // Conservar antes de retirar.
        frente = frente.Siguiente;           // Avanzar al sucesor.
        cantidad--;

        // Si se retiró el último nodo, final también debe quedar en null.
        if (frente == null)
        {
            final = null;
        }

        return dato;
    }

    /// <summary>Consulta el primer trabajo sin retirarlo.</summary>
    public TrabajoImpresion? Peek()
    {
        return frente?.Dato;
    }

    /// <summary>Lista los trabajos en orden FIFO (del frente al final).</summary>
    public void Mostrar()
    {
        if (IsEmpty())
        {
            Console.WriteLine("No hay trabajos pendientes.");
            return;
        }

        Nodo? actual = frente; // Referencia auxiliar: frente no se modifica.
        int posicion = 1;

        while (actual != null)
        {
            Console.WriteLine($"{posicion}. {actual.Dato}");
            actual = actual.Siguiente;
            posicion++;
        }
    }

    /// <summary>
    /// Suma las páginas de los trabajos en cola con un recorrido auxiliar.
    /// No modifica frente, final ni cantidad. Complejidad O(n).
    /// </summary>
    public int TotalPaginas()
    {
        int total = 0;
        Nodo? actual = frente;

        while (actual != null)
        {
            total += actual.Dato.Paginas;
            actual = actual.Siguiente;
        }

        return total;
    }

    /// <summary>Desvincula todos los nodos de la cola.</summary>
    public void Clear()
    {
        frente = null;
        final = null;
        cantidad = 0;
    }
}
