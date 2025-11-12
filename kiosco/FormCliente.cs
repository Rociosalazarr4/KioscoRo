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
            dataGridView1.DataSource = m.obtenerClientesParaCombo();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void btn_cancelar_Click(object sender, EventArgs e)
        {
            //no borra los datos, campos del formulario de la bd sino los de la pantalla
            txt_nombre.Text = "";
            txt_dni.Text = "";
            txt_telefono.Text = "";
            txt_dni.Text = "";
        }
        
        private void btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_borrar_cliente_Click(object sender, EventArgs e)
        {
            if(dataGridView1.CurrentRow !=null)
            {
                int dni = Convert.ToInt32(dataGridView1.CurrentRow.Cells["dni"].Value);
                ModeloCliente m = new ModeloCliente();
                
                if(m.eliminarCliente(dni))
                {
                    MessageBox.Show("Cliente eliminado correctamente");
                    CargarClientes();
                }
                else
                {
                    MessageBox.Show("Error al eliminar cliente");
                }
            }
            else
            {
                MessageBox.Show("selecciona un cliente para eliminar");
            }
        }

        private void btn_registrar_Click(object sender, EventArgs e)
        {


            int dni = int.Parse(txt_dni.Text);
            ModeloCliente m = new ModeloCliente();
            if (m.existeDni(dni))
            {
                MessageBox.Show("Este DNI ya está registrado como cliente.");
                return;
            }

            Cliente c = new Cliente();
            c.Dni = int.Parse(txt_dni.Text);
            c.Nombre = txt_nombre.Text;
            c.Apellido= txt_apellido.Text;
            c.Telefono = txt_telefono.Text;

            

            if(m.registrarCliente(c))
            {
                MessageBox.Show("cliente registrado correctamente");
                CargarClientes();
            }
            else
            {
                MessageBox.Show("error al registrar cliente");
            }
          
        }

        private void btn_registro_ct_Click(object sender, EventArgs e)
        {
            FormRegistroCT cliente = new FormRegistroCT();
            cliente.ShowDialog(); //es coomo el show
        }

        private void txt_dni_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_telefono_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
