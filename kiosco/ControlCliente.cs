using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class ControlCliente
    {

        public string ctrlRegistrarCliente(Cliente c)
        {
            ModeloCliente modelo = new ModeloCliente();
            
            if(string.IsNullOrEmpty(c.Nombre) || c.Dni ==0)
            {
                return "datos incompletos";
            }
            if (modelo.registrarCliente(c))
            {
                return "cliente registrado correctamente";
            }
            else
            {
                return "error al registrra cliente";
            }
        }

    }
}
