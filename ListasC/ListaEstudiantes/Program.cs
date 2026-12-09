using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        ListaEnlazada lista = new ListaEnlazada();
        int opcion;
        do
        {
            Console.WriteLine("\n=== REGISTRO ESTUDIANTIL ===");
            Console.WriteLine("1. Insertar al inicio");
            Console.WriteLine("2. Insertar al final");
            Console.WriteLine("3. Mostrar estudiantes");
            Console.WriteLine("4. Buscar estudiante");
            Console.WriteLine("5. Eliminar estudiante");
            Console.WriteLine("6. Contar estudiantes");
            Console.WriteLine("7. Calcular promedio general");
            Console.WriteLine("0. Salir");
            opcion = LeerEntero("Seleccione una opción: ");
            switch (opcion)
            {
                case 1:
                case 2:
                {
                    Estudiante estudiante = LeerEstudiante();
                    // Elegir la operación de inserción.
                    bool agregado = opcion == 1
                        ? lista.InsertarInicio(estudiante)
                        : lista.InsertarFinal(estudiante);
                    Console.WriteLine(agregado
                        ? "Estudiante registrado."
                        : "El código ya existe.");
                    break;
                }
                case 3:
                    lista.Mostrar();
                    break;
                case 4:
                {
                    int codigo = LeerEntero("Código a buscar: ");
                    Estudiante? encontrado = lista.Buscar(codigo);
                    Console.WriteLine(encontrado == null
                        ? "Estudiante no encontrado."
                        : encontrado.ToString());
                    break;
                }
                case 5:
                {
                    int codigo = LeerEntero("Código a eliminar: ");
                    Console.WriteLine(lista.Eliminar(codigo)
                        ? "Estudiante eliminado."
                        : "El código no existe.");
                    break;
                }
                case 6:
                    Console.WriteLine($"Total: {lista.Contar()}");
                    break;
                case 7:
                {
                    double? promedio = lista.CalcularPromedio();
                    Console.WriteLine(promedio.HasValue
                        ? $"Promedio general: {promedio.Value:F2}"
                        : "No existen estudiantes.");
                    break;
                }
                case 0:
                    Console.WriteLine("Programa finalizado.");
                    break;
                default:
                    Console.WriteLine("Opción incorrecta.");
                    break;
            }
        } while (opcion != 0);
    }

    // Leer un entero sin provocar excepciones de formato.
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

    // Capturar datos del estudiante y validar cada campo.
    static Estudiante LeerEstudiante()
    {
        int codigo;
        do { codigo = LeerEntero("Código positivo: "); }
        while (codigo <= 0);

        string nombre;
        do
        {
            Console.Write("Nombre: ");
            nombre = Console.ReadLine()?.Trim() ?? "";
        } while (string.IsNullOrWhiteSpace(nombre));

        double nota;
        while (true)
        {
            Console.Write("Calificación (0 a 5): ");
            string entrada = (Console.ReadLine() ?? "").Trim();
            // Aceptar punto o coma como separador decimal.
            if (double.TryParse(entrada.Replace(',', '.'),
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out nota)
                && nota >= 0 && nota <= 5) break;
            Console.WriteLine("Ingrese una calificación válida.");
        }
        return new Estudiante(codigo, nombre, nota);
    }
}
