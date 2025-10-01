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

// clase Principal
class Program
{
    static void Main()
    {
        // configuramos la consola a UTF-8 porque sino no sale el símbolo €
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // instancias de productos
        Producto p1 = new Producto("Camisa", "Camisa de algodón", 20);
        Producto p2 = new Producto("Pantalón", "Pantalón vaquero", 35);
        Producto p3 = new Producto("Zapatos", "Zapatos de cuero", 50);

        // llamamos a datos para cada producto
        p1.Datos();
        p2.Datos();
        p3.Datos();

        Console.ReadKey();
    }
}
