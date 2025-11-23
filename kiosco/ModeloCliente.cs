using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;
using System.Windows.Forms;

namespace kiosco
{
    public class ModeloCliente
    {
        private Conexion miConexion;
        private MySqlConnection conectar;

        public DataTable obtenerClientesParaCombo()
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT dni, nombre FROM cliente";
            MySqlCommand comando = new MySqlCommand(sql, conectar);
            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);

            conectar.Close();
            return tabla;
        }
        public bool registrarCliente(Cliente c)
        {
            miConexion = new Conexion();
            conectar =miConexion.getConexion();
            conectar.Open();
            string sql = "INSERT INTO cliente (nombre,apellido,dni,telefono) VALUES (@Nombre, @Apellido,@Dni,@Telefono)";
            MySqlCommand cmd = new MySqlCommand(sql, conectar);
            cmd.Parameters.AddWithValue("@nombre", c.Nombre);
            cmd.Parameters.AddWithValue("@apellido", c.Apellido);
            cmd.Parameters.AddWithValue("@dni", c.Dni);
            cmd.Parameters.AddWithValue("@telefono", c.Telefono);
            int filas = cmd.ExecuteNonQuery();
            conectar.Close();
            return filas > 0;
        }






        public bool existeDni(int dni)
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT COUNT(*) FROM cliente WHERE dni = @dni";
            MySqlCommand cmd = new MySqlCommand(sql, conectar);
            cmd.Parameters.AddWithValue("@dni", dni);

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            conectar.Close();

            return count > 0;
        }




        public DataTable ObtenerCuentaCorrientePorDni(int dni)
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT * FROM cuentacorriente WHERE DniCliente = @dni";
            MySqlCommand cmd = new MySqlCommand(sql, conectar);
            cmd.Parameters.AddWithValue("@dni", dni);

            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);

            conectar.Close();
            return tabla;
        }

        public bool EliminarCliente(int dni)
        {
            bool resultado = false;
            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();

                string sql = "DELETE FROM cliente WHERE dni = @dni";
                MySqlCommand cmd = new MySqlCommand(sql, conectar);
                cmd.Parameters.AddWithValue("@dni", dni);

                int filas = cmd.ExecuteNonQuery();
                resultado = filas > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar cliente: " + ex.Message);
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
