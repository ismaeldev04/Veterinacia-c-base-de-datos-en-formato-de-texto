namespace VeterinariaPawsAndClaws
{
    partial class Form11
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form11));
            this.lbCriterioCliente = new System.Windows.Forms.Label();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.txtCriterio = new System.Windows.Forms.TextBox();
            this.lvHistorialClinico = new System.Windows.Forms.ListView();
            this.SuspendLayout();
            // 
            // lbCriterioCliente
            // 
            this.lbCriterioCliente.AutoSize = true;
            this.lbCriterioCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCriterioCliente.Location = new System.Drawing.Point(14, 9);
            this.lbCriterioCliente.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbCriterioCliente.Name = "lbCriterioCliente";
            this.lbCriterioCliente.Size = new System.Drawing.Size(372, 25);
            this.lbCriterioCliente.TabIndex = 64;
            this.lbCriterioCliente.Text = "Buscar historial clinico por criterio";
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnBuscar.Location = new System.Drawing.Point(330, 50);
            this.btnBuscar.Margin = new System.Windows.Forms.Padding(2);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(56, 26);
            this.btnBuscar.TabIndex = 63;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            // 
            // txtCriterio
            // 
            this.txtCriterio.Location = new System.Drawing.Point(9, 50);
            this.txtCriterio.Margin = new System.Windows.Forms.Padding(2);
            this.txtCriterio.Name = "txtCriterio";
            this.txtCriterio.Size = new System.Drawing.Size(318, 20);
            this.txtCriterio.TabIndex = 62;
            // 
            // lvHistorialClinico
            // 
            this.lvHistorialClinico.HideSelection = false;
            this.lvHistorialClinico.Location = new System.Drawing.Point(9, 80);
            this.lvHistorialClinico.Margin = new System.Windows.Forms.Padding(2);
            this.lvHistorialClinico.Name = "lvHistorialClinico";
            this.lvHistorialClinico.Size = new System.Drawing.Size(380, 208);
            this.lvHistorialClinico.TabIndex = 61;
            this.lvHistorialClinico.UseCompatibleStateImageBehavior = false;
            // 
            // Form11
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(395, 295);
            this.Controls.Add(this.lbCriterioCliente);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.txtCriterio);
            this.Controls.Add(this.lvHistorialClinico);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximumSize = new System.Drawing.Size(411, 334);
            this.MinimumSize = new System.Drawing.Size(411, 334);
            this.Name = "Form11";
            this.Text = "Historial";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbCriterioCliente;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox txtCriterio;
        private System.Windows.Forms.ListView lvHistorialClinico;
    }
}