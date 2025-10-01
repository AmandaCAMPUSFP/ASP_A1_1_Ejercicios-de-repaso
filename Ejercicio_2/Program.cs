using System;

class Program
{
    static void Main()
    {
        // pedimos el nombre al usuario
        Console.Write("Introduce tu nombre: ");
        string nombre = Console.ReadLine(); // lo guarda en una variable string

        // mostramos el saludo personalizado
        Console.WriteLine("Hola, " + nombre + ", bienvenida al programa.");
    }
}
