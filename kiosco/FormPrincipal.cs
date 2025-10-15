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
        public FormPrincipal()
        {
            this.ControlBox = false;
            this.MinimizeBox = false;  // se muestra
            this.MaximizeBox = false;  // se muestra
            InitializeComponent();
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void btn_responsable_Click(object sender, EventArgs e)
        {
            FormResponsables responsables = new FormResponsables();
            responsables.Show();
        }
    }
}
