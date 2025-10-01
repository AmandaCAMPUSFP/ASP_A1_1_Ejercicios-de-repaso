using System;

class Program
{
    static void Main()
    {
        // pedimos el primer número al usuario
        Console.Write("Introduce el primer número: ");
        double num1 = Convert.ToDouble(Console.ReadLine()); // lee lo que el usuario escribió y 
                                                            // lo convierte a nuemro decimal

        // pedimos el segundo número al usuario
        Console.Write("Introduce el segundo número: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        // calculamos las operaciones básicas
        double suma = num1 + num2; // suma
        double resta = num1 - num2; // resta
        double multiplicacion = num1 * num2; // multiplicacion
        double division = num1 / num2; // division

        // mostramos los resultados
        Console.WriteLine("La suma es: " + suma);
        Console.WriteLine("La resta es: " + resta);
        Console.WriteLine("La multiplicación es: " + multiplicacion);
        Console.WriteLine("La división es: " + division);
    }
}

