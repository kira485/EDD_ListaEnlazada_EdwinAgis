using ListaEnlazada.Logica;
using System.Text;

public class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        MiListaEnlazada lista = new MiListaEnlazada();
        StringBuilder hist = new StringBuilder();
        //aca van los mnj

        int opc = 0;
        while (opc != 7)
        {
            MostrarMenu();
            Console.WriteLine(hist); //aca historial debajo del menu
            opc = LeerEntero("Ingresa opcion: ");
            try
            {
                switch (opc)
                {
                    case 1: //agg
                        {
                            int num = LeerEntero("Número a agregar: ");
                            lista.Agregar(num);
                            hist.AppendLine($"--Se agregó el {num}");
                            break;
                        }
                    //insertaar
                    case 2:
                        {
                            int num = LeerEntero("Número a insertar: ");
                            int posic = LeerEntero("Posición: ");
                            lista.Insertar(num, posic);
                            hist.AppendLine($"-- Se insertó el {num} en la posición {posic}");
                            break;
                        }
                    case 3:
                        //remover
                        {
                            int posic = LeerEntero("Posición a eliminar: ");
                            lista.Eliminar(posic);
                            hist.AppendLine($"-- Se eliminó el elemento de la posición {posic}");
                            break;
                        }
                    case 4:
                        //Ver elementos 
                        hist.AppendLine($"-- Lista ({lista.Cant} elementos):");
                        hist.AppendLine(lista.ToString());
                        break;
                    case 5:
                        //Ver pares
                        {
                            MiListaEnlazada pares = lista.ObtenerPares();
                            hist.AppendLine($"-- Pares encontrados ({pares.Cant}):");
                            hist.AppendLine(pares.ToString());
                            break;
                        }
                    case 6:
                        //Ver primos
                        {
                            MiListaEnlazada primos = lista.ObtenerPrimos();
                            hist.AppendLine($"-- Primos encontrados ({primos.Cant}):");
                            hist.AppendLine(primos.ToString());
                            break;
                        }
                    case 7:
                        break;
                    default:
                        hist.AppendLine("-- Opcion no válida.");
                        break;
                }
            }
            catch (Exception ex)
            {
                hist.AppendLine($"-- Error: {ex.Message}");
            }
        }

        Console.WriteLine("Saliste");
    }

    private static void MostrarMenu()
    {
        Console.Clear();
        Console.WriteLine("---LISTA ENLAZADA---");
        Console.WriteLine(" 1.-Agregar");
        Console.WriteLine(" 2.-Insertar");
        Console.WriteLine(" 3.-Eliminar");
        Console.WriteLine(" 4.-Ver Lista");
        Console.WriteLine(" 5.-Obtener Pares");
        Console.WriteLine(" 6.-Obtener Primos");
        Console.WriteLine(" 7.-Salir\n");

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