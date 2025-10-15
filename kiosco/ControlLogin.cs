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
        public bool usuarioValido(Usuario u)
        {
            ModeloLogin m = new ModeloLogin();

            // Validaciones básicas
            if (string.IsNullOrEmpty(u.Nombre) || string.IsNullOrEmpty(u.Password) || !correoValido(u.Correo))
            {
                return false;

            }

            Usuario usuarioEncontrado = m.buscarUsuario(u);

            if (usuarioEncontrado != null)
            {
                // Comparar la contraseña encriptada
                if (usuarioEncontrado.Password == (u.Password))
                    return true;
            }

            if (usuarioEncontrado != null)
            {
                // Comparar la contraseña encriptada
                if (usuarioEncontrado.Correo == (u.Correo))
                    return true;
            }
            return false;
        }
        private bool correoValido(string correo)
        {
            if (string.IsNullOrEmpty(correo))
                return false;

            // Regex básica para email
            string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(correo, patron);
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
