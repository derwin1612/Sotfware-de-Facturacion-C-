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

namespace Software_de_Betty_Variedades
{
    public partial class Formusuarios : Form
    {
        SqlConnection conexion = new SqlConnection("Data Source=DERWIN123\\MSSQLSERVER02; Initial Catalog=Betty_VariedadesOficial; Integrated Security=True");

        public Formusuarios()
        {
            InitializeComponent();
        }

        private void Formusuarios_Load(object sender, EventArgs e)
        {
            // Vuelve a cargar los datos en el DataGridView después de la inserción o actualización
            string consulta = "SELECT ID, IdEmpleado, Usuario, Clave, Rol, Estado FROM Usuarios"; // Corregir el nombre de la columna "Empleado"
            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
            DataTable dt = new DataTable();
            adaptador.Fill(dt);
            dataGridView1.DataSource = dt;

            // Refresca la vista del DataGridView
            dataGridView1.Refresh();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Llena los controles con los datos de la fila seleccionada
                txtUsuario.Text = row.Cells["Usuario"].Value.ToString();
                txtEmpleado.Text = row.Cells["IdEmpleado"].Value.ToString();
                txtClave.Text = row.Cells["Clave"].Value.ToString();
                txtconfirmarClave.Text = row.Cells["Clave"].Value.ToString();

                // Selecciona el rol en el ComboBox
                cmbRol.SelectedItem = row.Cells["Rol"].Value.ToString();

                // Selecciona el estado en el ComboBox
                cmbEstado.SelectedItem = row.Cells["Estado"].Value.ToString();
            }
        }

        private void CargarDatosEnDataGridView()
        {
            // Vuelve a cargar los datos en el DataGridView después de la inserción o actualización
            string consulta = "select ID, IdEmpleado, Usuario,  Clave, Rol, Estado From Usuarios";
            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
            DataTable dt = new DataTable();
            adaptador.Fill(dt);
            dataGridView1.DataSource = dt;

            // Refresca la vista del DataGridView
            dataGridView1.Refresh();
        }

        private void gunaButton2_Click(object sender, EventArgs e)
        {
            // Obtén los datos de los controles
            string usuario = txtUsuario.Text;
            string empleado = txtEmpleado.Text; // Ingresa directamente el IdEmpleado
            string clave = txtClave.Text;
            string confirmarClave = txtconfirmarClave.Text;
            string rol = cmbRol.SelectedItem?.ToString();
            string estado = cmbEstado.SelectedItem?.ToString();

            // Verifica que todos los campos obligatorios estén llenos
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(empleado) || string.IsNullOrEmpty(clave) || string.IsNullOrEmpty(confirmarClave) || string.IsNullOrEmpty(rol) || string.IsNullOrEmpty(estado))
            {
                MessageBox.Show("Por favor, completa todos los campos.");
                return;  // Sale del método sin realizar la inserción
            }

            // Verifica que las claves coincidan
            if (clave != confirmarClave)
            {
                MessageBox.Show("Las claves no coinciden. Por favor, verifica.");
                return;  // Sale del método sin realizar la inserción
            }

            try
            {
                // Abre la conexión
                conexion.Open();

                // Query para la inserción
                string query = "INSERT INTO Usuarios (Usuario, IdEmpleado, Clave, Rol, Estado) " +
                               "VALUES (@Usuario, @Empleado, @Clave, @Rol, @Estado)";

                // Crea un objeto SqlCommand con la consulta y la conexión
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    // Añade parámetros para evitar problemas de inyección SQL
                    cmd.Parameters.AddWithValue("@Usuario", usuario);
                    cmd.Parameters.AddWithValue("@Empleado", empleado);
                    cmd.Parameters.AddWithValue("@Clave", clave);
                    cmd.Parameters.AddWithValue("@Rol", rol);
                    cmd.Parameters.AddWithValue("@Estado", estado);

                    // Ejecuta la consulta
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Usuario agregado correctamente.");
                // Puedes agregar aquí la recarga de datos en el DataGridView si lo necesitas
                CargarDatosEnDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar usuario: " + ex.Message);
            }
            finally
            {
                // Cierra la conexión
                if (conexion.State == System.Data.ConnectionState.Open)
                    conexion.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Obtén los datos de los controles
            string usuario = txtUsuario.Text;
            string idEmpleado = txtEmpleado.Text; // Ahora se trata como string

            // Verifica que idEmpleado no esté vacío
            if (string.IsNullOrEmpty(idEmpleado))
            {
                MessageBox.Show("Por favor, selecciona un id empleado valido para actualizar.");
                return;  // Sale del método sin realizar la actualización
            }

            string clave = txtClave.Text;
            string confirmarClave = txtconfirmarClave.Text;
            string rol = cmbRol.SelectedItem?.ToString();
            string estado = cmbEstado.SelectedItem?.ToString();

            // Verifica que todos los campos obligatorios estén llenos
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(idEmpleado) || string.IsNullOrEmpty(rol) || string.IsNullOrEmpty(estado))
            {
                MessageBox.Show("Por favor, completa todos los campos.");
                return;  // Sale del método sin realizar la actualización
            }


