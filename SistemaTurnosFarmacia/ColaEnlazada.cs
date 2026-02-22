using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaTurnosFarmacia
{
    public class ColaEnlazada
    {
        private Nodo frente;
        private Nodo final;

        public ColaEnlazada()
        {
            frente = null;
            final = null;
        }

        // ENCOLAR (agrega al final)
        public void Encolar(string turno, string nombre)
        {
            Nodo nuevo = new Nodo(turno, nombre);

            if (frente == null)
            {
                frente = nuevo;
                final = nuevo;
            }
            else
            {
                final.Siguiente = nuevo;
                final = nuevo;
            }
        }

        // DESENCOLAR (quita el primero - FIFO)
        public string Desencolar()
        {
            if (frente == null)
                return null;

            string nombre = frente.Nombre;
            frente = frente.Siguiente;

            if (frente == null)
                final = null;

            return nombre;
        }

        // MOSTRAR TODOS
        public string MostrarTodos()
        {
            StringBuilder sb = new StringBuilder();
            Nodo actual = frente;

            while (actual != null)
            {
                sb.AppendLine(actual.Nombre);
                actual = actual.Siguiente;
            }

            return sb.ToString();
        }

        public Nodo ObtenerFrente()
        {
            return frente;
        }

        public bool EstaVacia()
        {
            return frente == null;
        }
    }
}
