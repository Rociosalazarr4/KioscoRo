using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace kiosco
{
    public partial class FormDetalleCompra : Form
    {
        public FormDetalleCompra()
        {
            InitializeComponent();
            this.ControlBox = false;
           
        }
        
        private void Btn_cancelar_Click(object sender, EventArgs e)
        {
            txt_precio_compra.Text = "";
            txt_cantidad.Text = "";
            cmb_nro_factura.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_codigo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_nro_factura.SelectedIndex = -1;
            cmb_codigo.SelectedIndex = -1;
        }

        private void FormDetalleCompra_Load(object sender, EventArgs e)
        {
            

            CargarNroFacturaEnComboBox();
            CargarCodigoEnComboBox();
            CargarDetalleCompra();

            
            
        }
        private void CargarDetalleCompra()
        {
            ModeloDetalleCompra m = new ModeloDetalleCompra();
            dataGridView1.DataSource = m.ObtenerDetalleCompra();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }
        private void Btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_precio_compra_TextChanged(object sender, EventArgs e)
        {
            CalcularPrecioSubtotal();
        }

        private void txt_cantidad_TextChanged(object sender, EventArgs e)
        {
            CalcularPrecioSubtotal();
        }
        private void CalcularPrecioSubtotal()
        {
            // Validar precio
            if (!decimal.TryParse(txt_precio_compra.Text, out decimal precioUnitario))
            {
                lbl_sub_total.Text = "0.00";
                return;
            }

            // Validar cantidad
            if (!int.TryParse(txt_cantidad.Text, out int cantidad))
            {
                lbl_sub_total.Text = "0.00";
                return;
            }

            // Calcular subtotal
            decimal subtotal = precioUnitario * cantidad;

            // Mostrar en el label con formato
            lbl_sub_total.Text = subtotal.ToString("0.00");
        }

        private void Btn_registrar_Click(object sender, EventArgs e)
        {
            try
            {
                DetalleCompra dcmp = new DetalleCompra();

               
                dcmp.Cantidad = int.Parse(txt_cantidad.Text);

                dcmp.PrecioCompra = decimal.Parse(txt_precio_compra.Text);

               
                dcmp.NroFactura = Convert.ToInt32(cmb_nro_factura.SelectedValue);

                
                dcmp.CodigoProducto = Convert.ToInt32(cmb_codigo.SelectedValue);
                dcmp.IdUsuario = Usuario.IdActual;
                dcmp.Subtotal = decimal.Parse(lbl_sub_total.Text);


                ControlDetalleCompra control = new ControlDetalleCompra();
                string mensaje = control.ctrlRegistrarDetalleCompra(dcmp);

                MessageBox.Show(mensaje, "Detalle de Compra",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

               
                CargarDetalleCompra();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void CargarCodigoEnComboBox()
        {
            try
            {
                ModeloProducto modelo = new ModeloProducto();
                cmb_codigo.DataSource = modelo.ObtenerCodigos();
                cmb_codigo.DisplayMember = "codigo"; // nombre de tu columna
                cmb_codigo.ValueMember = "codigo";
                cmb_codigo.SelectedIndex = -1;
                cmb_codigo.DropDownStyle = ComboBoxStyle.DropDownList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando Códigos: " + ex.Message);
            }
        }
        private void CargarNroFacturaEnComboBox()
        {
            try
            {
                ModeloCompra modelo = new ModeloCompra();
                cmb_nro_factura.DataSource = modelo.ObtenerNroFacturas(); // DataTable
                cmb_nro_factura.DisplayMember = "nro_factura";
                cmb_nro_factura.ValueMember = "nro_factura";
                cmb_nro_factura.SelectedIndex = -1;
                cmb_nro_factura.DropDownStyle = ComboBoxStyle.DropDownList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando Nro Factura: " + ex.Message);
            }
        }
        private void CargarDetalleCompraEnComboBox()
        {
            try
            {

                ModeloDetalleCompra c = new ModeloDetalleCompra();
                cmb_nro_factura.DataSource = c.ObtenerDetalleCompra();

               

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmb_codigo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
       
        
        private void cmb_nro_factura_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lbl_sub_total_Click(object sender, EventArgs e)
        {

        }

        private void btn_borrar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccioná un detalle para eliminar.");
                return;
            }

            // La PK REAL es nro_compra
            int nroCompra = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["nro_compra"].Value);

            ModeloDetalleCompra modelo = new ModeloDetalleCompra();

            if (modelo.EliminarDetalle(nroCompra))
            {
                MessageBox.Show("Detalle eliminado correctamente.");
                CargarDetalleCompra();
            }
            else
            {
                MessageBox.Show("No se pudo eliminar el detalle.");
            }
        }
    }
}
