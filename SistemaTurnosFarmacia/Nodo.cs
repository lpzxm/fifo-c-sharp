using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaTurnosFarmacia
{
    public class Nodo
    {
        public string Turno;
        public string Nombre;
        public Nodo Siguiente;

        public Nodo(string turno, string nombre)
        {
            Turno = turno;
            Nombre = nombre;
            Siguiente = null;
        }
    }
}
