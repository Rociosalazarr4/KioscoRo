using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using Mysqlx.Cursor;
using Org.BouncyCastle.Asn1.Cms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kiosco
{
    internal class ModeloVenta
    {
        //ATRIBUTOS DE INSTANCIA
        private Conexion miConexion;
        private MySqlConnection conectar;
        private String sql = "";
        private MySqlCommand comando;
        private MySqlDataReader reader;

        public bool registrarVenta(Venta v)
        {
            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();
                string sql = "INSERT INTO venta (forma_pago,fecha,iva,precio_cobrado,precio_neto,dniCliente,idUsuario)" +
                    " VALUES (@forma_pago,@fecha,@iva,@precio_cobrado,@precio_neto,@dniCliente,@idUsuario)";
                MySqlCommand cmd = new MySqlCommand(sql, conectar);
               
                cmd.Parameters.AddWithValue("@forma_pago", v.FormaPago);
                cmd.Parameters.AddWithValue("@fecha", v.Fecha);
                cmd.Parameters.AddWithValue("@iva", v.Iva);
                cmd.Parameters.AddWithValue("@precio_cobrado", v.PrecioCobro);
                cmd.Parameters.AddWithValue("@precio_neto", v.PrecioNeto);
                cmd.Parameters.AddWithValue("dniCliente", v.DniCliente); //1paso
                cmd.Parameters.AddWithValue("idUsuario", v.IdUsuario); //1paso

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

        //mostrar
        public DataTable MostrarDataGrid(int nroVenta)
        {
            DataTable tabla = new DataTable();

            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();
                string sql = "SELECT nro_factura,forma_pago,fecha,iva,precio_cobrado,precio_neto FROM movimiento WHERE nro_factura = @NroFactura ORDER BY fecha DESC";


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





        public DataTable ObtenerVenta()
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT * FROM venta";
            MySqlCommand comando = new MySqlCommand(sql, conectar);
            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);
            conectar.Close();
            return tabla;

        }



        public DataTable ObtenerDni()
        {

            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();
            string consulta = "SELECT dni  FROM cliente ";
            comando = new MySqlCommand(consulta, conectar);

            MySqlDataAdapter mysldt = new MySqlDataAdapter(comando);
            DataTable dt = new DataTable();
            mysldt.Fill(dt);
            conectar.Close();
            return dt;
        }
        public DataTable ObtenerDniCliente(int dni)//igual
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();
            string sql = "SELECT nro_factura,forma_pago,fecha,iva,precio_cobrado,precio_neto " +
                "FROM venta WHERE dniCliente= @dniCliente ORDER BY fecha DESC";

              
            MySqlCommand cmd = new MySqlCommand(sql, conectar);
            //aca
            cmd.Parameters.AddWithValue("@dniCliente", dni);

            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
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

            string sql = "SELECT nro_factura FROM venta";

            MySqlCommand cmd = new MySqlCommand(sql, conectar);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);

            DataTable tabla = new DataTable();
            da.Fill(tabla);

            conectar.Close();
            return tabla;
        }





        public bool EliminarVenta(int nrofacturaa)
          {
            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();

                string sql = "DELETE FROM venta WHERE nro_factura = @nro_factura";
                MySqlCommand cmd = new MySqlCommand(sql, conectar);
                cmd.Parameters.AddWithValue("@nro_factura", nrofacturaa);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar venta: " + ex.Message);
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
