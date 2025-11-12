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
    public class ModeloCuentaCorriente
    {
        private Conexion miConexion;
        private MySqlConnection conectar;
       
        public bool RegistrarCuentaCorriente(CuentaCorriente c)
        {
            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();





                string sqlVerificar = "SELECT COUNT(*) FROM cuentacorriente WHERE DniCliente = @DniCliente";
                MySqlCommand cmdVerificar = new MySqlCommand(sqlVerificar, conectar);
                cmdVerificar.Parameters.AddWithValue("@DniCliente", c.DniCliente);


                int cantidad = Convert.ToInt32(cmdVerificar.ExecuteScalar());




                if (cantidad > 0)
                {
                    MessageBox.Show("Este cliente ya tiene una cuenta corriente registrada.",
                                    "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    conectar.Close();
                    return false;
                }

                // Si no existe, registrar la cuenta corriente

                string sql = "INSERT INTO cuentacorriente (fecha_creacion,DniCliente,saldo,saldo_maximo,id_usuario )" +
                    "VALUES (@fecha_creacion,@DniCliente,@saldo,@saldo_maximo,@id_usuario)";
                MySqlCommand cmd = new MySqlCommand(sql, conectar);
                cmd.Parameters.AddWithValue("@fecha_creacion", c.FechaCreacion);
                cmd.Parameters.AddWithValue("@DniCliente", c.DniCliente);
                cmd.Parameters.AddWithValue("@saldo", c.Saldo);
                cmd.Parameters.AddWithValue("@saldo_maximo", c.Saldo_Maximo);
                cmd.Parameters.AddWithValue("@id_usuario", c.IdUsuario);
              
                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar cuenta corriente:" + ex.Message);
                return false;
            }
            finally
            {
                if (conectar != null && conectar.State == ConnectionState.Open)
                    conectar.Close();
                
             }

        }
        public DataTable ObtenerCuentaCorriente()
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();

            string sql = "SELECT * FROM cuentacorriente";
            MySqlCommand comando = new MySqlCommand(sql, conectar);
            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);
            conectar.Close();
            return tabla;
            
         }

        public DataTable ObtenerClientes()
        {
            miConexion = new Conexion();
            conectar = miConexion.getConexion();
            conectar.Open();
            string sql = "SELECT * FROM cliente";
            MySqlCommand comando = new MySqlCommand(sql, conectar);
            MySqlDataAdapter adapter = new MySqlDataAdapter(comando);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);
            conectar.Close();
            return tabla;
        }


        public bool EliminarCT(int nroC)
        {
            try
            {
                miConexion = new Conexion();
                conectar = miConexion.getConexion();
                conectar.Open();

                string sql = "DELETE FROM cuentacorriente WHERE nro_cuenta = @nro_cuenta";
                MySqlCommand cmd = new MySqlCommand(sql, conectar);
                cmd.Parameters.AddWithValue("@nro_cuenta", nroC);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar cuenta corriente: " + ex.Message);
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

