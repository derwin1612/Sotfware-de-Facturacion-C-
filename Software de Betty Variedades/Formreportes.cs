using Guna.UI.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Software_de_Betty_Variedades
{
    public partial class Formreportes : Form
    {
        private string rolUsuario;
        public Formreportes(string rolUsuario)
        {
            InitializeComponent();
            this.rolUsuario = rolUsuario;

            // Mostrar el rol del usuario en un label
            label1.Text = rolUsuario;
        }


        private void gunaAdvenceButton1_Click(object sender, EventArgs e)
        {
            Reportegeneral form1 = new Reportegeneral();
            form1.Show();
        }

        private void Button2_Click(object sender, EventArgs e)
        {
           
            Reporteempleados form1 = new Reporteempleados();
            form1.Show();
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            Reporteproductos form1 = new Reporteproductos();
            form1.Show();
        }

        private void gunaAdvenceButton2_Click(object sender, EventArgs e)
        {
            ReporteEmpleadoID form = new ReporteEmpleadoID();
            form.Show();
        }

        private void gunaAdvenceButton3_Click(object sender, EventArgs e)
        {
            ReporteventasxEmpleados form =  new ReporteventasxEmpleados();
            form.Show();
        }

        private void gunaAdvenceButton6_Click(object sender, EventArgs e)
        {
            FacturasxFecha facturasxFecha = new FacturasxFecha();
            facturasxFecha.Show();
        }

        private void gunaAdvenceButton4_Click(object sender, EventArgs e)
        {
            REproductosmasvendidos form= new REproductosmasvendidos();
            form.Show();
        }

        private void gunaAdvenceButton7_Click(object sender, EventArgs e)
        {
            Reportedventasfactura reportedventas = new Reportedventasfactura();
            reportedventas.Show();
        }

        private void Formreportes_Load(object sender, EventArgs e)
        {
            string rolUsuario = label1.Text;


            // Deshabilitar controles según el rol del usuario
            if (rolUsuario.Contains("Admin"))
            {
                // Si el usuario es Admin, no hacemos nada especial
            }
            else if (rolUsuario.Contains("Marketing"))
            {
                // Si el usuario es de Marketing, habilitamos el botón 4 y lo ponemos en gris
                gunaAdvenceButton4.Enabled = true;


                // Deshabilitamos los demás botones
                Button3.Enabled = false;
                Button2.Enabled = false;
                gunaAdvenceButton1.Enabled = false;
                gunaAdvenceButton2.Enabled = false;
                gunaAdvenceButton3.Enabled = false;
                gunaAdvenceButton6.Enabled = false;
                gunaAdvenceButton7.Enabled = false;
            }
            else if (rolUsuario.Contains("Contador"))
            {
                // Si el usuario es Contador, habilitamos el botón 7 y lo ponemos en gris
                gunaAdvenceButton7.Enabled = true;
               

                // Deshabilitamos los demás botones
                Button3.Enabled = false;
                gunaAdvenceButton1.Enabled = false;
                Button2.Enabled = false;
                gunaAdvenceButton2.Enabled = false;
                gunaAdvenceButton3.Enabled = false;
                gunaAdvenceButton4.Enabled = false;
                gunaAdvenceButton6.Enabled = false;
            }
            else
            {
                // Si el usuario no es ninguno de los roles anteriores, deshabilitamos todos los botones y los ponemos en gris
                Button3.Enabled = false;
                Button3.BaseColor = Color.Gray;

                gunaAdvenceButton1.Enabled = false;
                gunaAdvenceButton1.BaseColor = Color.Gray;

                Button2.Enabled = false;
                Button2.BaseColor = Color.Gray;

                gunaAdvenceButton2.Enabled = false;
                gunaAdvenceButton2.BaseColor = Color.Gray;

                gunaAdvenceButton3.Enabled = false;
                gunaAdvenceButton3.BaseColor = Color.Gray;

                gunaAdvenceButton6.Enabled = false;
                gunaAdvenceButton6.BaseColor = Color.Gray;

                gunaAdvenceButton7.Enabled = false;
                gunaAdvenceButton7.BaseColor = Color.Gray;
            }

        }

        private void gunaLabel6_Click(object sender, EventArgs e)
        {

        }
    }
}
