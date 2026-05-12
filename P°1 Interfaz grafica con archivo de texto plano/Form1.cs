using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P_1_Interfaz_grafica_con_archivo_de_texto_plano
{
    public partial class Form1 : Form
    {
        List<Producto> listaProductos = new List<Producto>();

        string archivo = "productos.txt";
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Producto p = new Producto();

            p.Id = int.Parse(txtId.Text);
            p.Nombre = txtNombre.Text;
            p.Precio = double.Parse(txtPrecio.Text);
            p.Stock = int.Parse(txtStock.Text);

            listaProductos.Add(p);

            MostrarDatos();

            Limpiar();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count > 0)
            {
                int indice = dgvProductos.SelectedRows[0].Index;

                listaProductos[indice].Id = int.Parse(txtId.Text);
                listaProductos[indice].Nombre = txtNombre.Text;
                listaProductos[indice].Precio = double.Parse(txtPrecio.Text);
                listaProductos[indice].Stock = int.Parse(txtStock.Text);

                MostrarDatos();

                MessageBox.Show("Registro modificado");
            }

        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow != null)
            {
                int indice = dgvProductos.CurrentRow.Index;

                listaProductos.RemoveAt(indice);

                MostrarDatos();

                Limpiar();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarArchivo();
            MostrarDatos();
        }
        private void CargarArchivo()
        {
            if (File.Exists(archivo))
            {
                string[] lineas = File.ReadAllLines(archivo);

                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split('|');

                    Producto p = new Producto();

                    p.Id = int.Parse(datos[0]);
                    p.Nombre = datos[1];
                    p.Precio = double.Parse(datos[2]);
                    p.Stock = int.Parse(datos[3]);

                    listaProductos.Add(p);
                }
            }
        }
        private void MostrarDatos()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = listaProductos;
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProductos.CurrentRow != null)
            {
                txtId.Text = dgvProductos.CurrentRow.Cells[0].Value.ToString();
                txtNombre.Text = dgvProductos.CurrentRow.Cells[1].Value.ToString();
                txtPrecio.Text = dgvProductos.CurrentRow.Cells[2].Value.ToString();
                txtStock.Text = dgvProductos.CurrentRow.Cells[3].Value.ToString();
            }
        }
        private void GuardarArchivo()
        {
            StreamWriter sw = new StreamWriter(archivo, false);

            foreach (Producto p in listaProductos)
            {
                sw.WriteLine(
                    p.Id + "" +
                    p.Nombre + "" +
                    p.Precio + "" +
                    p.Stock);
            }

            sw.Close();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            GuardarArchivo();

            Application.Exit();
        }
        private void Limpiar()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
        }
    }
}

