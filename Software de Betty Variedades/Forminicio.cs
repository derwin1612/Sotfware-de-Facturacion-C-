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
    public partial class Forminicio : Form
    {
        public static string Usuario { get; private set; }
        public static string Rol { get; private set; }
        public Forminicio()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void gunaAdvenceButton1_Click(object sender, EventArgs e)
        {
            if (label2.Text.Contains("Admin") || label2.Text.Contains("Cajero") || label2.Text.Contains("Supervisor"))
            {    
                Formfactura form2 = new Formfactura();
                form2.TopLevel = false;
                form2.FormBorderStyle = FormBorderStyle.None;
                form2.Dock = DockStyle.Fill;

                
                string idEmpleado = label3.Text;

               
                form2.SetIdEmpleado(idEmpleado);
                //button2.Enabled=true;
               
                panel3.Controls.Clear();
                panel3.Controls.Add(form2);

               
                form2.Show();
            }
            else
            {
                MessageBox.Show("No tienes permiso para acceder a este módulo.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void gunaAdvenceButton2_Click(object sender, EventArgs e)
        {
            if (label2.Text.Contains("Admin") || label2.Text.Contains("Supervisor") || label2.Text.Contains("Cajero") || label2.Text.Contains("Almacen"))
            {  
                Formproductos form2 = new Formproductos();
                form2.TopLevel = false;
                form2.FormBorderStyle = FormBorderStyle.None;
                form2.Dock = DockStyle.Fill;

               
                panel3.Controls.Clear();
                panel3.Controls.Add(form2);

              
                form2.Show();
            }
            else
            {
             MessageBox.Show("No tienes permiso para acceder a este módulo.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void gunaAdvenceButton3_Click(object sender, EventArgs e)
        {


            if (label2.Text.Contains("Admin"))
            {
                
                Formempleados form2 = new Formempleados();
                form2.TopLevel = false;
                form2.FormBorderStyle = FormBorderStyle.None;
                form2.Dock = DockStyle.Fill;

               
                panel3.Controls.Clear();
                panel3.Controls.Add(form2);

                
                form2.Show();
            }
            else
            {
                MessageBox.Show("No tienes permiso para acceder a este módulo.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        
        private void gunaAdvenceButton4_Click(object sender, EventArgs e)
        {
            if (label2.Text.Contains("Admin"))
            {
                
                Formusuarios formUsuarios = new Formusuarios();
                formUsuarios.TopLevel = false;
                formUsuarios.FormBorderStyle = FormBorderStyle.None;
                formUsuarios.Dock = DockStyle.Fill;

               
                panel3.Controls.Clear();
                panel3.Controls.Add(formUsuarios);

               
                formUsuarios.Show();
            }
            else
            {
                MessageBox.Show("No tienes permiso para acceder a este módulo.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void gunaAdvenceButton5_Click(object sender, EventArgs e)
        {
            if (label2.Text.Contains("Admin") || label2.Text.Contains("Cajero"))
            {
                
                Formclientes form2 = new Formclientes();
                form2.TopLevel = false;
                form2.FormBorderStyle = FormBorderStyle.None;
                form2.Dock = DockStyle.Fill;

                
                panel3.Controls.Clear();
                panel3.Controls.Add(form2);

               
                form2.Show();
            }
            else
            {
                MessageBox.Show("No tienes permiso para acceder a este módulo.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }


        private void gunaAdvenceButton6_Click(object sender, EventArgs e)
        {

            if (label2.Text.Contains("Admin") || label2.Text.Contains("Marketing") || label2.Text.Contains("Contador" ))
            {
                string rolUsuario = label2.Text;
                Formreportes form2 = new Formreportes(rolUsuario);
                form2.TopLevel = false;
                form2.FormBorderStyle = FormBorderStyle.None;
                form2.Dock = DockStyle.Fill;

              
                panel3.Controls.Clear();
                panel3.Controls.Add(form2);

               
                form2.Show();
            }
            else
            {
              
                MessageBox.Show("No tienes permiso para acceder a este módulo.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
               
        }
        public static void SetUsuarioRol(string usuario, string rol)
        {
            Usuario = usuario;
            Rol = rol;
        }
        private void Forminicio_Load(object sender, EventArgs e)
        {
            string rolUsuario = label2.Text;

         
            if (rolUsuario.Contains("Cajero"))
            {

                gunaAdvenceButton6.Enabled = false;
                gunaAdvenceButton6.BaseColor = Color.Gray;
                gunaAdvenceButton2.Enabled = false;
                gunaAdvenceButton2.BaseColor = Color.Gray;
                gunaAdvenceButton3.Enabled = false;
                gunaAdvenceButton3.BaseColor = Color.Gray;
                gunaAdvenceButton4.Enabled = false;
                gunaAdvenceButton4.BaseColor = Color.Gray;

            }
            else
            {
                // Deshabilitar botones específicos para otros roles
                if (rolUsuario.Contains("Marketing"))
                {
                    gunaAdvenceButton1.Enabled = false;
                    gunaAdvenceButton1.BaseColor = Color.Gray;
                    gunaAdvenceButton2.Enabled = false;
                    gunaAdvenceButton2.BaseColor = Color.Gray;
                    gunaAdvenceButton3.Enabled = false;
                    gunaAdvenceButton3.BaseColor = Color.Gray;
                    gunaAdvenceButton4.Enabled = false;
                    gunaAdvenceButton4.BaseColor = Color.Gray;
                    gunaAdvenceButton5.Enabled = false;
                    gunaAdvenceButton5.BaseColor = Color.Gray;
                }
                else

                if (rolUsuario.Contains("Supervisor"))
                {                                    
                    gunaAdvenceButton3.Enabled = false;
                    gunaAdvenceButton3.BaseColor = Color.Gray;
                    gunaAdvenceButton4.Enabled = false;
                    gunaAdvenceButton4.BaseColor = Color.Gray;
                    gunaAdvenceButton5.Enabled = false;
                    gunaAdvenceButton5.BaseColor = Color.Gray;
                    gunaAdvenceButton6.Enabled = false;
                    gunaAdvenceButton6.BaseColor = Color.Gray;
                }

                else

                if (rolUsuario.Contains("Contador"))
                {
                    gunaAdvenceButton1.Enabled = false;
                    gunaAdvenceButton1.BaseColor = Color.Gray;
                    gunaAdvenceButton2.Enabled = false;
                    gunaAdvenceButton2.BaseColor = Color.Gray;
                    gunaAdvenceButton3.Enabled = false;
                    gunaAdvenceButton3.BaseColor = Color.Gray;
                    gunaAdvenceButton4.Enabled = false;
                    gunaAdvenceButton4.BaseColor = Color.Gray;
                    gunaAdvenceButton5.Enabled = false;
                    gunaAdvenceButton5.BaseColor = Color.Gray;
                }

                else

                if (rolUsuario.Contains("Almacen"))
                {
                    gunaAdvenceButton1.Enabled = false;
                    gunaAdvenceButton1.BaseColor = Color.Gray;                   
                    gunaAdvenceButton3.Enabled = false;
                    gunaAdvenceButton3.BaseColor = Color.Gray;
                    gunaAdvenceButton4.Enabled = false;
                    gunaAdvenceButton4.BaseColor = Color.Gray;
                    gunaAdvenceButton5.Enabled = false;
                    gunaAdvenceButton5.BaseColor = Color.Gray;
                    gunaAdvenceButton6.Enabled = false;
                    gunaAdvenceButton6.BaseColor = Color.Gray;
                }
            }
        }

        public void SetUsuarioRolId(string usuario, string rol, int idEmpleado)
        {
            
            label1.Text = $"Usuario: {usuario}";

           
            label2.Text = $"Rol: {rol}";

            
            label3.Text = $"{idEmpleado}";
        }

        private void gunaAdvenceButton7_Click(object sender, EventArgs e)
        {
           
            DialogResult resultado = MessageBox.Show("¿Estás seguro de que deseas cerrar sesión?", "Cerrar sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (resultado == DialogResult.Yes)
            {
                this.Hide(); 
                Form1 loginForm = new Form1();
                loginForm.Show(); 
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
    

