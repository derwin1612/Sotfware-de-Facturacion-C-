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
    public partial class Form1 : Form
    {
        public static string Usuario { get; private set; }
        public static string Rol { get; private set; }
        public static int IdEmpleado { get; private set; }
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }



        private void gunaButton1_Click(object sender, EventArgs e)
        {
            string usuario = textBox1.Text;
            string clave = textBox2.Text;

            // Reemplaza "tu_cadena_de_conexion" con tu cadena de conexión real
            GestorUsuarios gestorUsuarios = new GestorUsuarios("Data Source=DERWIN123\\MSSQLSERVER02; Initial Catalog=Betty_VariedadesOficial; Integrated Security=True");

            if (gestorUsuarios.ValidarCredenciales(usuario, clave, out string rol, out int idEmpleado))
            {
                // Almacena el nombre de usuario, su rol y su ID de empleado
                Usuario = usuario;
                Rol = rol;
                IdEmpleado = idEmpleado;

                // Iniciar sesión exitosa
                //MessageBox.Show($"Inicio de sesión exitoso. Rol: {rol}");

                // Abre el formulario principal(Forminicio) y oculta el formulario actual
                Forminicio Menu = new Forminicio();
                Menu.SetUsuarioRolId(usuario, rol, idEmpleado);
                Menu.Show();
                this.Hide();
            }
            else
            {
                // Credenciales inválidas
                MessageBox.Show("Credenciales incorrectas. Verifica tu usuario y contraseña.");
            }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}