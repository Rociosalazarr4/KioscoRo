namespace kiosco
{
    partial class FormPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            this.btn_salir = new System.Windows.Forms.Button();
            this.btn_compras = new System.Windows.Forms.Button();
            this.btn_productos = new System.Windows.Forms.Button();
            this.btn_ventas = new System.Windows.Forms.Button();
            this.btn_cliente = new System.Windows.Forms.Button();
            this.btn_proveedor = new System.Windows.Forms.Button();
            this.btn_usuario = new System.Windows.Forms.Button();
            this.consulta_ct = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_salir
            // 
            this.btn_salir.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btn_salir.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_salir.Location = new System.Drawing.Point(270, 364);
            this.btn_salir.Name = "btn_salir";
            this.btn_salir.Size = new System.Drawing.Size(205, 63);
            this.btn_salir.TabIndex = 21;
            this.btn_salir.Text = "Salir";
            this.btn_salir.UseVisualStyleBackColor = false;
            this.btn_salir.Click += new System.EventHandler(this.btn_salir_Click);
            // 
            // btn_compras
            // 
            this.btn_compras.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_compras.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_compras.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_compras.Location = new System.Drawing.Point(222, 228);
            this.btn_compras.Name = "btn_compras";
            this.btn_compras.Size = new System.Drawing.Size(213, 47);
            this.btn_compras.TabIndex = 20;
            this.btn_compras.Text = "Compras";
            this.btn_compras.UseVisualStyleBackColor = false;
            this.btn_compras.Click += new System.EventHandler(this.btn_compras_Click);
            // 
            // btn_productos
            // 
            this.btn_productos.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_productos.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_productos.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_productos.Location = new System.Drawing.Point(13, 226);
            this.btn_productos.Name = "btn_productos";
            this.btn_productos.Size = new System.Drawing.Size(203, 49);
            this.btn_productos.TabIndex = 19;
            this.btn_productos.Text = "Productos";
            this.btn_productos.UseVisualStyleBackColor = false;
            this.btn_productos.Click += new System.EventHandler(this.btn_productos_Click);
            // 
            // btn_ventas
            // 
            this.btn_ventas.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_ventas.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ventas.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_ventas.Location = new System.Drawing.Point(222, 119);
            this.btn_ventas.Name = "btn_ventas";
            this.btn_ventas.Size = new System.Drawing.Size(213, 48);
            this.btn_ventas.TabIndex = 18;
            this.btn_ventas.Text = "Ventas";
            this.btn_ventas.UseVisualStyleBackColor = false;
            this.btn_ventas.Click += new System.EventHandler(this.btn_ventas_Click);
            // 
            // btn_cliente
            // 
            this.btn_cliente.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_cliente.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cliente.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_cliente.Location = new System.Drawing.Point(13, 173);
            this.btn_cliente.Name = "btn_cliente";
            this.btn_cliente.Size = new System.Drawing.Size(203, 47);
            this.btn_cliente.TabIndex = 17;
            this.btn_cliente.Text = "Cliente";
            this.btn_cliente.UseVisualStyleBackColor = false;
            this.btn_cliente.Click += new System.EventHandler(this.btn_cliente_Click);
            // 
            // btn_proveedor
            // 
            this.btn_proveedor.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_proveedor.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_proveedor.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_proveedor.Location = new System.Drawing.Point(13, 282);
            this.btn_proveedor.Name = "btn_proveedor";
            this.btn_proveedor.Size = new System.Drawing.Size(203, 54);
            this.btn_proveedor.TabIndex = 16;
            this.btn_proveedor.Text = "Proveedor";
            this.btn_proveedor.UseVisualStyleBackColor = false;
            this.btn_proveedor.Click += new System.EventHandler(this.btn_proveedor_Click);
            // 
            // btn_usuario
            // 
            this.btn_usuario.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_usuario.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_usuario.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_usuario.Location = new System.Drawing.Point(13, 119);
            this.btn_usuario.Name = "btn_usuario";
            this.btn_usuario.Size = new System.Drawing.Size(203, 48);
            this.btn_usuario.TabIndex = 15;
            this.btn_usuario.Text = "Usuario";
            this.btn_usuario.UseVisualStyleBackColor = false;
            this.btn_usuario.Click += new System.EventHandler(this.btn_usuario_Click);
            // 
            // consulta_ct
            // 
            this.consulta_ct.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.consulta_ct.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.consulta_ct.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.consulta_ct.Location = new System.Drawing.Point(222, 173);
            this.consulta_ct.Name = "consulta_ct";
            this.consulta_ct.Size = new System.Drawing.Size(213, 47);
            this.consulta_ct.TabIndex = 22;
            this.consulta_ct.Text = "Consulta_ct";
            this.consulta_ct.UseVisualStyleBackColor = false;
            this.consulta_ct.Click += new System.EventHandler(this.consulta_ct_Click);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::kiosco.Properties.Resources.nuevo1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(880, 450);
            this.Controls.Add(this.consulta_ct);
            this.Controls.Add(this.btn_salir);
            this.Controls.Add(this.btn_compras);
            this.Controls.Add(this.btn_productos);
            this.Controls.Add(this.btn_ventas);
            this.Controls.Add(this.btn_cliente);
            this.Controls.Add(this.btn_proveedor);
            this.Controls.Add(this.btn_usuario);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormPrincipal";
            this.Text = "FormPrincipal";
            this.Load += new System.EventHandler(this.FormPrincipal_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_salir;
        private System.Windows.Forms.Button btn_compras;
        private System.Windows.Forms.Button btn_productos;
        private System.Windows.Forms.Button btn_ventas;
        private System.Windows.Forms.Button btn_cliente;
        private System.Windows.Forms.Button btn_proveedor;
        private System.Windows.Forms.Button btn_usuario;
        private System.Windows.Forms.Button consulta_ct;
    }
}