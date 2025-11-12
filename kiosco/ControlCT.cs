using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    internal class ControlCT
    {
        public string ctrlRegistrarCT(CuentaCorriente cta)
        {
            ModeloCuentaCorriente modelo = new ModeloCuentaCorriente();

            // Validaciones básicas
            if (cta.DniCliente <= 0)
                return "Debe ingresar un DNI válido.";

            if (cta.Saldo < 0 || cta.Saldo_Maximo < 0)
                return "Saldo y Saldo Máximo no pueden ser negativos.";

            // Intentar registrar
            if (modelo.RegistrarCuentaCorriente(cta))
            {
                return "Cuenta corriente registrada correctamente.";
            }
            else
            {
                return "Error al registrar la cuenta corriente.";
            }
        }

        public string ctrlEliminarCT(int nroCuenta)
        {
            ModeloCuentaCorriente modelo = new ModeloCuentaCorriente();

            if (nroCuenta <= 0)
                return "Número de cuenta inválido.";

            if (modelo.EliminarCT(nroCuenta))
                return "Cuenta corriente eliminada correctamente.";
            else
                return "Error al eliminar la cuenta corriente.";
        }
    }
}


