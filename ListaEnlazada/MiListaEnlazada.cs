using System;
using System.Text;

namespace ListaEnlazada.Logica
{
    public class MiListaEnlazada
    {
        private Nodo _inicio;
        private Nodo _fin;
        private int _cant;
        private int _comp;

        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cant = 0;
        }

        public bool vacia => _cant == 0;
        public int Cant => _cant;
        public int Comp => _comp;


        public void Agregar(int num)
        {
            Nodo nvo = new Nodo(num);
            if (vacia)
            {
                _inicio = nvo;
                _fin = nvo;
            }
            else
            {
                _fin.Siguiente = nvo;
                _fin = nvo;
            }
            _cant++;
        }

        public void Insertar(int num, int posic)
        {
            if (posic >= _cant)
            {
                Agregar(num);
                return;
            }

            Nodo nvo = new Nodo(num);
            if (posic <= 0)
            {
                nvo.Siguiente = _inicio;
                _inicio = nvo;
            }
            else
            {
                Nodo ant = ObtenerNodo(posic - 1);
                nvo.Siguiente = ant.Siguiente;
                ant.Siguiente = nvo;
            }
            _cant++;
        }

        //eliminae por posición, nos da  true si se elimino o false si la posición no existe
        public bool Eliminar(int posic)
        {
            if (vacia)
            {
                return false;
            }
            if (posic < 0 || posic >= _cant)
            {
                return false;
            }

            if (posic == 0)
            {
                _inicio = _inicio.Siguiente;
                if (_inicio == null)
                {
                    _fin = null;
                }
            }
            else
            {
                Nodo ant = ObtenerNodo(posic - 1);
                Nodo elim = ant.Siguiente;
                ant.Siguiente = elim.Siguiente;
                if (elim == _fin)
                {
                    _fin = ant;
                }
            }
            _cant--;
            return true;
        }

        public override string ToString()
        {
            if (vacia)
            {
                return "La lista está vacía";
            }

            StringBuilder sal = new StringBuilder();
            int cont = 0;
            Nodo act = _inicio;
            while (act != null)
            {
                sal.Append(' ').Append(act.Dato).Append('\t');
                cont++;
                if (cont > 9)
                {
                    cont = 0;
                    sal.Append('\n');
                }
                act = act.Siguiente;
            }
            return sal.ToString();
        }

        private Nodo ObtenerNodo(int posic)
        {
            Nodo act = _inicio;
            for (int i = 0; i < posic; i++)
            {
                act = act.Siguiente;
            }
            return act;
        }

        //commit 3
        public bool EsPar(int num)
        {
            return num % 2 == 0;
        }

