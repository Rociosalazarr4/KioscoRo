using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class Proveedor
    {
        private string  nombre;
        private string  cuit;
        private string telefono;
        private string domicilio;



        public Proveedor() { }


        public Proveedor(string nombre, string cuit, string telefono, string domicilio)
        {
            Nombre = nombre;
            Cuit = cuit;
            Telefono = telefono;
            Domicilio = domicilio;

        }

        public string Nombre { get; set; }
        public string Cuit { get; set; }
        public string Telefono{ get; set; }
        public string Domicilio { get; set; }
       
    }
}
