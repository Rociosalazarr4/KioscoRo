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
        }

        private void FormCompra_Load(object sender, EventArgs e)
        {
           
        }


       /* private void CargarCompra()
        {
            ModeloCompra m = new ModeloCompra();
            dataGridView_compra.DataSource = m.ObtenerProducto();
            dataGridView_compra.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }*/


        private void Btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBox_cuit_proveedor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txt_nro_factura_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_iva_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_precio_cobro_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_precio_neto_TextChanged(object sender, EventArgs e)
        {

        }

        private void Btn_cancelar_Click(object sender, EventArgs e)
        {
            txt_iva.Text = "";
            txt_nro_factura.Text = "";
            txt_precio_cobro.Text = "";
            txt_precio_neto.Text = "";
            
        }

        private void dataGridView_compra_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
