using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class Venta
    {
        private int nro_factura;
        private string forma_pago;
        private DateTime fecha;
        private decimal iva;
        private decimal precio_cobro;
        private decimal precio_neto;
        private int dniCliente;     
        private int idUsuario;      


        public Venta() { }


        public Venta(int nroFactura, string formaPago, DateTime fecha, decimal iva, decimal precioCobro, decimal precioNeto, int dniCliente, int idUsuario)
        {
            NroFactura = nroFactura;
            FormaPago = formaPago;
            Fecha = fecha;
            Iva = iva;
            PrecioCobro = precioCobro;
            PrecioNeto = precioNeto;
            DniCliente = dniCliente;
            IdUsuario = idUsuario;
        }

        // Propiedades
        public int NroFactura { get => nro_factura; set => nro_factura = value; }
        public string FormaPago { get => forma_pago; set => forma_pago = value; }
        public DateTime Fecha { get => fecha; set => fecha = value; }
        public decimal Iva { get => iva; set => iva = value; }
        public decimal PrecioCobro { get => precio_cobro; set => precio_cobro = value; }
         public decimal PrecioNeto { get => precio_neto; set => precio_neto = value; }
        public int DniCliente { get => dniCliente; set => dniCliente = value; } 
        public int IdUsuario { get => idUsuario; set => idUsuario = value; }       


    }






}

