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
    public partial class FormResponsables : Form
    {
        public FormResponsables()
        {
            InitializeComponent();
            this.ControlBox = false;
            this.MinimizeBox = false;  // se muestra
            this.MaximizeBox = false;
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_registro_Click(object sender, EventArgs e)
        {
            FormRegistro registro = new FormRegistro();

            registro.Show();

        }

        private void FormResponsables_Load(object sender, EventArgs e)
        {

        }
    }
}
