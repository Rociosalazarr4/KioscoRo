using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class Movimiento
    {


        private int nro_cuenta;
        private DateTime fecha;
        private decimal debe;
        private decimal haber;
        private string descripcion;


        public Movimiento() { }


        public Movimiento(int nrocuenta, DateTime fecha, decimal debe, decimal haber, string descripcion)
        {
            NroCuenta = nrocuenta;
            Fecha = fecha;
            Debe = debe;
            Haber = haber;
            Descripcion = descripcion;
        }

        public int NroCuenta { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Debe { get; set; }
        public decimal Haber { get; set; }
        public string Descripcion { get; set; }
    }
}
