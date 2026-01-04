using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Software_de_Betty_Variedades
{
    public partial class Formclientes : Form
    {
        SqlConnection conexion = new SqlConnection("Data Source=DERWIN123\\MSSQLSERVER02; Initial Catalog=Betty_VariedadesOficial; Integrated Security=True");

        public Formclientes()
        {
            InitializeComponent();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = row.Cells["IdClientes"].Value.ToString();
                textBox2.Text = row.Cells["Nombre"].Value.ToString();
                textBox3.Text = row.Cells["Apellido"].Value.ToString();
                textBox5.Text = row.Cells["Telefono"].Value.ToString();
                textBox4.Text = row.Cells["Correo"].Value.ToString();
                textBox6.Text = row.Cells["Direccion"].Value.ToString();
            }
        }

        private void Formclientes_Load(object sender, EventArgs e)
        {
            string consulta = "select IdClientes, Nombre, Apellido, Telefono, Correo, Direccion From Clientes";
            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
            DataTable dt = new DataTable();
            adaptador.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void CargarDatosClientesEnDataGridView()
        {

            string consultaClientes = "SELECT IdClientes, Nombre, Apellido, Telefono, Correo, Direccion FROM Clientes";
            SqlDataAdapter adaptadorClientes = new SqlDataAdapter(consultaClientes, conexion);
            DataTable dtClientes = new DataTable();
            adaptadorClientes.Fill(dtClientes);
            dataGridView1.DataSource = dtClientes;


            dataGridView1.Refresh();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int idCliente = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["IdClientes"].Value);

                string nombreCliente = textBox2.Text;
                string apellidoCliente = textBox3.Text;
                string correoCliente = textBox4.Text;
                string telefonoCliente = textBox5.Text;
                string direccionCliente = textBox6.Text;

                if (string.IsNullOrEmpty(nombreCliente) || string.IsNullOrEmpty(apellidoCliente))
                {
                    MessageBox.Show("Por favor, completa los campos obligatorios (nombre y apellido).");
                    return;
                }

                // Verifica si el correo electrónico proporcionado es válido
                if (!string.IsNullOrEmpty(correoCliente) && !EmailValido(correoCliente))
                {
                    MessageBox.Show("El formato del correo electrónico no es válido. Asegúrate de ingresar una dirección de correo electrónico válida (por ejemplo, ejemplo@dominio.com).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    conexion.Open();

                    string query = "UPDATE Clientes SET Nombre = @Nombre, Apellido = @Apellido, " +
                                   "Telefono = @Telefono, Correo = @Correo, Direccion = @Direccion " +
                                   "WHERE IdClientes = @IdCliente";

                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", nombreCliente);
                        cmd.Parameters.AddWithValue("@Apellido", apellidoCliente);
                        cmd.Parameters.AddWithValue("@Telefono", telefonoCliente ?? DBNull.Value.ToString());
                        cmd.Parameters.AddWithValue("@Correo", correoCliente ?? DBNull.Value.ToString());
                        cmd.Parameters.AddWithValue("@Direccion", direccionCliente ?? DBNull.Value.ToString());
                        cmd.Parameters.AddWithValue("@IdCliente", idCliente);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Cliente actualizado correctamente.");
                    CargarDatosClientesEnDataGridView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar cliente: " + ex.Message);
                }
                finally
                {
                    if (conexion.State == System.Data.ConnectionState.Open)
                        conexion.Close();
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un cliente antes de intentar actualizar.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
        }

        public bool EmailValido(string email)
        {
            // Expresión regular para validar direcciones de correo electrónico
            Regex regex = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
            return regex.IsMatch(email);
        }

        bool correovalido;
        private void button6_Click(object sender, EventArgs e)
        {
            // Obtén los datos de los TextBoxes
            string nombreCliente = textBox2.Text;
            string apellidoCliente = textBox3.Text;
            string correoCliente = textBox4.Text;
            string telefonoCliente = textBox5.Text;
            string direccionCliente = textBox6.Text;

            // Verifica que todos los campos obligatorios estén llenos
            if (string.IsNullOrEmpty(nombreCliente) || string.IsNullOrEmpty(apellidoCliente))
            {
                MessageBox.Show("Por favor, completa los campos obligatorios (nombre y apellido).");
                return;  // Sale del método sin realizar la inserción
            }

            correovalido = EmailValido(correoCliente);
            MessageBox.Show(correovalido.ToString() + " " + correoCliente);
            if (correovalido)
            {
                try
                {
                    // Abre la conexión
                    conexion.Open();

                    // Query para la inserción
                    string query = "INSERT INTO Clientes (Nombre, Apellido, Telefono, Correo, Direccion) " +
                                   "VALUES (@Nombre, @Apellido, @Telefono, @Correo, @Direccion)";

                    // Crea un objeto SqlCommand con la consulta y la conexión
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        // Añade parámetros para evitar problemas de inyección SQL
                        cmd.Parameters.AddWithValue("@Nombre", nombreCliente);
                        cmd.Parameters.AddWithValue("@Apellido", apellidoCliente);
                        cmd.Parameters.AddWithValue("@Telefono", telefonoCliente ?? DBNull.Value.ToString());
                        cmd.Parameters.AddWithValue("@Correo", correoCliente ?? DBNull.Value.ToString());
                        cmd.Parameters.AddWithValue("@Direccion", direccionCliente ?? DBNull.Value.ToString());

                        // Ejecuta la consulta
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Cliente agregado correctamente.");

                    CargarDatosClientesEnDataGridView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al agregar cliente: " + ex.Message);
                }
                finally
                {
                    // Cierra la conexión
                    if (conexion.State == System.Data.ConnectionState.Open)
                        conexion.Close();
                }
            }
            else
            {
                MessageBox.Show("El formato del correo electrónico no es válido. Asegúrate de ingresar una dirección de correo electrónico válida (por ejemplo, ejemplo@dominio.com).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void button2_Click(object sender, EventArgs e)
        {

            string columnaSeleccionada = comboBox1.SelectedItem?.ToString();


            string textoBusqueda = textBox7.Text.Trim();


            if (!string.IsNullOrEmpty(columnaSeleccionada) && !string.IsNullOrEmpty(textoBusqueda))
            {

                ((DataTable)dataGridView1.DataSource).DefaultView.RowFilter = string.Empty;

                try
                {

                    string filtro = string.Empty;

                    if (columnaSeleccionada == "IdClientes")
                    {

                        int idCliente;

                        if (int.TryParse(textoBusqueda, out idCliente))
                        {

                            filtro = $"IdClientes = {idCliente}";
                        }
                        else
                        {
                            MessageBox.Show("El valor proporcionado para IdClientes no es válido.");
                            return;
                        }
                    }
                    else
                    {


                        filtro = $"{columnaSeleccionada} LIKE '%{textoBusqueda}%'";
                    }


                    ((DataTable)dataGridView1.DataSource).DefaultView.RowFilter = filtro;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al aplicar el filtro: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una columna y proporciona un valor de búsqueda.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

            ((DataTable)dataGridView1.DataSource).DefaultView.RowFilter = string.Empty;


            dataGridView1.ClearSelection();
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verificar si la tecla presionada no es un dígito ni la tecla de retroceso
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                // Indicar que se ha manejado el evento y no procesar la tecla
                e.Handled = true;
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            string texto = textBox5.Text.Trim();


            string telefonoSoloDigitos = Regex.Replace(texto, @"[^\d]", "");


            if (telefonoSoloDigitos.Length == 10)
            {

                string telefonoFormateado = string.Format("({0})-{1}-{2}",
                                            telefonoSoloDigitos.Substring(0, 3),
                                            telefonoSoloDigitos.Substring(3, 3),
                                            telefonoSoloDigitos.Substring(6));


                textBox5.Text = telefonoFormateado;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {

            // Verificar si la tecla presionada no es una letra ni la tecla de retroceso
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                // Indicar que se ha manejado el evento y no procesar la tecla
                e.Handled = true;
            }
        }
        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verificar si la tecla presionada no es una letra ni la tecla de retroceso
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                // Indicar que se ha manejado el evento y no procesar la tecla
                e.Handled = true;
            }
        }

    }
}