using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace kiosco
{
    public partial class FormVenta : Form
    {
        public FormVenta()
        {

            this.ControlBox = false;
            InitializeComponent();
            CargarClientesEnComboBox();
        }

        private void FormVenta_Load(object sender, EventArgs e)
        {
            //se carga eel datagrid con las ventas
            CargarVentas();
        }
        private void CargarVentas()
        {
            ModeloVenta m = new ModeloVenta();
            dataGridView1.DataSource = m.ObtenerVenta();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

        private void Btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lbl_precio_neto_Click(object sender, EventArgs e)
        {

        }

        private void Btn_registrar_Click(object sender, EventArgs e)
        {

            try
            {
                Venta vta = new Venta();
                vta.FormaPago = cmb_forma_pago.Text;
                vta.Fecha = DateTime.Now;
                vta.Iva = decimal.Parse(txt_iva.Text);
                vta.PrecioCobro = decimal.Parse(txt_precio_cobro.Text);
                vta.PrecioNeto = decimal.Parse(lbl_precio_neto.Text);

                vta.IdUsuario = Usuario.IdActual;


                //  Capturar el cliente seleccionado

                vta.DniCliente = Convert.ToInt32(CBox_dni_cliente.SelectedValue);



                //tiene su control
                ControlVenta control = new ControlVenta();
                string mensaje = control.ctrlRegistrarVenta(vta);
                MessageBox.Show(mensaje, "Registro de ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //  Actualizar el DataGrid
                CargarVentas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);
            }
        }


        private void CargarClientesEnComboBox()
        {
            try
            {

                ModeloVenta v = new ModeloVenta();
                CBox_dni_cliente.DataSource = v.ObtenerDni();

                CBox_dni_cliente.ValueMember = "dni";
                CBox_dni_cliente.DisplayMember = "dni";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CBox_dni_cliente_SelectedIndexChanged(object sender, EventArgs e)
        {


            if (CBox_dni_cliente.SelectedItem != null)
            {
                DataRowView fila = (DataRowView)CBox_dni_cliente.SelectedItem;
                int dni = Convert.ToInt32(fila["dni"]);

                ModeloVenta modeloventa = new ModeloVenta();
                DataTable ventas = modeloventa.ObtenerDniCliente(dni);
                dataGridView1.DataSource = ventas;
            }




        }

        private void txt_iva_TextChanged(object sender, EventArgs e)
        {
            CalcularPrecioNeto();
        }

        private void txt_precio_cobro_TextChanged(object sender, EventArgs e)
        {
            CalcularPrecioNeto();
        }


        private void CalcularPrecioNeto()
        {
            if (decimal.TryParse(txt_precio_cobro.Text, out decimal precioCobrado) &&
                decimal.TryParse(txt_iva.Text, out decimal iva))
            {
                decimal precioNeto = precioCobrado / (1 + (iva / 100));
                lbl_precio_neto.Text = precioNeto.ToString("0.00");
            }
            else
            {
                lbl_precio_neto.Text = "0.00"; // si no hay datos válidos
            }
        }

        private void btn_borrar_cliente_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int nrofac = Convert.ToInt32(dataGridView1.CurrentRow.Cells["nro_factura"].Value);
                ModeloVenta m = new ModeloVenta();

                if (m.EliminarVenta(nrofac))
                {
                    MessageBox.Show("Cuenta eliminada correctamente");
                    CargarVentas();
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

        private void Btn_cancelar_Click(object sender, EventArgs e)
        {
            txt_iva.Text = "";
            txt_precio_cobro.Text = "";
            // Configuramos los ComboBox para que no se pueda escribir
            cmb_forma_pago.DropDownStyle = ComboBoxStyle.DropDownList;
            CBox_dni_cliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_forma_pago.SelectedIndex = -1;
            CBox_dni_cliente.SelectedIndex = -1;
        }

        private void cmb_forma_pago_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_detalle_venta_Click(object sender, EventArgs e)
        {
            FormDetalleVenta dtaventa = new FormDetalleVenta();
            dtaventa.Show();


        }
    }

}