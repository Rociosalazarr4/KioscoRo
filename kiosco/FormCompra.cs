using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kiosco
{
    public partial class FormCompra : Form
    {
        public FormCompra()
        {
            InitializeComponent();
            this.ControlBox = false;
            CargarProveedorEnComboBox();
        }

        private void FormCompra_Load(object sender, EventArgs e)
        {
            CargarCompra();
        }
        


         private void CargarCompra()
         {
             ModeloCompra m = new ModeloCompra();
             dataGridView_compra.DataSource = m.ObtenerCompra();
             dataGridView_compra.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
         }


        private void Btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

      
        private void comboBox_cuit_proveedor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_cuit_proveedor.SelectedValue != null)
            {
                
                string cuit = comboBox_cuit_proveedor.SelectedValue.ToString();

                ModeloCompra modelocompra = new ModeloCompra();
                DataTable compra = modelocompra.ObtenerCuit(cuit);
                dataGridView_compra.DataSource = compra;
            }
        }



        private void CargarProveedorEnComboBox()
        {
            try
            {

                ModeloCompra c = new ModeloCompra();
                comboBox_cuit_proveedor.DataSource = c.ObtenerProveedores();

                comboBox_cuit_proveedor.ValueMember = "cuit";
                 comboBox_cuit_proveedor.DisplayMember = "cuit";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }











        private void txt_nro_factura_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_iva_TextChanged(object sender, EventArgs e)
        {
            CalcularPrecioNeto();
            CalcularTotal();

        }

        private void txt_precio_cobro_TextChanged(object sender, EventArgs e)
        {
            CalcularPrecioNeto();
            CalcularTotal();
        }

        private void txt_precio_neto_TextChanged(object sender, EventArgs e)
        {

        }

        private void Btn_cancelar_Click(object sender, EventArgs e)
        {
            comboBox_cuit_proveedor.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_cuit_proveedor.SelectedIndex = -1;

            txt_iva.Text = "";
           
            txt_precio_cobro.Text = "";
            lbl_precio_neto.Text = "";
            lbl_total.Text = "";
        }

        private void dataGridView_compra_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Btn_registrar_Click(object sender, EventArgs e)
        {
            try
            {


                Compra c = new Compra();
                c.CuitProveedor = comboBox_cuit_proveedor.SelectedValue.ToString();
                
                c.Fecha = DateTime.Now;
                c.IdUsuario = Usuario.IdActual;


                c.Iva = decimal.Parse(txt_iva.Text);
                c.PrecioCobro = decimal.Parse(txt_precio_cobro.Text);
                c.PrecioNeto = decimal.Parse(lbl_precio_neto.Text);
                c.Total = decimal.Parse(lbl_total.Text);

                //tiene su control
                ControlCompra control = new ControlCompra();
                string mensaje = control.ctrlRegistrarCompra(c);
                MessageBox.Show(mensaje, "Registro de compras", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 🔹 Actualizar el DataGrid
                CargarCompra();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);
            }
        }

        private void txt_total_TextChanged(object sender, EventArgs e)
        {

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

        private void lbl_total_Click(object sender, EventArgs e)
        {

        }
        private void CalcularTotal()
        {
            try
            {
                decimal precioCobrado = Convert.ToDecimal(txt_precio_cobro.Text);
                decimal iva = Convert.ToDecimal(txt_iva.Text);

                decimal ivaValor = precioCobrado * (iva / 100);
                decimal total = precioCobrado + ivaValor;

                lbl_total.Text = total.ToString("0.00");
            }
            catch
            {
                lbl_total.Text = "0.00"; // si no hay datos válidos
            }
        }

        private void btn_detalle_compra_Click(object sender, EventArgs e)
        {
            FormDetalleCompra dtacompra = new FormDetalleCompra();
            dtacompra.Show();
        }

        private void Btn_Borrar_Cliente_Click(object sender, EventArgs e)
        {

        }

        private void btn_borrar_Click(object sender, EventArgs e)
        {
            if (dataGridView_compra.CurrentRow != null)
            {
                int nroFactura = Convert.ToInt32(
                    dataGridView_compra.CurrentRow.Cells["nro_factura"].Value
                );

                ModeloCompra mc = new ModeloCompra();

                if (mc.EliminarCompra(nroFactura))
                {
                    MessageBox.Show("Compra eliminada correctamente.");
                    CargarCompra(); // refresca el DataGrid
                }
                else
                {
                    MessageBox.Show("Elimine primero el detalle de la compra con su respecto nro de factura.");
                }
            }
            else
            {
                MessageBox.Show("Selecciona una compra para eliminar.");
            }
        }
    }


    
}
