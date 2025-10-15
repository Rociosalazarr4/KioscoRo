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
            this.btn_salir = new System.Windows.Forms.Button();
            this.btn_compras = new System.Windows.Forms.Button();
            this.btn_productos = new System.Windows.Forms.Button();
            this.btn_ventas = new System.Windows.Forms.Button();
            this.btn_cliente = new System.Windows.Forms.Button();
            this.btn_proveedor = new System.Windows.Forms.Button();
            this.btn_responsable = new System.Windows.Forms.Button();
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
            this.btn_compras.Font = new System.Drawing.Font("Microsoft Tai Le", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_compras.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_compras.Location = new System.Drawing.Point(403, 283);
            this.btn_compras.Name = "btn_compras";
            this.btn_compras.Size = new System.Drawing.Size(220, 75);
            this.btn_compras.TabIndex = 20;
            this.btn_compras.Text = "Compras";
            this.btn_compras.UseVisualStyleBackColor = false;
            // 
            // btn_productos
            // 
            this.btn_productos.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_productos.Font = new System.Drawing.Font("Microsoft Tai Le", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_productos.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_productos.Location = new System.Drawing.Point(69, 282);
            this.btn_productos.Name = "btn_productos";
            this.btn_productos.Size = new System.Drawing.Size(220, 75);
            this.btn_productos.TabIndex = 19;
            this.btn_productos.Text = "Productos";
            this.btn_productos.UseVisualStyleBackColor = false;
            // 
            // btn_ventas
            // 
            this.btn_ventas.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_ventas.Font = new System.Drawing.Font("Microsoft Tai Le", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ventas.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_ventas.Location = new System.Drawing.Point(403, 201);
            this.btn_ventas.Name = "btn_ventas";
            this.btn_ventas.Size = new System.Drawing.Size(220, 75);
            this.btn_ventas.TabIndex = 18;
            this.btn_ventas.Text = "Ventas";
            this.btn_ventas.UseVisualStyleBackColor = false;
            // 
            // btn_cliente
            // 
            this.btn_cliente.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_cliente.Font = new System.Drawing.Font("Microsoft Tai Le", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cliente.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_cliente.Location = new System.Drawing.Point(69, 201);
            this.btn_cliente.Name = "btn_cliente";
            this.btn_cliente.Size = new System.Drawing.Size(220, 75);
            this.btn_cliente.TabIndex = 17;
            this.btn_cliente.Text = "Cliente";
            this.btn_cliente.UseVisualStyleBackColor = false;
            // 
            // btn_proveedor
            // 
            this.btn_proveedor.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_proveedor.Font = new System.Drawing.Font("Microsoft Tai Le", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_proveedor.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_proveedor.Location = new System.Drawing.Point(403, 120);
            this.btn_proveedor.Name = "btn_proveedor";
            this.btn_proveedor.Size = new System.Drawing.Size(220, 75);
            this.btn_proveedor.TabIndex = 16;
            this.btn_proveedor.Text = "Proveedor";
            this.btn_proveedor.UseVisualStyleBackColor = false;
            // 
            // btn_responsable
            // 
            this.btn_responsable.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_responsable.Font = new System.Drawing.Font("Microsoft Tai Le", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_responsable.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_responsable.Location = new System.Drawing.Point(69, 120);
            this.btn_responsable.Name = "btn_responsable";
            this.btn_responsable.Size = new System.Drawing.Size(220, 75);
            this.btn_responsable.TabIndex = 15;
            this.btn_responsable.Text = "Responsable";
            this.btn_responsable.UseVisualStyleBackColor = false;
            this.btn_responsable.Click += new System.EventHandler(this.btn_responsable_Click);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::kiosco.Properties.Resources._60;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(880, 450);
            this.Controls.Add(this.btn_salir);
            this.Controls.Add(this.btn_compras);
            this.Controls.Add(this.btn_productos);
            this.Controls.Add(this.btn_ventas);
            this.Controls.Add(this.btn_cliente);
            this.Controls.Add(this.btn_proveedor);
            this.Controls.Add(this.btn_responsable);
            this.DoubleBuffered = true;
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
        private System.Windows.Forms.Button btn_responsable;
    }
}