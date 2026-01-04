using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Software_de_Betty_Variedades
{
    public class GestorUsuarios
    {
        private readonly string cadenaConexion;

        public GestorUsuarios(string connectionString)
        {
            cadenaConexion = connectionString;
        }

        public bool ValidarCredenciales(string usuario, string clave, out string rol, out int idEmpleado)
        {
            rol = null;
            idEmpleado = -1;

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                conexion.Open();

                string consulta = "SELECT Rol, IdEmpleado FROM Usuarios WHERE Usuario = @Usuario AND Clave = @Clave AND Estado = 'Activo';";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@Usuario", usuario);
                    comando.Parameters.AddWithValue("@Clave", clave);

                    SqlDataReader reader = comando.ExecuteReader();

                    if (reader.Read())
                    {
                        rol = reader["Rol"].ToString();
                        idEmpleado = Convert.ToInt32(reader["IdEmpleado"]);
                        return true;
                    }
                }
            }

            return false;
        }
    }
}