using ListaEnlazada;
using ListaEnlazada.Logica;
using System.Text;

public class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        MiListaEnlazada lista = new MiListaEnlazada();
        int opc = 0;

        while (opc != 6)
        {
            MostrarMenu();
            opc = LeerEntero("Ingresa opcion: ");
            try
            {
                switch (opc)
                {
                    case 1: //agg
                        {
                            int num = LeerEntero("Número a agregar: ");
                            lista.Agregar(num);
                            Console.WriteLine("Número agregado.");
                            break;
                        }
                    //insertaar
                    case 2:
                        {
                            int num = LeerEntero("Número a insertar: ");
                            int posic = LeerEntero("Posición: ");
                            lista.Insertar(num, posic);
                            Console.WriteLine("Número insertado.");
                            break;
                        }
                    case 3:
                        //remover
                        {
                            int posic = LeerEntero("Posición a eliminar: ");
                            lista.Eliminar(posic);
                            Console.WriteLine("Elemento eliminado.");
                            break;
                        }
                    case 4:
                        //Ver elementos 
                        Console.WriteLine($"\nElementos: {lista.Cant}");
                        Console.WriteLine(lista);
                        break;
                    case 6:
                        Console.WriteLine("Saliste");
                        break;
                    default:
                        Console.WriteLine("Opcion no válida.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            if (opc != 6)
            {
                Console.WriteLine("\nPresiona enter");
                Console.ReadKey();
            }
        }
    }

    private static void MostrarMenu()
    {
        Console.Clear();
        Console.WriteLine("\n\nLISTA ENLAZADA\n\n");
        Console.WriteLine(" 1.-Agregar\n");
        Console.WriteLine(" 2.-Insertar\n");
        Console.WriteLine(" 3.-Eliminar\n");
        Console.WriteLine(" 4.-Ver Lista\n");
        Console.WriteLine(" 6.-Salir\n");

    }

    private static int LeerEntero(string msj)
    {
        while (true)
        {
            Console.Write(msj);
            if (int.TryParse(Console.ReadLine(), out int num))
            {
                return num;
            }
            Console.WriteLine("ingresa un numero entero");
        }
    }
}