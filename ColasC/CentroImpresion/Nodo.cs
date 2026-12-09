/// <summary>Nodo que almacena un trabajo de impresión y el enlace al siguiente.</summary>
public class Nodo
{
    public TrabajoImpresion Dato { get; }
    public Nodo? Siguiente { get; set; }

    public Nodo(TrabajoImpresion dato)
    {
        Dato = dato;       // Referencia al trabajo.
        Siguiente = null;  // El nodo nace sin sucesor.
    }
}
