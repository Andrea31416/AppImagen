using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppImagen
{
    public partial class Form1 : Form
    {
        ListaEnlazada<Metadato> lista = new ListaEnlazada<Metadato>();
        public Form1()
        {
            InitializeComponent();

            dataGridView1.Columns.Add("Nombre", "Nombre");
            dataGridView1.Columns.Add("Resolucion", "Resolucion");
            dataGridView1.Columns.Add("Tamaño", "Tamaño");
        }

        void MostrarLista()
        {
            dataGridView1.Rows.Clear();

            nodo<Metadato> actual = lista.cabeza;

            while (actual != null)
            {
                dataGridView1.Rows.Add(
                    actual.Value.Nombre,
                    actual.Value.Resolucion,
                    actual.Value.Tamanio
                );

                actual = actual.Next;
            }
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            Metadato c = new Metadato();

            c.Nombre = txtNombre.Text;
            c.Resolucion = txtResolucion.Text;
            c.Tamanio = txtTamanio.Text;

            lista.InsertarALaCabeza(c);

            MostrarLista();
            txtNombre.Clear();
            txtResolucion.Clear();
            txtTamanio.Clear();
            txtPosicion.Clear();
        }

        private void btnFinal_Click(object sender, EventArgs e)
        {
            Metadato c = new Metadato();

            c.Nombre = txtNombre.Text;
            c.Resolucion = txtResolucion.Text;
            c.Tamanio = txtTamanio.Text;

            lista.InsertarAlFinal(c);

            MostrarLista();
            txtNombre.Clear();
            txtResolucion.Clear();
            txtTamanio.Clear();
            txtPosicion.Clear();
        }

        private void btnMedio_Click(object sender, EventArgs e)
        {
            Metadato c = new Metadato();

            c.Nombre = txtNombre.Text;
            c.Resolucion = txtResolucion.Text;
            c.Tamanio = txtTamanio.Text;

            int posicion = int.Parse(txtPosicion.Text);

            lista.InsertarEnPosicion(c, posicion);

            MostrarLista();
            txtNombre.Clear();
            txtResolucion.Clear();
            txtTamanio.Clear();
            txtPosicion.Clear();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            int fila = dataGridView1.CurrentRow.Index;

            nodo<Metadato> actual = lista.cabeza;
            int contador = 0;

            while (actual != null)
            {
                if (contador == fila)
                {
                    lista.Eliminar(actual.Value);
                    break;
                }

                actual = actual.Next;
                contador++;
            }

            MostrarLista();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var actual = lista.cabeza;

            while (actual != null)
            {
                Metadato c = actual.Value;

                if (c.Nombre == txtBuscar.Text)
                {
                    MessageBox.Show(
                        "Nombre: " + c.Nombre +
                        "\nResolucion: " + c.Resolucion +
                        "\nTamanio: " + c.Tamanio
                    );
                    return;
                }

                actual = actual.Next;
            }

            MessageBox.Show("Contacto no encontrado");
        }
    }
}
