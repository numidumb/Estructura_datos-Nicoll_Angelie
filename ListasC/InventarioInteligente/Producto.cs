using System.Globalization;

/// <summary>
/// Producto del inventario. Código, nombre, categoría y precio son de solo
/// lectura; la cantidad solo cambia mediante CambiarCantidad, que impide
/// valores negativos.
/// </summary>
public class Producto
{
    public int Codigo { get; }
    public string Nombre { get; }
    public string Categoria { get; }
    public decimal Precio { get; }
    public int Cantidad { get; private set; }

    public Producto(int codigo, string nombre, string categoria, decimal precio, int cantidad)
    {
        Codigo = codigo;
        Nombre = nombre;
        Categoria = categoria;
        Precio = precio;
        Cantidad = cantidad;
    }

    /// <summary>Cambia las existencias; devuelve false si el valor es negativo.</summary>
    public bool CambiarCantidad(int nuevaCantidad)
    {
        if (nuevaCantidad < 0)
            return false;

        Cantidad = nuevaCantidad;
        return true;
    }

    /// <summary>Valor de las existencias de este producto: precio × cantidad.</summary>
    public decimal ValorTotal()
    {
        return Precio * Cantidad;
    }

    /// <summary>Formatea un valor en pesos con punto como separador de miles (85.000).</summary>
    public static string FormatearPesos(decimal valor)
    {
        return valor.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.');
    }

    public override string ToString()
    {
        return $"Código: {Codigo} | {Nombre} | {Categoria} | ${FormatearPesos(Precio)} COP | Cant.: {Cantidad}";
    }
}
