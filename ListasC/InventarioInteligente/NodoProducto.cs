/// <summary>Nodo que almacena un producto y la referencia al siguiente nodo.</summary>
public class NodoProducto
{
    public Producto Dato { get; }
    public NodoProducto? Siguiente { get; set; } // null en el último nodo.

    public NodoProducto(Producto producto)
    {
        Dato = producto;
        Siguiente = null; // El nodo nace sin sucesor.
    }
}
