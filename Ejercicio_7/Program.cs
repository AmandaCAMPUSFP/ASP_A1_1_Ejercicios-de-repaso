using System;

class Program
{
    static void Main()
    {
        // pedimos el nombre del corredor
        Console.Write("Introduce el nombre del corredor: ");
        string nombre = Console.ReadLine(); 

        // pedimos los tiempos de tres carreras
        Console.Write("Introduce el tiempo de la primera carrera (en segundos): ");
        double t1 = Convert.ToDouble(Console.ReadLine()); // convierte el valro introducido en decimal

        Console.Write("Introduce el tiempo de la segunda carrera (en segundos): ");
        double t2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Introduce el tiempo de la tercera carrera (en segundos): ");
        double t3 = Convert.ToDouble(Console.ReadLine());

        // calculamos el promedio usando el método CalcularPromedio()
        double promedio = CalcularPromedio(t1, t2, t3);

        // mostramos el resultado
        Console.WriteLine($"Hola, {nombre}, tu tiempo medio es: {promedio} segundos");

        Console.ReadKey();
    }

    // método que recibe tres tiempos y devuelve el promedio
    static double CalcularPromedio(double a, double b, double c)
    {
        return (a + b + c) / 3;
    }
}
