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
    public partial class FormProveedor : Form
    {
        public FormProveedor()
        {
            InitializeComponent();
        }

        private void Btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Btn_cancelar_Click(object sender, EventArgs e)
        {
            txt_cuit.Text = "";
            txt_domicilio.Text = "";
            txt_nombre.Text = "";
            txt_telefono.Text = "";
        }

        private void Btn_registrar_Click(object sender, EventArgs e)
        {

        }
    }
}
