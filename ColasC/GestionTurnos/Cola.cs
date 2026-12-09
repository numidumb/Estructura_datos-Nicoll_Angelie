using System;

/// <summary>Cola dinámica mediante nodos enlazados.</summary>
public class Cola
{
    private Nodo? frente;  // Primer nodo.
    private Nodo? final;   // Último nodo.
    private int cantidad;  // Número de nodos pendientes.

    // Constructor: la cola comienza vacía.
    public Cola()
    {
        frente = null;
        final = null;
        cantidad = 0;
    }

    // Consulta si hay elementos sin recorrer la cola.
    public bool IsEmpty()
    {
        return frente == null;
    }

    // Consulta la cantidad de nodos en tiempo constante.
    public int Count()
    {
        return cantidad;
    }

    /// <summary>Agrega un turno al final de la cola.</summary>
    public void Enqueue(Turno turno)
    {
        Nodo nuevo = new Nodo(turno);

        if (final == null)
        {
            // Cola vacía: nuevo es también el primer nodo.
            frente = nuevo;
        }
        else
        {
            // Conectar el último nodo con el nuevo.
            final.Siguiente = nuevo;
        }

        final = nuevo; // Actualizar el último nodo.
        cantidad++;
    }

    /// <summary>Retira el primero; null si no hay turnos.</summary>
    public Turno? Dequeue()
    {
        if (frente == null)
        {
            return null; // No hay turno para atender.
        }

        Turno dato = frente.Dato;  // Conservar el turno.
        frente = frente.Siguiente; // Avanzar al sucesor.
        cantidad--;

        // Si se retiró el último, ambas referencias son null.
        if (frente == null)
        {
            final = null;
        }

        return dato; // Entregar el turno retirado.
    }

    /// <summary>Consulta el primer turno sin retirarlo.</summary>
    public Turno? Peek()
    {
        return frente?.Dato;
    }

    /// <summary>Muestra los turnos en orden de llegada.</summary>
    public void Mostrar()
    {
        if (IsEmpty())
        {
            Console.WriteLine("No hay turnos pendientes.");
            return;
        }

        Nodo? actual = frente; // Referencia auxiliar.
        int posicion = 1;

        while (actual != null)
        {
            Console.WriteLine($"{posicion}. {actual.Dato}");
            actual = actual.Siguiente; // Avanzar al siguiente.
            posicion++;
        }
    }

    /// <summary>Desvincula todos los nodos de la cola.</summary>
    public void Clear()
    {
        frente = null;
        final = null;
        cantidad = 0;
    }
}
