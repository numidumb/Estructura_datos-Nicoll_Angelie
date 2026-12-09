/// <summary>
/// Solicitud de impresión: código consecutivo, usuario, documento y páginas.
/// Las propiedades son de solo lectura para evitar modificaciones accidentales.
/// </summary>
public class TrabajoImpresion
{
    public int Codigo { get; }
    public string Usuario { get; }
    public string Documento { get; }
    public int Paginas { get; }

    public TrabajoImpresion(int codigo, string usuario, string documento, int paginas)
    {
        Codigo = codigo;
        Usuario = usuario;
        Documento = documento;
        Paginas = paginas;
    }

    // Representación del trabajo al imprimirlo en consola.
    public override string ToString()
    {
        return $"#{Codigo:D3} | {Usuario} | {Documento} | {Paginas} pág.";
    }
}
