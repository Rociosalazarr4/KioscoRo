using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class ControlDetalleCompra
    {
        public string ctrlRegistrarDetalleCompra(DetalleCompra dc)
        {

            ModeloDetalleCompra modelo = new ModeloDetalleCompra();  // ← CORREGIDO
            string rta = "";

            // Validaciones
            if (dc.NroFactura <= 0)
            {
                rta = "Debe seleccionar un número de factura válido.";
            }
            else if (dc.CodigoProducto <= 0)
            {
                rta = "Debe seleccionar un producto válido.";
            }
            else if (dc.Cantidad <= 0)
            {
                rta = "La cantidad debe ser mayor a 0.";
            }
            else if (dc.PrecioCompra <= 0)
            {
                rta = "El precio de compra debe ser mayor a 0.";
            }
            else
            {
                
                if (modelo.RegistrarDetalleCompra(dc))  
                {
                    rta = "Detalle de compra registrado correctamente.";
                }
                else
                {
                    rta = "Error al registrar el detalle de compra.";
                }
            }

            return rta;
        }

   }
}

