using System;

class Program
{
    static void Main()
    {
        // pedimos la edad al usuario
        Console.Write("Introduce tu edad en años: ");
        int edad = Convert.ToInt32(Console.ReadLine()); // convierte el valor introducido
                                                        // en un numero entero (int)

        // calculamos los meses vividos
        int meses = edad * 12;

        // mostramos el resultado en consola
        Console.WriteLine("Has vivido aproximadamente " + meses + " meses.");
    }
}
