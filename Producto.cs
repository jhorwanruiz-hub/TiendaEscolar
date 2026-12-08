
using System;

namespace TiendaEscolar
{
    internal class Producto
    {
        private int codigo;
        private string nombre;
        private double precio;
        private int existencia;

        public int Codigo
        {
            get { return codigo; }
        }

        public string Nombre
        {
            get { return nombre; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    nombre = value;
                }
            }
        }

        public double Precio
        {
            get { return precio; }
            set
            {
                if (value > 0)
                {
                    precio = value;
                }
            }
        }

        public int Existencia
        {
            get { return existencia; }
            set
            {
                if (value >= 0)
                {
                    existencia = value;
                }
            }
        }

        public Producto(int codigo, string nombre,
                        double precio, int existencia)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre no puede estar vacio.");
            }

            if (precio <= 0)
            {
                throw new ArgumentException("El precio debe ser mayor que cero.");
            }

            if (existencia < 0)
            {
                throw new ArgumentException("La existencia no puede ser negativa.");
            }

            this.codigo = codigo;
            this.nombre = nombre;
            this.precio = precio;
            this.existencia = existencia;
        }

        public void Vender(int cantidad)
        {
            if (cantidad <= 0)
            {
                Console.WriteLine("La cantidad debe ser mayor que cero.");
            }
            else if (cantidad > existencia)
            {
                Console.WriteLine("No hay suficiente existencia.");
            }
            else
            {
                existencia -= cantidad;
                Console.WriteLine("Venta realizada correctamente.");
            }
        }

        public void Reabastecer(int cantidad)
        {
            if (cantidad <= 0)
            {
                Console.WriteLine("La cantidad debe ser mayor que cero.");
            }
            else
            {
                existencia += cantidad;
                Console.WriteLine("Producto reabastecido correctamente.");
            }
        }


        public void MostrarInformacion()
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Codigo: " + codigo);
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Precio: " + precio);
            Console.WriteLine("Existencia: " + existencia);
            Console.WriteLine("---------------------------------");
        }
    }
}
