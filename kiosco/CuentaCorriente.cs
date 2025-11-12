using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class CuentaCorriente
    {
        public int IdUsuario { get; set; }
        public int DniCliente { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int NroCuenta { get; set; }
        public float Saldo { get; set; }
        public float Saldo_Maximo { get; set; }
       
    }
}
