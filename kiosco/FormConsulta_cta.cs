using System;
using System.Data;
using System.Windows.Forms;

namespace kiosco
{
    public partial class FormConsulta_cta : Form
    {
        public FormConsulta_cta()
        {
            this.ControlBox = false;
            InitializeComponent();
            CargarUsuariosEnComboBox();
            Mostrar();
        }



        private void Btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Btn_registrar_Click(object sender, EventArgs e)
        {
            try {

                Movimiento m = new Movimiento();
                m.Fecha = dateTimePicker1.Value;
                m.Descripcion = txt_descripcion.Text;
                m.Debe = decimal.Parse(txt_debe.Text);
                m.Haber = decimal.Parse(txt_haber.Text);
                m.NroCuenta = Convert.ToInt32(cmbnotransa.SelectedValue);

                ControlMovimiento control = new ControlMovimiento();
                string mensaje = control.ctrlRegistrarMovimiento(m);
                MessageBox.Show(mensaje, "Registro de movimiento", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Recargar grilla
                ModeloMovimiento modelo = new ModeloMovimiento();
             DataGridMovimientos.DataSource = modelo.MostrarDataGrid(m.NroCuenta);
            }

           catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void Btn_cancelar_Click(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Now;
            
            cmbnotransa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbnotransa.SelectedIndex = -1;
            txt_descripcion.Text = "";
            txt_debe.Text = "";
            txt_haber.Text = "";

        }
        
        private void FormConsulta_cta_Load(object sender, EventArgs e)
        {
            CargarUsuariosEnComboBox();
            ModeloCuentaCorriente modelo = new ModeloCuentaCorriente();
            DataTable cuentas = modelo.ObtenerCuentaCorriente(); // método que trae nro_cuenta y nombre cliente

                

        }



        public void Mostrar()
        {
            if (cmbnotransa.SelectedValue != null)
    {
                int nroCuenta = Convert.ToInt32(cmbnotransa.SelectedValue);
                ModeloMovimiento m = new ModeloMovimiento();
                DataTable dt = m.MostrarDataGrid(nroCuenta);

                DataGridMovimientos.DataSource = null;
                DataGridMovimientos.DataSource = dt;
            }
        }

        private void CargarUsuariosEnComboBox()
        {
            try
            {

                ModeloMovimiento m = new ModeloMovimiento();
                cmbnotransa.DataSource = m.ObtenerNrocuentact();

                cmbnotransa.ValueMember = "nro_cuenta";
                cmbnotransa.DisplayMember = "nro_cuenta";
               
            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DataGridMovimientos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        
        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }




        private void CargarNroTransaccion()
        {
            ModeloMovimiento modelo = new ModeloMovimiento();
            //el metodo te lleva a modelocuentacorriente
            DataTable tabla = modelo.ObtenerNroTransaccion();

            if (tabla != null && tabla.Rows.Count > 0)
            {
                DataGridMovimientos.DataSource = tabla;
            }
            else
            {
                DataGridMovimientos.DataSource = null;
                MessageBox.Show("No hay movimientos registrados.");
            }
        }





        private void btn_borrar_movimiento_Click(object sender, EventArgs e)
        {
            if (DataGridMovimientos.CurrentRow != null)
            {
                int nrots = Convert.ToInt32(DataGridMovimientos.CurrentRow.Cells["nro_transaccion"].Value);
                ModeloMovimiento m = new ModeloMovimiento();

                if (m.EliminarMV(nrots))
                {
                    MessageBox.Show("Cuenta eliminada correctamente");
                    CargarNroTransaccion();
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

        private void cmbnotransa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbnotransa.SelectedItem != null)
            {
                DataRowView fila = (DataRowView)cmbnotransa.SelectedItem;
                int nroCuenta = Convert.ToInt32(fila["nro_cuenta"]);

                ModeloMovimiento modelo = new ModeloMovimiento();
                DataTable movimientos = modelo.ObtenerMovimientosPorCuenta(nroCuenta);
                DataGridMovimientos.DataSource = movimientos;
            }
        }


        /* private void cargarDataGrid()
         {
             // Crear el modelo
             ModeloMovimiento modelo = new ModeloMovimiento();

             // Tomar el número de cuenta del ComboBox o TextBox
             int nroCuenta = Convert.ToInt32(cmbCuenta.SelectedValue);

             // Cargar los datos filtrados
             dataGridView1.DataSource = modelo.MostrarDataGrid(nroCuenta);
             dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
         }*/



    }
}


