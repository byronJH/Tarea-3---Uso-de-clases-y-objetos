namespace Escuelita_Mengeche
{
    internal class Program
    {
        static void Main(string[] args)
        {


            // Producto 1
            Console.WriteLine("\n===== ESCUELA MENGECHE ====== ");
            Console.WriteLine();


            string Codigo1 = LeerCodigo("Ingrese el codigo del producto: ");
            Console.WriteLine();

            string Nombre1 = LeerTexto("Ingrese el nombre del producto: ");
            Console.WriteLine();

            int Precio1 = LeerNumero("Ingrese el precio del producto: ", 1);
            Console.WriteLine();


            int Existencia1 = LeerNumero("Ingrese la existencia del producto: ", 0);
            Console.WriteLine();


            // Producto 2
            string Codigo2 = LeerCodigo("Ingrese el codigo del producto 2: ");
            Console.WriteLine();

            string Nombre2 = LeerTexto("Ingrese el nombre del producto 2: ");
            Console.WriteLine();

            int Precio2 = LeerNumero("Ingrese el precio del producto 2: ", 1);
            Console.WriteLine();


            int Existencia2 = LeerNumero("Ingrese la existencia del producto 2: ", 0);
            Console.WriteLine();


            // Producto 3
            string Codigo3 = LeerCodigo("Ingrese el codigo del producto 3: ");
            Console.WriteLine();

            string Nombre3 = LeerTexto("Ingrese el nombre del producto 3: ");
            Console.WriteLine();

            int Precio3 = LeerNumero("Ingrese el precio del producto 3: ", 1);
            Console.WriteLine();


            int Existencia3 = LeerNumero("Ingrese la existencia del producto 3: ", 0);
            Console.WriteLine();




            //objetos 
            Producto Producto1 = new Producto(Codigo1, Nombre1, Precio1, Existencia1);

            Producto Producto2 = new Producto(Codigo2, Nombre2, Precio2, Existencia2);

            Producto Producto3 = new Producto(Codigo3, Nombre3, Precio3, Existencia3);




            // metodos del producto 1

            Console.WriteLine("\n=== PRODUCTO 1 === ");

            Producto1.MostrarInformacion();
            Console.WriteLine();


            int Vender1 = LeerNumero($"Ingrese la cantidad que desea vender de {Nombre1}: ", 0);
            Producto1.Vender(Vender1);
            Console.WriteLine();


            int Reabastecer1 = LeerNumero($"Ingrese la cantidad que desea Reabastecer de {Nombre1}: ", 0);
            Producto1.reabastecer(Reabastecer1);



            // metodos del producto 2
            Console.WriteLine("\n=== PRODUCTO 2 === ");

            Producto2.MostrarInformacion();
            Console.WriteLine();

            int Vender2 = LeerNumero($"Ingrese la cantidad que desea vender de {Nombre2}: ", 0);
            Producto2.Vender(Vender2);
            Console.WriteLine();


            int Reabastecer2 = LeerNumero($"Ingrese la cantidad que desea Reabastecer de {Nombre2}: ", 0);
            Producto2.reabastecer(Reabastecer2);



            // metodos del producto 3
            Console.WriteLine("\n=== PRODUCTO 3 === ");

            Producto3.MostrarInformacion();
            Console.WriteLine();


            int Vender3 = LeerNumero($"Ingrese la cantidad que desea vender de M: ", 0);
            Producto3.Vender(Vender3);
            Console.WriteLine();


            int Reabastecer3 = LeerNumero($"Ingrese la cantidad que desea Reabastecer de MENTAFENTAMINA: ", 0);
            Producto3.reabastecer(Reabastecer3);


            Console.WriteLine("\n=== Cantidad Actualizada ===");

            Producto1.MostrarInformacion();
            Console.WriteLine();

            Producto2.MostrarInformacion();
            Console.WriteLine();

            Producto3.MostrarInformacion();
            Console.WriteLine();


            Console.ReadKey();
        }


        static string LeerTexto(string mensaje)
        {
            string dato;

            do
            {
                Console.Write(mensaje);
                dato = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(dato))
                {
                    Console.WriteLine("Error: este campo no puede estar vacío.");
                }

            } while (string.IsNullOrWhiteSpace(dato));

            return dato;

        }

        static int LeerNumero(string mensaje, int minimo)
        {
            int numero;

            while (true)
            {
                Console.Write(mensaje);

                if (int.TryParse(Console.ReadLine(), out numero) && numero >= minimo)
                {
                    return numero;
                }

                Console.WriteLine($"Error: introduzca un número válido, mínimo {minimo}.");
            }
        }

        static string LeerCodigo(string mensaje, string codigo1 = "", string codigo2 = "")
        {
            while (true)
            {
                string codigo = LeerTexto(mensaje).Trim();

                if (codigo.ToUpper() != codigo1.ToUpper() && codigo.ToUpper() != codigo2.ToUpper())
                { 
                    return codigo;

                }

                Console.WriteLine("Error: el código ya existe. Ingrese un código único.");

            }

        }

    }
}
