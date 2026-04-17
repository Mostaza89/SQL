using MySql.Data.MySqlClient;
using SQL.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SQL
{
    public partial class Usuario : Form
    {

        private bool Login(string user, string pass)
        {
            Cone db = new Cone();

            using (MySqlConnection conexion = db.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM usuario WHERE nombre_usuario = @user AND contraseña = @pass";

                using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@user", user);
                    cmd.Parameters.AddWithValue("@pass", pass);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        public Usuario()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void BNiniciarSesion_Click(object sender, EventArgs e)
        {
            string user = TB.Text.Trim();
            string pass = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Por favor, ingrese el usuario y la contraseña.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (Login(user, pass))
                {
                    MessageBox.Show("Inicio de sesión exitoso. Bienvenido " + user, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error de inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Usuario_Load(object sender, EventArgs e)
        {

        }

        private void BNvolver_Click(object sender, EventArgs e)
        {
            Ventas ventas= new Ventas();
            ventas.Show();
            this.Hide();

        }
    }
}
