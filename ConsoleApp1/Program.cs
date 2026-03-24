using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Habitacion
    {
        public int codigo;
        public int tipo;
        public double precio;
        public int cantidad;
        public int estado;

        Dictionary<Habitacion, int> habitaciones = new Dictionary<Habitacion, int>();
        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.WriteLine("---BIENVENIDO---");
                Console.WriteLine("1. Agregar Habitacion");
                Console.WriteLine("2. Modificar Habitacion");
                Console.WriteLine("3. Eliminar Habitacion");
                Console.WriteLine("4. Buscar Habitacion");
                Console.WriteLine("5. Mostrar Habitaciones");
                Console.WriteLine("6. Registrar Reserva");
                Console.WriteLine("7. Registar Salida de Huesped");
                Console.WriteLine("8. Mostrar Habitacion mas cara");
                Console.WriteLine("9. Mostrar la habitación con menor cantidad de noches reservadas");
                Console.WriteLine("10. Mostrar el valor total estimado de reservaciones");
                Console.WriteLine("11. Salir");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("");
                        Console.WriteLine("1. Agregar Habitacion");
                        Console.WriteLine("");
                        Console.WriteLine("Ingrese el codigo de Habitacion");
                        
                        Console.WriteLine("Ingrese el tipo de Habitacion");
                        Console.WriteLine("Ingrese el Precio por Noche");
                        Console.WriteLine("Ingrese la Cantidad de Noches");
                        Console.WriteLine("Ingrese el Estado de Habitacion");
                        break;
                    case 2:
                        Console.WriteLine("2. Modificar Habitacion");
                        break;
                    case 3:
                        Console.WriteLine("3. Eliminar Habitacion");
                        break;
                    case 4:
                        Console.WriteLine("4. Buscar Habitacion");
                        break;
                    case 5:
                        Console.WriteLine("5. Agregar Habitacion");
                        break;
                    case 6:
                        Console.WriteLine("6. Agregar Habitacion");
                        break;
                    case 7:
                        Console.WriteLine("7. Agregar Habitacion");
                        break;
                    case 8:
                        Console.WriteLine("8. Agregar Habitacion");
                        break;
                    case 9:
                        Console.WriteLine("9. Agregar Habitacion");
                        break;
                    case 10:
                        Console.WriteLine("10. Agregar Habitacion");
                        break;
                    case 11:
                        Console.WriteLine("---Hasta Luego---");
                        break;
                    default:
                        Console.WriteLine("----ERROR----");
                        break;
                }
            }while (opcion != 11);
        }
    }
}
