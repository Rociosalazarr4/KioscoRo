using MySql.Data.MySqlClient;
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
    public partial class FormRegistro : Form
    {
        public FormRegistro()
        {
            InitializeComponent();
            this.ControlBox = false;
            this.MinimizeBox = false;  // se muestra
            this.MaximizeBox = false;  // se muestra
        }
        private void cargarDataGrid()
        {
            dataGridView1.DataSource = null;
            //se va a mostrar a modelousuarios
             ModeloUsuarios m = new ModeloUsuarios();
             dataGridView1.DataSource = m.ObtenerUsuarios();
             dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            
        }

    

        private void text_nom_ap_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboTipos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void cargarUsuariosEnComboBox()
        {
            try
            {
                comboTipos.ValueMember = "ID";//de la tabla aassi estaba
                comboTipos.DisplayMember = "Rol";//de la tabla aasi estaba
                ModeloUsuarios m = new ModeloUsuarios();
                comboTipos.DataSource = m.ObtenerTipos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void txt_contrasena_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_confirmar_contrasena_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_correo_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_cancelar_Click(object sender, EventArgs e)
        {
            text_nom_ap.Text = "";
            txt_contrasena.Text = "";
            txt_confirmar_contrasena.Text = "";
            comboTipos.Text = "";
            txt_dni.Text = "";
        }

        private void btn_registrar_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario user = new Usuario();
                user.Nombre = text_nom_ap.Text;
                user.UsuarioNombre = text_nom_ap.Text;
                user.IdTipo = int.Parse(comboTipos.SelectedValue.ToString());
                user.Password = txt_contrasena.Text;
                user.PasswordConfirma = txt_confirmar_contrasena.Text;

                // Verificar que el DNI contenga solo números
                if (!int.TryParse(txt_dni.Text, out int dniValido))
                {
                    MessageBox.Show("El DNI debe contener solo números (sin puntos ni letras).",
                                    "Error de formato",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return; // Detiene el registro
                }

                user.Dni = dniValido;
               
                ControlUsuario control = new ControlUsuario();
                MessageBox.Show(
                    control.ctrlRegistroUsuarios(user),
                    "Control de usuarios",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation
                );

                cargarDataGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormRegistro_Load(object sender, EventArgs e)
        {
            cargarUsuariosEnComboBox();
            cargarDataGrid();
        }

       

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void btn_borrar_usuario_Click(object sender, EventArgs e)
        {
               if (dataGridView1.CurrentRow != null)
                {
                    int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);

                    ModeloUsuarios modelo = new ModeloUsuarios();
                    if (modelo.EliminarUsuario(id))
                    {
                        MessageBox.Show("Usuario eliminado correctamente.");
                        cargarDataGrid(); // Recarga los datos para que desaparezca de la tabla
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar el usuario.");
                    }
                }
                else
                {
                    MessageBox.Show("Seleccioná un usuario para eliminar.");
                }
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void txt_dni_TextChanged(object sender, EventArgs e)
        {

        }
    }
    }
    

