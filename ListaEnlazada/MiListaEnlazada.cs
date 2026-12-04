using System;
using System.Text;

namespace ListaEnlazada.Logica
{
    public class MiListaEnlazada
    {
        private Nodo _inicio;
        private Nodo _fin;
        private int _cant;

        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cant = 0;
        }

        public bool vacia => _cant == 0;
        public int Cant => _cant;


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

        //Elimina por posición. Devuelve true si se eliminó, false si la posición no existe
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
        //aca elina valor 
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

        //sdfdsf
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
    }
}