namespace kiosco
{
    partial class FormRegistro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRegistro));
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.btn_salir = new System.Windows.Forms.Button();
            this.lbl_dni = new System.Windows.Forms.Label();
            this.comboTipos = new System.Windows.Forms.ComboBox();
            this.txt_confirmar_contrasena = new System.Windows.Forms.TextBox();
            this.txt_contrasena = new System.Windows.Forms.TextBox();
            this.text_nom_ap = new System.Windows.Forms.TextBox();
            this.lbl_confirmar_contrasena = new System.Windows.Forms.Label();
            this.lbl_contrasena = new System.Windows.Forms.Label();
            this.tipo_usuario = new System.Windows.Forms.Label();
            this.lbl_nom_ape = new System.Windows.Forms.Label();
            this.btn_registrar = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btn_borrar_usuario = new System.Windows.Forms.Button();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.btn_cancelar = new System.Windows.Forms.Button();
            this.txt_dni = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackgroundImage = global::kiosco.Properties.Resources._5;
            this.pictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox4.Location = new System.Drawing.Point(420, 374);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(49, 81);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 31;
            this.pictureBox4.TabStop = false;
            // 
            // btn_salir
            // 
            this.btn_salir.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_salir.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_salir.Location = new System.Drawing.Point(420, 374);
            this.btn_salir.Name = "btn_salir";
            this.btn_salir.Size = new System.Drawing.Size(177, 81);
            this.btn_salir.TabIndex = 30;
            this.btn_salir.Text = "Salir";
            this.btn_salir.UseVisualStyleBackColor = false;
            this.btn_salir.Click += new System.EventHandler(this.btn_salir_Click);
            // 
            // lbl_dni
            // 
            this.lbl_dni.AutoSize = true;
            this.lbl_dni.Font = new System.Drawing.Font("Microsoft Tai Le", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_dni.Location = new System.Drawing.Point(28, 309);
            this.lbl_dni.Name = "lbl_dni";
            this.lbl_dni.Size = new System.Drawing.Size(156, 31);
            this.lbl_dni.TabIndex = 40;
            this.lbl_dni.Text = "Dni Usuario:";
            // 
            // comboTipos
            // 
            this.comboTipos.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboTipos.FormattingEnabled = true;
            this.comboTipos.Location = new System.Drawing.Point(313, 177);
            this.comboTipos.Name = "comboTipos";
            this.comboTipos.Size = new System.Drawing.Size(183, 31);
            this.comboTipos.TabIndex = 39;
            this.comboTipos.SelectedIndexChanged += new System.EventHandler(this.comboTipos_SelectedIndexChanged);
            // 
            // txt_confirmar_contrasena
            // 
            this.txt_confirmar_contrasena.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_confirmar_contrasena.Location = new System.Drawing.Point(313, 263);
            this.txt_confirmar_contrasena.Name = "txt_confirmar_contrasena";
            this.txt_confirmar_contrasena.Size = new System.Drawing.Size(183, 29);
            this.txt_confirmar_contrasena.TabIndex = 38;
            this.txt_confirmar_contrasena.TextChanged += new System.EventHandler(this.txt_confirmar_contrasena_TextChanged);
            // 
            // txt_contrasena
            // 
            this.txt_contrasena.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_contrasena.Location = new System.Drawing.Point(313, 219);
            this.txt_contrasena.Name = "txt_contrasena";
            this.txt_contrasena.Size = new System.Drawing.Size(183, 32);
            this.txt_contrasena.TabIndex = 37;
            this.txt_contrasena.TextChanged += new System.EventHandler(this.txt_contrasena_TextChanged);
            // 
            // text_nom_ap
            // 
            this.text_nom_ap.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.text_nom_ap.Location = new System.Drawing.Point(313, 133);
            this.text_nom_ap.Name = "text_nom_ap";
            this.text_nom_ap.Size = new System.Drawing.Size(183, 32);
            this.text_nom_ap.TabIndex = 36;
            this.text_nom_ap.TextChanged += new System.EventHandler(this.text_nom_ap_TextChanged);
            // 
            // lbl_confirmar_contrasena
            // 
            this.lbl_confirmar_contrasena.AutoSize = true;
            this.lbl_confirmar_contrasena.Font = new System.Drawing.Font("Microsoft Tai Le", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_confirmar_contrasena.Location = new System.Drawing.Point(28, 263);
            this.lbl_confirmar_contrasena.Name = "lbl_confirmar_contrasena";
            this.lbl_confirmar_contrasena.Size = new System.Drawing.Size(263, 31);
            this.lbl_confirmar_contrasena.TabIndex = 35;
            this.lbl_confirmar_contrasena.Text = "Confirme Contraseña:";
            // 
            // lbl_contrasena
            // 
            this.lbl_contrasena.AutoSize = true;
            this.lbl_contrasena.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_contrasena.Location = new System.Drawing.Point(28, 219);
            this.lbl_contrasena.Name = "lbl_contrasena";
            this.lbl_contrasena.Size = new System.Drawing.Size(167, 34);
            this.lbl_contrasena.TabIndex = 34;
            this.lbl_contrasena.Text = "Contraseña:";
            // 
            // tipo_usuario
            // 
            this.tipo_usuario.AutoSize = true;
            this.tipo_usuario.Font = new System.Drawing.Font("Microsoft Tai Le", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tipo_usuario.Location = new System.Drawing.Point(28, 177);
            this.tipo_usuario.Name = "tipo_usuario";
            this.tipo_usuario.Size = new System.Drawing.Size(205, 31);
            this.tipo_usuario.TabIndex = 33;
            this.tipo_usuario.Text = "Tipo De Usuario:";
            // 
            // lbl_nom_ape
            // 
            this.lbl_nom_ape.AutoSize = true;
            this.lbl_nom_ape.Font = new System.Drawing.Font("Microsoft Tai Le", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_nom_ape.Location = new System.Drawing.Point(28, 134);
            this.lbl_nom_ape.Name = "lbl_nom_ape";
            this.lbl_nom_ape.Size = new System.Drawing.Size(238, 31);
            this.lbl_nom_ape.TabIndex = 32;
            this.lbl_nom_ape.Text = "Nombre y Apellido:";
            // 
            // btn_registrar
            // 
            this.btn_registrar.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_registrar.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_registrar.Location = new System.Drawing.Point(12, 371);
            this.btn_registrar.Name = "btn_registrar";
            this.btn_registrar.Size = new System.Drawing.Size(196, 80);
            this.btn_registrar.TabIndex = 44;
            this.btn_registrar.Text = "Registrar";
            this.btn_registrar.UseVisualStyleBackColor = false;
            this.btn_registrar.Click += new System.EventHandler(this.btn_registrar_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::kiosco.Properties.Resources._111;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Location = new System.Drawing.Point(12, 371);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(54, 79);
            this.pictureBox2.TabIndex = 45;
            this.pictureBox2.TabStop = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(638, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(331, 302);
            this.dataGridView1.TabIndex = 46;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btn_borrar_usuario
            // 
            this.btn_borrar_usuario.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_borrar_usuario.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_borrar_usuario.Location = new System.Drawing.Point(612, 374);
            this.btn_borrar_usuario.Name = "btn_borrar_usuario";
            this.btn_borrar_usuario.Size = new System.Drawing.Size(206, 82);
            this.btn_borrar_usuario.TabIndex = 47;
            this.btn_borrar_usuario.Text = "Borrar Usuario";
            this.btn_borrar_usuario.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_borrar_usuario.UseVisualStyleBackColor = false;
            this.btn_borrar_usuario.Click += new System.EventHandler(this.btn_borrar_usuario_Click);
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackgroundImage = global::kiosco.Properties.Resources._2;
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox3.Location = new System.Drawing.Point(612, 374);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(58, 81);
            this.pictureBox3.TabIndex = 48;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox5.Image = global::kiosco.Properties.Resources.limpieza;
            this.pictureBox5.Location = new System.Drawing.Point(215, 372);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(51, 80);
            this.pictureBox5.TabIndex = 49;
            this.pictureBox5.TabStop = false;
            // 
            // btn_cancelar
            // 
            this.btn_cancelar.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_cancelar.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cancelar.Location = new System.Drawing.Point(215, 371);
            this.btn_cancelar.Name = "btn_cancelar";
            this.btn_cancelar.Size = new System.Drawing.Size(189, 81);
            this.btn_cancelar.TabIndex = 42;
            this.btn_cancelar.Text = "Limpiar";
            this.btn_cancelar.UseVisualStyleBackColor = false;
            this.btn_cancelar.Click += new System.EventHandler(this.btn_cancelar_Click);
            // 
            // txt_dni
            // 
            this.txt_dni.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_dni.Location = new System.Drawing.Point(313, 308);
            this.txt_dni.Name = "txt_dni";
            this.txt_dni.Size = new System.Drawing.Size(183, 32);
            this.txt_dni.TabIndex = 51;
            this.txt_dni.TextChanged += new System.EventHandler(this.txt_dni_TextChanged);
            // 
            // FormRegistro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::kiosco.Properties.Resources.nuevo2;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(969, 468);
            this.Controls.Add(this.txt_dni);
            this.Controls.Add(this.pictureBox5);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.btn_borrar_usuario);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btn_registrar);
            this.Controls.Add(this.btn_cancelar);
            this.Controls.Add(this.lbl_dni);
            this.Controls.Add(this.comboTipos);
            this.Controls.Add(this.txt_confirmar_contrasena);
            this.Controls.Add(this.txt_contrasena);
            this.Controls.Add(this.text_nom_ap);
            this.Controls.Add(this.lbl_confirmar_contrasena);
            this.Controls.Add(this.lbl_contrasena);
            this.Controls.Add(this.tipo_usuario);
            this.Controls.Add(this.lbl_nom_ape);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.btn_salir);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormRegistro";
            this.Text = "FormRegistro";
            this.Load += new System.EventHandler(this.FormRegistro_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Button btn_salir;
        private System.Windows.Forms.Label lbl_dni;
        private System.Windows.Forms.ComboBox comboTipos;
        private System.Windows.Forms.TextBox txt_confirmar_contrasena;
        private System.Windows.Forms.TextBox txt_contrasena;
        private System.Windows.Forms.TextBox text_nom_ap;
        private System.Windows.Forms.Label lbl_confirmar_contrasena;
        private System.Windows.Forms.Label lbl_contrasena;
        private System.Windows.Forms.Label tipo_usuario;
        private System.Windows.Forms.Label lbl_nom_ape;
        private System.Windows.Forms.Button btn_registrar;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btn_borrar_usuario;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Button btn_cancelar;
        private System.Windows.Forms.TextBox txt_dni;
    }
}