using System;
using System.Collections.Generic;
using System.Text;

namespace EDD_ListaEnlazada_Nestor_Sanchez
{
    internal class Nodo
    {
        public int Dato { get; set; }

        public Nodo? Siguiente { get; set; }

        public Nodo(int dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }
}
