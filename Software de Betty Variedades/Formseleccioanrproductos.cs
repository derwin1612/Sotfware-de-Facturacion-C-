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
    public partial class Formseleccioanrproductos : Form
    {
        SqlConnection conexion = new SqlConnection("Data Source=DERWIN123\\MSSQLSERVER02; Initial Catalog=Betty_VariedadesOficial; Integrated Security=True");
        public int IdProductoSeleccionado { get; private set; }
        public Formseleccioanrproductos()
        {
            InitializeComponent();
        }

        private void Formseleccioanrproductos_Load(object sender, EventArgs e)
        {
            CargarDatosEnDataGridView();
        }

        private void CargarDatosEnDataGridView()
        {
            // Vuelve a cargar los datos de productos en el DataGridView
            string consulta = "SELECT ID_Producto, Descripcion, Categoria, Precio, Stock, TallasDisponibles, ColoresDisponibles FROM Productos";
            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
            DataTable dt = new DataTable();
            adaptador.Fill(dt);
            dataGridViewProductos.DataSource = dt;

            // Refresca la vista del DataGridView
            dataGridViewProductos.Refresh();
        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
            if (dataGridViewProductos.SelectedRows.Count > 0)
            {
                IdProductoSeleccionado = Convert.ToInt32(dataGridViewProductos.SelectedRows[0].Cells["ID_Producto"].Value);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un producto.", "Seleccionar Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void gunaButton2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Obtener la columna seleccionada en el ComboBox
            string columnaSeleccionada = comboBox1.SelectedItem?.ToString();

            // Obtener el texto de búsqueda desde el TextBox
            string textoBusqueda = textBox3.Text.Trim();

            // Verificar si la columna y el texto de búsqueda no son nulos o vacíos
            if (!string.IsNullOrEmpty(columnaSeleccionada) && !string.IsNullOrEmpty(textoBusqueda))
            {
                // Limpiar cualquier filtro existente
                ((DataTable)dataGridViewProductos.DataSource).DefaultView.RowFilter = string.Empty;

                try
                {
                    // Construir la expresión de filtro
                    string filtro = string.Empty;

                    if (columnaSeleccionada == "Id_Producto")
                    {
                        // Para la columna "Id_Producto" (numérica), el filtro se maneja de manera diferente
                        int idProducto;

                        if (int.TryParse(textoBusqueda, out idProducto))
                        {
                            // Usa el nombre de la columna en tu DataTable, que es "ID_Producto"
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
                        // Para otras columnas, usar LIKE para búsqueda de texto
                        // Usa el nombre de la columna en tu DataTable, que puede ser "Descripcion", "Categoria", etc.
                        filtro = $"{columnaSeleccionada} LIKE '%{textoBusqueda}%'";
                    }

                    // Aplicar el filtro al DataView del DataGridView
                    ((DataTable)dataGridViewProductos.DataSource).DefaultView.RowFilter = filtro;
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
    }

}
