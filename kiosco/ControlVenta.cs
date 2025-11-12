using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    internal class ControlVenta
    {
        public string ctrlRegistrarVenta(Venta vta)
        {
            ModeloVenta modelo = new ModeloVenta();
            string rta = "";

            
            if (string.IsNullOrEmpty(vta.FormaPago))
            {
                rta = "Debe seleccionar una forma de pago.";
            }
            else if (vta.Iva < 0)
            {
                rta = "El IVA no puede ser negativo.";
            }
            else if (vta.PrecioCobro <= 0)
            {
                rta = "Debe ingresar un precio cobrado válido.";
            }
            else if (vta.PrecioNeto < 0)
            {
                rta = "El precio neto no puede ser negativo.";
            }
            else
            {
                // Si todas las validaciones son correctas, registrar en el modelo
                if (modelo.registrarVenta(vta))
                {
                    rta = "Venta registrada correctamente.";
                }
                else
                {
                    rta = "Error al registrar la venta.";
                }
            }

            return rta;
        }
    }

}

