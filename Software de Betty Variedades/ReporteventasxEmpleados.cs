using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Software_de_Betty_Variedades
{
    public partial class ReporteventasxEmpleados : Form
    {
        public ReporteventasxEmpleados()
        {
            InitializeComponent();
        }

        private void ReporteventasxEmpleados_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          
            int empleadoID;
            if (!int.TryParse(txtEmpleadoID.Text, out empleadoID))
            {
                MessageBox.Show("Por favor, ingrese un ID de empleado válido.");
                return;
            }

       
            DateTime fechaInicio = dateTimePickerFechaInicio.Value;
            DateTime fechaFin = dateTimePickerFechaFin.Value;

            this.dataTable1TableAdapter.Fill(this.dataSet2.DataTable1, fechaInicio, fechaFin, empleadoID);
            this.reportViewer1.RefreshReport();
        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
