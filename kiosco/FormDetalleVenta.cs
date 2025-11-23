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
    public partial class FormDetalleVenta : Form
    {
        public FormDetalleVenta()
        {
            InitializeComponent();
            this.ControlBox = false;
        }

        private void Btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormDetalleVenta_Load(object sender, EventArgs e)
        {

            CargarNroFacturaEnComboBox();
            CargarCodigoEnComboBox();
            CargarDetalleVenta();


        }
        private void CargarNroFacturaEnComboBox()
        {
            try
            {
                ModeloVenta modelo = new ModeloVenta();
                cmb_nro_factura.DataSource = modelo.ObtenerNroFacturas(); //datatable esta funcion debe eestar en modelo venta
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
        private void CargarDetalleVenta()
        {
            ModeloDetalleVenta m = new ModeloDetalleVenta();
            dataGridView1.DataSource = m.ObtenerDetalleVenta();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

        private void txt_precio_venta_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_cantidad_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmb_codigo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmb_nro_factura_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Btn_cancelar_Click(object sender, EventArgs e)
        {
            txt_precio_venta.Text = "";
            txt_cantidad.Text = "";
            cmb_codigo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_nro_factura.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_codigo.SelectedIndex = -1;
            cmb_nro_factura.SelectedIndex = -1;

        }

        private void Btn_registrar_Click(object sender, EventArgs e)
        {
            try
            {
                int codigoProducto = Convert.ToInt32(cmb_codigo.SelectedValue);
                int cantidadVendida = int.Parse(txt_cantidad.Text);

                ModeloProducto modeloProducto = new ModeloProducto();
                Producto producto = modeloProducto.ObtenerProductoPorCodigo(codigoProducto);

                if (producto == null)
                {
                    MessageBox.Show("Error: Producto no encontrado.");
                    return;
                }

                // ✔ Verificar stock suficiente
                if (cantidadVendida > producto.StockActual)
                {
                    MessageBox.Show(
                        "No hay suficiente stock.\n" +
                        "Stock disponible: " + producto.StockActual,
                        "Stock insuficiente",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // ✔ Calcular nuevo stock
                int nuevoStock = producto.StockActual - cantidadVendida;

                // ✔ Actualizar stock en BD
                modeloProducto.ActualizarStock(codigoProducto, nuevoStock);

                // ✔ Mostrar alerta si quedó bajo el mínimo
                if (nuevoStock <= producto.StockMinimo)
                {
                    MessageBox.Show(
                        "⚠️ Atención: el producto \"" + producto.Nombre +
                        "\" tiene poco stock.\nStock actual: " + nuevoStock,
                        "Poco stock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }

                // ✔ Registrar detalle venta normalmente
                DetalleVenta dtv = new DetalleVenta();
                dtv.PrecioVenta = decimal.Parse(txt_precio_venta.Text);
                dtv.Cantidad = cantidadVendida;
                dtv.CodigoProducto = codigoProducto;
                dtv.NroFactura = Convert.ToInt32(cmb_nro_factura.SelectedValue);

                ControlDetalleVenta control = new ControlDetalleVenta();
                string mensaje = control.CtrlRegistrarDetalleVenta(dtv);

                MessageBox.Show(mensaje);
                CargarDetalleVenta();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
    
}
