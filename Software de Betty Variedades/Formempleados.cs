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
    public partial class Formempleados : Form
    {
        SqlConnection conexion = new SqlConnection("Data Source=DERWIN123\\MSSQLSERVER02; Initial Catalog=Betty_VariedadesOficial; Integrated Security=True");

        public Formempleados()
        {
            InitializeComponent();
        }

        private void gunaLabel5_Click(object sender, EventArgs e)
        {

        }

        private void gunaElipsePanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Formempleados_Load(object sender, EventArgs e)
        {
            string consulta = "select IdEmpleado, Nombre, Apellido, Cedula, Correo, Direccion, Celular, Estado From Empleados";
            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
            DataTable dt = new DataTable();
            adaptador.Fill(dt);
            dataGridView1.DataSource = dt;

            cmbEstado.Items.Add("Activo");
            cmbEstado.Items.Add("Inactivo");
            cmbEstado.SelectedIndex = 0; // Establecer el valor predeterminado a "Activo"
        }

        private void button4_Click(object sender, EventArgs e)
        {
            dataGridView1.Text = "";
            textBox3.Text = "";
            textBox2.Text = "";
            textBox7.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            textBox4.Text = "";
            cmbEstado.SelectedIndex = 0; 
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = row.Cells["IdEmpleado"].Value.ToString();
                textBox2.Text = row.Cells["Nombre"].Value.ToString();
                textBox3.Text = row.Cells["Apellido"].Value.ToString();
                textBox4.Text = row.Cells["Cedula"].Value.ToString();
                textBox5.Text = row.Cells["Correo"].Value.ToString();
                textBox6.Text = row.Cells["Direccion"].Value.ToString();
                textBox7.Text = row.Cells["Celular"].Value.ToString();

                
                string estado = row.Cells["Estado"].Value.ToString();
                cmbEstado.SelectedItem = estado;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            
            string nombre = textBox2.Text;
            string apellido = textBox3.Text;
            string cedula = textBox4.Text;
            string correo = textBox5.Text;
            string direccion = textBox6.Text;
            string celular = textBox7.Text;
            bool estadoActivo = (cmbEstado.SelectedItem?.ToString() == "Activo");

            if (!string.IsNullOrEmpty(correo) && !IsValidEmail(correo))
            {
                MessageBox.Show("El formato del correo electrónico no es válido.Asegúrate de ingresar una dirección de correo electrónico válida (por ejemplo, ejemplo@dominio.com)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(apellido) || string.IsNullOrEmpty(cedula))
            {
                MessageBox.Show("Por favor, completa todos los campos.");
                return;  
            }

            try
            {
                
                conexion.Open();

                
                string query = "INSERT INTO Empleados (Nombre, Apellido, Cedula, Correo, Direccion, Celular, Estado) " +
                               "VALUES (@Nombre, @Apellido, @Cedula, @Correo, @Direccion, @Celular, @Estado)";

               
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Apellido", apellido);
                    cmd.Parameters.AddWithValue("@Cedula", cedula);
                    cmd.Parameters.AddWithValue("@Correo", correo);
                    cmd.Parameters.AddWithValue("@Direccion", direccion);
                    cmd.Parameters.AddWithValue("@Celular", celular);
                    cmd.Parameters.AddWithValue("@Estado", estadoActivo);

                   
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Empleado agregado correctamente.");
                CargarDatosEnDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar empleado: " + ex.Message);
            }
            finally
            {
               
                if (conexion.State == System.Data.ConnectionState.Open)
                    conexion.Close();
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                // Patrón para validar el formato del correo electrónico
                string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
                return Regex.IsMatch(email, pattern);
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            if (dataGridView1.SelectedRows.Count > 0)
            {
              
                int idEmpleado = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["IdEmpleado"].Value);

               
                string nombre = textBox2.Text;
                string apellido = textBox3.Text;
                string cedula = textBox4.Text;
                string correo = textBox5.Text;
                string direccion = textBox6.Text;
                string celular = textBox7.Text;
                bool estadoActivo = (cmbEstado.SelectedItem.ToString() == "Activo");
               
                if (!string.IsNullOrEmpty(correo) && !IsValidEmail(correo))
                {
                    MessageBox.Show("El formato del correo electrónico no es válido. Asegúrate de ingresar una dirección de correo electrónico válida (por ejemplo, ejemplo@dominio.com)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                   
                    conexion.Open();

                   
                    string query = "UPDATE Empleados SET Nombre = @Nombre, Apellido = @Apellido, Cedula = @Cedula, " +
                                   "Correo = @Correo, Direccion = @Direccion, Celular = @Celular, Estado = @Estado " +
                                   "WHERE IdEmpleado = @IdEmpleado";

                 
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                       
                        cmd.Parameters.AddWithValue("@Nombre", nombre);
                        cmd.Parameters.AddWithValue("@Apellido", apellido);
                        cmd.Parameters.AddWithValue("@Cedula", cedula);
                        cmd.Parameters.AddWithValue("@Correo", correo);
                        cmd.Parameters.AddWithValue("@Direccion", direccion);
                        cmd.Parameters.AddWithValue("@Celular", celular);
                        cmd.Parameters.AddWithValue("@Estado", estadoActivo);
                        cmd.Parameters.AddWithValue("@IdEmpleado", idEmpleado);

                        // Ejecuta la consulta
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Empleado actualizado correctamente.");
                    CargarDatosEnDataGridView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar empleado: " + ex.Message);
                }
                finally
                {
                 
                    if (conexion.State == System.Data.ConnectionState.Open)
                        conexion.Close();
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un empleado antes de intentar actualizar.");
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
               
                string columnaSeleccionada = comboBox1.SelectedItem?.ToString();

             
                string textoBusqueda = textBox8.Text.Trim();

               
                if (!string.IsNullOrEmpty(columnaSeleccionada) && !string.IsNullOrEmpty(textoBusqueda))
                {
                    
                    ((DataTable)dataGridView1.DataSource).DefaultView.RowFilter = string.Empty;

                    try
                    {
                        
                        string filtro = string.Empty;

                        if (columnaSeleccionada == "IdEmpleado")
                        {
                            
                            int idEmpleado;

                            if (int.TryParse(textoBusqueda, out idEmpleado))
                            {
                               
                                filtro = $"IdEmpleado = {idEmpleado}";
                            }
                            else
                            {
                                MessageBox.Show("El valor proporcionado para IdEmpleado no es válido.");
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
        }

        private void button3_Click(object sender, EventArgs e)
        {
           
            ((DataTable)dataGridView1.DataSource).DefaultView.RowFilter = string.Empty;

            
            dataGridView1.ClearSelection();
        }

        private void CargarDatosEnDataGridView()
        {
            
            string consulta = "select IdEmpleado, Nombre, Apellido, Cedula, Correo, Direccion, Celular, Estado From Empleados";
            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
            DataTable dt = new DataTable();
            adaptador.Fill(dt);
            dataGridView1.DataSource = dt;

            
            dataGridView1.Refresh();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            string texto = textBox7.Text.Trim();

            
            string telefonoSoloDigitos = Regex.Replace(texto, @"[^\d]", "");

           
            if (telefonoSoloDigitos.Length == 10)
            {
                
                string telefonoFormateado = string.Format("({0})-{1}-{2}",
                                            telefonoSoloDigitos.Substring(0, 3),
                                            telefonoSoloDigitos.Substring(3, 3),
                                            telefonoSoloDigitos.Substring(6));

                
                textBox7.Text = telefonoFormateado;

            }
        }

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verificar si la tecla presionada no es un dígito ni la tecla de retroceso
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                // Indicar que se ha manejado el evento y no procesar la tecla
                e.Handled = true;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                // Indicar que se ha manejado el evento y no procesar la tecla
                e.Handled = true;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                // Indicar que se ha manejado el evento y no procesar la tecla
                e.Handled = true;
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            string texto = textBox4.Text.Trim();

           
            string cedulaSoloDigitos = Regex.Replace(texto, @"[^\d]", "");

            
            if (cedulaSoloDigitos.Length == 11)
            {
                
                string cedulaFormateada = string.Format("{0}-{1}-{2}",
                                            cedulaSoloDigitos.Substring(0, 3),
                                            cedulaSoloDigitos.Substring(3, 7),
                                            cedulaSoloDigitos.Substring(10));

              
                textBox4.Text = cedulaFormateada;
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verificar si la tecla presionada no es un dígito ni la tecla de retroceso
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                // Indicar que se ha manejado el evento y no procesar la tecla
                e.Handled = true;
            }
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }
    }
}
