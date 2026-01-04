using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Drawing.Printing;
using Microsoft.ReportingServices.Diagnostics.Internal;

namespace Software_de_Betty_Variedades
{
    public partial class Formfactura : Form
    {
        private string connectionString = "Data Source=DERWIN123\\MSSQLSERVER02; Initial Catalog=Betty_VariedadesOficial; Integrated Security=True";

        public Formfactura()
        {
            InitializeComponent();
            textBox12.TextChanged += CalcularCambio;
            textBox9.TextChanged += textBox9_TextChanged;
        }


        private void Formfactura_Load(object sender, EventArgs e)
        {

            string idEmpleado = textBox2.Text;


            if (int.TryParse(idEmpleado, out int id))
            {

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT Nombre FROM Empleados WHERE IdEmpleado = @IdEmpleado";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IdEmpleado", id);

                        try
                        {
                            connection.Open();
                            object result = command.ExecuteScalar();

                            if (result != null)
                            {
                                textBox1.Text = result.ToString();
                            }
                            else
                            {
                                MessageBox.Show("Empleado no encontrado.");
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error al buscar el empleado: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("ID de empleado no válido.");
            }
        }



        public void SetIdEmpleado(string idEmpleado)
        {
            textBox2.Text = idEmpleado;
        }

        private void CalcularCambio(object sender, EventArgs e)
        {

            if (!string.IsNullOrEmpty(textBox11.Text) && !string.IsNullOrEmpty(textBox12.Text))
            {

                if (!decimal.TryParse(textBox11.Text, out decimal totalFactura) || !decimal.TryParse(textBox12.Text, out decimal efectivo))
                {
                    MessageBox.Show("Por favor, ingresa valores numéricos válidos para calcular el cambio.");
                    textBox12.Text = "";
                    return;
                }


                decimal devuelta = efectivo - totalFactura;
                textBox13.Text = devuelta.ToString();
            }
        }

        private int ObtenerIdFactura()
        {
            int idFacturaa = 0;
            using (SqlConnection connection = new SqlConnection(connectionString))
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("SELECT top 1 Id_Factura from  Factura order by ID_Factura desc", connection);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read() && reader["Id_Factura"] != DBNull.Value)
                    {
                        idFacturaa = Convert.ToInt32(reader["Id_Factura"]);
                    }

                    connection.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al obtener el ID de la factura: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            return idFacturaa;
        }


