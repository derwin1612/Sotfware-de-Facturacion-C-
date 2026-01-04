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
    public partial class FormBuscarEmpleadoUsuario : Form
    {
        public int IdEmpleadoSeleccionado { get; private set; }


        private string connectionString = "Data Source=DERWIN123\\MSSQLSERVER02; Initial Catalog=Betty_VariedadesOficial; Integrated Security=True";


        public FormBuscarEmpleadoUsuario()
        {
            InitializeComponent();
        }

        private void FormBuscarEmpleadoUsuario_Load(object sender, EventArgs e)
        {
            CargarEmpleados();
        }


        private void CargarEmpleados()
        {
            try
            {
                // Conecta a la base de datos y carga los empleados en el DataGridView
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT IdEmpleado, Nombre, Apellido FROM Empleados";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los empleados: " + ex.Message);
            }
        }



        private void Button1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verifica si se seleccionó una fila
            if (e.RowIndex >= 0)
            {
                // Obtiene el valor del ID del empleado seleccionado en la fila
                IdEmpleadoSeleccionado = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["IdEmpleado"].Value);

                // Cierra el formulario con DialogResult.OK para indicar que se seleccionó un empleado
                DialogResult = DialogResult.OK;
            }
        }

        private void gunaButton2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
