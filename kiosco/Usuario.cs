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
        private string nombre;
        private int idTipo;
        private int dni;         

        public  Usuario() { }//lo genero vacio despues se carga

        public Usuario(string name, string pass,int dni)
        {
            Nombre = name;
            Password = pass;
            Dni = dni;
           
        }


        public int Id { get => id; set => id = value; }
        public string UsuarioNombre { get => usuario; set => usuario = value; }
        public int Dni { get => dni; set => dni = value; }
        public string Password { get => password; set => password = value; }
        public string PasswordConfirma
        {
            get => passwordConfirma; set =>
            passwordConfirma = value;
        }
      
        public string Nombre { get => nombre; set => nombre = value; }
        public int IdTipo { get => idTipo; set => idTipo = value; }





        //  Propiedades estáticas para guardar el usuario actual (sesión)
        public static int IdActual { get; set; }
        public static string NombreActual { get; set; }
        public static int DniActual { get; set; }








    }
}
