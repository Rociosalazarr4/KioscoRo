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
            this.ControlBox = false;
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
        private void CargarProveedor()
        {
            ModeloProveedor m = new ModeloProveedor();
            dataGridView1.DataSource = m.ObtenerProveedor();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }
        private void Btn_registrar_Click(object sender, EventArgs e)
        {
            try
            {
                //el formulario recibe los datos ingreados por el usuario y los gauurada

                Proveedor pvdr = new Proveedor();
                //ponemos los datos necesarios en el objeto
                //A traves d pdt. accede a Producto
                //guarda 123 en pd

                pvdr.Nombre = txt_nombre.Text;
                pvdr.Telefono = txt_telefono.Text;
                pvdr.Domicilio = txt_domicilio.Text;
                pvdr.Cuit = txt_cuit.Text;


                //tiene su control
                ControlProveedor control = new ControlProveedor();
                ModeloProveedor modelo = new ModeloProveedor();



                string mensaje = control.ctrlRegistrarProveedor(pvdr); ;
                MessageBox.Show(mensaje, "Registro de producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarProveedor();
                // 🔹 Actualizar el DataGrid

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);
            }

        }

        private void FormProveedor_Load(object sender, EventArgs e)
        {
            CargarProveedor();
        }

        private void btn_borrar_proveedor_Click(object sender, EventArgs e)
        {

            if (dataGridView1.CurrentRow != null)
            {
                int cuit = Convert.ToInt32(dataGridView1.CurrentRow.Cells["cuit"].Value);

                ModeloProveedor p = new ModeloProveedor();

                if (p.EliminarProveedor(cuit))
                {
                    MessageBox.Show("Proveedor eliminado correctamente");
                    CargarProveedor();   // refresca la tabla
                }
                else
                {
                    MessageBox.Show("Error al eliminar proveedor");
                }
            }
            else
            {
                MessageBox.Show("Selecciona un proveedor para eliminar");
            }
        }
    }
 }