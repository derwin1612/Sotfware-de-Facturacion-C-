using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Software_de_Betty_Variedades
{
    public partial class Reportefacturacion : Form
    {
        private int IdFactura;
        public Reportefacturacion(int IdFactura)
        {
            
            InitializeComponent();
            this.IdFactura = IdFactura;
        }
       
        private void Reportefacturacion_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
            this.obtenerReporteFacturaTableAdapter.Fill(this.dataSet6.ObtenerReporteFactura, IdFactura);
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