            if (!string.IsNullOrEmpty(clave) && clave != confirmarClave)
            {
                MessageBox.Show("Las claves no coinciden. Por favor, verifica.");
                return;
            }

            try
            {

                conexion.Open();


                string query = "UPDATE Usuarios SET Clave = @Clave, Rol = @Rol, Estado = @Estado, IdEmpleado = @Empleado " +
               "WHERE Usuario = @Usuario";


                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    // Añade parámetros para evitar problemas de inyección SQL
                    cmd.Parameters.AddWithValue("@Usuario", usuario);
                    cmd.Parameters.AddWithValue("@Empleado", idEmpleado);
                    cmd.Parameters.AddWithValue("@Clave", string.IsNullOrEmpty(clave) ? DBNull.Value : (object)clave);
                    cmd.Parameters.AddWithValue("@Rol", rol);
                    cmd.Parameters.AddWithValue("@Estado", estado);

                    // Ejecuta la consulta
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Usuario actualizado correctamente.");
                // Puedes agregar aquí la recarga de datos en el DataGridView si lo necesitas
                CargarDatosEnDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar usuario: " + ex.Message);
            }
            finally
            {
                // Cierra la conexión
                if (conexion.State == System.Data.ConnectionState.Open)
                    conexion.Close();
            }
        }


        private void gunaButton1_Click(object sender, EventArgs e)
        {
            // Obtener la columna seleccionada en el ComboBox
            string columnaSeleccionada = cmbBuscarPor.SelectedItem?.ToString();

            // Obtener el texto de búsqueda desde el TextBox
            string textoBusqueda = txtbuscar.Text.Trim();

            // Verificar si la columna y el texto de búsqueda no son nulos o vacíos
            if (!string.IsNullOrEmpty(columnaSeleccionada) && !string.IsNullOrEmpty(textoBusqueda))
            {
                // Limpiar cualquier filtro existente
                ((DataTable)dataGridView1.DataSource).DefaultView.RowFilter = string.Empty;

                try
                {
                    // Construir la expresión de filtro
                    string filtro = string.Empty;

                    if (columnaSeleccionada == "ID")
                    {
                        // Para la columna "ID" (numérica), el filtro se maneja de manera diferente
                        int idUsuario;

                        if (int.TryParse(textoBusqueda, out idUsuario))
                        {
                            // Usa el nombre de la columna en tu DataTable, que es "ID"
                            filtro = $"ID = {idUsuario}";
                        }
                        else
                        {
                            MessageBox.Show("El valor proporcionado para ID no es válido.");
                            return;
                        }
                    }
                    else
                    {
                        // Para otras columnas, usar LIKE para búsqueda de texto
                        // Usa el nombre de la columna en tu DataTable, que puede ser "Usuario", "IdEmpleado", etc.
                        filtro = $"{columnaSeleccionada} LIKE '%{textoBusqueda}%'";
                    }

                    // Aplicar el filtro al DataView del DataGridView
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
            CargarDatosEnDataGridView();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtUsuario.Clear();
            txtEmpleado.Clear();
            txtClave.Clear();
            txtconfirmarClave.Clear();
            cmbRol.SelectedIndex = -1;  // Deselecciona cualquier ítem seleccionado en el ComboBox de Rol
            cmbEstado.SelectedIndex = 0;
        }

        private void txtEmpleado_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verificar si la tecla presionada no es un dígito ni la tecla de retroceso
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                // Indicar que se ha manejado el evento y no procesar la tecla
                e.Handled = true;
            }
        }

        private void gunaButton3_Click(object sender, EventArgs e)
        {
            using (FormBuscarEmpleadoUsuario formBuscarEmpleado = new FormBuscarEmpleadoUsuario())
            {
                // Muestra el formulario de búsqueda de empleados como un cuadro de diálogo
                DialogResult result = formBuscarEmpleado.ShowDialog();

                // Verifica si se seleccionó un empleado en el formulario de búsqueda
                if (result == DialogResult.OK)
                {
                    // Obtiene el ID del empleado seleccionado del formulario de búsqueda
                    int idEmpleadoSeleccionado = formBuscarEmpleado.IdEmpleadoSeleccionado;

                    txtEmpleado.Text = idEmpleadoSeleccionado.ToString();
                }
            }
        }

    }

}