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
           
            
          
            //evento textchan ocurre cuando el text cambia, llama al metofo
            txt_usuario.TextChanged += Campos_TextChanged;
            txt_contraseña.TextChanged += Campos_TextChanged;
            txt_dni.TextChanged += Campos_TextChanged;
            this.ControlBox = false;
            this.MinimizeBox = false;  // se muestra
            this.MaximizeBox = false;  // se muestra
            this.ShowInTaskbar = true;//para que aparezca el icono
           
        }

        private void btn_cancelar_Click(object sender, EventArgs e)
        {
            txt_usuario.Text = "";
            txt_contraseña.Text = "";
            txt_dni.Text = "";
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
                if (!int.TryParse(txt_dni.Text, out int dni))
                {
                    MessageBox.Show("El campo DNI debe contener solo números.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Usuario u = new Usuario(usuario, pass, dni);
                 ControlLogin control = new ControlLogin();
                Usuario usuarioValido = control.usuarioValido(u);
              
                

                 if (usuarioValido != null)

                 {


                    // ✅ GUARDAR los datos del usuario logueado en las variables estáticas
                    Usuario.IdActual = usuarioValido.Id;
                    Usuario.NombreActual = usuarioValido.Nombre;
                    Usuario.DniActual = usuarioValido.Dni;




                    MessageBox.Show("¡Bienvenido a Polirubro Mis soles!", "Inicio de Sesión ",
                     MessageBoxButtons.OK, MessageBoxIcon.Information);

                     FormPrincipal principal = new FormPrincipal(usuarioValido);
                     principal.Show();
                    this.Hide();

                 }
                 else
                 {

                    MessageBox.Show("Usuario/Contraseña/DNI inválido. Revise los datos",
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
        private void Campos_TextChanged(object sender, EventArgs e)
        {
            // Si alguno de los campos tiene texto, mostrar el botón
            if (!string.IsNullOrWhiteSpace(txt_usuario.Text) ||
                !string.IsNullOrWhiteSpace(txt_contraseña.Text) ||
                !string.IsNullOrWhiteSpace(txt_dni.Text))
                
            {
                btn_cancelar.Visible = true;
                pictureBox1.Visible = true; //porque hay texto
            }
            else
            {
                btn_cancelar.Visible = false;
                pictureBox1.Visible = false;
            }
        }
      

        private void btn_cancelar_Click_1(object sender, EventArgs e)
        {
            txt_usuario.Clear();
            txt_contraseña.Clear();
            txt_dni.Clear();
           
        }

        private void txt_dni_TextChanged(object sender, EventArgs e)
        {
            //puse false useSystemPasswordChar
        }

        private void lbl_dni_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked==true)
            {
               

                txt_contraseña.UseSystemPasswordChar = false;

            }
            else
            {
                txt_contraseña.UseSystemPasswordChar = true;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {


                txt_dni.UseSystemPasswordChar = false;

            }
            else
            {
                txt_dni.UseSystemPasswordChar = true;
            }
        }
    }
}
