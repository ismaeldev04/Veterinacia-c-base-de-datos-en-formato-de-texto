namespace VeterinariaPawsAndClaws
{
    partial class FormNuevoCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormNuevoCliente));
            this.btRegistrar = new System.Windows.Forms.Button();
            this.txtCliente = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtCarnet = new System.Windows.Forms.TextBox();
            this.lbCarnet = new System.Windows.Forms.Label();
            this.lbNumeroTel = new System.Windows.Forms.Label();
            this.lbDueño = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btRegistrar
            // 
            this.btRegistrar.BackColor = System.Drawing.Color.Thistle;
            this.btRegistrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btRegistrar.Location = new System.Drawing.Point(22, 228);
            this.btRegistrar.Margin = new System.Windows.Forms.Padding(2);
            this.btRegistrar.Name = "btRegistrar";
            this.btRegistrar.Size = new System.Drawing.Size(94, 30);
            this.btRegistrar.TabIndex = 56;
            this.btRegistrar.Text = "Registrar";
            this.btRegistrar.UseVisualStyleBackColor = false;
            this.btRegistrar.Click += new System.EventHandler(this.btRegistrar_Click);
            // 
            // txtCliente
            // 
            this.txtCliente.Location = new System.Drawing.Point(22, 76);
            this.txtCliente.Margin = new System.Windows.Forms.Padding(2);
            this.txtCliente.Name = "txtCliente";
            this.txtCliente.Size = new System.Drawing.Size(222, 20);
            this.txtCliente.TabIndex = 55;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(22, 140);
            this.txtTelefono.Margin = new System.Windows.Forms.Padding(2);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(222, 20);
            this.txtTelefono.TabIndex = 54;
            // 
            // txtCarnet
            // 
            this.txtCarnet.Location = new System.Drawing.Point(22, 198);
            this.txtCarnet.Margin = new System.Windows.Forms.Padding(2);
            this.txtCarnet.Name = "txtCarnet";
            this.txtCarnet.Size = new System.Drawing.Size(222, 20);
            this.txtCarnet.TabIndex = 53;
            // 
            // lbCarnet
            // 
            this.lbCarnet.AutoSize = true;
            this.lbCarnet.BackColor = System.Drawing.Color.Pink;
            this.lbCarnet.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCarnet.Location = new System.Drawing.Point(20, 172);
            this.lbCarnet.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbCarnet.Name = "lbCarnet";
            this.lbCarnet.Size = new System.Drawing.Size(37, 16);
            this.lbCarnet.TabIndex = 52;
            this.lbCarnet.Text = "NIT:";
            // 
            // lbNumeroTel
            // 
            this.lbNumeroTel.AutoSize = true;
            this.lbNumeroTel.BackColor = System.Drawing.Color.Pink;
            this.lbNumeroTel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNumeroTel.Location = new System.Drawing.Point(20, 113);
            this.lbNumeroTel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbNumeroTel.Name = "lbNumeroTel";
            this.lbNumeroTel.Size = new System.Drawing.Size(148, 16);
            this.lbNumeroTel.TabIndex = 51;
            this.lbNumeroTel.Text = "Numero de telefono:";
            // 
            // lbDueño
            // 
            this.lbDueño.AutoSize = true;
            this.lbDueño.BackColor = System.Drawing.Color.Pink;
            this.lbDueño.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDueño.Location = new System.Drawing.Point(20, 50);
            this.lbDueño.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbDueño.Name = "lbDueño";
            this.lbDueño.Size = new System.Drawing.Size(56, 16);
            this.lbDueño.TabIndex = 50;
            this.lbDueño.Text = "Cliente";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.PaleTurquoise;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(68, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 20);
            this.label1.TabIndex = 57;
            this.label1.Text = "Nuevo Cliente";
            // 
            // FormNuevoCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::VeterinariaPawsAndClaws.Properties.Resources.Capture;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(281, 274);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btRegistrar);
            this.Controls.Add(this.txtCliente);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.txtCarnet);
            this.Controls.Add(this.lbCarnet);
            this.Controls.Add(this.lbNumeroTel);
            this.Controls.Add(this.lbDueño);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximumSize = new System.Drawing.Size(297, 313);
            this.MinimumSize = new System.Drawing.Size(297, 313);
            this.Name = "FormNuevoCliente";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nuevo cliente";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btRegistrar;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.TextBox txtCarnet;
        private System.Windows.Forms.Label lbCarnet;
        private System.Windows.Forms.Label lbNumeroTel;
        private System.Windows.Forms.Label lbDueño;
        private System.Windows.Forms.Label label1;
    }
}