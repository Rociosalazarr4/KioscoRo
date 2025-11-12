using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    internal class ControlMovimiento
    {
        public string ctrlRegistrarMovimiento(Movimiento m)
        {
            ModeloMovimiento modelo = new ModeloMovimiento();
            string rta = "";

            // Validaciones básicas
            if (string.IsNullOrEmpty(m.Descripcion))
            {
                rta = "Debe ingresar una descripción.";
            }
            else if (m.Debe < 0 || m.Haber < 0)
            {
                rta = "Debe y Haber no pueden ser negativos.";
            }
            else if (m.Debe == 0 && m.Haber == 0)
            {
                rta = "Debe ingresar un valor en Debe o en Haber.";
            }
            else if (m.NroCuenta <= 0)
            {
                rta = "Debe seleccionar una cuenta válida.";
            }
            else
            {
                // Si pasa todas las validaciones, intenta registrar
                if (modelo.RegistrarMovimiento(m))
                {
                    rta = "Movimiento registrado correctamente.";
                }
                else
                {
                    rta = "Error al registrar el movimiento.";
                }
            }

            return rta;
        }
    }
}

