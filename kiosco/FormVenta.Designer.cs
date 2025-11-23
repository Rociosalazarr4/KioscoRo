namespace kiosco
{
    partial class FormVenta
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Btn_salir = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.Btn_registrar = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Btn_cancelar = new System.Windows.Forms.Button();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.cmb_forma_pago = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_fecha = new System.Windows.Forms.Label();
            this.dateTime = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_iva = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_precio_cobro = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.lbl_precio_neto = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.CBox_dni_cliente = new System.Windows.Forms.ComboBox();
            this.btn_borrar_cliente = new System.Windows.Forms.Button();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.btn_detalle_venta = new System.Windows.Forms.Button();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.SuspendLayout();
            // 
            // Btn_salir
            // 
            this.Btn_salir.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Btn_salir.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_salir.Location = new System.Drawing.Point(208, 362);
            this.Btn_salir.Name = "Btn_salir";
            this.Btn_salir.Size = new System.Drawing.Size(139, 63);
            this.Btn_salir.TabIndex = 50;
            this.Btn_salir.Text = "Salir";
            this.Btn_salir.UseVisualStyleBackColor = false;
            this.Btn_salir.Click += new System.EventHandler(this.Btn_salir_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::kiosco.Properties.Resources._5;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Location = new System.Drawing.Point(208, 362);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(49, 63);
            this.pictureBox2.TabIndex = 55;
            this.pictureBox2.TabStop = false;
            // 
            // Btn_registrar
            // 
            this.Btn_registrar.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Btn_registrar.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_registrar.Location = new System.Drawing.Point(5, 361);
            this.Btn_registrar.Name = "Btn_registrar";
            this.Btn_registrar.Size = new System.Drawing.Size(197, 63);
            this.Btn_registrar.TabIndex = 57;
            this.Btn_registrar.Text = "Registrar Venta";
            this.Btn_registrar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_registrar.UseVisualStyleBackColor = false;
            this.Btn_registrar.Click += new System.EventHandler(this.Btn_registrar_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::kiosco.Properties.Resources._111;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(5, 361);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(49, 63);
            this.pictureBox1.TabIndex = 58;
            this.pictureBox1.TabStop = false;
            // 
            // Btn_cancelar
            // 
            this.Btn_cancelar.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Btn_cancelar.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_cancelar.Location = new System.Drawing.Point(353, 362);
            this.Btn_cancelar.Name = "Btn_cancelar";
            this.Btn_cancelar.Size = new System.Drawing.Size(169, 64);
            this.Btn_cancelar.TabIndex = 76;
            this.Btn_cancelar.Text = "Limpiar";
            this.Btn_cancelar.UseVisualStyleBackColor = false;
            this.Btn_cancelar.Click += new System.EventHandler(this.Btn_cancelar_Click);
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackgroundImage = global::kiosco.Properties.Resources.limpieza;
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox3.Location = new System.Drawing.Point(353, 360);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(51, 62);
            this.pictureBox3.TabIndex = 77;
            this.pictureBox3.TabStop = false;
            // 
            // cmb_forma_pago
            // 
            this.cmb_forma_pago.FormattingEnabled = true;
            this.cmb_forma_pago.Items.AddRange(new object[] {
            "Transferencia",
            "Efectivo"});
            this.cmb_forma_pago.Location = new System.Drawing.Point(141, 96);
            this.cmb_forma_pago.Name = "cmb_forma_pago";
            this.cmb_forma_pago.Size = new System.Drawing.Size(121, 21);
            this.cmb_forma_pago.TabIndex = 78;
            this.cmb_forma_pago.SelectedIndexChanged += new System.EventHandler(this.cmb_forma_pago_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(7, 96);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 21);
            this.label1.TabIndex = 79;
            this.label1.Text = "Forma de Pago:";
            // 
            // lbl_fecha
            // 
            this.lbl_fecha.AutoSize = true;
            this.lbl_fecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fecha.Location = new System.Drawing.Point(9, 135);
            this.lbl_fecha.Name = "lbl_fecha";
            this.lbl_fecha.Size = new System.Drawing.Size(64, 20);
            this.lbl_fecha.TabIndex = 80;
            this.lbl_fecha.Text = "Fecha:";
            // 
            // dateTime
            // 
            this.dateTime.Location = new System.Drawing.Point(79, 135);
            this.dateTime.Name = "dateTime";
            this.dateTime.Size = new System.Drawing.Size(200, 20);
            this.dateTime.TabIndex = 81;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(7, 167);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 20);
            this.label2.TabIndex = 82;
            this.label2.Text = "Iva:";
            // 
            // txt_iva
            // 
            this.txt_iva.Location = new System.Drawing.Point(51, 167);
            this.txt_iva.Name = "txt_iva";
            this.txt_iva.Size = new System.Drawing.Size(100, 20);
            this.txt_iva.TabIndex = 83;
            this.txt_iva.TextChanged += new System.EventHandler(this.txt_iva_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(9, 202);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(142, 20);
            this.label3.TabIndex = 84;
            this.label3.Text = "Precio de Cobro:";
            // 
            // txt_precio_cobro
            // 
            this.txt_precio_cobro.Location = new System.Drawing.Point(159, 202);
            this.txt_precio_cobro.Name = "txt_precio_cobro";
            this.txt_precio_cobro.Size = new System.Drawing.Size(100, 20);
            this.txt_precio_cobro.TabIndex = 85;
            this.txt_precio_cobro.TextChanged += new System.EventHandler(this.txt_precio_cobro_TextChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(377, 87);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(384, 110);
            this.dataGridView1.TabIndex = 86;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(7, 250);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 20);
            this.label4.TabIndex = 90;
            this.label4.Text = "Precio Neto:";
            // 
            // lbl_precio_neto
            // 
            this.lbl_precio_neto.AutoSize = true;
            this.lbl_precio_neto.Font = new System.Drawing.Font("Microsoft YaHei", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_precio_neto.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lbl_precio_neto.Location = new System.Drawing.Point(151, 237);
            this.lbl_precio_neto.Name = "lbl_precio_neto";
            this.lbl_precio_neto.Size = new System.Drawing.Size(0, 36);
            this.lbl_precio_neto.TabIndex = 94;
            this.lbl_precio_neto.Click += new System.EventHandler(this.lbl_precio_neto_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(7, 289);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 20);
            this.label5.TabIndex = 96;
            this.label5.Text = "Dni Cliente:";
            // 
            // CBox_dni_cliente
            // 
            this.CBox_dni_cliente.FormattingEnabled = true;
            this.CBox_dni_cliente.Location = new System.Drawing.Point(115, 291);
            this.CBox_dni_cliente.Name = "CBox_dni_cliente";
            this.CBox_dni_cliente.Size = new System.Drawing.Size(151, 21);
            this.CBox_dni_cliente.TabIndex = 98;
            this.CBox_dni_cliente.SelectedIndexChanged += new System.EventHandler(this.CBox_dni_cliente_SelectedIndexChanged);
            // 
            // btn_borrar_cliente
            // 
            this.btn_borrar_cliente.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_borrar_cliente.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_borrar_cliente.Location = new System.Drawing.Point(528, 360);
            this.btn_borrar_cliente.Name = "btn_borrar_cliente";
            this.btn_borrar_cliente.Size = new System.Drawing.Size(151, 67);
            this.btn_borrar_cliente.TabIndex = 99;
            this.btn_borrar_cliente.Text = "Borrar Venta";
            this.btn_borrar_cliente.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_borrar_cliente.UseVisualStyleBackColor = false;
            this.btn_borrar_cliente.Click += new System.EventHandler(this.btn_borrar_cliente_Click);
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackgroundImage = global::kiosco.Properties.Resources.TACHO;
            this.pictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox4.Location = new System.Drawing.Point(528, 364);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(43, 58);
            this.pictureBox4.TabIndex = 100;
            this.pictureBox4.TabStop = false;
            // 
            // btn_detalle_venta
            // 
            this.btn_detalle_venta.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_detalle_venta.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_detalle_venta.Location = new System.Drawing.Point(695, 361);
            this.btn_detalle_venta.Name = "btn_detalle_venta";
            this.btn_detalle_venta.Size = new System.Drawing.Size(161, 67);
            this.btn_detalle_venta.TabIndex = 101;
            this.btn_detalle_venta.Text = "Detalle venta";
            this.btn_detalle_venta.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_detalle_venta.UseVisualStyleBackColor = false;
            this.btn_detalle_venta.Click += new System.EventHandler(this.btn_detalle_venta_Click);
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox5.Image = global::kiosco.Properties.Resources.detalle;
            this.pictureBox5.Location = new System.Drawing.Point(695, 363);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(41, 65);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 102;
            this.pictureBox5.TabStop = false;
            // 
            // FormVenta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::kiosco.Properties.Resources.kiosco;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(868, 450);
            this.Controls.Add(this.pictureBox5);
            this.Controls.Add(this.btn_detalle_venta);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.btn_borrar_cliente);
            this.Controls.Add(this.CBox_dni_cliente);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lbl_precio_neto);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txt_precio_cobro);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_iva);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dateTime);
            this.Controls.Add(this.lbl_fecha);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmb_forma_pago);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.Btn_cancelar);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.Btn_registrar);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.Btn_salir);
            this.DoubleBuffered = true;
            this.Name = "FormVenta";
            this.Text = "FormVenta";
            this.Load += new System.EventHandler(this.FormVenta_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Btn_salir;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button Btn_registrar;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button Btn_cancelar;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.ComboBox cmb_forma_pago;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_fecha;
        private System.Windows.Forms.DateTimePicker dateTime;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_iva;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_precio_cobro;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbl_precio_neto;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox CBox_dni_cliente;
        private System.Windows.Forms.Button btn_borrar_cliente;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Button btn_detalle_venta;
        private System.Windows.Forms.PictureBox pictureBox5;
    }
}