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
                        AgregarLista(hist, "Pares ", pares);
                        hist.AppendLine(Tiempo(sw));
                        break;
                    }
                case 8:
                    //primos
                    {
                        Stopwatch sw = Stopwatch.StartNew();
                        MiListaEnlazada primos = lista.ObtenerPrimos();
                        sw.Stop();
                        AgregarLista(hist, "Primos ", primos);
                        hist.AppendLine(Tiempo(sw));
                        break;
                    }

                //comit 5 creo 
                //hasta el 11
                case 9:
                    //busqueda por posicion 
                    {
                        int val = LeerEntero("Valor a buscar: ");
                        Stopwatch sw = Stopwatch.StartNew();
                        int pos = lista.BusquedaSecuencial(val);
                        sw.Stop();
                        if (pos >= 0)
                        {
                            hist.AppendLine("-- El " + val + " se encontró en la posición " + pos);
                        }
                        else
                        {
                            hist.AppendLine("-- El " + val + " no se encontró en la lista");
                        }
                        hist.AppendLine(Tiempo(sw));
                        break;
                    }
                case 10:
                    //busqueda por posicion pero con comparaciones 
                    {
                        int val = LeerEntero("Valor a buscar: ");
                        Stopwatch sw = Stopwatch.StartNew();
                        int pos = lista.BusquedaSecuencialMejorada(val);
                        sw.Stop();
                        if (pos >= 0)
                        {
                            hist.AppendLine("-- El " + val + " se encontró en la posición " + pos);
                        }
                        else
                        {
                            hist.AppendLine("-- El " + val + " no se encontró en la lista");
                        }
                        hist.AppendLine("   Comparaciones realizadas: " + lista.Comp);
                        hist.AppendLine(Tiempo(sw));
                        break;
                    }
                case 11:
                    //buscar todas las veces que sale un num
                    {
                        int val = LeerEntero("Valor a buscar: ");
                        Stopwatch sw = Stopwatch.StartNew();
                        MiListaEnlazada posiciones = lista.BuscarTodos(val);
                        sw.Stop();
                        if (posiciones.vacia)
                        {
                            hist.AppendLine("-- El " + val + " no se encontró en la lista");
                        }
                        else
                        {
                            hist.AppendLine("-- El " + val + " aparece " + posiciones.Cant + " veces");

                            //  quitar como comentario cuando sean pocos registros o poner un if pa que se vea
                            //  solo cuando sean menos de 10 o solo se muestres los primeros 10
                            hist.AppendLine("   Posiciones: " + posiciones.ComoTexto());
                        }
                        hist.AppendLine(Tiempo(sw));
                        break;
                    }

                case 12:
                    //ordenamiento burbuja
                    {
                        if (lista.Cant <= 1000)
                        {
                            AgregarLista(hist, "Antes--Burbuja", lista);
                        }
                        Stopwatch sw = Stopwatch.StartNew();
                        lista.OrdenamientoBurbuja();
                        sw.Stop();
                        if (lista.Cant <= 1000)
                        {
                            AgregarLista(hist, "Después--Burbuja", lista);
                        }
                        hist.AppendLine("-- Lista ordenada con Burbuja (" + lista.Cant + " elementos)");
                        hist.AppendLine(Tiempo(sw));
                        break;
                    }
                case 13:
                    //ordenamiento seleccion
                    {
                        if (lista.Cant <= 1000)
                        {
                            AgregarLista(hist, "Antes (Selección)", lista);
                        }
                        Stopwatch sw = Stopwatch.StartNew();
                        lista.OrdenamientoSeleccion();
                        sw.Stop();
                        if (lista.Cant <= 1000)
                        {
                            AgregarLista(hist, "Después (Selección)", lista);
                        }
                        hist.AppendLine("-- Lista ordenada con Selección (" + lista.Cant + " elementos)");
                        hist.AppendLine(Tiempo(sw));
                        break;
                    }
                case 14:
                    //ordenamiento insercion
                    {
                        if (lista.Cant <= 1000)
                        {
                            AgregarLista(hist, "Antes (Inserción)", lista);
                        }
                        Stopwatch sw = Stopwatch.StartNew();
                        lista.OrdenamientoInsercion();
                        sw.Stop();
                        if (lista.Cant <= 1000)
                        {
                            AgregarLista(hist, "Después (Inserción)", lista);
                        }
                        hist.AppendLine("-- Lista ordenada con Inserción (" + lista.Cant + " elementos)");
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
        Console.WriteLine("---LISTA ENLAZADA---\n");
        Console.WriteLine(" 1.-Agregar");
        Console.WriteLine(" 2.-Insertar");
        Console.WriteLine(" 3.-Eliminar");
        Console.WriteLine(" 4.-Cambiar");
        Console.WriteLine(" 5.-Mostrar Lista");
        Console.WriteLine(" 6.-Llenar Aleatoriamente");
        Console.WriteLine(" 7.-Obtener Pares");
        Console.WriteLine(" 8.-Obtener Primos");
        Console.WriteLine(" 9.-Búsqueda Secuencial");
        Console.WriteLine("10.-Búsqueda Mejorada");
        Console.WriteLine("11.-Buscar Todos");
        Console.WriteLine("12.-Ordenamiento Burbuja");
        Console.WriteLine("13.-Ordenamiento Selección");
        Console.WriteLine("14.-Ordenamiento Inserción");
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
        return "   Tiempo: " + min + " min || " + seg + " s || " + ms + " ms || " + nano + " ns   (total: " + ns + " ns)";
    }



    //muestra la lista siempre
    private static void AgregarLista(StringBuilder hist, string titulo, MiListaEnlazada l)
    {
        hist.AppendLine("-- " + titulo + " (" + l.Cant + " elementos):");
        hist.AppendLine(l.ToString());
    }

}