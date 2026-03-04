using System;
namespace CaribeMarket
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Inserte su Nombre: ");
            String nombre = Console.ReadLine();

            Console.WriteLine("Inserte su Edad:");
            int edad = int.Parse(Console.ReadLine());

            Console.WriteLine("Inserte su Correo:");
            String correo = Console.ReadLine();

            Console.WriteLine("Inserte su Numero de Telefono:");
            String telefono = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nombre) || edad <= 0)
            {
                Console.WriteLine("Estado del Cliente: Rechazado");
            }
            else
                if (!string.IsNullOrWhiteSpace(nombre) && (!string.IsNullOrWhiteSpace(correo) || !string.IsNullOrWhiteSpace(telefono)))
                {
                    Console.WriteLine("Estado del Cliente: Activo");
                }
                else
                {
                    Console.WriteLine("Estado del Cliente: Pendiente");
                }

            Console.ReadKey();

        }
    }
}