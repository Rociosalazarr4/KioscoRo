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
    public class ModeloMovimiento
    {
        private Conexion miConexion;
        private MySqlConnection conectar;
        private String sql = "";
        private MySqlCommand comando;
        private MySqlDataReader reader;


        //mostrar
        

        public DataTable MostrarDataGrid(int nroCuenta)
        {
            DataTable tabla = new DataTable();

            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();
                 string sql = "SELECT nro_cuenta, fecha, descripcion, debe, haber FROM movimiento WHERE nro_cuenta = @nroCuenta ORDER BY fecha DESC";


                MySqlCommand comando = new MySqlCommand(sql, conectar);
                comando.Parameters.AddWithValue("@nroCuenta", nroCuenta);

                MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
                adapter.Fill(tabla);
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar movimientos: " + ex.Message);
            }
            finally
            {
                if (conectar != null && conectar.State == ConnectionState.Open)
                    conectar.Close();
            }

            return tabla;
        

    


        }
        // Registrar movimiento
        public bool RegistrarMovimiento(Movimiento m)
        {

            try
            {


                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();
                string sql = "INSERT INTO movimiento ( fecha, descripcion, debe, haber,nro_cuenta) " +
                             "VALUES (@fecha, @descripcion, @debe, @haber, @nro_cuenta)";

              
                MySqlCommand cmd = new MySqlCommand(sql, conectar);

                cmd.Parameters.AddWithValue("@fecha", m.Fecha);
                cmd.Parameters.AddWithValue("@descripcion", m.Descripcion);
                cmd.Parameters.AddWithValue("@debe", m.Debe);
                cmd.Parameters.AddWithValue("@haber", m.Haber);
                cmd.Parameters.AddWithValue("@nro_cuenta", m.NroCuenta);
                
                int filas = cmd.ExecuteNonQuery();
                conectar.Close();



                // 2️⃣ Actualizar saldo de la cuenta corriente
             /*   string sqlUpdate = "UPDATE cuentacorriente " +
                                   "SET saldo = saldo + @haber - @debe " +
                                   "WHERE nro_cuenta = @nro_cuenta";
                MySqlCommand cmdUpdate = new MySqlCommand(sqlUpdate, conectar);
                cmdUpdate.Parameters.AddWithValue("@haber", m.Haber);
                cmdUpdate.Parameters.AddWithValue("@debe", m.Debe);
                cmdUpdate.Parameters.AddWithValue("@nro_cuenta", m.NroCuenta);
                cmdUpdate.ExecuteNonQuery();*/



                return filas > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar movimiento: " + ex.Message);
                return false;
            }
        }
        public DataTable ObtenerNroTransaccion()
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT * FROM movimiento";
            MySqlCommand comando = new MySqlCommand(sql, conectar);
            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);
            conectar.Close();
            return tabla;

        }
        public DataTable ObtenerMovimientosPorCuenta(int nroCuenta)
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT * FROM movimiento  WHERE  nro_cuenta =@nroCuenta";
            MySqlCommand cmd = new MySqlCommand(sql, conectar);
            cmd.Parameters.AddWithValue("@nroCuenta", nroCuenta);

            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);
            conectar.Close();
            return tabla;
        }

        //Si después de registrar un movimiento querés mostrar el saldo actualizado, podés agregar un método rápido:

        public decimal ObtenerSaldoCuenta(int nroCuenta)
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();
                                                                 //comoenlab.d //comosellamaaca
            string sql = "SELECT saldo FROM cuentacorriente WHERE nro_cuenta = @nroCuenta";
            MySqlCommand cmd = new MySqlCommand(sql, conectar);
            cmd.Parameters.AddWithValue("@nroCuenta", nroCuenta);

            object result = cmd.ExecuteScalar();
            conectar.Close();

            return result != null ? Convert.ToDecimal(result) : 0;
        }

       
        public DataTable ObtenerNrocuentact()
        {
          
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();
            string consulta = "SELECT nro_cuenta  FROM cuentacorriente ";
            comando = new MySqlCommand(consulta, conectar);

            MySqlDataAdapter mysldt = new MySqlDataAdapter(comando);
            DataTable dt = new DataTable();
            mysldt.Fill(dt);
            conectar.Close();
            return dt;
        }

        public DataTable BuscarMovimientos(int nroCuenta)
        {
            Conexion miConexion = new Conexion();
            MySqlConnection conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT nro_transaccion, fecha, nro_cuenta, descripcion, debe, haber " +
                         "FROM movimiento WHERE nro_cuenta = @nroCuenta ORDER BY fecha DESC";

            MySqlCommand cmd = new MySqlCommand(sql, conectar);
            cmd.Parameters.AddWithValue("@nroCuenta", nroCuenta);

            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            conectar.Close();
            return dt;
        }





      








        public bool EliminarMV(int nrot)
        {
            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();

                string sql = "DELETE FROM movimiento WHERE nro_transaccion= @nro_transaccion";
                MySqlCommand cmd = new MySqlCommand(sql, conectar);
                cmd.Parameters.AddWithValue("@nro_transaccion", nrot);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar  nro de transaccion: " + ex.Message);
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
   