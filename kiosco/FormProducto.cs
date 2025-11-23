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
    public partial class FormProducto : Form
    {
        public FormProducto()
        {
            InitializeComponent();
            this.ControlBox = false;
        }

        private void FormProducto_Load(object sender, EventArgs e)
        {
            CargarProducto();
        }
        private void CargarProducto()
        {
            ModeloProducto m = new ModeloProducto();
            dataGridView_productos.DataSource = m.ObtenerProducto();
            dataGridView_productos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_cancelar_Click(object sender, EventArgs e)
        {
          

            txt_codigo.Text = "";
            txt_nombre.Text = "";
            txt_precio_costo.Text = "";
            txt_precio_compra.Text = "";
            txt_stock_maximo.Text = "";
            txt_stock_actual.Text = "";
            txt_stock_minimo.Text = "";
            txt_buscar_producto.Text = "";

        }

        private void btn_registrar_Click(object sender, EventArgs e)
        {
            try
            {
                //el formulario recibe los datos ingreados por el usuario y los gauurada

                Producto pdt = new Producto();
                //ponemos los datos necesarios en el objeto
                //A traves d pdt. accede a Producto
                //guarda 123 en pd

                pdt.Codigo = int.Parse(txt_codigo.Text);
                pdt.Nombre = txt_nombre.Text;
                pdt.PrecioCosto = decimal.Parse(txt_precio_costo.Text);
                pdt.PrecioCompra_Actual = decimal.Parse(txt_precio_compra.Text);
                pdt.StockMaximo = int.Parse(txt_stock_maximo.Text);
                pdt.PrecioVenta = int.Parse(txt_precio_venta.Text);
                pdt.StockActual = int.Parse(txt_stock_actual.Text);
                pdt.StockMinimo = int.Parse(txt_stock_minimo.Text);




                //tiene su control
                ControlProducto control = new ControlProducto();
                string mensaje = control.ctrlRegistrarProducto(pdt); ;
                MessageBox.Show(mensaje, "Registro de producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarProducto();
                // 🔹 Actualizar el DataGrid

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);
            }
        }

        private void btn_borrar_cliente_Click(object sender, EventArgs e)
        {
            if (dataGridView_productos.CurrentRow != null)
            {
                int codigo = Convert.ToInt32(dataGridView_productos.CurrentRow.Cells["codigo"].Value);

                ModeloProducto p = new ModeloProducto();

                if (p.EliminarProducto(codigo))
                {
                    MessageBox.Show("Proveedor eliminado correctamente");
                    CargarProducto();   // refresca la tabla
                }
                else
                {
                    MessageBox.Show("Error al eliminar proveedor");
                }
            }
            else
            {
                MessageBox.Show("Selecciona un proveedor para eliminar");
            }
        }

        private void dataGridView_productos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        
       
        private void txt_buscar_producto_TextChanged(object sender, EventArgs e)
        {
            ModeloProducto m = new ModeloProducto();
            string texto = txt_buscar_producto.Text.Trim();

            if (texto == "")
            {
                CargarProducto();
                return;
            }

            dataGridView_productos.DataSource = m.FiltrarProductos(texto);
        }
    }
    
}
