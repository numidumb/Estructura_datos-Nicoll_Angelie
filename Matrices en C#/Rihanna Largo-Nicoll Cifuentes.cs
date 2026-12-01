using System;
using System.Globalization;

class Program
{
    const int ESTUDIANTES = 5;
    const int CORTES = 3;

    const double NOTA_APROBACION = 3.0;

    static void Main()
    {
       
        double[,] notas = new double[ESTUDIANTES, CORTES];

       
        Console.WriteLine("=== REGISTRO DE CALIFICACIONES ===");
        for (int i = 0; i < notas.GetLength(0); i++)
        {
            for (int j = 0; j < notas.GetLength(1); j++)
            {
                notas[i, j] = LeerNota($"Estudiante {i + 1} - Corte {j + 1}: ");
            }
        }

      
        Console.WriteLine("\n=== MATRIZ DE CALIFICACIONES ===");
        Console.WriteLine("Estudiante\tCorte 1\tCorte 2\tCorte 3");
        for (int i = 0; i < notas.GetLength(0); i++)
        {
            Console.Write($"{i + 1}\t\t");
            for (int j = 0; j < notas.GetLength(1); j++)
            {
                Console.Write($"{notas[i, j]:F1}\t");
            }
            Console.WriteLine();
        }

        
        double[] promedios = new double[notas.GetLength(0)];
        double sumaGeneral = 0;
        int aprobados = 0;
        int reprobados = 0;
        int mejorEstudiante = 0;

        Console.WriteLine("\n=== PROMEDIO POR ESTUDIANTE ===");
        for (int i = 0; i < notas.GetLength(0); i++)
        {
            double sumaEstudiante = 0; // se reinicia por cada fila
            for (int j = 0; j < notas.GetLength(1); j++)
            {
                sumaEstudiante += notas[i, j];
            }

            promedios[i] = sumaEstudiante / notas.GetLength(1);
            sumaGeneral += sumaEstudiante;

            string estado;
            if (promedios[i] >= NOTA_APROBACION)
            {
                estado = "Aprobado";
                aprobados++;
            }
            else
            {
                estado = "Reprobado";
                reprobados++;
            }

            if (promedios[i] > promedios[mejorEstudiante])
            {
                mejorEstudiante = i;
            }

            Console.WriteLine($"Estudiante {i + 1}: {promedios[i]:F2} - {estado}");
        }

        double promedioGeneral = sumaGeneral / notas.Length;

        double[] promedioCortes = new double[notas.GetLength(1)];
        for (int j = 0; j < notas.GetLength(1); j++)
        {
            double sumaCorte = 0; // se reinicia por cada columna
            for (int i = 0; i < notas.GetLength(0); i++)
            {
                sumaCorte += notas[i, j];
            }
            promedioCortes[j] = sumaCorte / notas.GetLength(0);
        }

        Console.WriteLine("\n=== RESULTADOS DEL GRUPO ===");
        Console.WriteLine($"Mejor promedio: Estudiante {mejorEstudiante + 1} ({promedios[mejorEstudiante]:F2})");
        Console.WriteLine($"Promedio general del grupo: {promedioGeneral:F2}");
        Console.WriteLine($"Aprobados: {aprobados}");
        Console.WriteLine($"Reprobados: {reprobados}");

        Console.WriteLine("\n=== PROMEDIO POR CORTE ===");
        for (int j = 0; j < promedioCortes.Length; j++)
        {
            Console.WriteLine($"Corte {j + 1}: {promedioCortes[j]:F2}");
        }
    }

    static double LeerNota(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine();

            if (entrada != null)
            {
                entrada = entrada.Trim().Replace(',', '.');
            }

            if (double.TryParse(entrada, NumberStyles.Float, CultureInfo.InvariantCulture, out double nota)
                && nota >= 0 && nota <= 5)
            {
                return nota;
            }

            Console.WriteLine("Nota inválida. Ingresa un número entre 0 y 5.");
        }
    }
}
