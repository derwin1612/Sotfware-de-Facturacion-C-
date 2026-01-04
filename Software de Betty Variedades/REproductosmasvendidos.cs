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
    public partial class REproductosmasvendidos : Form
    {
        public REproductosmasvendidos()
        {
            InitializeComponent();
        }

        private void REproductosmasvendidos_Load(object sender, EventArgs e)
        {

            this.productosTableAdapter.Fill(this.dataSet4.Productos);
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {
            this.productosTableAdapter.Fill(this.dataSet4.Productos);

            // Refrescar el informe
            this.reportViewer1.RefreshReport();

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
           
           
        }
    }
}
