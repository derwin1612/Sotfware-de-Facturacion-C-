using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Software_de_Betty_Variedades
{
    public static class Sesion
    {
        public static int IdEmpleado { get; private set; }

        public static void IniciarSesion(int idEmpleado)
        {
            IdEmpleado = idEmpleado;
        }
    }
}