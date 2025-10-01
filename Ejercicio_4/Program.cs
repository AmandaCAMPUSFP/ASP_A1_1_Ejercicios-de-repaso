using System;

class Program
{
    static void Main()
    {
        // pedimos los dos números al usuario
        Console.Write("Introduce el primer número: ");
        double num1 = Convert.ToDouble(Console.ReadLine()); // convierte la entrada en decimal

        Console.Write("Introduce el segundo número: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        // comprobamos si el número es mayor o si son iguales
        if (num1 > num2) 
        {
            Console.WriteLine("El número mayor es: " + num1);
        }
        else if (num2 > num1)
        {
            Console.WriteLine("El número mayor es: " + num2);
        }
        else
        {
            Console.WriteLine("Los números son iguales.");
        }

        Console.ReadKey(); // espera a que el usuario presione una tecla antes de cerrar la consola
    }
}
