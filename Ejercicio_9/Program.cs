using System;
// clase Producto
class Producto
{
    public string Nombre;
    public string Descripcion;
    public double Precio;


    // constructor de la clase producto
    public Producto(string nombre, string descripcion, double precio)
    {
        Nombre = nombre;
        Descripcion = descripcion;
        Precio = precio;
    }


    // método que muestra los datos en consola
    public void Datos()
    {
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Descripción: {Descripcion}");
        Console.WriteLine($"Precio: {Precio}€\n");
    }
}


class Program
{
    static void Main()
    {
        // configuramos la consola a UTF-8 porque sino no sale el símbolo €
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        double total = 0; // creamos la variable total que almacena la suma de los precios

        for (int i = 1; i <= 3; i++) // se repite 3 veces para 3 productos
        // i = 1 → inicio del contador
        // i <= 3 → condición para que siga ejecutándose
        // i++ → después de cada vuelta, i aumenta en 1
        {
            Console.Write($"Introduce el nombre del producto {i}: ");
            string nombre = Console.ReadLine(); // lee el nombre y el precio del producto 

            Console.Write($"Introduce el precio del producto {i}: ");
            double precio = Convert.ToDouble(Console.ReadLine());

            // creamos un objeto "producto" y una descripción automática
            Producto p = new Producto(nombre, $"Producto {i}", precio);
            
            p.Datos(); // llamamos al método Datos() del objeto "p" para ver la info

            total += precio; // calcula el total
        }

        Console.WriteLine($"El total de la compra es: {total}€"); // imprime el total de la compra

        Console.ReadKey();
    }
}
