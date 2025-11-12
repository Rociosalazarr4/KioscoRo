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
    public partial class FormPrincipal : Form
    {
        private Usuario usuarioActual;
        public FormPrincipal(Usuario u)
        {
            this.ControlBox = false;
            this.MinimizeBox = false;  // se muestra
            this.MaximizeBox = false;  // se muestra
            InitializeComponent();
            usuarioActual = u;
            btn_usuario.Enabled = (usuarioActual.IdTipo == 1);
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit(); // <-- Esto cierra toda la app, no solo el form
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {

        }

       

        private void btn_ventas_Click(object sender, EventArgs e)
        {
            FormVenta venta = new FormVenta();
            venta.Show();
        }

        private void btn_cliente_Click(object sender, EventArgs e)
        {
            FormCliente  cliente= new FormCliente();
            cliente.ShowDialog(); //es coomo el show
        }

        private void btn_productos_Click(object sender, EventArgs e)
        {
            FormProducto producto = new FormProducto();
            producto.Show();
        }

        private void btn_proveedor_Click(object sender, EventArgs e)
        {
            FormProveedor proveedor = new FormProveedor();
            proveedor.Show();
        }

        private void btn_compras_Click(object sender, EventArgs e)
        {
            FormCompra compra = new FormCompra();
            compra.Show();
        }

        private void btn_usuario_Click(object sender, EventArgs e)
        {
            if (usuarioActual.IdTipo == 1)
            {
                FormRegistro registro = new FormRegistro();
                registro.ShowDialog();
            }
            else
            {
                MessageBox.Show("Solo el administrador puede acceder a este formulario.",
            "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void consulta_ct_Click(object sender, EventArgs e)
        {
            FormConsulta_cta f = new FormConsulta_cta();
            f.ShowDialog();
        }
    }
}
