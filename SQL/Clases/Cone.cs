using MySql.Data.MySqlClient;
using System;

namespace SQL.Clases
{
    public class Cone
    {
        private string conexionString = "server=localhost;database=ventas;user=root;password=10500Perritos.;AllowUserVariables=True;";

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
                throw new Exception("Error de conexión: " + ex.Message);
            }
        }
    }
}
