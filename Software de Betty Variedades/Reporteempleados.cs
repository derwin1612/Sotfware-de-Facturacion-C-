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
    public partial class Reporteempleados : Form
    {
        public Reporteempleados()
        {
            InitializeComponent();
        }

        private void Reporteempleados_Load(object sender, EventArgs e)
        {
            
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
            bool activo = true; // Asigna el valor predeterminado (activos)
            if (cmbEstadoEmpleado.SelectedItem != null)
            {
                string estadoSeleccionado = cmbEstadoEmpleado.SelectedItem.ToString();
                if (estadoSeleccionado == "No Activos")
                {
                    activo = false;
                }
            }

            // Filtra los datos de empleados según el estado seleccionado
            this.empleadosTableAdapter.Fill(this.betty_VariedadesOficialDataSet1.Empleados, activo);

            // Refresca el informe
            this.reportViewer1.RefreshReport();
        }
    }
}
