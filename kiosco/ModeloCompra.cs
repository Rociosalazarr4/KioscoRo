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
    internal class ModeloCompra
    {

        private Conexion miConexion;
        private MySqlConnection conectar;
        private String sql = "";
        private MySqlCommand comando;
        private MySqlDataReader reader;

        public DataTable ObtenerCompra()//establecemos la conexion xon la base de dtaos y despues e cierra y así devolverlo en el dtagrid
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT * FROM compra";
            MySqlCommand comando = new MySqlCommand(sql, conectar);
            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);
            conectar.Close();
            return tabla;
        }
        public bool RegistrarCompra(Compra c)
        {
            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();

                string sql = "INSERT INTO compra (cuit_proveedor, fecha, id_usuario, iva, precio_cobrado, precio_neto, total)" +
                            "VALUES(@cuit_proveedor, @fecha, @id_usuario, @iva, @precio_cobrado, @precio_neto, @total)";
                MySqlCommand cmd = new MySqlCommand(sql, conectar);
                
                cmd.Parameters.AddWithValue("@cuit_proveedor", c.CuitProveedor);
                cmd.Parameters.AddWithValue("@fecha", c.Fecha);
                cmd.Parameters.AddWithValue("@id_usuario", c.IdUsuario);
                cmd.Parameters.AddWithValue("@iva", c.Iva);
                cmd.Parameters.AddWithValue("@precio_cobrado", c.PrecioCobro);
                cmd.Parameters.AddWithValue("@precio_neto", c.PrecioNeto);
                cmd.Parameters.AddWithValue("@total", c.Total);

                int filas = cmd.ExecuteNonQuery();
                conectar.Close();
                return filas > 0; // devuelve true si insertó algo
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar compra: " + ex.Message);
                return false;
            }
        }
        public DataTable ObtenerCuit(string cuit)//igual
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();
            string sql = "SELECT nro_factura , fecha, iva, precio_cobrado , precio_neto, total " +
                "FROM compra WHERE cuit_proveedor = @cuit_proveedor ORDER BY fecha DESC";


            MySqlCommand cmd = new MySqlCommand(sql, conectar);
            //aca
            cmd.Parameters.AddWithValue("@cuit_proveedor", cuit);

            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);
            conectar.Close();
            return tabla;
        }
        public DataTable ObtenerProveedores()
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();
            string sql = "SELECT cuit FROM proveedor ORDER BY cuit";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conectar);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            conectar.Close();
            return dt;
        }

       
        public DataTable MostrarDataGrid(int nroVenta)
        {
            DataTable tabla = new DataTable();

            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();
                string sql = "SELECT  nro_factura, fecha, iva, precio_cobrado, precio_neto , total FROM proveedor WHERE cuit = @CuitProveedor ORDER BY fecha DESC";


                MySqlCommand comando = new MySqlCommand(sql, conectar);
                comando.Parameters.AddWithValue("@NroFactura", nroVenta);

                MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
                adapter.Fill(tabla);
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar ventas: " + ex.Message);
            }
            finally
            {
                if (conectar != null && conectar.State == ConnectionState.Open)
                    conectar.Close();
            }

            return tabla;




        }
        public DataTable ObtenerCompraPorNroFactura(int nroFactura)
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT * FROM compra WHERE nro_factura = @nroFactura";
            MySqlCommand comando = new MySqlCommand(sql, conectar);
            comando.Parameters.AddWithValue("@nroFactura", nroFactura);

            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);

            conectar.Close();
            return tabla;
        }
        public DataTable ObtenerNroFacturas()
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT nro_factura FROM compra";
            MySqlCommand comando = new MySqlCommand(sql, conectar);
            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);

            DataTable tabla = new DataTable();
            adapter.Fill(tabla);

            conectar.Close();
            return tabla;

        }
        public DataTable ObtenerCodigos()
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT codigo FROM producto";
            MySqlCommand comando = new MySqlCommand(sql, conectar);
            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);

            DataTable tabla = new DataTable();
            adapter.Fill(tabla);

            conectar.Close();
            return tabla;
        }
        public bool EliminarCompra(int nroFactura)
        {
            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();

                string sql = "DELETE FROM compra WHERE nro_factura = @nroFactura";
                MySqlCommand cmd = new MySqlCommand(sql, conectar);
                cmd.Parameters.AddWithValue("@nroFactura", nroFactura);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar la compra: " + ex.Message);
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

