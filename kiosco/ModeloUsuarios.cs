using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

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
        public bool existeUsuario(Usuario user)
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



        public bool registrarUsuario(Usuario user)
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();
            sql = "INSERT INTO usuario (ID, Nombre, Correo, idTipoUser, Contraseña) " +
           "VALUES (@ID, @Nombre, @Correo, @idTipoUser, @Contraseña)";
             MySqlCommand comando = new MySqlCommand(sql, conectar);
             comando.Parameters.AddWithValue("@ID", null);
             comando.Parameters.AddWithValue("@Nombre", user.Nombre);
             comando.Parameters.AddWithValue("@Correo", user.Correo);
             comando.Parameters.AddWithValue("@idTipoUser", user.IdTipo);     
             comando.Parameters.AddWithValue("@Contraseña", user.Password);
           
            int tuplas = comando.ExecuteNonQuery();
            conectar.Close();
            if (tuplas > 0)
                return true;
            else
                return false;
        }

        public DataTable obtenerUsuarios()
        {
            Conexion miConexion = new Conexion();
            MySqlConnection conectar = miConexion.getConexion();
            conectar.Open();


            //rol de tipousuario
            string sql = "Select concat(u.Nombre,'-', u.Correo) as Socio, tp.Rol as 'Tipo usuario' " +
                         "from usuario u INNER JOIN tipousuario tp ON u.idTipoUser=tp.ID";

            MySqlCommand comando = new MySqlCommand(sql, conectar);
            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            adapter.SelectCommand = comando;

            DataTable tabla = new DataTable();
            tabla.Locale = System.Globalization.CultureInfo.InvariantCulture;
            //llenar la fila
            adapter.Fill(tabla);
            //cerrar la conexión
            conectar.Close();
            return tabla;
        }
        public DataTable obtenerTipos()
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
        public bool eliminarUsuario(int idUser)
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            sql = "DELETE FROM usuarios WHERE tipousuario = @idUser";
            MySqlCommand comando = new MySqlCommand(sql, conectar);
            comando.Parameters.AddWithValue("@idUser", idUser);

            int tuplas = comando.ExecuteNonQuery();
            conectar.Close();

            if (tuplas > 0)
                return true;   // se borró un registro
            else
                return false;  // no se borró nada
        }
    }
}
