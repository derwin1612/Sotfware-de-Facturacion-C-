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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Software_de_Betty_Variedades
{
    public partial class Formproductos : Form
    {
        SqlConnection conexion = new SqlConnection("Data Source=DERWIN123\\MSSQLSERVER02; Initial Catalog=Betty_VariedadesOficial; Integrated Security=True");

        public Formproductos()
        {
            InitializeComponent();
        }

        private void Formproductos_Load(object sender, EventArgs e)
        {
            CargarDatosEnDataGridView();
        }

        private void CargarDatosEnDataGridView()
        {
           
            string consulta = "SELECT ID_Producto, Descripcion, Categoria, Precio, Stock, TallasDisponibles, ColoresDisponibles, FechaIngreso FROM Productos";
            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
            DataTable dt = new DataTable();
            adaptador.Fill(dt);
            dataGridView1.DataSource = dt;

           
            dataGridView1.Refresh();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells["ID_Producto"].Value.ToString();
                txtDescripcion.Text = row.Cells["Descripcion"].Value.ToString();
                cmbCategoria.SelectedItem = row.Cells["Categoria"].Value.ToString();
                txtPrecio.Text = row.Cells["Precio"].Value.ToString();
                txtStock.Text = row.Cells["Stock"].Value.ToString();
                txtTallas.Text = row.Cells["TallasDisponibles"].Value.ToString();
                txtColores.Text = row.Cells["ColoresDisponibles"].Value.ToString();

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
          
            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                   
                    int idProducto = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID_Producto"].Value);

                    
                    string descripcion = txtDescripcion.Text;
                    string categoria = cmbCategoria.SelectedItem?.ToString();
                    decimal precio = Convert.ToDecimal(txtPrecio.Text);
                    int stock = Convert.ToInt32(txtStock.Text);
                    string tallas = txtTallas.Text;
                    string colores = txtColores.Text;

                    
                    if (string.IsNullOrEmpty(descripcion) || string.IsNullOrEmpty(categoria) || precio <= 0 || stock < 0)
                    {
                        MessageBox.Show("Por favor, completa los campos obligatorios.");
                        return;  
                    }

                    
                    conexion.Open();

                    
                    string query = "UPDATE Productos SET Descripcion = @Descripcion, Categoria = @Categoria, " +
                                   "Precio = @Precio, Stock = @Stock, TallasDisponibles = @Tallas, " +
                                   "ColoresDisponibles = @Colores WHERE ID_Producto = @ID_Producto";

                    
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                       
                        cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                        cmd.Parameters.AddWithValue("@Categoria", categoria);
                        cmd.Parameters.AddWithValue("@Precio", precio);
                        cmd.Parameters.AddWithValue("@Stock", stock);
                        cmd.Parameters.AddWithValue("@Tallas", tallas);
                        cmd.Parameters.AddWithValue("@Colores", colores);
                        cmd.Parameters.AddWithValue("@ID_Producto", idProducto);

                      
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Producto actualizado correctamente.");
                    CargarDatosEnDataGridView();
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar producto: " + ex.Message);
                }
                finally
                {
                    
                    if (conexion.State == System.Data.ConnectionState.Open)
                        conexion.Close();
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un producto antes de intentar actualizar.");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            
            string descripcion = txtDescripcion.Text;
            string categoria = cmbCategoria.SelectedItem?.ToString();
            decimal precio = 0;
            int stock = 0;
            if (!string.IsNullOrEmpty(txtPrecio.Text) && !string.IsNullOrEmpty(txtStock.Text))
            {
                precio = Convert.ToDecimal(txtPrecio.Text);
                stock = Convert.ToInt32(txtStock.Text);
            }
            string tallas = txtTallas.Text;
            string colores = txtColores.Text;
            DateTime fechaIngreso = DateTime.Now;

            
            if (string.IsNullOrEmpty(descripcion) || string.IsNullOrEmpty(categoria) || precio <= 0 || stock < 0)
            {
                MessageBox.Show("Por favor, completa los campos.");
                return;
            }

            try
            {
                
                conexion.Open();

                
                string query = "INSERT INTO Productos (Descripcion, Categoria, Precio, Stock, TallasDisponibles, ColoresDisponibles, FechaIngreso) " +
                               "VALUES (@Descripcion, @Categoria, @Precio, @Stock, @Tallas, @Colores, @FechaIngreso)";

               
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    // Asignar los parámetros del comando
                    cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                    cmd.Parameters.AddWithValue("@Categoria", categoria);
                    cmd.Parameters.AddWithValue("@Precio", precio);
                    cmd.Parameters.AddWithValue("@Stock", stock);
                    cmd.Parameters.AddWithValue("@Tallas", tallas);
                    cmd.Parameters.AddWithValue("@Colores", colores);
                    cmd.Parameters.AddWithValue("@FechaIngreso", fechaIngreso);

                    
                    cmd.ExecuteNonQuery();
                }

              
                MessageBox.Show("Producto agregado correctamente.");

              
                CargarDatosEnDataGridView();
            }
            catch (Exception ex)
            {
              
                MessageBox.Show("Error al agregar producto: " + ex.Message);
            }
            finally
            {
               
                if (conexion.State == System.Data.ConnectionState.Open)
                    conexion.Close();
            }
        }


        private void txtDescripcion_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verificar si la tecla presionada no es una letra ni la tecla de retroceso
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                // Indicar que se ha manejado el evento y no procesar la tecla
                e.Handled = true;
            }
        }

        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verificar si la tecla presionada no es un dígito ni la tecla de retroceso
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                // Indicar que se ha manejado el evento y no procesar la tecla
                e.Handled = true;
            }
        }

        private void txtColores_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verificar si la tecla presionada no es una letra ni la tecla de retroceso
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                // Indicar que se ha manejado el evento y no procesar la tecla
                e.Handled = true;
            }
        }

        private void txtTallas_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txtStock_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty; 
            txtDescripcion.Text = string.Empty;
            txtPrecio.Text = string.Empty;
            txtColores.Text = string.Empty;
            txtTallas.Text = string.Empty;
            txtStock.Text = string.Empty;


           
            cmbCategoria.SelectedIndex = -1; 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            string columnaSeleccionada = comboBox1.SelectedItem?.ToString();

            
            string textoBusqueda = textBox3.Text.Trim();

            
            if (!string.IsNullOrEmpty(columnaSeleccionada) && !string.IsNullOrEmpty(textoBusqueda))
            {
                // Limpiar cualquier filtro existente
                ((DataTable)dataGridView1.DataSource).DefaultView.RowFilter = string.Empty;

                try
                {
                   
                    string filtro = string.Empty;

                    if (columnaSeleccionada == "Id_Producto")
                    {
                        
                        int idProducto;

                        if (int.TryParse(textoBusqueda, out idProducto))
                        {
                            
                            filtro = $"ID_Producto = {idProducto}";
                        }
                        else
                        {
                            MessageBox.Show("El valor proporcionado para Id_Producto no es válido.");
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
            CargarDatosEnDataGridView();

        }

        private void txtDescripcion_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtStock_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verificar si la tecla presionada no es un dígito ni la tecla de retroceso
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                // Indicar que se ha manejado el evento y no procesar la tecla
                e.Handled = true;
            }
        }
    }
    
}

    
