using AeropuertoSQL.CLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AeropuertoSQL.PL
{
    public partial class frmPasajeros : Form
    {
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        public frmPasajeros()
        {
            InitializeComponent();
        }

        private int idPasajeroSeleccionado = 0;

        private void frmDatosVuelos_Load_1(object sender, EventArgs e)
        {
            Pasajeros pasajeros = new Pasajeros();
            dataGridView2.DataSource = pasajeros.ObtenerTodosLosPasajeros();
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridView2.Rows[e.RowIndex];
                idPasajeroSeleccionado = Convert.ToInt32(fila.Cells["IdPasajero"].Value);
                txtIdVuelo.Text = fila.Cells["IdVuelo"].Value.ToString();
                txtapellido.Text = fila.Cells["apellido"].Value.ToString();
                txtnombre.Text = fila.Cells["nombre"].Value.ToString();
                txtAsiento.Text = fila.Cells["Asiento"].Value.ToString();
            }
        }


        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            Pasajeros pasajeros = new Pasajeros();
            int IdVuelo = Convert.ToInt32(txtIdVuelo.Text);
            string apellido = txtapellido.Text;
            string nombre = txtnombre.Text;
            int Asiento = Convert.ToInt32(txtAsiento.Text);
            pasajeros.AgregarPasajeros(IdVuelo, apellido, nombre, Asiento);
            MessageBox.Show("Datos agregados correctamente");
            dataGridView2.DataSource = pasajeros.ObtenerTodosLosPasajeros();
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            if (idPasajeroSeleccionado == 0)
            {
                MessageBox.Show("Por favor, selecciona un dato de la tabla primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Pasajeros pasajeros = new Pasajeros();
            int IdPasajero = idPasajeroSeleccionado;
            int IdVuelo = Convert.ToInt32(txtIdVuelo.Text);
            string apellido = txtapellido.Text;
            string nombre = txtnombre.Text;
            int Asiento = Convert.ToInt32(txtAsiento.Text);
            pasajeros.ModificarPasajeros(IdPasajero, IdVuelo, apellido, nombre, Asiento);
            MessageBox.Show("Datos modificados correctamente");
            dataGridView2.DataSource = pasajeros.ObtenerTodosLosPasajeros();
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (idPasajeroSeleccionado == 0)
            {
                MessageBox.Show("Por favor, selecciona un dato de la tabla primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show("¿Estás seguro de que deseas eliminar este dato?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                Pasajeros pasajeros = new Pasajeros();
                pasajeros.EliminarPasajeros(idPasajeroSeleccionado);

                MessageBox.Show("Dato eliminado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dataGridView2.DataSource = pasajeros.ObtenerTodosLosPasajeros();
                idPasajeroSeleccionado = 0;
                txtIdVuelo.Clear();
                txtapellido.Clear();
                txtnombre.Clear();
                txtAsiento.Clear();
            }
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Desea cerrar la ventana?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void txtBusqueda_KeyDown(object sender, KeyEventArgs e)
        {
            using (SqlConnection conexion = new Conexion().conectar())
            {
                string query = @"SELECT * FROM Pasajeros WHERE IdPasajero LIKE @IdPasajero";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conexion);
                adapter.SelectCommand.Parameters.AddWithValue("@IdPasajero", "%" + txtBusqueda.Text + "%");
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView2.DataSource = dataTable;
            }
        }
    }
}
