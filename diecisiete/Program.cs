// Cree un sistema básico de inventario con menú que permita agregar, eliminar y mostrar productos.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<int, string> inventario = new Dictionary<int, string>();
        int opcion;

        do
        {
            Console.WriteLine("|   INVENTARIO BÁSICO   |");
            Console.WriteLine("| 1. Agregar producto   |");
            Console.WriteLine("| 2. Eliminar producto  |");
            Console.WriteLine("| 3. Mostrar productos  |");
            Console.WriteLine("| 4. Salir              |");
            Console.WriteLine("< Seleccione una opción > ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese ID: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Ingrese nombre del producto: ");
                    string nombre = Console.ReadLine();

                    inventario.Add(id, nombre);
                    Console.WriteLine("Producto agregado correctamente.");
                    break;

                case 2:
                    Console.Write("Ingrese ID a eliminar: ");
                    id = int.Parse(Console.ReadLine());

                    if (inventario.Remove(id))
                    {
                        Console.WriteLine("Producto eliminado correctamente.");
                    }
                    else
                    {
                        Console.WriteLine("No existe un producto con ese ID.");
                    }
                    break;

                case 3:
                    Console.WriteLine("| LISTADO DE PRODUCTOS |");
                    foreach (var producto in inventario)
                    {
                        Console.WriteLine("ID: " + producto.Key + ", Nombre: " + producto.Value);
                    }
                    Console.WriteLine();
                    break;

                case 4:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción No válida.");
                    break;
            }

        } while (opcion != 4);
    }
}