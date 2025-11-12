using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    internal class ControlProducto
    {
        public string ctrlRegistrarProducto(Producto p)
        {
            ModeloProducto modelo = new ModeloProducto();

            // Validaciones básicas
            if (p.Codigo <= 0 ||
                string.IsNullOrEmpty(p.Nombre) ||
                p.PrecioCosto <= 0 ||
                p.PrecioCompra_Actual <= 0 ||
                p.PrecioVenta <= 0)
            {
                return "Datos del producto incompletos o inválidos.";
            }

            // Registrar producto en la base de datos
            if (modelo.RegistrarProducto(p))
            {
                return "Producto registrado correctamente.";
            }
            else
            {
                return "Error al registrar el producto.";
            }
        }
    }
}
