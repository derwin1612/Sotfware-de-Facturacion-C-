using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Software_de_Betty_Variedades
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Nombre { get; set; }

        
        public Cliente(int idCliente, string nombreCliente)
        {
            IdCliente = idCliente;
            Nombre = nombreCliente;
        }

        
    }
}
