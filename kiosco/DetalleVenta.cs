using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class DetalleVenta
    {
        private int nro_venta;         // Autoincremental
        private int cantidad;
        private decimal precio_venta;
        private int nro_factura;       // FK hacia VENTA
        private int codigo_producto;   // FK hacia PRODUCTO

        public DetalleVenta() { }

        // Constructor SIN nro_venta porque lo genera la BD
        public DetalleVenta(int nroventa,int cantidad,  decimal precioVenta, int nroFactura, int codigoProducto)
        {
            NroVenta = nroventa;
            Cantidad = cantidad;
            PrecioVenta = precioVenta;
            NroFactura = nroFactura;
            CodigoProducto = codigoProducto;
        }

        // Propiedades
        public int NroVenta { get => nro_venta; set => nro_venta = value; }
        public int Cantidad { get => cantidad; set => cantidad = value; }
        public decimal PrecioVenta { get => precio_venta; set => precio_venta = value; }
        public int NroFactura { get => nro_factura; set => nro_factura = value; }
        public int CodigoProducto { get => codigo_producto; set => codigo_producto = value; }
    }
}