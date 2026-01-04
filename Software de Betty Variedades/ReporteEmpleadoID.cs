using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Software_de_Betty_Variedades
{
    public partial class ReporteEmpleadoID : Form
    {
        public ReporteEmpleadoID()
        {
            InitializeComponent();
        }

        private void ReporteEmpleadoID_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        private void btnGenerarInforme_Click(object sender, EventArgs e)
        {
            // Obtener el ID de empleado del TextBox
            int empleadoID;
            if (!int.TryParse(txtEmpleadoID.Text, out empleadoID))
            {
                MessageBox.Show("Por favor, ingrese un ID de empleado válido.");
                return;
            }
            
            // Obtener el estado seleccionado del ComboBox
            this.empleadosTableAdapter.Fill(this.dataSet1.Empleados, empleadoID);
            this.reportViewer1.RefreshReport();
        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
