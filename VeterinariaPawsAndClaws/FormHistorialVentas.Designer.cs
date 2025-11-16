namespace VeterinariaPawsAndClaws
{
    partial class FormHistorialVentas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormHistorialVentas));
            this.lvHistorialVentas = new System.Windows.Forms.ListView();
            this.btSalir = new System.Windows.Forms.Button();
            this.lbHistorialVentas = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lvHistorialVentas
            // 
            this.lvHistorialVentas.HideSelection = false;
            this.lvHistorialVentas.Location = new System.Drawing.Point(9, 70);
            this.lvHistorialVentas.Margin = new System.Windows.Forms.Padding(2);
            this.lvHistorialVentas.Name = "lvHistorialVentas";
            this.lvHistorialVentas.Size = new System.Drawing.Size(573, 236);
            this.lvHistorialVentas.TabIndex = 0;
            this.lvHistorialVentas.UseCompatibleStateImageBehavior = false;
            this.lvHistorialVentas.DoubleClick += new System.EventHandler(this.lvHistorialVentas_DoubleClick);
            // 
            // btSalir
            // 
            this.btSalir.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSalir.Location = new System.Drawing.Point(496, 325);
            this.btSalir.Margin = new System.Windows.Forms.Padding(2);
            this.btSalir.Name = "btSalir";
            this.btSalir.Size = new System.Drawing.Size(85, 31);
            this.btSalir.TabIndex = 2;
            this.btSalir.Text = "Salir";
            this.btSalir.UseVisualStyleBackColor = false;
            this.btSalir.Click += new System.EventHandler(this.btSalir_Click);
            // 
            // lbHistorialVentas
            // 
            this.lbHistorialVentas.AutoSize = true;
            this.lbHistorialVentas.BackColor = System.Drawing.Color.Thistle;
            this.lbHistorialVentas.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHistorialVentas.Location = new System.Drawing.Point(168, 25);
            this.lbHistorialVentas.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbHistorialVentas.Name = "lbHistorialVentas";
            this.lbHistorialVentas.Size = new System.Drawing.Size(209, 25);
            this.lbHistorialVentas.TabIndex = 3;
            this.lbHistorialVentas.Text = "Historial de ventas";
            // 
            // FormHistorialVentas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.lbHistorialVentas);
            this.Controls.Add(this.btSalir);
            this.Controls.Add(this.lvHistorialVentas);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximumSize = new System.Drawing.Size(616, 405);
            this.MinimumSize = new System.Drawing.Size(616, 405);
            this.Name = "FormHistorialVentas";
            this.Text = "FormHistorialVentas";
            this.Load += new System.EventHandler(this.FormHistorialVentas_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvHistorialVentas;
        private System.Windows.Forms.Button btSalir;
        private System.Windows.Forms.Label lbHistorialVentas;
    }
}