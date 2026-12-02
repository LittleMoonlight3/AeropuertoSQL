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
    public class Pasajeros
    {
        Conexion con = new Conexion();

        public DataTable ObtenerTodosLosPasajeros()
        {
            using (SqlConnection conexion = con.conectar())
            {
                string query = "SELECT * FROM Pasajeros";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conexion);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }
        public void AgregarPasajeros(int IdVuelo, string apellido, string nombre, int Asiento)
        {
            using (SqlConnection conexion = con.conectar())
            {
                string query = "INSERT INTO Pasajeros (IdVuelo, apellido, nombre, Asiento) VALUES (@IdVuelo, @apellido, @nombre, @Asiento)";
                SqlCommand command = new SqlCommand(query, conexion);
                command.Parameters.AddWithValue("@IdVuelo", IdVuelo);
                command.Parameters.AddWithValue("@apellido", apellido);
                command.Parameters.AddWithValue("@nombre", nombre);
                command.Parameters.AddWithValue("@Asiento", Asiento);
                if (conexion.State == ConnectionState.Closed)
                {
                    conexion.Open();
                }
                command.ExecuteNonQuery();
            }
        }
        public void ModificarPasajeros(int idPasajero, int IdVuelo, string apellido, string nombre, int Asiento)
        {
            using (SqlConnection conexion = con.conectar())
            {
                string query = "UPDATE Pasajeros SET IdVuelo = @IdVuelo, apellido = @apellido, nombre = @nombre, Asiento = @Asiento WHERE IdPasajero = @IdPasajero";
                SqlCommand command = new SqlCommand(query, conexion);
                command.Parameters.AddWithValue("@IdPasajero", idPasajero);
                command.Parameters.AddWithValue("@IdVuelo", IdVuelo);
                command.Parameters.AddWithValue("@apellido", apellido);
                command.Parameters.AddWithValue("@nombre", nombre);
                command.Parameters.AddWithValue("@Asiento", Asiento);
                if (conexion.State == ConnectionState.Closed)
                {
                    conexion.Open();
                }
                command.ExecuteNonQuery();
            }
        }

        public void EliminarPasajeros(int idPasajero)
        {
            using (SqlConnection conexion = new Conexion().conectar())
            {
                string query = "DELETE FROM Pasajeros WHERE IdPasajero = @IdPasajero";
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@IdPasajero", idPasajero);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
