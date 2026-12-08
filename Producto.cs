using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Escuelita_Mengeche
{
    internal class Producto
    {
        private readonly string codigo;
        private string nombre = string.Empty;
        private int precio;
        private int existencia;


        public Producto(string codigo, string nombre, int precio, int existencia)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException("El código no puede estar vacío.");

            this.codigo = codigo;
            this.Nombre = nombre;
            this.Precio = precio;
            this.Existencia = existencia;
        }


        // Código: solamente permite consultar.
        public string Codigo
        {
            get { return codigo; }

        }

        // Nombre: no permite valores vacíos.
        public string Nombre
        {
            get { return nombre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre no puede estar vacío.");

                nombre = value;
            }
        }

        // Precio: debe ser mayor que cero.
        public int Precio
        {
            get { return precio; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("El precio debe ser mayor que cero.");

                precio = value;
            }
        }

        // Existencia: no puede ser negativa.
        public int Existencia
        {
            get { return existencia; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("La existencia no puede ser negativa.");

                existencia = value;
            }
        }



        public void Vender(int Cantidad)
        {

            if (Existencia <= 0)
            {
                Console.WriteLine($"Error, no hay existencia de {Nombre}");
                return;

            }
           
            while (Cantidad <= 0 || Cantidad > Existencia)
            {
                Console.WriteLine("Error, la cantidad vendida debe ser mayor a 0");
                Console.Write("Ingrese la cantidad que desea vender: ");
                Cantidad = int.Parse(Console.ReadLine());
            }       

                Existencia -= Cantidad;

                Console.WriteLine($"se vendio {Cantidad} cantidad de _{Nombre}_, quedan {Existencia} en existencia ");
            
        }


        public void reabastecer(int Cantidad)
        {


            while (Cantidad <= 0)
            {
                Console.Write("Error, la cantidad reabastecida debe ser mayor a 0 - sobrepasar la existencia, ingrese una nueva cantidad: ");
                if (!int.TryParse(Console.ReadLine(), out Cantidad))
                {
                    Cantidad = 0;
                }
            }
            
                Existencia += Cantidad;

                Console.WriteLine($"se reabastecio {Cantidad} cantidad de {Nombre}, haora hay {Existencia} en existencia");
            

        }


        public void MostrarInformacion()
        {
            Console.WriteLine($"Codigo: {Codigo}");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Precio: {Precio}");
            Console.WriteLine($"Existencia: {Existencia}");
        }



    }
}
