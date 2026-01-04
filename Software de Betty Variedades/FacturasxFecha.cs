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
    public partial class FacturasxFecha : Form
    {
        public FacturasxFecha()
        {
            InitializeComponent();
        }

        private void FacturasxFecha_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            DateTime fechaInicio = dateTimePickerFechaInicio.Value;
            DateTime fechaFin = dateTimePickerFechaFin.Value;

            // Llena el DataTable con los datos de las facturas por fecha utilizando el TableAdapter y DataSet
            this.facturaTableAdapter.Fill(this.dataSet3.Factura, fechaInicio, fechaFin);

            // Refresca el informe
            this.reportViewer1.RefreshReport();
        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
