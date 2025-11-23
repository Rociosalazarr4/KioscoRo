using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class Compra
    {
         private int nro_factura;
            private DateTime fecha;
            private int idUsuario;
            private decimal iva;
            private decimal precio_cobro;
            private decimal precio_neto;
            private string cuit_proveedor;
            private decimal total;

            public Compra() { }

            public Compra(int nroFactura, DateTime fecha, int idUsuario, decimal iva, decimal precioCobro, decimal precioNeto, string cuitproveedor, decimal total)
            {
                NroFactura = nroFactura;
                Fecha = fecha;
                IdUsuario = idUsuario;
                Iva = iva;
                PrecioCobro = precioCobro;
                PrecioNeto = precioNeto;
                CuitProveedor = cuitproveedor;
                Total = total;
            }

            public int NroFactura { get => nro_factura; set => nro_factura = value; }
            public DateTime Fecha { get => fecha; set => fecha = value; }
            public int IdUsuario { get => idUsuario; set => idUsuario = value; }
            public decimal Iva { get => iva; set => iva = value; }
            public decimal PrecioCobro { get => precio_cobro; set => precio_cobro = value; }
            public decimal PrecioNeto { get => precio_neto; set => precio_neto = value; }
            public string CuitProveedor { get => cuit_proveedor; set => cuit_proveedor = value; }
            public decimal Total { get => total; set => total = value; }
        }

    }