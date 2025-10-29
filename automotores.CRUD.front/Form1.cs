using automotores.BACK;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace automotores.CRUD.front
{
    public partial class frmInicio : Form

    {
        Autos autos = new Autos();
        public frmInicio()
        {
            InitializeComponent();

            
            dgvAutos.Columns.Add("Nombre", "Nombre");
            dgvAutos.Columns.Add("Pintura", "Pintura");
            dgvAutos.Columns.Add("Precio", "Precio");

            // Cargar lista al iniciar
            CargarLista();

            // Evento para guardar al cerrar
            this.FormClosing += new FormClosingEventHandler(frmInicio_FormClosing);

        }
        private void CargarLista()
        {
            dgvAutos.Rows.Clear();
            foreach (DataRow row in autos.Lista.Rows)
            {
                dgvAutos.Rows.Add(row["Nombre"], row["Pintura"], row["Precio"]);
            }
        }

        private void btAgregar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtPintura.Text == "" || txtPrecio.Text == "")
            {
                MessageBox.Show("Complete todos los campos antes de agregar.");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                MessageBox.Show("Ingrese un precio válido.");
                return;
            }

            Auto auto = new Auto()
            {
                Nombre = txtNombre.Text,
                Pintura = txtPintura.Text,
                Precio = precio
            };

            autos.Insert(auto);
            CargarLista();
            Limpiar();
        }
        
        private void btBuscar_Click(object sender, EventArgs e)
        {
            dgvAutos.Rows.Clear();
            string nombre = txtNombre.Text.ToLower();

            foreach (DataRow row in autos.Lista.Rows)
            {
                if (nombre == "" || row["Nombre"].ToString().ToLower() == nombre)
                {
                    dgvAutos.Rows.Add(row["Nombre"], row["Pintura"], row["Precio"]);
                }
            }
        }

        private void btActualizar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Ingrese el nombre del auto a actualizar.");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                MessageBox.Show("Ingrese un precio válido.");
                return;
            }

            bool actualizado = autos.Actualizar(txtNombre.Text, txtPintura.Text, precio);
            if (actualizado)
                MessageBox.Show("Auto actualizado correctamente.");
            else
                MessageBox.Show("Auto no encontrado.");

            CargarLista();
            Limpiar();
        }

        private void btEliminar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Ingrese el nombre del auto a eliminar.");
                return;
            }

            bool eliminado = autos.Eliminar(txtNombre.Text);
            if (eliminado)
                MessageBox.Show("Auto eliminado.");
            else
                MessageBox.Show("Auto no encontrado.");

            CargarLista();
            Limpiar();
        }

        private void Limpiar()
        {
            txtNombre.Text = "";
            txtPintura.Text = "";
            txtPrecio.Text = "";
            txtNombre.Focus();
        }
        // Guardar al cerrar el formulario
        private void frmInicio_FormClosing(object sender, FormClosingEventArgs e)
        {
            autos.GuardarEnArchivo();
        }
    }
 
}
