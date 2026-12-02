using AeropuertoSQL.CLL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeropuertoSQL
{
    public class Aerolineas
    {
        Conexion con = new Conexion();

        public DataTable ObtenerTodosLosAerolineas()
        {
            using (SqlConnection conexion = con.conectar())
            {
                string query = "SELECT * FROM Aerolinea";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conexion);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }
        public void AgregarAerolineas(string nombreAerolinea)
        {
            using (SqlConnection conexion = con.conectar())
            {
                string query = "INSERT INTO Aerolinea (nombreAerolinea) VALUES (@nombreAerolinea)";
                SqlCommand command = new SqlCommand(query, conexion);
                command.Parameters.AddWithValue("@nombreAerolinea", nombreAerolinea);
                if (conexion.State == ConnectionState.Closed)
                {
                    conexion.Open();
                }
                command.ExecuteNonQuery();
            }
        }
        public void ModificarAerolineas(int idAerolinea, string nombreAerolinea)
        {
            using (SqlConnection conexion = con.conectar())
            {
                string query = "UPDATE Aerolinea SET nombreAerolinea = @nombreAerolinea WHERE idAerolinea = @idAerolinea";
                SqlCommand command = new SqlCommand(query, conexion);
                command.Parameters.AddWithValue("@idAerolinea", idAerolinea);
                command.Parameters.AddWithValue("@nombreAerolinea", nombreAerolinea);
                if (conexion.State == ConnectionState.Closed)
                {
                    conexion.Open();
                }
                command.ExecuteNonQuery();
            }
        }

        public void EliminarAerolineas(int idAerolinea)
        {
            using (SqlConnection conexion = new Conexion().conectar())
            {
                string query = "DELETE FROM Aerolinea WHERE idAerolinea = @idAerolinea";
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@idAerolinea", idAerolinea);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
