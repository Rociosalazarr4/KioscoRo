using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class ControlDetalleVenta
    {
        public string CtrlRegistrarDetalleVenta(DetalleVenta dv)
        {
            ModeloDetalleVenta modelo = new ModeloDetalleVenta();  // Instancia del modelo
            string rta = "";

            // Validaciones
            if (dv.NroFactura <= 0)
            {
                rta = "Debe seleccionar un número de factura válido.";
            }
            else if (dv.CodigoProducto <= 0)
            {
                rta = "Debe seleccionar un producto válido.";
            }
            else if (dv.Cantidad <= 0)
            {
                rta = "La cantidad debe ser mayor a 0.";
            }
            else if (dv.PrecioVenta <= 0)
            {
                rta = "El precio de venta debe ser mayor a 0.";
            }
            else
            {
                // Llamada al modelo para registrar el detalle
                if (modelo.RegistrarDetalleVenta(dv))
                {
                    rta = "Detalle de venta registrado correctamente.";
                }
                else
                {
                    rta = "Error al registrar el detalle de venta.";
                }
            }

            return rta;
        }

    }
}