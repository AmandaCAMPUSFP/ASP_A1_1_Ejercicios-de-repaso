using System;

class Program
{
    static void Main()
    {
        // pedimos la nota al usuario
        Console.Write("Introduce la nota (0-10): ");
        double nota = Convert.ToDouble(Console.ReadLine());

        // comprobamos si es aprobado o suspendido
        if (nota >= 5)
        {
            Console.WriteLine("Aprobado");
        }
        else
        {
            Console.WriteLine("Suspendido");
        }

        Console.ReadKey(); // espera antes de cerrar la consola
    }
}
