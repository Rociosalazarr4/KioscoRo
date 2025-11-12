using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace kiosco
{
    public class ControlLogin
    {

       //sirve para validar usuarios al iniciar sesión

        public Usuario usuarioValido(Usuario u)
        {
            ModeloLogin m = new ModeloLogin();

            // Validaciones básicas
            if (string.IsNullOrEmpty(u.Nombre) || string.IsNullOrEmpty(u.Password) || u.Dni <=0 || u.Dni.ToString().Length !=8)
            {
                return null;
            }


            Usuario usuarioEncontrado = m.buscarUsuario(u);

            if (usuarioEncontrado != null)
            {
                // Comparar la contraseña encriptada
                if (usuarioEncontrado.Password == u.Password && usuarioEncontrado.Dni==u.Dni )
                    return usuarioEncontrado;
            }

            return null;
        }
       


        private string generarEncriptacionSHA1(string cadena)//incripta contraseña
        {
            UTF8Encoding enc = new UTF8Encoding();
            byte[] data = enc.GetBytes(cadena);
            SHA1CryptoServiceProvider sha = new SHA1CryptoServiceProvider();
            byte[] result = sha.ComputeHash(data);

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < result.Length; i++)
            {
                if (result[i] < 16) sb.Append("0");
                sb.Append(result[i].ToString("x"));
            }
            return sb.ToString();
        }
    }
}