using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kiosco
{
    public partial class FormRegistroCT : Form
    {
        public FormRegistroCT()
        {
            InitializeComponent();
            this.ControlBox = false;
          
        }

       

        private void btn_registrar_Click(object sender, EventArgs e)
        {
            try
            {
                CuentaCorriente cta = new CuentaCorriente();
                cta.FechaCreacion = DateTime.Now;
                cta.DniCliente = int.Parse(txt_dni_cliente.Text);
                cta.Saldo = decimal.Parse(txt_saldo.Text);
                cta.SaldoMaximo = decimal.Parse(txt_saldo_maximo.Text);
                cta.IdUsuario = Usuario.IdActual;
                ControlCT control = new ControlCT();
                ModeloCuentaCorriente modelo = new ModeloCuentaCorriente();
                if (modelo.RegistrarCuentaCorriente(cta))
                {
                    MessageBox.Show("cuenta corriente registrada correctamente");
                    CargarCuentasCorrientes();
                }
                else
                {
                    MessageBox.Show("Error al registrar cuenta corriente.");
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:"+ ex.Message);
            }
        }

        private void CargarCuentasCorrientes()
        {
            ModeloCuentaCorriente modelo = new ModeloCuentaCorriente();
            //el metodo te lleva a modelocuentacorriente
            DataTable tabla = modelo.ObtenerCuentaCorriente();

            if (tabla != null && tabla.Rows.Count > 0)
            {
                dataGridView1.DataSource = tabla;
            }
            else
            {
                dataGridView1.DataSource = null;
                MessageBox.Show("No hay cuentas corrientes registradas.");
            }
        }



        private void FormRegistroCT_Load(object sender, EventArgs e)
        {
            CargarCuentasCorrientes();
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void btn_cancelar_Click(object sender, EventArgs e)
        {
            
            dateTime_fecha.Value = DateTime.Now;
            txt_dni_cliente.Text = "";
            txt_saldo.Text = "";
            txt_saldo_maximo.Text= "";

        }

        
       

    

     
        

        private void txt_nro_cuenta_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_borrar_ct_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int nrocta = Convert.ToInt32(dataGridView1.CurrentRow.Cells["nro_cuenta"].Value);
                ModeloCuentaCorriente m = new ModeloCuentaCorriente();

                if (m.EliminarCT(nrocta))
                {
                    MessageBox.Show("Cuenta eliminada correctamente");
                    CargarCuentasCorrientes();
                }
                else
                {
                    MessageBox.Show("Error al eliminar cliente");
                }
            }
            else
            {
                MessageBox.Show("selecciona un cliente para eliminar");
            }
        }
    }
    
}
