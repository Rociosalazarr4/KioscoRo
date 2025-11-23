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
    public class ModeloProducto
    {
        private Conexion miConexion;
        private MySqlConnection conectar;
        private String sql = "";
        private MySqlCommand comando;
        private MySqlDataReader reader;

        public DataTable ObtenerProducto()//establecemos la conexion xon la base de dtaos y despues e cierra y así devolverlo en el dtagrid
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT * FROM producto";
            MySqlCommand comando = new MySqlCommand(sql, conectar);
            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);
            conectar.Close();
            return tabla;
        }
        public bool RegistrarProducto(Producto p)//contiene p todos los datos de producto
        {
            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();
                //insert into cada dato que esta es para guardar, que campos se van a llamar
                string sql = "INSERT INTO producto (codigo,nombre,precio_costo,precio_compra_actual,stock_maximo,precio_venta,stock_actual,stock_minimo) " +
              "VALUES (@codigo,@nombre,@precio_costo,@precio_compra_actual,@stock_maximo,@precio_venta,@stock_actual,@stock_minimo)";//se le asigana valor
                MySqlCommand cmd = new MySqlCommand(sql, conectar);

                cmd.Parameters.AddWithValue("@codigo", p.Codigo);//vinculamos
                cmd.Parameters.AddWithValue("@nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@precio_costo", p.PrecioCosto);
                cmd.Parameters.AddWithValue("@precio_compra_actual", p.PrecioCompra_Actual);
                cmd.Parameters.AddWithValue("@stock_maximo", p.StockMaximo);
                cmd.Parameters.AddWithValue("precio_venta", p.PrecioVenta); //1paso
                cmd.Parameters.AddWithValue("stock_actual", p.StockActual); //1paso
                cmd.Parameters.AddWithValue("stock_minimo", p.StockMinimo); //1paso


                int filas = cmd.ExecuteNonQuery();
                conectar.Close();
                return filas > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar venta: " + ex.Message);
                return false;
            }
        }
        public DataTable MostrarDataGrid(int nroVenta)
        {
            DataTable tabla = new DataTable();

            try
            {
                miConexion = new Conexion();
                string sql = "SELECT * FROM movimiento";

                conectar.Open();



                MySqlCommand comando = new MySqlCommand(sql, conectar);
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
        public bool EliminarProducto(int producto)
        {
            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();

                string sql = "DELETE FROM producto WHERE codigo = @codigo";
                MySqlCommand cmd = new MySqlCommand(sql, conectar);
                cmd.Parameters.AddWithValue("@codigo", producto);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar producto: " + ex.Message);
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


        public Producto ObtenerProductoPorCodigo(int codigo)
        {
            Producto p = null;

            Conexion miConexion = new Conexion();
            MySqlConnection con = miConexion.getConexion();
            con.Open();

            string sql = "SELECT codigo, nombre, stock_actual, stock_minimo FROM producto WHERE codigo = @codigo";
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@codigo", codigo);

            MySqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                p = new Producto();
                p.Codigo = dr.GetInt32("codigo");
                p.Nombre = dr.GetString("nombre");
                p.StockActual = dr.GetInt32("stock_actual");
                p.StockMinimo = dr.GetInt32("stock_minimo");
            }

            con.Close();
            return p;
        }
        public bool ActualizarStock(int codigo, int nuevoStock)
        {
            Conexion miConexion = new Conexion();
            MySqlConnection con = miConexion.getConexion();
            con.Open();

            string sql = "UPDATE producto SET stock_actual = @stock WHERE codigo = @codigo";
            MySqlCommand cmd = new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@stock", nuevoStock);
            cmd.Parameters.AddWithValue("@codigo", codigo);

            int filas = cmd.ExecuteNonQuery();
            con.Close();

            return filas > 0;
        }
        public DataTable FiltrarProductos(string texto)
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT * FROM producto WHERE nombre LIKE @txt OR codigo LIKE @txt";

            MySqlCommand comando = new MySqlCommand(sql, conectar);
            comando.Parameters.AddWithValue("@txt", "%" + texto + "%");

            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);

            conectar.Close();
            return tabla;
        }

    }
}
