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
    public partial class frmAerolineas : Form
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

        public frmAerolineas()
        {
            InitializeComponent();
        }

        private int idAerolineaSeleccionada = 0;

        private void frmAerolineas_Load_1(object sender, EventArgs e)
        {
            Aerolineas aerolineas = new Aerolineas();
            dataGridView2.DataSource = aerolineas.ObtenerTodosLosAerolineas();
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridView2.Rows[e.RowIndex];
                idAerolineaSeleccionada = Convert.ToInt32(fila.Cells["idAerolinea"].Value);
                txtnombreAerolinea.Text = fila.Cells["nombreAerolinea"].Value.ToString();
            }
        }


        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            Aerolineas aerolineas = new Aerolineas();
            string nombreAerolinea = txtnombreAerolinea.Text;
            aerolineas.AgregarAerolineas(nombreAerolinea);
            MessageBox.Show("Datos agregados correctamente");
            dataGridView2.DataSource = aerolineas.ObtenerTodosLosAerolineas();
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            if (idAerolineaSeleccionada == 0)
            {
                MessageBox.Show("Por favor, selecciona un dato de la tabla primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Aerolineas aerolineas = new Aerolineas();
            string nombreAerolinea = txtnombreAerolinea.Text;
            aerolineas.ModificarAerolineas(idAerolineaSeleccionada, nombreAerolinea);
            MessageBox.Show("Datos modificados correctamente");
            dataGridView2.DataSource = aerolineas.ObtenerTodosLosAerolineas();
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (idAerolineaSeleccionada == 0)
            {
                MessageBox.Show("Por favor, selecciona un dato de la tabla primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show("¿Estás seguro de que deseas eliminar este dato?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                Aerolineas aerolineas = new Aerolineas();
                aerolineas.EliminarAerolineas(idAerolineaSeleccionada);

                MessageBox.Show("Dato eliminado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dataGridView2.DataSource = aerolineas.ObtenerTodosLosAerolineas();
                idAerolineaSeleccionada = 0;
                txtnombreAerolinea.Clear();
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
                string query = @"SELECT * FROM Aerolinea WHERE idAerolinea LIKE @idAerolinea";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conexion);
                adapter.SelectCommand.Parameters.AddWithValue("@idAerolinea", "%" + txtBusqueda.Text + "%");
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView2.DataSource = dataTable;
            }
        }
    }
}
