using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class Usuario
    {
        //ATRIBUTOS de instancia
        private int id;
        private string usuario;
        private string password;
        private string passwordConfirma;
        private string correo;
        private string nombre;
        private int idTipo;
        public Usuario() { }

        public Usuario(string name, string pass, string correo)
        {
            Nombre = name;
            Password = pass;
            Correo = correo;
        }


        public int Id { get => id; set => id = value; }
        public string UsuarioNombre { get => usuario; set => usuario = value; }
        public string Correo { get => correo; set => correo = value; }
        public string Password { get => password; set => password = value; }
        public string PasswordConfirma
        {
            get => passwordConfirma; set =>
            passwordConfirma = value;
        }
        public string Nombre { get => nombre; set => nombre = value; }
        public int IdTipo { get => idTipo; set => idTipo = value; }
    }
}
