using System;
using System.Collections.Generic;
using System.Text;

namespace ListaEnlazada.Logica
{
    public class Nodo
    {
        public int Dato;
        public Nodo Siguiente;


        public Nodo(int dato)//aca es el constrctor principal arturo 
        {
            Dato = dato;
            Siguiente = null;
        }
    }
}
