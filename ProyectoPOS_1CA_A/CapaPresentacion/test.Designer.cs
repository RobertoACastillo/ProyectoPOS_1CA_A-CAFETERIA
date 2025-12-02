namespace ProyectoPOS_1CA_A.CapaPresentacion
{
    partial class test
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
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnProbarPagos = new System.Windows.Forms.Button();
            this.btnProbarClientes = new System.Windows.Forms.Button();
            this.btnProbarStock = new System.Windows.Forms.Button();
            this.btnValidarVenta = new System.Windows.Forms.Button();
            this.btnProbarVentaTransaccional = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(577, 66);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(211, 77);
            this.btnCerrar.TabIndex = 0;
            this.btnCerrar.Text = "cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnProbarPagos
            // 
            this.btnProbarPagos.Location = new System.Drawing.Point(360, 66);
            this.btnProbarPagos.Name = "btnProbarPagos";
            this.btnProbarPagos.Size = new System.Drawing.Size(211, 77);
            this.btnProbarPagos.TabIndex = 1;
            this.btnProbarPagos.Text = "Probar Pagos";
            this.btnProbarPagos.UseVisualStyleBackColor = true;
            this.btnProbarPagos.Click += new System.EventHandler(this.btnProbarPagos_Click);
            // 
            // btnProbarClientes
            // 
            this.btnProbarClientes.Location = new System.Drawing.Point(143, 66);
            this.btnProbarClientes.Name = "btnProbarClientes";
            this.btnProbarClientes.Size = new System.Drawing.Size(211, 77);
            this.btnProbarClientes.TabIndex = 2;
            this.btnProbarClientes.Text = "Clientes Activos";
            this.btnProbarClientes.UseVisualStyleBackColor = true;
            this.btnProbarClientes.Click += new System.EventHandler(this.btnProbarClientes_Click);
            // 
            // btnProbarStock
            // 
            this.btnProbarStock.Location = new System.Drawing.Point(12, 186);
            this.btnProbarStock.Name = "btnProbarStock";
            this.btnProbarStock.Size = new System.Drawing.Size(211, 77);
            this.btnProbarStock.TabIndex = 3;
            this.btnProbarStock.Text = "Stock";
            this.btnProbarStock.UseVisualStyleBackColor = true;
            this.btnProbarStock.Click += new System.EventHandler(this.btnProbarStock_Click);
            // 
            // btnValidarVenta
            // 
            this.btnValidarVenta.Location = new System.Drawing.Point(251, 186);
            this.btnValidarVenta.Name = "btnValidarVenta";
            this.btnValidarVenta.Size = new System.Drawing.Size(211, 77);
            this.btnValidarVenta.TabIndex = 4;
            this.btnValidarVenta.Text = "Validar Venta";
            this.btnValidarVenta.UseVisualStyleBackColor = true;
            this.btnValidarVenta.Click += new System.EventHandler(this.btnValidarVenta_Click);
            // 
            // btnProbarVentaTransaccional
            // 
            this.btnProbarVentaTransaccional.Location = new System.Drawing.Point(512, 186);
            this.btnProbarVentaTransaccional.Name = "btnProbarVentaTransaccional";
            this.btnProbarVentaTransaccional.Size = new System.Drawing.Size(211, 77);
            this.btnProbarVentaTransaccional.TabIndex = 5;
            this.btnProbarVentaTransaccional.Text = "Prueba de venta rapida";
            this.btnProbarVentaTransaccional.UseVisualStyleBackColor = true;
            this.btnProbarVentaTransaccional.Click += new System.EventHandler(this.btnProbarVentaTransaccional_Click);
            // 
            // test
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnProbarVentaTransaccional);
            this.Controls.Add(this.btnValidarVenta);
            this.Controls.Add(this.btnProbarStock);
            this.Controls.Add(this.btnProbarClientes);
            this.Controls.Add(this.btnProbarPagos);
            this.Controls.Add(this.btnCerrar);
            this.Name = "test";
            this.Text = "test";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnProbarPagos;
        private System.Windows.Forms.Button btnProbarClientes;
        private System.Windows.Forms.Button btnProbarStock;
        private System.Windows.Forms.Button btnValidarVenta;
        private System.Windows.Forms.Button btnProbarVentaTransaccional;
    }
}