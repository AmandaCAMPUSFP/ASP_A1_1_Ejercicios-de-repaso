using System;

class Program
{
    static void Main()
    {
        // pedimos un número al usuario
        Console.Write("Introduce un número: ");
        int num = Convert.ToInt32(Console.ReadLine());

        // comprobamos si el número es par o impar usando %
        if (num % 2 == 0)
        {
            Console.WriteLine("El número es par.");
        }
        else
        {
            Console.WriteLine("El número es impar.");
        }

        Console.ReadKey(); // espera antes de cerrar la consola
    }
}
