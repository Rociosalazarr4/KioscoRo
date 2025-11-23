namespace kiosco
{
    partial class FormCompra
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
            this.lbl_fecha = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_iva = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_precio_cobro = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBox_cuit_proveedor = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dataGridView_compra = new System.Windows.Forms.DataGridView();
            this.Btn_salir = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.Btn_registrar = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Btn_cancelar = new System.Windows.Forms.Button();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.lbl_precio_neto = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbl_total = new System.Windows.Forms.Label();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.btn_detalle_compra = new System.Windows.Forms.Button();
            this.btn_borrar = new System.Windows.Forms.Button();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_compra)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_fecha
            // 
            this.lbl_fecha.AutoSize = true;
            this.lbl_fecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fecha.Location = new System.Drawing.Point(6, 105);
            this.lbl_fecha.Name = "lbl_fecha";
            this.lbl_fecha.Size = new System.Drawing.Size(64, 20);
            this.lbl_fecha.TabIndex = 81;
            this.lbl_fecha.Text = "Fecha:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(91, 104);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker1.TabIndex = 82;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 139);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 20);
            this.label2.TabIndex = 85;
            this.label2.Text = "Iva:";
            // 
            // txt_iva
            // 
            this.txt_iva.Location = new System.Drawing.Point(50, 141);
            this.txt_iva.Name = "txt_iva";
            this.txt_iva.Size = new System.Drawing.Size(100, 20);
            this.txt_iva.TabIndex = 86;
            this.txt_iva.TextChanged += new System.EventHandler(this.txt_iva_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 175);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(142, 20);
            this.label3.TabIndex = 87;
            this.label3.Text = "Precio de Cobro:";
            // 
            // txt_precio_cobro
            // 
            this.txt_precio_cobro.Location = new System.Drawing.Point(154, 177);
            this.txt_precio_cobro.Name = "txt_precio_cobro";
            this.txt_precio_cobro.Size = new System.Drawing.Size(100, 20);
            this.txt_precio_cobro.TabIndex = 88;
            this.txt_precio_cobro.TextChanged += new System.EventHandler(this.txt_precio_cobro_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 215);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 20);
            this.label4.TabIndex = 89;
            this.label4.Text = "Precio Neto:";
            // 
            // comboBox_cuit_proveedor
            // 
            this.comboBox_cuit_proveedor.FormattingEnabled = true;
            this.comboBox_cuit_proveedor.Location = new System.Drawing.Point(141, 71);
            this.comboBox_cuit_proveedor.Name = "comboBox_cuit_proveedor";
            this.comboBox_cuit_proveedor.Size = new System.Drawing.Size(238, 21);
            this.comboBox_cuit_proveedor.TabIndex = 91;
            this.comboBox_cuit_proveedor.SelectedIndexChanged += new System.EventHandler(this.comboBox_cuit_proveedor_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(3, 72);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(132, 20);
            this.label5.TabIndex = 92;
            this.label5.Text = "Cuit Proveedor:";
            // 
            // dataGridView_compra
            // 
            this.dataGridView_compra.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_compra.Location = new System.Drawing.Point(406, 112);
            this.dataGridView_compra.Name = "dataGridView_compra";
            this.dataGridView_compra.Size = new System.Drawing.Size(382, 225);
            this.dataGridView_compra.TabIndex = 93;
            this.dataGridView_compra.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_compra_CellContentClick);
            // 
            // Btn_salir
            // 
            this.Btn_salir.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Btn_salir.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_salir.Location = new System.Drawing.Point(195, 364);
            this.Btn_salir.Name = "Btn_salir";
            this.Btn_salir.Size = new System.Drawing.Size(126, 63);
            this.Btn_salir.TabIndex = 94;
            this.Btn_salir.Text = "Salir";
            this.Btn_salir.UseVisualStyleBackColor = false;
            this.Btn_salir.Click += new System.EventHandler(this.Btn_salir_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::kiosco.Properties.Resources._5;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Location = new System.Drawing.Point(195, 363);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(46, 63);
            this.pictureBox2.TabIndex = 95;
            this.pictureBox2.TabStop = false;
            // 
            // Btn_registrar
            // 
            this.Btn_registrar.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Btn_registrar.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_registrar.Location = new System.Drawing.Point(10, 364);
            this.Btn_registrar.Name = "Btn_registrar";
            this.Btn_registrar.Size = new System.Drawing.Size(179, 63);
            this.Btn_registrar.TabIndex = 96;
            this.Btn_registrar.Text = "Registrar Compra";
            this.Btn_registrar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_registrar.UseVisualStyleBackColor = false;
            this.Btn_registrar.Click += new System.EventHandler(this.Btn_registrar_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::kiosco.Properties.Resources._111;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(10, 364);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(49, 63);
            this.pictureBox1.TabIndex = 97;
            this.pictureBox1.TabStop = false;
            // 
            // Btn_cancelar
            // 
            this.Btn_cancelar.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Btn_cancelar.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_cancelar.Location = new System.Drawing.Point(327, 365);
            this.Btn_cancelar.Name = "Btn_cancelar";
            this.Btn_cancelar.Size = new System.Drawing.Size(165, 64);
            this.Btn_cancelar.TabIndex = 98;
            this.Btn_cancelar.Text = "Limpiar";
            this.Btn_cancelar.UseVisualStyleBackColor = false;
            this.Btn_cancelar.Click += new System.EventHandler(this.Btn_cancelar_Click);
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackgroundImage = global::kiosco.Properties.Resources.limpieza;
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox3.Location = new System.Drawing.Point(327, 365);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(51, 62);
            this.pictureBox3.TabIndex = 99;
            this.pictureBox3.TabStop = false;
            // 
            // lbl_precio_neto
            // 
            this.lbl_precio_neto.AutoSize = true;
            this.lbl_precio_neto.Font = new System.Drawing.Font("Microsoft Tai Le", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_precio_neto.Location = new System.Drawing.Point(119, 215);
            this.lbl_precio_neto.Name = "lbl_precio_neto";
            this.lbl_precio_neto.Size = new System.Drawing.Size(0, 31);
            this.lbl_precio_neto.TabIndex = 100;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(6, 259);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 20);
            this.label6.TabIndex = 101;
            this.label6.Text = "Total:";
            // 
            // lbl_total
            // 
            this.lbl_total.AutoSize = true;
            this.lbl_total.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_total.Location = new System.Drawing.Point(85, 259);
            this.lbl_total.Name = "lbl_total";
            this.lbl_total.Size = new System.Drawing.Size(0, 34);
            this.lbl_total.TabIndex = 102;
            this.lbl_total.Click += new System.EventHandler(this.lbl_total_Click);
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox5.Image = global::kiosco.Properties.Resources.detalle;
            this.pictureBox5.Location = new System.Drawing.Point(498, 364);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(42, 65);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 104;
            this.pictureBox5.TabStop = false;
            // 
            // btn_detalle_compra
            // 
            this.btn_detalle_compra.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_detalle_compra.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_detalle_compra.Location = new System.Drawing.Point(498, 362);
            this.btn_detalle_compra.Name = "btn_detalle_compra";
            this.btn_detalle_compra.Size = new System.Drawing.Size(173, 67);
            this.btn_detalle_compra.TabIndex = 103;
            this.btn_detalle_compra.Text = "Detalle compra";
            this.btn_detalle_compra.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_detalle_compra.UseVisualStyleBackColor = false;
            this.btn_detalle_compra.Click += new System.EventHandler(this.btn_detalle_compra_Click);
            // 
            // btn_borrar
            // 
            this.btn_borrar.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_borrar.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_borrar.Location = new System.Drawing.Point(680, 362);
            this.btn_borrar.Name = "btn_borrar";
            this.btn_borrar.Size = new System.Drawing.Size(129, 67);
            this.btn_borrar.TabIndex = 105;
            this.btn_borrar.Text = "Borrar ";
            this.btn_borrar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_borrar.UseVisualStyleBackColor = false;
            this.btn_borrar.Click += new System.EventHandler(this.btn_borrar_Click);
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackgroundImage = global::kiosco.Properties.Resources.TACHO;
            this.pictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox4.Location = new System.Drawing.Point(680, 362);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(52, 67);
            this.pictureBox4.TabIndex = 106;
            this.pictureBox4.TabStop = false;
            // 
            // FormCompra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::kiosco.Properties.Resources.kiosco1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(878, 450);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.btn_borrar);
            this.Controls.Add(this.pictureBox5);
            this.Controls.Add(this.btn_detalle_compra);
            this.Controls.Add(this.lbl_total);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lbl_precio_neto);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.Btn_cancelar);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.Btn_registrar);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.Btn_salir);
            this.Controls.Add(this.dataGridView_compra);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.comboBox_cuit_proveedor);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txt_precio_cobro);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_iva);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.lbl_fecha);
            this.DoubleBuffered = true;
            this.Name = "FormCompra";
            this.Text = "FormCompra";
            this.Load += new System.EventHandler(this.FormCompra_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_compra)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_fecha;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_iva;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_precio_cobro;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBox_cuit_proveedor;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dataGridView_compra;
        private System.Windows.Forms.Button Btn_salir;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button Btn_registrar;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button Btn_cancelar;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label lbl_precio_neto;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbl_total;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Button btn_detalle_compra;
        private System.Windows.Forms.Button btn_borrar;
        private System.Windows.Forms.PictureBox pictureBox4;
    }
}