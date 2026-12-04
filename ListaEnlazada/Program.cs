using ListaEnlazada.Logica;
using System.Diagnostics;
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
        while (opc != 15)
        {
            MostrarMenu();
            Console.WriteLine(hist); //aca historial debajo del menu
            opc = LeerEntero("Ingresa opcion: ");

            switch (opc)
            {
                case 1: //agg
                    {
                        int num = LeerEntero("Número a agregar: ");
                        Stopwatch sw = Stopwatch.StartNew();
                        lista.Agregar(num);
                        sw.Stop();
                        hist.AppendLine("-- Se agregó el " + num);
                        hist.AppendLine(Tiempo(sw));
                        break;
                    }
                //insertaar
                case 2:
                    {
                        int num = LeerEntero("Número a insertar: ");
                        int posic = LeerEntero("Posición: ");
                        Stopwatch sw = Stopwatch.StartNew();
                        lista.Insertar(num, posic);
                        sw.Stop();
                        hist.AppendLine("-- Se insertó el " + num + " en la posición " + posic);
                        hist.AppendLine(Tiempo(sw));
                        break;
                    }
                case 3:
                    //remover por la posicion o con el  valor
                    {
                        int modo = LeerEntero("Eliminar por 1) Posición ---  2) Valor: ");
                        if (modo == 1)
                        {
                            int posic = LeerEntero("Posición a eliminar: ");
                            Stopwatch sw = Stopwatch.StartNew();
                            bool ok = lista.Eliminar(posic);
                            sw.Stop();
                            if (ok)
                            {
                                hist.AppendLine("-- Se eliminó el elemento de la posición " + posic);
                            }
                            else
                            {
                                hist.AppendLine("-- No se pudo eliminar: la posición no existe o la lista está vacía");
                            }
                            hist.AppendLine(Tiempo(sw));
                        }
                        else
                        {
                            int val = LeerEntero("Valor a eliminar: ");
                            Stopwatch sw = Stopwatch.StartNew();
                            bool ok = lista.EliminarValor(val);
                            sw.Stop();
                            if (ok)
                            {
                                hist.AppendLine("-- Se eliminó el valor " + val);
                            }
                            else
                            {
                                hist.AppendLine("-- El valor " + val + " no existe en la lista");
                            }
                            hist.AppendLine(Tiempo(sw));
                        }
                        break;
                    }
                case 4:
                    //cambiar 
                    {
                        int posic = LeerEntero("Posición a modificar: ");
                        int num = LeerEntero("Nuevo valor: ");
                        Stopwatch sw = Stopwatch.StartNew();
                        bool ok = lista.Cambiar(posic, num);
                        sw.Stop();
                        if (ok)
                        {
                            hist.AppendLine("-- Se cambió la posición " + posic + " por el valor " + num);
                        }
                        else
                        {
                            hist.AppendLine("-- No se pudo cambiar: la posición " + posic + " no existe");
                        }
                        hist.AppendLine(Tiempo(sw));
                        break;
                    }
                case 5:
                    //ver los elementos 
                    AgregarLista(hist, "Lista", lista);
                    break;
                case 6:
                    //llenarr aleatoriamente
                    {
                        int total = LeerEntero("Cantidad de registros: ");
                        int min = LeerEntero("Valor mínimo: ");
                        int max = LeerEntero("Valor máximo: ");
                        Stopwatch sw = Stopwatch.StartNew();
                        lista.Llenar(total, min, max);
                        sw.Stop();
                        hist.AppendLine("-- Lista se lleno con " + lista.Cant + " números aleatorios");
                        hist.AppendLine(Tiempo(sw));
                        break;
                    }
                case 7:
                    //pares
                    {
                        Stopwatch sw = Stopwatch.StartNew();
                        MiListaEnlazada pares = lista.ObtenerPares();
                        sw.Stop();
                        AgregarLista(hist, "Pares: ", pares);
                        hist.AppendLine(Tiempo(sw));
                        break;
                    }
                case 8:
                    //primos
                    {
                        Stopwatch sw = Stopwatch.StartNew();
                        MiListaEnlazada primos = lista.ObtenerPrimos();
                        sw.Stop();
                        AgregarLista(hist, "Primos: ", primos);
                        hist.AppendLine(Tiempo(sw));
                        break;
                    }
                case 15:
                    break;


                default:
                    hist.AppendLine("-- Opcion no válida.");
                    break;
            }
        }

        Console.WriteLine("Saliste, adioooos");
    }

    private static void MostrarMenu()
    {
        Console.Clear();
        Console.WriteLine("---LISTA ENLAZADA---");
        Console.WriteLine(" 1.-Agregar");
        Console.WriteLine(" 2.-Insertar");
        Console.WriteLine(" 3.-Eliminar");
        Console.WriteLine(" 4.-Cambiar");
        Console.WriteLine(" 5.-Mostrar Lista");
        Console.WriteLine(" 6.-Llenar Aleatoriamente");
        Console.WriteLine(" 7.-Obtener Pares");
        Console.WriteLine(" 8.-Obtener Primos");
        //9
        //10
        //11
        //etc esos quien los hace?

        Console.WriteLine("15.-Salir\n");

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
    //tiempo
    private static string Tiempo(Stopwatch sw)
    {
        long ns = (long)(sw.ElapsedTicks * (1000000000.0 / Stopwatch.Frequency));
        long min = ns / 60000000000;
        long resto = ns % 60000000000;
        long seg = resto / 1000000000;
        resto = resto % 1000000000;
        long ms = resto / 1000000;
        long nano = resto % 1000000;
        return "   Tiempo: " + min + " min-- " + seg + " s-- " + ms + " ms-- " + nano + " ns   (total: " + ns + " ns)";
    }



    //muestra la lista siempre
    private static void AgregarLista(StringBuilder hist, string titulo, MiListaEnlazada l)
    {
        hist.AppendLine("-- " + titulo + " (" + l.Cant + " elementos):");
        hist.AppendLine(l.ToString());
    }

}