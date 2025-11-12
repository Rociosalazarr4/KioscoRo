using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    //usamos f12
    public class Cliente
    {
        private string nombre;
        private int dni;
        private string telefono;
        private string apellido;

        public Cliente() { }


        public Cliente(string nombre, string apellido, int dni, string telefono)
        {
            Nombre = nombre;
            Apellido = apellido;
            Dni = dni;
            Telefono = telefono;
        }




        public string Nombre { get; set; }
        public int Dni { get; set; }
        public string Telefono { get; set; }
        public string Apellido { get; set; }
    }
}
