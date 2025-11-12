using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace kiosco
{
    public class ControlUsuario
    {
        //sirve para registrar, actualizar o  borrar usuarios
        public string ctrlRegistroUsuarios(Usuario user)
        {
            ModeloUsuarios modelo = new ModeloUsuarios();
            string rta = "";

            if (string.IsNullOrEmpty(user.UsuarioNombre) ||
                string.IsNullOrEmpty(user.Password) ||
                string.IsNullOrEmpty(user.PasswordConfirma) ||
                user.IdTipo == 0 ||
                string.IsNullOrEmpty(user.Nombre))
                
            {
                rta = "Datos incompletos";
            }
            else
            {
                if (user.Password == user.PasswordConfirma)
                {
                    if (modelo.ExisteUsuario(user))
                    {
                        rta = $"¡El nombre de usuario {user.UsuarioNombre} no está disponible!";
                    }
                    else
                    {
                        user.Password = generarSHA1(user.Password);
                        if (modelo.RegistrarUsuario(user))
                        {
                            rta = "¡Alta exitosa!";
                        }
                        else
                        {
                            rta = "¡Error inesperado!";
                        }
                    }
                }
                else
                {
                    rta = "¡Las contraseñas no coinciden!";
                }
            }

            return rta;
        }



        public Usuario usuarioValido(Usuario u)
        {
            ModeloLogin m = new ModeloLogin();

            // Validaciones básicas
            if (string.IsNullOrEmpty(u.Nombre) || string.IsNullOrEmpty(u.Password))
                return null;

            Usuario usuarioEncontrado = m.buscarUsuario(u);

            if (usuarioEncontrado != null)
            {
                // Comparar contraseña y correo
                if (usuarioEncontrado.Password == u.Password )
                    return usuarioEncontrado;
            }

            return null;
        }

       
    

    private string generarSHA1(string cadena)
        {
            UTF8Encoding enc = new UTF8Encoding();
            byte[] data = enc.GetBytes(cadena);
            byte[] result;
            SHA1CryptoServiceProvider sha = new SHA1CryptoServiceProvider();
            result = sha.ComputeHash(data);
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < result.Length; i++)
            {
                if (result[i] < 16)
                {
                    sb.Append("0");
                }
                sb.Append(result[i].ToString("x"));
            }
            return sb.ToString();
        }
        private string generarSHA2(string cadena)
        {
            UTF8Encoding enc = new UTF8Encoding();
            byte[] data = enc.GetBytes(cadena);
            byte[] result;

            using (SHA1CryptoServiceProvider sha = new SHA1CryptoServiceProvider())
            {
                result = sha.ComputeHash(data);
            }

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < result.Length; i++)
            {
                sb.Append(result[i].ToString("x2"));
            }

            return sb.ToString();
        }

    }
}
