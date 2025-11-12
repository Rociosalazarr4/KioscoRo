using System;
using MySql.Data.MySqlClient;
using System.Text;

namespace kiosco
{
    public class ModeloLogin
    {
         private MySqlConnection miConexion;
            private string sql = "";
            private MySqlCommand comando;
            private MySqlDataReader reader;

            public Usuario buscarUsuario(Usuario u)
            {
                Usuario usuarioResultante = null;
                Conexion c = new Conexion();
                miConexion = c.getConexion();
                miConexion.Open();

                sql = "SELECT * FROM Usuario WHERE Nombre LIKE @Nombre";
                comando = new MySqlCommand(sql, miConexion);
                comando.Parameters.AddWithValue("@Nombre", u.Nombre);

                reader = comando.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        usuarioResultante = new Usuario();
                        usuarioResultante.Id = int.Parse(reader["ID"].ToString());
                        usuarioResultante.Nombre = reader["Nombre"].ToString();
                        usuarioResultante.Password = reader["Contraseña"].ToString();
                        usuarioResultante.Dni = int.Parse(reader["dni"].ToString());
                       
                        usuarioResultante.IdTipo = int.Parse(reader["idTipoUser"].ToString());
                    }
                }

                miConexion.Close();
                return usuarioResultante;
            }
    }
}
