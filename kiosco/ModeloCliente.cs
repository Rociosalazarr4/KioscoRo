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













        public bool eliminarCliente(int Dni)
        {
            bool resultado = false;
            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();

                string sql = "DELETE FROM cliente WHERE Dni = @dni";
                MySqlCommand cmd = new MySqlCommand(@sql, conectar);
                cmd.Parameters.AddWithValue("@dni", Dni);

                int filas = cmd.ExecuteNonQuery();
                resultado = filas > 0;
                conectar.Close();
                return resultado;
                
            }
            catch(Exception ex) 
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
