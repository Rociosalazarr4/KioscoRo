using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kiosco
{
    public class ModeloProveedor
    {
        private Conexion miConexion;
        private MySqlConnection conectar;
        private String sql = "";
        private MySqlCommand comando;
        private MySqlDataReader reader;


        //mostrar
        public bool RegistrarProveedor(Proveedor p)
        {

            try
            {


                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();
                string sql = "INSERT INTO proveedor (nombre, cuit, telefono, domicilio) " +
                             "VALUES (@nombre, @cuit, @telefono, @domicilio)";


                MySqlCommand cmd = new MySqlCommand(sql, conectar);

                cmd.Parameters.AddWithValue("@nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@cuit", p.Cuit);
                cmd.Parameters.AddWithValue("@telefono",p.Telefono);
                cmd.Parameters.AddWithValue("@domicilio",p.Domicilio);
             
                int filas = cmd.ExecuteNonQuery();
                conectar.Close();


                return filas > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar movimiento: " + ex.Message);
                return false;
            }
        }
        public DataTable ObtenerProveedor()//establecemos la conexion xon la base de dtaos y despues e cierra y así devolverlo en el dtagrid
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT * FROM proveedor";
            MySqlCommand comando = new MySqlCommand(sql, conectar);
            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);
            conectar.Close();
            return tabla;
        }
        public bool EliminarProveedor(int prov)
        {
            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();

                string sql = "DELETE FROM proveedor WHERE cuit = @cuit";
                MySqlCommand cmd = new MySqlCommand(sql, conectar);
                cmd.Parameters.AddWithValue("@cuit", prov);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar proveedor: " + ex.Message);
                return false;
            }
            finally
            {
                if (conectar != null && conectar.State == ConnectionState.Open)
                    conectar.Close();
            }
        }

    }
}
