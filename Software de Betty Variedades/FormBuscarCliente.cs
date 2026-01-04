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
    public partial class FormBuscarCliente : Form
    {
        SqlConnection conexion = new SqlConnection("Data Source=DERWIN123\\MSSQLSERVER02; Initial Catalog=Betty_VariedadesOficial; Integrated Security=True");

        public Cliente ClienteSeleccionado { get; private set; }

        public FormBuscarCliente()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Lógica para obtener el cliente seleccionado del DataGridView
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Obtener los datos del cliente seleccionado
                int idCliente = (int)dataGridView1.SelectedRows[0].Cells["IdClientes"].Value;
                string nombreCliente = dataGridView1.SelectedRows[0].Cells["Nombre"].Value.ToString();
                // Puedes obtener otros datos del cliente según sea necesario

                // Crear un nuevo objeto Cliente con los datos obtenidos
                ClienteSeleccionado = new Cliente(idCliente, nombreCliente);

                // Cerrar el formulario como DialogResult.OK
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un cliente de la lista.");
            }
        }

        private void CargarDatosClientesEnDataGridView()
        {
            // Vuelve a cargar los datos de clientes en el DataGridView después de la inserción o actualización
            string consultaClientes = "SELECT IdClientes, Nombre, Apellido, Telefono, Correo, Direccion FROM Clientes";
            SqlDataAdapter adaptadorClientes = new SqlDataAdapter(consultaClientes, conexion);
            DataTable dtClientes = new DataTable();
            adaptadorClientes.Fill(dtClientes);
            dataGridView1.DataSource = dtClientes;

            // Refresca la vista del DataGridView
            dataGridView1.Refresh();
        }

        private void FormBuscarCliente_Load(object sender, EventArgs e)
        {
            CargarDatosClientesEnDataGridView();
        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Obtener la columna seleccionada en el ComboBox
            string columnaSeleccionada = comboBox1.SelectedItem?.ToString();

            // Obtener el texto de búsqueda desde el TextBox
            string textoBusqueda = textBox7.Text.Trim();

            // Verificar si la columna y el texto de búsqueda no son nulos o vacíos
            if (!string.IsNullOrEmpty(columnaSeleccionada) && !string.IsNullOrEmpty(textoBusqueda))
            {
                // Limpiar cualquier filtro existente
                ((DataTable)dataGridView1.DataSource).DefaultView.RowFilter = string.Empty;

                try
                {
                    // Construir la expresión de filtro
                    string filtro = string.Empty;

                    if (columnaSeleccionada == "IdClientes")
                    {
                        // Para la columna "IdClientes" (numérica), el filtro se maneja de manera diferente
                        int idCliente;

                        if (int.TryParse(textoBusqueda, out idCliente))
                        {
                            // Usa el nombre de la columna en tu DataTable, que es "IdClientes"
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
                        // Para otras columnas, usar LIKE para búsqueda de texto
                        // Usa el nombre de la columna en tu DataTable, que puede ser "Nombre", "Apellido", etc.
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
            CargarDatosClientesEnDataGridView();
        }
    }

}
