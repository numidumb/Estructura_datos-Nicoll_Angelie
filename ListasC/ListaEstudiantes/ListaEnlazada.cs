using System;

public class ListaEnlazada
{
    // Referencia privada al primer nodo. null = lista vacía.
    private Nodo? cabeza;

    public ListaEnlazada()
    {
        cabeza = null;
    }

    public bool EstaVacia()
    {
        return cabeza == null;
    }

    // Insertar antes del primer nodo. Rechazar duplicados.
    public bool InsertarInicio(Estudiante estudiante)
    {
        if (Buscar(estudiante.Codigo) != null)
            return false;

        Nodo nuevo = new Nodo(estudiante);
        nuevo.Siguiente = cabeza; // Conservar la cabeza anterior.
        cabeza = nuevo;           // Actualizar la cabeza.
        return true;
    }

    // Insertar después del último nodo.
    public bool InsertarFinal(Estudiante estudiante)
    {
        if (Buscar(estudiante.Codigo) != null)
            return false;

        Nodo nuevo = new Nodo(estudiante);
        if (cabeza == null)
        {
            cabeza = nuevo; // Primer nodo de una lista vacía.
            return true;
        }

        Nodo actual = cabeza;
        while (actual.Siguiente != null)
            actual = actual.Siguiente;

        actual.Siguiente = nuevo; // Enlazar el nuevo último nodo.
        return true;
    }

    // Mostrar los datos de todos los nodos desde la cabeza.
    public void Mostrar()
    {
        if (EstaVacia())
        {
            Console.WriteLine("La lista está vacía.");
            return;
        }

        Nodo? actual = cabeza;
        Console.WriteLine("\nLISTADO DE ESTUDIANTES");
        while (actual != null)
        {
            Console.WriteLine(actual.Dato);
            actual = actual.Siguiente; // Avanzar al siguiente nodo.
        }
    }

    // Buscar un estudiante por su código.
    public Estudiante? Buscar(int codigo)
    {
        Nodo? actual = cabeza;
        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
                return actual.Dato; // Coincidencia encontrada.
            actual = actual.Siguiente;
        }
        return null; // No existe el código solicitado.
    }

    // Eliminar un nodo por código.
    public bool Eliminar(int codigo)
    {
        if (cabeza == null) return false; // Lista vacía.

        if (cabeza.Dato.Codigo == codigo)
        {
            cabeza = cabeza.Siguiente; // Eliminar el primero.
            return true;
        }

        Nodo anterior = cabeza;
        Nodo? actual = cabeza.Siguiente;
        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
            {
                anterior.Siguiente = actual.Siguiente;
                return true; // El nodo queda desvinculado.
            }
            anterior = actual;
            actual = actual.Siguiente;
        }
        return false; // Código no encontrado.
    }

    // Contar los nodos de la lista.
    public int Contar()
    {
        int contador = 0;
        Nodo? actual = cabeza;
        while (actual != null)
        {
            contador++;
            actual = actual.Siguiente;
        }
        return contador;
    }

    // Calcular la media aritmética de las notas.
    public double? CalcularPromedio()
    {
        double suma = 0;
        int contador = 0;
        Nodo? actual = cabeza;
        while (actual != null)
        {
            suma += actual.Dato.Nota;
            contador++;
            actual = actual.Siguiente;
        }
        // Evitar la división entre cero si la lista está vacía.
        if (contador == 0) return null;
        return suma / contador;
    }
}
