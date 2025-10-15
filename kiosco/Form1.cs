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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.ControlBox = false;
            this.MinimizeBox = false;  // se muestra
            this.MaximizeBox = false;  // se muestra
            this.ShowInTaskbar = true;//para que aparezca el icono
        }

        private void btn_cancelar_Click(object sender, EventArgs e)
        {
            txt_usuario.Text = "";
            txt_contraseña.Text = "";
            txt_correo.Text = "";
        }

        private void txt_usuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_contraseña_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_correo_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            DialogResult resp = MessageBox.Show("Cerrar sistema, ¿confirma ? ", "Kiosco", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (resp == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btn_iniciar_Click(object sender, EventArgs e)
        {
            try
            {
                string usuario = txt_usuario.Text;
                string pass = txt_contraseña.Text;
                string correo = txt_correo.Text;
                Usuario u = new Usuario(usuario, pass, correo);
                ControlLogin control = new ControlLogin();
                bool validacion = control.usuarioValido(u);

                if (validacion)
                {
                    MessageBox.Show("¡Bienvenido!", "Inicio de Sesión",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    FormPrincipal principal = new FormPrincipal();
                    
                    principal.Show();

                   
                }
                else
                {
                    MessageBox.Show("Usuario/Contraseña/Correo inválido. Revise los datos",
                    "Inicio de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_registro_Click(object sender, EventArgs e)
        {
           
        }

        private void txt_telefono_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
