using MySql.Data.MySqlClient;
using System;

namespace SQL.Clases
{
    public class Cone
    {
        private string conexionString = "server=localhost;database=Ventas;user=usuario_app;password=;";

        public MySqlConnection GetConnection()
        {
            try
            {
                MySqlConnection conexion = new MySqlConnection(conexionString);
                conexion.Open();
                return conexion;
            }
            catch (MySqlException ex)
            {
                throw new Exception("Error de conexión a la base de datos: " + ex.Message);
            }
        }
    }
}