        private void gunaTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox3.Text))
            {
                if (textBox3.Text.Length > 9) // Cambia 9 por la longitud máxima permitida
                {
                    MessageBox.Show("El ID del cliente ingresado es demasiado largo. Por favor, ingresa un ID válido.");
                    return;
                }

                int idCliente;
                if (int.TryParse(textBox3.Text, out idCliente))
                {
                    BuscarClientePorId(idCliente);
                }
                else
                {
                    MessageBox.Show("El ID del cliente ingresado no es válido.");
                }
            }

            else
            {
                using (var formBuscarCliente = new FormBuscarCliente())
                {
                    var result = formBuscarCliente.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        Cliente clienteSeleccionado = formBuscarCliente.ClienteSeleccionado;

                        textBox4.Text = clienteSeleccionado.Nombre;
                        textBox3.Text = clienteSeleccionado.IdCliente.ToString();

                    }
                }
            }
        }


        private void BuscarClientePorId(int idCliente)
        {


            using (SqlConnection connection = new SqlConnection(connectionString))
            {

                string query = "SELECT Nombre FROM Clientes WHERE IdClientes = @IdCliente";


                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@IdCliente", idCliente);

                    try
                    {

                        connection.Open();


                        object result = command.ExecuteScalar();


                        if (result != null)
                        {

                            textBox4.Text = result.ToString();
                        }
                        else
                        {

                            MessageBox.Show("Cliente no encontrado.");
                        }
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show("Error al buscar el cliente: " + ex.Message);
                    }
                }
            }
        }





        private void button6_Click(object sender, EventArgs e)
        {
            //int idEmpleado = int.Parse(textBox2.Text);


            //using (SqlConnection connection = new SqlConnection(connectionString))
            //{

            //    string query = "SELECT Nombre FROM Empleados WHERE IdEmpleado = @IdEmpleado";


            //    using (SqlCommand command = new SqlCommand(query, connection))
            //    {

            //        command.Parameters.AddWithValue("@IdEmpleado", idEmpleado);

            //        try
            //        {

            //            connection.Open();


            //            object result = command.ExecuteScalar();


            //            if (result != null)
            //            {

            //                textBox1.Text = result.ToString();
            //            }
            //            else
            //            {

            //                MessageBox.Show("Empleado no encontrado.");
            //            }
            //        }
            //        catch (Exception ex)
            //        {

            //            MessageBox.Show("Error al buscar el empleado: " + ex.Message);
            //        }
            //    }

            //}
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int idProducto = int.Parse(textBox14.Text);


            using (SqlConnection connection = new SqlConnection(connectionString))
            {

                string query = "SELECT Descripcion, Precio FROM Productos WHERE ID_Producto = @IdProducto";


                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@IdProducto", idProducto);

                    try
                    {

                        connection.Open();


                        SqlDataReader reader = command.ExecuteReader();


                        if (reader.Read())
                        {

                            textBox7.Text = reader["Descripcion"].ToString();
                            textBox8.Text = reader["Precio"].ToString();
                        }
                        else
                        {

                            MessageBox.Show("Producto no encontrado.");
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show("Error al buscar el producto: " + ex.Message);
                    }
                }
            }
        }

        private void LimpiarCamposProducto()
        {
            textBox14.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
        }

        private void gunaButton4_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(textBox14.Text))
            {

                MostrarFormularioProductos();
            }
            else
            {
                BuscarProductoPorId();
            }
        }


        private void MostrarFormularioProductos()
        {

            Formseleccioanrproductos formProductos = new Formseleccioanrproductos();


            DialogResult result = formProductos.ShowDialog();


            if (result == DialogResult.OK)
            {

                int idProductoSeleccionado = formProductos.IdProductoSeleccionado;


                textBox14.Text = idProductoSeleccionado.ToString();


                BuscarProductoPorId();
            }
        }

        private void BuscarProductoPorId()
        {
            if (!string.IsNullOrEmpty(textBox14.Text))
            {
                if (textBox14.Text.Length > 9) // Cambia 9 por la longitud máxima permitida
                {
                    MessageBox.Show("El ID del producto ingresado es demasiado largo. Por favor, ingresa un ID válido.");
                    return;
                }

                int idProducto;
                if (int.TryParse(textBox14.Text, out idProducto))
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "SELECT Descripcion, Precio FROM Productos WHERE ID_Producto = @IdProducto";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@IdProducto", idProducto);

                            try
                            {
                                connection.Open();
                                SqlDataReader reader = command.ExecuteReader();

                                if (reader.Read())
                                {
                                    textBox7.Text = reader["Descripcion"].ToString();
                                    textBox8.Text = reader["Precio"].ToString();
                                }
                                else
                                {
                                    MessageBox.Show("Producto no encontrado.");
                                }

                                reader.Close();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Error al buscar el producto: " + ex.Message);
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("El ID del producto ingresado no es válido.");
                }
            }
            else
            {
                MessageBox.Show("Por favor, ingresa un ID de producto.");
            }
        }
   
    



        private void gunaButton1_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrEmpty(textBox14.Text) || string.IsNullOrEmpty(textBox7.Text) ||
                string.IsNullOrEmpty(textBox8.Text) || string.IsNullOrEmpty(textBox9.Text))
            {
                MessageBox.Show("Por favor, completa todos los campos antes de agregar el producto a la factura.");
                return;
            }

            // Verificar si la cantidad es mayor que cero

            int cantidad;
            if (!int.TryParse(textBox9.Text, out cantidad) || cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser un número entero mayor que cero.");
                return;
            }

            int idProducto = int.Parse(textBox14.Text);
            string descripcion = textBox7.Text;
            decimal precio = decimal.Parse(textBox8.Text);
            //int cantidad = int.Parse(textBox9.Text);
            decimal subtotal = precio * cantidad;


            dataGridView1.Rows.Add(idProducto, descripcion, cantidad, precio, subtotal);


            decimal totalFactura = 0;
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                totalFactura += Convert.ToDecimal(fila.Cells[4].Value);
            }
            textBox11.Text = totalFactura.ToString();


            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();


                    string queryActualizarStock = "UPDATE Productos SET Stock = Stock - @Cantidad WHERE ID_Producto = @IdProducto";
                    using (SqlCommand command = new SqlCommand(queryActualizarStock, connection))
                    {
                        command.Parameters.AddWithValue("@Cantidad", cantidad);
                        command.Parameters.AddWithValue("@IdProducto", idProducto);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar el stock del producto: " + ex.Message);
            }


            LimpiarCamposProducto();
        }

        private void button1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            LimpiarCamposProducto();
        }


        private void textBox11_TextChanged(object sender, EventArgs e)
        {
            CalcularCambio();
        }

        private void CalcularCambio()
        {
            if (!string.IsNullOrEmpty(textBox11.Text) && !string.IsNullOrEmpty(textBox12.Text))
            {
                decimal totalFactura = decimal.Parse(textBox11.Text);
                decimal efectivo = decimal.Parse(textBox12.Text);

                decimal devuelta = efectivo - totalFactura;
                textBox13.Text = devuelta.ToString();
            }
        }
        private void ImprimirFactura(object sender, PrintPageEventArgs e)
        {
            // Aquí debes implementar el código para dibujar la factura en la página de impresión
            // Puedes utilizar las propiedades y métodos de e.Graphics para dibujar texto, líneas, etc.
        }

        private void ActualizarStockProducto(int idProducto, int cantidad)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string queryActualizarStock = "UPDATE Productos SET Stock = Stock - @Cantidad WHERE ID_Producto = @IdProducto";
                    using (SqlCommand command = new SqlCommand(queryActualizarStock, connection))
                    {
                        command.Parameters.AddWithValue("@Cantidad", cantidad);
                        command.Parameters.AddWithValue("@IdProducto", idProducto);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar el stock del producto en la base de datos: " + ex.Message);
            }
        }
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            try
            {
                // Verifica si hay al menos un producto en el DataGridView
                if (dataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show("No hay productos en la factura. Agrega al menos un producto para generar la factura.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Sale del método si no hay productos en la factura
                }

                decimal totalFactura = decimal.Parse(textBox11.Text);
                int idCliente = int.Parse(textBox3.Text);
                int idEmpleado = int.Parse(textBox2.Text);
                DateTime fecha = DateTime.Now;

                int idFactura;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string queryInsertFactura = "INSERT INTO Factura (IdClientes, IdEmpleado, Fecha, Total) VALUES (@IdCliente, @IdEmpleado, @Fecha, @Total); SELECT SCOPE_IDENTITY();";
                    using (SqlCommand command = new SqlCommand(queryInsertFactura, connection))
                    {
                        command.Parameters.AddWithValue("@IdCliente", idCliente);
                        command.Parameters.AddWithValue("@IdEmpleado", idEmpleado);
                        command.Parameters.AddWithValue("@Fecha", fecha);
                        command.Parameters.AddWithValue("@Total", totalFactura);
                        idFactura = Convert.ToInt32(command.ExecuteScalar());
                    }
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    foreach (DataGridViewRow fila in dataGridView1.Rows)
                    {
                        int idProducto = Convert.ToInt32(fila.Cells[0].Value);
                        int cantidad = Convert.ToInt32(fila.Cells[2].Value);
                        decimal precioUnitario = Convert.ToDecimal(fila.Cells[3].Value);
                        decimal subtotal = Convert.ToDecimal(fila.Cells[4].Value);

                        string queryInsertDetalle = "INSERT INTO Factura_Detallada (Id_Factura, Id_Producto, Cantidad, Precio_Unitario, Subtotal) VALUES (@IdFactura, @IdProd, @Cantidad, @PrecioUnitario, @Subtotal);";
                        using (SqlCommand command = new SqlCommand(queryInsertDetalle, connection))
                        {
                            command.Parameters.AddWithValue("@IdFactura", idFactura);
                            command.Parameters.AddWithValue("@IdProd", idProducto);
                            command.Parameters.AddWithValue("@Cantidad", cantidad);
                            command.Parameters.AddWithValue("@PrecioUnitario", precioUnitario);
                            command.Parameters.AddWithValue("@Subtotal", subtotal);
                            command.ExecuteNonQuery();
                        }
                    }
                }

                foreach (DataGridViewRow fila in dataGridView1.Rows)
                {
                    int idProducto = Convert.ToInt32(fila.Cells[0].Value);
                    int cantidad = Convert.ToInt32(fila.Cells[2].Value);
                    ActualizarStockProducto(idProducto, cantidad);
                }

                MessageBox.Show("La factura se ha guardado correctamente en la base de datos y se ha enviado a la impresora.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                int idFacturaa = ObtenerIdFactura();
                Reportefacturacion form1 = new Reportefacturacion(idFacturaa);
                form1.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar y/o imprimir la factura: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gunaButton5_Click(object sender, EventArgs e)
        {
            textBox14.Text = "";
            textBox7.Text = "";
            textBox8.Text = "";
            textBox9.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";

            textBox12.Text = "";
            dataGridView1.Rows.Clear();
            textBox11.Text = "0.00";
            textBox13.Text = "0.00";
        }

        private void textBox14_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                
                e.Handled = true;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                
                e.Handled = true;
            }
        }

        private void textBox9_KeyPress(object sender, KeyPressEventArgs e)
        {
            textBox9.KeyPress += ValidacionModulo.TextBoxSoloNumeros_KeyPress;
        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

            int maxCantidad = 1000; 

            if (!string.IsNullOrWhiteSpace(textBox9.Text)) 
            {
                if (!int.TryParse(textBox9.Text, out int cantidad))
                {
                    MessageBox.Show("Por favor, ingresa un número válido para la cantidad.");
                    textBox9.Text = ""; 
                }
                else if (cantidad > maxCantidad)
                {
                    MessageBox.Show($"La cantidad máxima permitida es de {maxCantidad}.");
                    textBox9.Text = maxCantidad.ToString(); 
                }
            }
        }

        private void textBox3_Validating(object sender, CancelEventArgs e)
        {

        }
    }

}


