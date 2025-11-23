using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class ControlCompra
    {
        public string ctrlRegistrarCompra(Compra cmp)
        {
            ModeloCompra modelo = new ModeloCompra();
            string rta = "";

            // Validaciones
            if (string.IsNullOrEmpty(cmp.CuitProveedor))
            {
                rta = "Debe seleccionar un proveedor.";
            }
            else if (cmp.Iva < 0)
            {
                rta = "El IVA no puede ser negativo.";
            }
            else if (cmp.PrecioCobro <= 0)
            {
                rta = "Debe ingresar un precio cobrado válido.";
            }
            else
            {
                // Calcular Precio Neto automáticamente
                cmp.PrecioNeto = cmp.PrecioCobro + cmp.Iva;

                // Registrar la compra en el modelo
                if (modelo.RegistrarCompra(cmp))
                {
                    rta = "Compra registrada correctamente.";
                }
                else
                {
                    rta = "Error al registrar la compra.";
                }
            }

            return rta;
        }
    }
}
