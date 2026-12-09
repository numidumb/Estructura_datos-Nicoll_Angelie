public class Estudiante
{
    // Propiedades de solo lectura: el código no cambia.
    public int Codigo { get; }
    public string Nombre { get; }
    public double Nota { get; }

    public Estudiante(int codigo, string nombre, double nota)
    {
        Codigo = codigo;
        Nombre = nombre;
        Nota = nota;
    }

    // Representación textual de los datos del estudiante.
    public override string ToString()
    {
        return $"Código: {Codigo} | Nombre: {Nombre} | Nota: {Nota:F2}";
    }
}
