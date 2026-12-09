using System;

/// <summary>
/// Lista simplemente enlazada de productos. La cabeza es privada: solo esta
/// clase conoce y modifica los enlaces. Lista vacía: cabeza == null.
/// </summary>
public class ListaProductos
{
    private NodoProducto? cabeza;

    public ListaProductos()
    {
        cabeza = null;
    }

    /// <summary>Indica si la lista no tiene nodos.</summary>
    public bool EstaVacia()
    {
        return cabeza == null;
    }

    /// <summary>Registra un producto antes del primer nodo; false si el código ya existe.</summary>
    public bool InsertarInicio(Producto producto)
    {
        if (BuscarProducto(producto.Codigo) != null)
            return false;

        NodoProducto nuevo = new NodoProducto(producto);
        nuevo.Siguiente = cabeza; // Primero conservar la cabeza anterior...
        cabeza = nuevo;           // ...y después actualizar la cabeza.
        return true;
    }

    /// <summary>Registra un producto después del último nodo; false si el código ya existe.</summary>
    public bool InsertarFinal(Producto producto)
    {
        if (BuscarProducto(producto.Codigo) != null)
            return false;

        NodoProducto nuevo = new NodoProducto(producto);

        if (cabeza == null)
        {
            cabeza = nuevo; // Lista vacía: el nuevo es el primer nodo.
            return true;
        }

        NodoProducto actual = cabeza;
        while (actual.Siguiente != null)
            actual = actual.Siguiente;

        actual.Siguiente = nuevo; // Enlazar el nuevo último nodo.
        return true;
    }

    /// <summary>Muestra todos los productos desde la cabeza.</summary>
    public void MostrarProductos()
    {
        if (EstaVacia())
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        Console.WriteLine("\nINVENTARIO");
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            Console.WriteLine(actual.Dato);
            actual = actual.Siguiente;
        }
    }

    /// <summary>Busca un producto por código; null si no existe.</summary>
    public Producto? BuscarProducto(int codigo)
    {
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
                return actual.Dato;
            actual = actual.Siguiente;
        }
        return null;
    }

    /// <summary>
    /// Elimina un producto por código conservando los enlaces.
    /// Contempla eliminar la cabeza, un nodo intermedio, el último y el único nodo.
    /// </summary>
    public bool EliminarProducto(int codigo)
    {
        if (cabeza == null)
            return false; // Lista vacía.

        if (cabeza.Dato.Codigo == codigo)
        {
            cabeza = cabeza.Siguiente; // Si era el único nodo, cabeza queda en null.
            return true;
        }

        NodoProducto anterior = cabeza;
        NodoProducto? actual = cabeza.Siguiente;

        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
            {
                anterior.Siguiente = actual.Siguiente; // Saltar el nodo eliminado.
                return true;
            }
            anterior = actual;
            actual = actual.Siguiente;
        }

        return false; // Código inexistente.
    }

    /// <summary>
    /// Cambia las existencias de un producto. Devuelve false si el código no existe
    /// o si la nueva cantidad es negativa.
    /// </summary>
    public bool ActualizarCantidad(int codigo, int nuevaCantidad)
    {
        Producto? producto = BuscarProducto(codigo);
        if (producto == null)
            return false;

        return producto.CambiarCantidad(nuevaCantidad);
    }

    /// <summary>Cuenta las referencias (nodos) de producto.</summary>
    public int ContarProductos()
    {
        int contador = 0;
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            contador++;
            actual = actual.Siguiente;
        }
        return contador;
    }

    /// <summary>Suma las unidades en existencia de todos los productos.</summary>
    public int ContarUnidades()
    {
        int unidades = 0;
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            unidades += actual.Dato.Cantidad;
            actual = actual.Siguiente;
        }
        return unidades;
    }

    /// <summary>Suma precio × cantidad de todos los nodos.</summary>
    public decimal CalcularValorInventario()
    {
        decimal total = 0;
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            total += actual.Dato.ValorTotal();
            actual = actual.Siguiente;
        }
        return total;
    }

    /// <summary>Devuelve el producto de mayor precio unitario; null si la lista está vacía.</summary>
    public Producto? ProductoMasCaro()
    {
        Producto? masCaro = null;
        NodoProducto? actual = cabeza;

        while (actual != null)
        {
            if (masCaro == null || actual.Dato.Precio > masCaro.Precio)
                masCaro = actual.Dato;
            actual = actual.Siguiente;
        }
        return masCaro;
    }

    /// <summary>Muestra los productos con menos de 5 unidades y devuelve cuántos son.</summary>
    public int ProductosBajoStock()
    {
        int encontrados = 0;
        NodoProducto? actual = cabeza;

        while (actual != null)
        {
            if (actual.Dato.Cantidad < 5)
            {
                Console.WriteLine(actual.Dato);
                encontrados++;
            }
            actual = actual.Siguiente;
        }
        return encontrados;
    }

    // ---------- Retos adicionales (opcionales) ----------

    /// <summary>
    /// Ordena de menor a mayor precio reenlazando los nodos (inserción ordenada),
    /// sin copiar a arreglos ni colecciones. Es estable: precios iguales conservan su orden.
    /// </summary>
    public void OrdenarPorPrecio()
    {
        NodoProducto? ordenada = null;   // Nueva lista, inicialmente vacía.
        NodoProducto? actual = cabeza;

        while (actual != null)
        {
            NodoProducto? siguiente = actual.Siguiente; // Guardar antes de desenlazar.

            if (ordenada == null || actual.Dato.Precio < ordenada.Dato.Precio)
            {
                actual.Siguiente = ordenada; // Va al inicio de la lista ordenada.
                ordenada = actual;
            }
            else
            {
                NodoProducto auxiliar = ordenada;
                while (auxiliar.Siguiente != null &&
                       auxiliar.Siguiente.Dato.Precio <= actual.Dato.Precio)
                {
                    auxiliar = auxiliar.Siguiente;
                }
                actual.Siguiente = auxiliar.Siguiente;
                auxiliar.Siguiente = actual;
            }

            actual = siguiente;
        }

        cabeza = ordenada;
    }

    /// <summary>Invierte el orden de los nodos cambiando sus referencias.</summary>
    public void InvertirLista()
    {
        NodoProducto? anterior = null;
        NodoProducto? actual = cabeza;

        while (actual != null)
        {
            NodoProducto? siguiente = actual.Siguiente; // Guardar el resto de la lista.
            actual.Siguiente = anterior;                // Invertir el enlace.
            anterior = actual;
            actual = siguiente;
        }

        cabeza = anterior; // El último nodo original pasa a ser la cabeza.
    }
}
