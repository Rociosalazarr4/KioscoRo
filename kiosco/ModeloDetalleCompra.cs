using Microsoft.Win32;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kiosco
{
    internal class ModeloDetalleCompra
    {
        //ATRIBUTOS DE INSTANCIA
        private Conexion miConexion;
        private MySqlConnection conectar;
        private String sql = "";
        private MySqlCommand comando;
        private MySqlDataReader reader;


        public bool RegistrarDetalleCompra(DetalleCompra c)
        {
            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();

                string sql = "INSERT INTO detalle_compra (cantidad,precio_compra_unitario,nro_factura,codigo_producto,sub_total,id_usuario) " +
             "VALUES (@cantidad,@precio_compra_unitario,@nro_factura,@codigo_producto,@sub_total,@id_usuario)";

                MySqlCommand cmd = new MySqlCommand(sql, conectar);
                cmd.Parameters.AddWithValue("@cantidad", c.Cantidad);
                cmd.Parameters.AddWithValue("@precio_compra_unitario", c.PrecioCompra);
                cmd.Parameters.AddWithValue("@nro_factura", c.NroFactura);
                cmd.Parameters.AddWithValue("@codigo_producto", c.CodigoProducto);
                cmd.Parameters.AddWithValue("@sub_total", c.Subtotal);
                cmd.Parameters.AddWithValue("@id_usuario", c.IdUsuario);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar detalle de compra: " + ex.Message);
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

            string sql = "SELECT nro_factura FROM compra";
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


        public DataTable ObtenerDetalleCompra()
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT * FROM detalle_compra";
            MySqlCommand comando = new MySqlCommand(sql, conectar);
            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);

            conectar.Close();
            return tabla;
        }





        public bool EliminarDetalle(int nroCompra)
        {
            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();

                string sql = "DELETE FROM detalle_compra WHERE nro_compra = @nro_compra";

                MySqlCommand cmd = new MySqlCommand(sql, conectar);
                cmd.Parameters.AddWithValue("@nro_compra", nroCompra);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar detalle: " + ex.Message);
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
