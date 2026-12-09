/// <summary>Nodo que almacena un turno y su enlace.</summary>
public class Nodo
{
    public Turno Dato { get; }
    public Nodo? Siguiente { get; set; }

    public Nodo(Turno dato)
    {
        Dato = dato;       // Referencia al objeto Turno.
        Siguiente = null;  // El nodo nace sin sucesor.
    }
}
