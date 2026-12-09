public class Nodo
{
    public Estudiante Dato { get; }        // Referencia al dato.
    public Nodo? Siguiente { get; set; }   // Puede ser null.

    public Nodo(Estudiante estudiante)
    {
        Dato = estudiante;
        Siguiente = null;
    }
}