        public bool EsPrimo(int num)
        {
            if (num < 2) return false;
            if (num == 2) return true;
            if (num % 2 == 0) return false;

            for (int i = 3; (long)i * i <= num; i += 2)
            {
                if (num % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        public MiListaEnlazada ObtenerPares()
        {
            MiListaEnlazada pares = new MiListaEnlazada();
            Nodo act = _inicio;
            while (act != null)
            {
                if (EsPar(act.Dato))
                {
                    pares.Agregar(act.Dato);
                }
                act = act.Siguiente;
            }
            return pares;
        }

        public MiListaEnlazada ObtenerPrimos()
        {
            MiListaEnlazada primos = new MiListaEnlazada();
            Nodo act = _inicio;
            while (act != null)
            {
                if (EsPrimo(act.Dato))
                {
                    primos.Agregar(act.Dato);
                }
                act = act.Siguiente;
            }
            return primos;
        }

        //commit 4
        //aca elimina el  valor 
        public bool EliminarValor(int val)
        {
            Nodo primero = null;
            Nodo nuevo = _inicio;

            while (nuevo != null)
            {
                if (nuevo.Dato == val)
                {
                    if (primero == null)
                    {
                        _inicio = nuevo.Siguiente;
                    }
                    else
                    {
                        primero.Siguiente = nuevo.Siguiente;
                    }
                    if (nuevo == _fin)
                    {
                        _fin = primero;
                    }
                    _cant--;
                    return true;
                }
                primero = nuevo;
                nuevo = nuevo.Siguiente;
            }
            return false;
        }

        //
        public bool Cambiar(int posic, int nvoValor)
        {
            if (posic < 0 || posic >= _cant)
            {
                return false;
            }
            Nodo act = ObtenerNodo(posic);
            act.Dato = nvoValor;
            return true;
        }


        //vaciar list  y llenar con num aleatorios ww
        public void Llenar(int total, int min, int max)
        {
            //se cambian los valores cuando el primero es mayor que el segundo 


            if (min > max)
            {
                int x = min;
                min = max;
                max = x;
            }

            _inicio = null;
            _fin = null;
            _cant = 0;

            Random rnd = new Random();
            for (int i = 0; i < total; i++)
            {
                Agregar(rnd.Next(min, max));
            }
        }

        //commit 5
        //recorree nodo por nodo
        public int BusquedaSecuencial(int val)
        {
            Nodo act = _inicio;
            int posic = 0;
            while (act != null)
            {
                if (act.Dato == val)
                {
                    return posic;
                }
                act = act.Siguiente;
                posic++;
            }
            return -1;
        }

        //igual  que la anterior pero cuenta las comparaciones 
        public int BusquedaSecuencialMejorada(int val)
        {
            //agg comp al inicio 
            _comp = 0;
            Nodo act = _inicio;
            int posic = 0;
            while (act != null)
            {
                _comp++;
                if (act.Dato == val)
                {
                    return posic;
                }
                act = act.Siguiente;
                posic++;
            }
            return -1;
        }

        //busca todos los numero iguales que salen             
        public MiListaEnlazada BuscarTodos(int val)
        {
            MiListaEnlazada posiciones = new MiListaEnlazada();
            Nodo act = _inicio;
            int posic = 0;
            while (act != null)
            {
                if (act.Dato == val)
                {
                    posiciones.Agregar(posic);
                }
                act = act.Siguiente;
                posic++;
            }
            return posiciones;
        }

        //mejorar 
        //si funciona pero se ven todos los registros 
        //asi que clausurado, cambiar despues 
        public string ComoTexto()
        {
            StringBuilder sal = new StringBuilder();
            Nodo act = _inicio;
            // while (act != null)//cambiar para que solo se muestren

            int count = 0;
            while (act != null)   //asi da error en la linea de abajo  con || cant > 10
            {
                sal.Append(act.Dato);
                if (act.Siguiente != null)
                {
                    sal.Append(", ");
                }
                act = act.Siguiente;
                count++;
                if (count >= 10) //aca ya jalaaaaaaa
                {
                    sal.Append("etc...");
                    return sal.ToString();

                }
            }
            return sal.ToString();
        }




        //Burbuja: compara cada nodo con el siguiente y los intercambia si estan al revés.
        //En cada pasada el mayor se va al final. Si una pasada no cambia nada, ya está ordenada
        public void OrdenamientoBurbuja()
        {
            if (_cant < 2)
            {
                return;
            }

            int lim = _cant;
            bool camb = true;
            while (camb)
            {
                camb = false;
                Nodo act = _inicio;
                for (int i = 0; i < lim - 1; i++)
                {
                    if (act.Dato > act.Siguiente.Dato)
                    {
                        Intercambiar(act, act.Siguiente);
                        camb = true;
                    }
                    act = act.Siguiente;
                }
                lim--;
            }
        }

        //en cada recorrido busca el valor min y lo pone al inicio de lo que falta ordenar
        public void OrdenamientoSeleccion()
        {
            Nodo i = _inicio;
            while (i != null)
            {
                Nodo min = i;
                Nodo j = i.Siguiente;
                while (j != null)
                {
                    if (j.Dato < min.Dato)
                    {
                        min = j;
                    }
                    j = j.Siguiente;
                }
                if (min != i)
                {
                    Intercambiar(i, min);
                }
                i = i.Siguiente;
            }
        }

        //Inserción: toma cada nodo de la lista y lo enlaza en su posición correcta
        //dentro de una lista nueva (ord) que siempre va ordenada
        public void OrdenamientoInsercion()
        {
            if (_cant < 2)
            {
                return;
            }

            Nodo ord = null;
            Nodo act = _inicio;

            while (act != null)
            {
                Nodo sig = act.Siguiente; //se guarda el siguiente antes de mover el nodo

                if (ord == null || act.Dato < ord.Dato)
                {
                    //va al inicio de la lista ordenada
                    act.Siguiente = ord;
                    ord = act;
                }
                else
                {
                    //se busca el nodo después del cual debe ir
                    Nodo aux = ord;
                    while (aux.Siguiente != null && aux.Siguiente.Dato <= act.Dato)
                    {
                        aux = aux.Siguiente;
                    }
                    act.Siguiente = aux.Siguiente;
                    aux.Siguiente = act;
                }
                act = sig;
            }

            _inicio = ord;

            //como el orden cambió, se busca de nuevo el último nodo
            Nodo ult = _inicio;
            while (ult.Siguiente != null)
            {
                ult = ult.Siguiente;
            }
            _fin = ult;
        }

        //cambia los datos de dos nodos
        private void Intercambiar(Nodo a, Nodo b)
        {
            int x = a.Dato;
            a.Dato = b.Dato;
            b.Dato = x;
        }


    }
}