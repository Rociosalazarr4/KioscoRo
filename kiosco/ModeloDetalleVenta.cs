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
    internal class ModeloDetalleVenta
    {
        //ATRIBUTOS DE INSTANCIA
        private Conexion miConexion;
        private MySqlConnection conectar;
        private String sql = "";
        private MySqlCommand comando;
        private MySqlDataReader reader;




        public bool RegistrarDetalleVenta(DetalleVenta v)
        {
            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();

                string sql = "INSERT INTO detalle_venta (cantidad,precio_venta,codigo_producto,nro_factura) " +
                             "VALUES (@cantidad,@precio_venta,@codigo_producto,@nro_factura)";

                MySqlCommand cmd = new MySqlCommand(sql, conectar);
                cmd.Parameters.AddWithValue("@cantidad", v.Cantidad);
                cmd.Parameters.AddWithValue("@precio_venta", v.PrecioVenta);
                cmd.Parameters.AddWithValue("@codigo_producto", v.CodigoProducto);
                cmd.Parameters.AddWithValue("@nro_factura", v.NroFactura);


                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar detalle de venta: " + ex.Message);
                return false;
            }
            finally
            {
                if (conectar != null && conectar.State == ConnectionState.Open)
                    conectar.Close();
            }
        }


        public DataTable ObtenerNroFacturas()
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT nro_factura FROM venta";
            MySqlCommand cmd = new MySqlCommand(sql, conectar);

            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable tabla = new DataTable();
            da.Fill(tabla);

            conectar.Close();
            return tabla;
        }




        public DataTable ObtenerCodigos()
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT codigo FROM producto";
            MySqlCommand cmd = new MySqlCommand(sql, conectar);

            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable tabla = new DataTable();
            da.Fill(tabla);

            conectar.Close();
            return tabla;
        }

        public DataTable ObtenerDetalleVenta()
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT * FROM detalle_venta";
            MySqlCommand comando = new MySqlCommand(sql, conectar);
            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);

            conectar.Close();
            return tabla;
        }


    }
}
