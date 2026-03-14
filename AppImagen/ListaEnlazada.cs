using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppImagen
{
    public class ListaEnlazada<T>
    {
        public nodo<T> cabeza { get; set; }
        public nodo<T> ultimo { get; set; }

        public int count { get; set; }

        public int Count => count;
        public bool IsEmpty => count == 0;

        // Insertar al inicio
        public void InsertarALaCabeza(T value)
        {
            var newNodo = new nodo<T>(value);

            newNodo.Next = cabeza;
            cabeza = newNodo;

            if (ultimo == null)
                ultimo = cabeza;

            count++;
        }

        // Insertar al final
        public void InsertarAlFinal(T value)
        {
            var newNodo = new nodo<T>(value);

            if (IsEmpty)
            {
                cabeza = newNodo;
                ultimo = newNodo;
            }
            else
            {
                ultimo.Next = newNodo;
                ultimo = newNodo;
            }

            count++;

        }

        // Insertar en una posición
        public void InsertarEnPosicion(T value, int posicion)
        {
            if (posicion <= 1)
            {
                InsertarALaCabeza(value);
                return;
            }

            if (posicion > count)
            {
                InsertarAlFinal(value);
                return;
            }

            var newNodo = new nodo<T>(value);
            var actual = cabeza;

            for (int i = 1; i < posicion - 1; i++)
            {
                actual = actual.Next;
            }

            newNodo.Next = actual.Next;
            actual.Next = newNodo;

            count++;
        }

        // Eliminar
        public void Eliminar(T value)
        {
            if (IsEmpty)
                return;

            if (cabeza.Value.Equals(value))
            {
                cabeza = cabeza.Next;
                count--;
                return;
            }

            var actual = cabeza;

            while (actual.Next != null && !actual.Next.Value.Equals(value))
            {
                actual = actual.Next;
            }

            if (actual.Next != null)
            {
                actual.Next = actual.Next.Next;
                count--;
            }
        }

        // Buscar
        public nodo<T> Buscar(T value)
        {
            var actual = cabeza;

            while (actual != null)
            {
                if (actual.Value.Equals(value))
                    return actual;

                actual = actual.Next;
            }

            return null;
        }
    }
}
