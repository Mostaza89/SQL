using MySql.Data.MySqlClient;
using Mysqlx.Cursor;
using SQL.Clases;
using System;
using System.Data;
using System.Windows.Forms;

namespace SQL
{
    public partial class Ventas : Form
    {
        private readonly Cone db = new Cone();

        public Ventas()
        {
            InitializeComponent();
            // Asegura que los datos se carguen al crear el formulario
            CargarDatos();

            // Manejar clicks en la fila (más confiable que CellContentClick para seleccionar)
            this.dataGridView1.CellClick += DataGridView1_CellClick;
        }

        private void CargarDatos()
        {
            try
            {
                using (MySqlConnection conexion = db.GetConnection())
                {
                    string query = "SELECT * FROM articulos";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conexion);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            TBid.Clear();
            TBarticulo.Clear();
            TBprecio.Clear();
        }

        private void BNagregararticulo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TBarticulo.Text))
            {
                MessageBox.Show("Escribe el nombre del artículo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(TBprecio.Text, out decimal precio))
            {
                MessageBox.Show("Precio inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conexion = db.GetConnection())
                using (MySqlCommand cmd = new MySqlCommand("INSERT INTO articulos (nombre, precio) VALUES (@nombre, @precio)", conexion))
                {
                    cmd.Parameters.AddWithValue("@nombre", TBarticulo.Text.Trim());
                    cmd.Parameters.Add("@precio", MySqlDbType.Decimal).Value = precio;
                    cmd.ExecuteNonQuery();
                }
                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BNeiminararticulo_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(TBid.Text, out int id))
            {
                MessageBox.Show("Id inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("¿Eliminar artículo con id " + id + "?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conexion = db.GetConnection())
                using (MySqlCommand cmd = new MySqlCommand("DELETE FROM articulos WHERE id=@id", conexion))
                {
                    cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
                    int afectadas = cmd.ExecuteNonQuery();
                    if (afectadas == 0)
                    {
                        MessageBox.Show("No se encontró el artículo para eliminar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BNmodificararticulo_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(TBid.Text, out int id))
            {
                MessageBox.Show("Id inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TBarticulo.Text))
            {
                MessageBox.Show("Escribe el nombre del artículo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(TBprecio.Text, out decimal precio))
            {
                MessageBox.Show("Precio inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conexion = db.GetConnection())
                using (MySqlCommand cmd = new MySqlCommand("UPDATE articulos SET nombre=@nombre, precio=@precio WHERE id=@id", conexion))
                {
                    cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
                    cmd.Parameters.AddWithValue("@nombre", TBarticulo.Text.Trim());
                    cmd.Parameters.Add("@precio", MySqlDbType.Decimal).Value = precio;
                    int afectadas = cmd.ExecuteNonQuery();
                    if (afectadas == 0)
                    {
                        MessageBox.Show("No se encontró el artículo para modificar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BNconsultararticulo_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(TBid.Text, out int id))
            {
                MessageBox.Show("Id inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conexion = db.GetConnection())
                using (MySqlCommand cmd = new MySqlCommand("SELECT nombre, precio FROM articulos WHERE id=@id", conexion))
                {
                    cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            TBarticulo.Text = reader["nombre"].ToString();
                            TBprecio.Text = reader["precio"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("Artículo no encontrado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Manejador usado por el constructor para seleccionar una fila completa al hacer click
        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Rows.Count > e.RowIndex)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                // Validar valores nulos por seguridad
                var idVal = row.Cells["id"].Value;
                var nombreVal = row.Cells["nombre"].Value;
                var precioVal = row.Cells["precio"].Value;

                if (idVal != null) TBid.Text = idVal.ToString(); else TBid.Clear();
                if (nombreVal != null) TBarticulo.Text = nombreVal.ToString(); else TBarticulo.Clear();
                if (precioVal != null) TBprecio.Text = precioVal.ToString(); else TBprecio.Clear();
            }
        }

        // Mantengo los stubs (si el diseñador los llama)
        private void TBid_TextChanged(object sender, EventArgs e) { }
        private void TBarticulo_TextChanged(object sender, EventArgs e) { }
        private void TBprecio_TextChanged(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            Usuario usuario = new Usuario();
            usuario.Show();
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            añadir añadir=new añadir();
            añadir.Show();
            this.Hide();
        }
    }
}
