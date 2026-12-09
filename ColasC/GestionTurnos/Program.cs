using System;

class Program
{
    static void Main()
    {
        GestorTurnos gestor = new GestorTurnos();
        string opcion;

        do
        {
            Console.WriteLine("\n=== GESTIÓN DE TURNOS ===");
            Console.WriteLine("1. Registrar usuario");
            Console.WriteLine("2. Atender siguiente turno");
            Console.WriteLine("3. Consultar próximo turno");
            Console.WriteLine("4. Mostrar pendientes");
            Console.WriteLine("5. Mostrar estadísticas");
            Console.WriteLine("6. Cancelar pendientes");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");
            opcion = Console.ReadLine() ?? "0";

            switch (opcion)
            {
                case "1":
                    string? nombre = LeerTexto("Nombre: ");
                    if (nombre == null) return;
                    string? motivo = LeerTexto("Motivo: ");
                    if (motivo == null) return;
                    gestor.Registrar(nombre, motivo);
                    break;
                case "2": gestor.Atender(); break;
                case "3": gestor.ConsultarProximo(); break;
                case "4": gestor.MostrarPendientes(); break;
                case "5": gestor.MostrarEstadisticas(); break;
                case "6": gestor.CancelarPendientes(); break;
                case "0": Console.WriteLine("Hasta pronto."); break;
                default: Console.WriteLine("Opción inválida."); break;
            }
        } while (opcion != "0");
    }

    // Solicita texto no vacío; null indica fin de entrada.
    static string? LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();
            if (texto == null) return null;
            if (!string.IsNullOrWhiteSpace(texto))
                return texto.Trim();
            Console.WriteLine("El campo es obligatorio.");
        }
    }
}
