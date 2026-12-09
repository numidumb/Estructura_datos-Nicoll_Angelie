using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        ListaProductos lista = new ListaProductos();
        int opcion;

        do
        {
            Console.WriteLine("\n=== INVENTARIO INTELIGENTE ===");
            Console.WriteLine("1. Insertar producto al inicio");
            Console.WriteLine("2. Insertar producto al final");
            Console.WriteLine("3. Mostrar productos");
            Console.WriteLine("4. Buscar producto");
            Console.WriteLine("5. Eliminar producto");
            Console.WriteLine("6. Actualizar cantidad");
            Console.WriteLine("7. Contar productos");
            Console.WriteLine("8. Calcular valor del inventario");
            Console.WriteLine("9. Producto más caro");
            Console.WriteLine("10. Productos con bajo stock (< 5)");
            Console.WriteLine("11. (Opcional) Ordenar por precio");
            Console.WriteLine("12. (Opcional) Invertir lista");
            Console.WriteLine("0. Salir");
            opcion = LeerEntero("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                case 2:
                    RegistrarProducto(lista, opcion == 1);
                    break;
                case 3:
                    lista.MostrarProductos();
                    break;
                case 4:
                {
                    int codigo = LeerEntero("Código a buscar: ");
                    Producto? encontrado = lista.BuscarProducto(codigo);
                    Console.WriteLine(encontrado == null
                        ? "Producto no encontrado."
                        : encontrado.ToString());
                    break;
                }
                case 5:
                {
                    int codigo = LeerEntero("Código a eliminar: ");
                    Console.WriteLine(lista.EliminarProducto(codigo)
                        ? "Producto eliminado."
                        : "El código no existe (o el inventario está vacío).");
                    break;
                }
                case 6:
                    ActualizarCantidad(lista);
                    break;
                case 7:
                    Console.WriteLine($"Referencias de productos: {lista.ContarProductos()}");
                    Console.WriteLine($"Unidades en existencia: {lista.ContarUnidades()}");
                    break;
                case 8:
                    if (lista.EstaVacia())
                        Console.WriteLine("El inventario está vacío.");
                    else
                        Console.WriteLine($"Valor total del inventario: ${Producto.FormatearPesos(lista.CalcularValorInventario())} COP");
                    break;
                case 9:
                {
                    Producto? masCaro = lista.ProductoMasCaro();
                    Console.WriteLine(masCaro == null
                        ? "El inventario está vacío."
                        : $"Producto más caro: {masCaro}");
                    break;
                }
                case 10:
                {
                    if (lista.EstaVacia())
                    {
                        Console.WriteLine("El inventario está vacío.");
                        break;
                    }
                    Console.WriteLine("\nPRODUCTOS CON BAJO STOCK");
                    if (lista.ProductosBajoStock() == 0)
                        Console.WriteLine("Ningún producto tiene menos de 5 unidades.");
                    break;
                }
                case 11:
                    lista.OrdenarPorPrecio();
                    Console.WriteLine("Lista ordenada de menor a mayor precio.");
                    break;
                case 12:
                    lista.InvertirLista();
                    Console.WriteLine("Lista invertida.");
                    break;
                case 0:
                    Console.WriteLine("Programa finalizado.");
                    break;
                default:
                    Console.WriteLine("Opción incorrecta.");
                    break;
            }
        } while (opcion != 0);
    }

    // Captura y valida un producto nuevo; lo inserta al inicio o al final.
    static void RegistrarProducto(ListaProductos lista, bool alInicio)
    {
        int codigo = LeerCodigoPositivo("Código positivo: ");

        // Rechazar el duplicado antes de pedir el resto de los datos.
        if (lista.BuscarProducto(codigo) != null)
        {
            Console.WriteLine("El código ya existe.");
            return;
        }

        string nombre = LeerTextoObligatorio("Nombre: ");
        string categoria = LeerTextoObligatorio("Categoría: ");
        decimal precio = LeerPrecio("Precio (COP, sin puntos de miles): ");
        int cantidad = LeerCantidadNoNegativa("Cantidad: ");

        Producto producto = new Producto(codigo, nombre, categoria, precio, cantidad);
        bool agregado = alInicio
            ? lista.InsertarInicio(producto)
            : lista.InsertarFinal(producto);

        Console.WriteLine(agregado ? "Producto registrado." : "El código ya existe.");
    }

    // Cambia las existencias de un producto existente.
    static void ActualizarCantidad(ListaProductos lista)
    {
        int codigo = LeerEntero("Código del producto: ");
        if (lista.BuscarProducto(codigo) == null)
        {
            Console.WriteLine("Producto no encontrado.");
            return;
        }

        int nuevaCantidad = LeerCantidadNoNegativa("Nueva cantidad: ");
        Console.WriteLine(lista.ActualizarCantidad(codigo, nuevaCantidad)
            ? "Cantidad actualizada."
            : "No se pudo actualizar la cantidad.");
    }

    // Lee un entero sin provocar excepciones de formato.
    static int LeerEntero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out int numero))
                return numero;
            Console.WriteLine("Ingrese un entero válido.");
        }
    }

    // Lee un código entero mayor que cero.
    static int LeerCodigoPositivo(string mensaje)
    {
        while (true)
        {
            int codigo = LeerEntero(mensaje);
            if (codigo > 0)
                return codigo;
            Console.WriteLine("El código debe ser mayor que cero.");
        }
    }

    // Lee texto que no esté vacío ni formado solo por espacios.
    static string LeerTextoObligatorio(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = (Console.ReadLine() ?? "").Trim();
            if (!string.IsNullOrWhiteSpace(texto))
                return texto;
            Console.WriteLine("El campo es obligatorio.");
        }
    }

    // Lee un precio decimal estrictamente mayor que cero (acepta punto o coma decimal).
    static decimal LeerPrecio(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string entrada = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
            if (decimal.TryParse(entrada, NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out decimal precio) && precio > 0)
                return precio;
            Console.WriteLine("Ingrese un precio válido mayor que cero.");
        }
    }

    // Lee un entero mayor o igual que cero.
    static int LeerCantidadNoNegativa(string mensaje)
    {
        while (true)
        {
            int cantidad = LeerEntero(mensaje);
            if (cantidad >= 0)
                return cantidad;
            Console.WriteLine("La cantidad no puede ser negativa.");
        }
    }
}
