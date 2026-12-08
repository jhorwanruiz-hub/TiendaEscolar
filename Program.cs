
using System;
using System.Collections.Generic;
using TiendaEscolar;

class Program
{
    static void Main(string[] args)
    {
        List<Producto> productos = new List<Producto>();

        Console.WriteLine("=== REGISTRO DE PRODUCTOS ===");

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("\nProducto numero " + (i + 1));

            int codigo = LeerEntero("Ingrese el codigo: ");

            string nombre;

            do
            {
                Console.Write("Ingrese el nombre: ");
                nombre = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(nombre))
                    Console.WriteLine("El nombre no puede estar vacio.");

            } while (string.IsNullOrWhiteSpace(nombre));

            double precio;

            do
            {
                precio = LeerDecimal("Ingrese el precio: ");

                if (precio <= 0)
                    Console.WriteLine("El precio debe ser mayor que cero.");

            } while (precio <= 0);

            int existencia;

            do
            {
                existencia = LeerEntero("Ingrese la existencia: ");

                if (existencia < 0)
                    Console.WriteLine("La existencia no puede ser negativa.");

            } while (existencia < 0);

            Producto nuevo = new Producto(codigo, nombre, precio, existencia);

            productos.Add(nuevo);

            Console.WriteLine("Producto registrado correctamente.");
        }

        int opcion;

        do
        {
            Console.Clear();

            Console.WriteLine("===== TIENDA ESCOLAR =====");
            Console.WriteLine("1. Mostrar productos");
            Console.WriteLine("2. Vender producto");
            Console.WriteLine("3. Reabastecer producto");
            Console.WriteLine("0. Salir");

            opcion = LeerEntero("Seleccione una opcion: ");

            switch (opcion)
            {
                case 1:

                    Console.WriteLine("\n=== LISTA DE PRODUCTOS ===");

                    foreach (Producto p in productos)
                    {
                        p.MostrarInformacion();
                    }

                    break;

                case 2:

                    MostrarProductos(productos);

                    int numeroVenta = LeerEntero(
                        "Seleccione el numero del producto: ");

                    if (numeroVenta >= 1 && numeroVenta <= productos.Count)
                    {
                        int cantidad = LeerEntero(
                            "Cantidad que desea vender: ");

                        productos[numeroVenta - 1].Vender(cantidad);
                    }
                    else
                    {
                        Console.WriteLine("Producto no encontrado.");
                    }

                    break;

                case 3:

                    MostrarProductos(productos);

                    int numeroReabastecer = LeerEntero(
                        "Seleccione el numero del producto: ");

                    if (numeroReabastecer >= 1 &&
                        numeroReabastecer <= productos.Count)
                    {
                        int cantidad = LeerEntero(
                            "Cantidad que desea agregar: ");

                        productos[numeroReabastecer - 1].Reabastecer(cantidad);
                    }
                    else
                    {
                        Console.WriteLine("Producto no encontrado.");
                    }

                    break;

                case 0:

                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:

                    Console.WriteLine("Opcion no valida.");
                    break;
            }

            // ESTA PARTE VA FUERA DEL SWITCH
            if (opcion != 0)
            {
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcion != 0);
    }

    static int LeerEntero(string mensaje)
    {
        int numero;

        while (true)
        {
            Console.Write(mensaje);

            if (int.TryParse(Console.ReadLine(), out numero))
                return numero;

            Console.WriteLine("Debe ingresar un numero entero valido.");
        }
    }

    static double LeerDecimal(string mensaje)
    {
        double numero;

        while (true)
        {
            Console.Write(mensaje);

            if (double.TryParse(Console.ReadLine(), out numero))
                return numero;

            Console.WriteLine("Debe ingresar un numero valido.");
        }
    }

    static void MostrarProductos(List<Producto> productos)
    {
        Console.WriteLine("\n=== PRODUCTOS DISPONIBLES ===");

        for (int i = 0; i < productos.Count; i++)
        {
            Console.WriteLine(
                (i + 1) + ". " + productos[i].Nombre +
                " - Existencia: " + productos[i].Existencia
            );
        }
    }
}
