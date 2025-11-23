using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace kiosco
{
    public partial class FormCliente : Form
    {
        //este es el formulario donde se registra los clientes
        public FormCliente()
        {
            InitializeComponent();
            this.ControlBox = false;//no muetra  ninguno de los tres botones
            /*this.MinimizeBox = false;
            this.MaximizeBox = false;  */
        }

        private void FormCliente_Load(object sender, EventArgs e)
        {
            //se carga eel datagrid con los clientes
            CargarClientes();
        }
        private void CargarClientes()
        {
            ModeloCliente m = new ModeloCliente();
            DataGridView1.DataSource = m.obtenerClientesParaCombo();
            DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

       

        private void Btn_cancelar_Click(object sender, EventArgs e)
        {
            //no borra los datos, campos del formulario de la bd sino los de la pantalla
            txt_nombre.Text = "";
            txt_dni.Text = "";
            txt_telefono.Text = "";
            txt_dni.Text = "";
        }
        
        private void Btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }



      
    

    private void Btn_registro_ct_Click(object sender, EventArgs e)
        {
            FormRegistroCT cliente = new FormRegistroCT();
            cliente.ShowDialog(); //es coomo el show
        }

       

        

        
        
    

        private void Btn_cancelar_Click_1(object sender, EventArgs e)
        {
            txt_apellido.Text = "";
            txt_telefono.Text = "";
            txt_dni.Text = "";
            txt_nombre.Text = "";
        }

        private void Btn_salir_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void Btn_Borrar_Cliente_Click_1(object sender, EventArgs e)
        {
            if (DataGridView1.CurrentRow != null)
            {
                // Tomamos el DNI del cliente seleccionado
                int dni = Convert.ToInt32(DataGridView1.CurrentRow.Cells["dni"].Value);

                // Instanciamos los modelos
                ModeloCuentaCorriente mct = new ModeloCuentaCorriente();
                ModeloCliente mcli = new ModeloCliente();

                // Verificamos si tiene cuentas corrientes
                DataTable cuentas = mcli.ObtenerCuentaCorrientePorDni(dni);

                if (cuentas.Rows.Count > 0)
                {
                    MessageBox.Show("Primero debes borrar la cuenta corriente del cliente antes de eliminarlo.");
                    return; // no continúa con el borrado
                }

                // Si no tiene cuentas, se puede borrar
                if (mcli.EliminarCliente(dni))
                {
                    MessageBox.Show("Cliente eliminado correctamente");
                    CargarClientes(); // refresca el DataGrid
                }
                else
                {
                    MessageBox.Show("Error al eliminar cliente");
                }
            }
            else
            {
                MessageBox.Show("Selecciona un cliente para eliminar");
            }
        }

        private void Btn_registrar_Click_1(object sender, EventArgs e)
        {
            try
            {

                ModeloCliente m = new ModeloCliente();

                // VALIDAR DNI
                if (!int.TryParse(txt_dni.Text, out int dni))
                {
                    MessageBox.Show("El DNI debe contener solo números.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (m.existeDni(dni))
                {
                    MessageBox.Show("Este DNI ya está registrado como cliente.");
                    return;
                }



                // CREAR OBJETO
                Cliente c = new Cliente();
                c.Dni = dni;
                c.Nombre = txt_nombre.Text.Trim();
                c.Apellido = txt_apellido.Text.Trim();
                c.Telefono = txt_telefono.Text.Trim();

                // REGISTRAR DESDE EL CONTROL
                ControlCliente control = new ControlCliente();
                string rta = control.CtrlRegistrarCliente(c);

                MessageBox.Show(rta, "Control de Clientes", MessageBoxButtons.OK);

                CargarClientes();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btn_registro_ct_Click_1(object sender, EventArgs e)
        {
            FormRegistroCT registroct = new FormRegistroCT();
            registroct.Show();
        }
    }
}
