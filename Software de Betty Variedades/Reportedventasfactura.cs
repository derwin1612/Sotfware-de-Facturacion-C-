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
    public partial class Reportedventasfactura : Form
    {
        public Reportedventasfactura()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            // Obtener las fechas de inicio y fin seleccionadas por el usuario
            DateTime fechaInicio = dateTimePickerFechaInicio.Value;
            DateTime fechaFin = dateTimePickerFechaFin.Value;

            // Obtener el nombre del cliente ingresado por el usuario (puede ser null si no se ingresa nada)
            string nombreCliente = !string.IsNullOrWhiteSpace(txtNombreCliente.Text) ? txtNombreCliente.Text.Trim() : null; // txtNombreCliente es el nombre del TextBox donde ingresa el nombre del cliente

            try
            {
                // Llenar el DataTable con los datos de las facturas por fecha y cliente utilizando el TableAdapter
                this.buscarFacturasPorFechaYClienteTableAdapter.Fill(this.dataSet5.BuscarFacturasPorFechaYCliente, fechaInicio, fechaFin, nombreCliente);

                // Refrescar el informe
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar facturas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void Reportedventasfactura_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
    
}
