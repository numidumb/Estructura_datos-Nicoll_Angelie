/// <summary>Datos de un turno de atención.</summary>
public class Turno
{
    public int Numero { get; }
    public string Nombre { get; }
    public string Motivo { get; }

    // Constructor: inicializa los datos del turno.
    public Turno(int numero, string nombre, string motivo)
    {
        Numero = numero;
        Nombre = nombre;
        Motivo = motivo;
    }

    // Representación del turno al imprimirlo.
    public override string ToString()
    {
        return $"T{Numero:D3} | {Nombre} | {Motivo}";
    }
}
