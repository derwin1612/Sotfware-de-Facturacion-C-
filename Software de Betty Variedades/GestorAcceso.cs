using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Software_de_Betty_Variedades
{
  
    public class GestorAcceso
    {
        // Método para abrir el módulo de usuarios
        public static void AbrirModuloUsuarios()
        {
            if (VerificarRolUsuario("Administrador"))
            {
                // El usuario tiene permiso para acceder al módulo de usuarios
                Formusuarios formUsuarios = new Formusuarios();
                formUsuarios.Show();
            }
            else
            {
                // El usuario no tiene permiso para acceder al módulo de usuarios
                MessageBox.Show("No tienes permiso para acceder a este módulo.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Método para verificar el rol del usuario
        private static bool VerificarRolUsuario(string rolPermitido)
        {
            // Aquí debes implementar la lógica para obtener el rol del usuario actual
            // Puedes consultar la base de datos o algún otro almacenamiento de roles

            // En este ejemplo, se simula que el usuario actual tiene el rol "Administrador"
            string rolUsuarioActual = "Administrador";

            // Verificar si el usuario tiene el rol permitido
            return rolUsuarioActual == rolPermitido;
        }
    }
}

