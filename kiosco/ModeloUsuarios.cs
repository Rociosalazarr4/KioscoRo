using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace kiosco
{
    public class ModeloUsuarios
    {

        //ATRIBUTOS DE INSTANCIA
        private Conexion miConexion;
        private MySqlConnection conectar;
        private String sql = "";
        private MySqlCommand comando;
        private MySqlDataReader reader;
        public bool ExisteUsuario(Usuario user)
        {
            bool rta = false;
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();
            sql = "Select * from usuario where Nombre Like @Nombre";
            comando = new MySqlCommand(sql, conectar);
            comando.Parameters.AddWithValue("@Nombre", user.UsuarioNombre);
            reader = comando.ExecuteReader();
            if (reader.HasRows)
                rta = true;
            conectar.Close();
            return rta;
        }



        public bool RegistrarUsuario(Usuario user)
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();
            sql = "INSERT INTO usuario (Nombre, idTipoUser, Contraseña,dni) " +
           "VALUES (@Nombre, @idTipoUser, @Contraseña,@dni)";
             MySqlCommand comando = new MySqlCommand(sql, conectar);
             comando.Parameters.AddWithValue("@ID", null);
             comando.Parameters.AddWithValue("@Nombre", user.Nombre);
             comando.Parameters.AddWithValue("@idTipoUser", user.IdTipo);     
             comando.Parameters.AddWithValue("@Contraseña", user.Password);
            comando.Parameters.AddWithValue("@dni", user.Dni);

            int tuplas = comando.ExecuteNonQuery();
            conectar.Close();
            if (tuplas > 0)
                return true;
            else
                return false;
        }

         public DataTable ObtenerUsuarios()
         {
             Conexion miConexion = new Conexion();
             MySqlConnection conectar = miConexion.getConexion();
             conectar.Open();
            //lo que se ve en el ddatagrid
             string sql = "SELECT u.ID, concat(u.Nombre,'--', u.dni) as Socio, tp.Rol as 'Tipo usuario' " +
                          "FROM usuario u INNER JOIN tipousuario tp ON u.idTipoUser = tp.ID";

             MySqlCommand comando = new MySqlCommand(sql, conectar);
             MySqlDataAdapter adapter = new MySqlDataAdapter(comando);

             DataTable tabla = new DataTable();
             adapter.Fill(tabla);
             conectar.Close();

             return tabla;
         }
       
        public DataTable ObtenerTipos()
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();
            string consulta = "Select * from tipousuario";
            comando = new MySqlCommand(consulta, conectar);
            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
        public bool EliminarUsuario(int id)
        {
            bool resultado = false;
            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();

                string query = "DELETE FROM usuario WHERE ID = @id";
                MySqlCommand cmd = new MySqlCommand(query, conectar);
                cmd.Parameters.AddWithValue("@id", id);

                int filas = cmd.ExecuteNonQuery();
                resultado = filas > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar usuario: " + ex.Message);
            }
            finally
            {
                if (conectar != null && conectar.State == ConnectionState.Open)
                    conectar.Close();
            }

            return resultado;
        }
    }
}
