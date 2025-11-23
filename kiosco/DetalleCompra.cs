using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class DetalleCompra
    {
        private int nro_compra;           // Autoincremental
        private int cantidad;
        private decimal precio_compra_unitario;
        private int nro_factura;         // FK
        private int codigo_producto;     // FK
        private int id_usuario;
        private decimal sub_total;

        public DetalleCompra() { }

        // Constructor SIN nro_venta porque lo genera la BD
        public DetalleCompra(int idUsuario,int nro_compra,int cantidad, decimal precioCompra, int nroFactura, int codigoProducto, decimal subtotal)
        {
            IdUsuario = idUsuario;
            NroCompra = nro_compra;
           Cantidad = cantidad;
            PrecioCompra = precioCompra;
            NroFactura = nroFactura;
            CodigoProducto = codigoProducto;
            Subtotal = subtotal;
        }

        // Propiedades
        public int IdUsuario { get => id_usuario; set => id_usuario = value; }
        public int NroCompra { get => nro_compra; set => nro_compra = value; }
        public int Cantidad { get => cantidad; set => cantidad = value; }
        //igual que arriba
        public decimal PrecioCompra { get => precio_compra_unitario; set => precio_compra_unitario = value; }
        public int NroFactura { get => nro_factura; set => nro_factura = value; }
        public int CodigoProducto { get => codigo_producto; set => codigo_producto = value; }
        public decimal Subtotal { get => sub_total; set => sub_total = value; }
    }
}


    
