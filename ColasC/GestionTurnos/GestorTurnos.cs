using System;

/// <summary>Administra los turnos y sus estadísticas.</summary>
public class GestorTurnos
{
    private readonly Cola pendientes = new Cola();
    private int siguienteNumero = 1;
    private int atendidos = 0;

    // Generar un turno y registrarlo al final.
    public void Registrar(string nombre, string motivo)
    {
        Turno turno = new Turno(siguienteNumero, nombre, motivo);
        siguienteNumero++;
        pendientes.Enqueue(turno);
        Console.WriteLine($"Turno asignado: {turno}");
    }

    // Retirar al primero y actualizar las estadísticas.
    public void Atender()
    {
        Turno? turno = pendientes.Dequeue();
        if (turno == null)
        {
            Console.WriteLine("No hay usuarios por atender.");
            return;
        }

        atendidos++;
        Console.WriteLine($"Atendiendo: {turno}");
    }

    // Consultar el turno sin modificar la cola.
    public void ConsultarProximo()
    {
        Turno? turno = pendientes.Peek();
        Console.WriteLine(turno == null
            ? "No hay turnos pendientes."
            : $"Próximo turno: {turno}");
    }

    public void MostrarPendientes()
    {
        pendientes.Mostrar();
    }

    public void MostrarEstadisticas()
    {
        Console.WriteLine($"Pendientes: {pendientes.Count()}");
        Console.WriteLine($"Atendidos: {atendidos}");
    }

    // Cancelar pendientes, sin reiniciar números ni atendidos.
    public void CancelarPendientes()
    {
        pendientes.Clear();
        Console.WriteLine("Turnos pendientes cancelados.");
    }
}
