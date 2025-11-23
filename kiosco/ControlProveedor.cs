using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class ControlProveedor
    {
        public string ctrlRegistrarProveedor(Proveedor prov)
        {
            ModeloProveedor modelo = new ModeloProveedor();

            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(prov.Cuit))
                return "Debe ingresar un CUIT válido.";

            if (string.IsNullOrWhiteSpace(prov.Nombre))
                return "Debe ingresar un nombre.";

            if (string.IsNullOrWhiteSpace(prov.Telefono))
                return "Debe ingresar un teléfono.";

            if (string.IsNullOrWhiteSpace(prov.Domicilio))
                return "Debe ingresar un domicilio.";

            // Registrar proveedor
            if (modelo.RegistrarProveedor(prov))
            {
                return "Proveedor registrado correctamente.";
            }
            else
            {
                return "Error al registrar el proveedor.";
            }
        }
    }
}
