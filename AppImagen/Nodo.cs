using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppImagen
{
    public sealed class nodo<T>
    {
        public T Value { get; set; }
        public nodo<T> Next { get; set; }

        public nodo(T value)
        {
            Value = value;
            Next = null;
        }
    }
}
