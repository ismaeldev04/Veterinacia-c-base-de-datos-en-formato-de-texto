namespace VeterinariaPawsAndClaws
{
    partial class FormVentas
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVentas));
            this.btnBuscarHistorialClinico = new System.Windows.Forms.Button();
            this.precio = new System.Windows.Forms.Label();
            this.lbMotivoVicita = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbDatosDuenio = new System.Windows.Forms.Label();
            this.txtCliente = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtCarnet = new System.Windows.Forms.TextBox();
            this.lbNombre = new System.Windows.Forms.Label();
            this.lbTelefono = new System.Windows.Forms.Label();
            this.lbCI = new System.Windows.Forms.Label();
            this.lblPrecioTotal = new System.Windows.Forms.Label();
            this.lblServicio = new System.Windows.Forms.Label();
            this.txtNombreMascota = new System.Windows.Forms.TextBox();
            this.lbNombreMascota = new System.Windows.Forms.Label();
            this.lbFecha = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chbBanioPeluqueria = new System.Windows.Forms.CheckBox();
            this.chbEstelirizacion = new System.Windows.Forms.CheckBox();
            this.chbVacunacion = new System.Windows.Forms.CheckBox();
            this.chbCuracion = new System.Windows.Forms.CheckBox();
            this.chbConsulta = new System.Windows.Forms.CheckBox();
            this.cbTipoPago = new System.Windows.Forms.ComboBox();
            this.lbTipoPago = new System.Windows.Forms.Label();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtEspecie = new System.Windows.Forms.TextBox();
            this.lblFechaVenta = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblSubTotal = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.btnSalir = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.lblIdHistoriaClinica = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblIdServicio = new System.Windows.Forms.Label();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.lbRutaFoto = new System.Windows.Forms.Label();
            this.btnAgregarDescuento = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.btHistialCliente = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnBuscarHistorialClinico
            // 
            this.btnBuscarHistorialClinico.BackColor = System.Drawing.Color.PowderBlue;
            this.btnBuscarHistorialClinico.Location = new System.Drawing.Point(55, 96);
            this.btnBuscarHistorialClinico.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBuscarHistorialClinico.Name = "btnBuscarHistorialClinico";
            this.btnBuscarHistorialClinico.Size = new System.Drawing.Size(243, 22);
            this.btnBuscarHistorialClinico.TabIndex = 5;
            this.btnBuscarHistorialClinico.Text = "Buscar Historial Clinico";
            this.btnBuscarHistorialClinico.UseVisualStyleBackColor = false;
            this.btnBuscarHistorialClinico.Click += new System.EventHandler(this.btnBuscarHistorialClinico_Click);
            // 
            // precio
            // 
            this.precio.AutoSize = true;
            this.precio.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.precio.Location = new System.Drawing.Point(336, 365);
            this.precio.Name = "precio";
            this.precio.Size = new System.Drawing.Size(88, 15);
            this.precio.TabIndex = 17;
            this.precio.Text = "Precio Total:";
            // 
            // lbMotivoVicita
            // 
            this.lbMotivoVicita.AutoSize = true;
            this.lbMotivoVicita.BackColor = System.Drawing.Color.Violet;
            this.lbMotivoVicita.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMotivoVicita.Location = new System.Drawing.Point(63, 276);
            this.lbMotivoVicita.Name = "lbMotivoVicita";
            this.lbMotivoVicita.Size = new System.Drawing.Size(142, 15);
            this.lbMotivoVicita.TabIndex = 16;
            this.lbMotivoVicita.Text = "Datos de la mascota:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Violet;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(257, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 31);
            this.label1.TabIndex = 21;
            this.label1.Text = "Ventas";
            // 
            // lbDatosDuenio
            // 
            this.lbDatosDuenio.AutoSize = true;
            this.lbDatosDuenio.BackColor = System.Drawing.Color.PaleTurquoise;
            this.lbDatosDuenio.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDatosDuenio.Location = new System.Drawing.Point(52, 157);
            this.lbDatosDuenio.Name = "lbDatosDuenio";
            this.lbDatosDuenio.Size = new System.Drawing.Size(112, 15);
            this.lbDatosDuenio.TabIndex = 1;
            this.lbDatosDuenio.Text = "Datos del dueño";
            // 
            // txtCliente
            // 
            this.txtCliente.Location = new System.Drawing.Point(128, 174);
            this.txtCliente.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCliente.Name = "txtCliente";
            this.txtCliente.Size = new System.Drawing.Size(143, 21);
            this.txtCliente.TabIndex = 7;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(128, 201);
            this.txtTelefono.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(143, 21);
            this.txtTelefono.TabIndex = 8;
            // 
            // txtCarnet
            // 
            this.txtCarnet.Location = new System.Drawing.Point(128, 227);
            this.txtCarnet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCarnet.Name = "txtCarnet";
            this.txtCarnet.Size = new System.Drawing.Size(143, 21);
            this.txtCarnet.TabIndex = 9;
            // 
            // lbNombre
            // 
            this.lbNombre.AutoSize = true;
            this.lbNombre.BackColor = System.Drawing.Color.PaleTurquoise;
            this.lbNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNombre.Location = new System.Drawing.Point(63, 180);
            this.lbNombre.Name = "lbNombre";
            this.lbNombre.Size = new System.Drawing.Size(58, 15);
            this.lbNombre.TabIndex = 13;
            this.lbNombre.Text = "Nombre";
            // 
            // lbTelefono
            // 
            this.lbTelefono.AutoSize = true;
            this.lbTelefono.BackColor = System.Drawing.Color.PaleTurquoise;
            this.lbTelefono.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTelefono.Location = new System.Drawing.Point(63, 204);
            this.lbTelefono.Name = "lbTelefono";
            this.lbTelefono.Size = new System.Drawing.Size(63, 15);
            this.lbTelefono.TabIndex = 14;
            this.lbTelefono.Text = "Telefono";
            // 
            // lbCI
            // 
            this.lbCI.AutoSize = true;
            this.lbCI.BackColor = System.Drawing.Color.PaleTurquoise;
            this.lbCI.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCI.Location = new System.Drawing.Point(63, 224);
            this.lbCI.Name = "lbCI";
            this.lbCI.Size = new System.Drawing.Size(49, 15);
            this.lbCI.TabIndex = 15;
            this.lbCI.Text = "Carnet";
            // 
            // lblPrecioTotal
            // 
            this.lblPrecioTotal.AutoSize = true;
            this.lblPrecioTotal.Location = new System.Drawing.Point(631, 119);
            this.lblPrecioTotal.Name = "lblPrecioTotal";
            this.lblPrecioTotal.Size = new System.Drawing.Size(0, 15);
            this.lblPrecioTotal.TabIndex = 22;
            // 
            // lblServicio
            // 
            this.lblServicio.AutoSize = true;
            this.lblServicio.Location = new System.Drawing.Point(211, 279);
            this.lblServicio.Name = "lblServicio";
            this.lblServicio.Size = new System.Drawing.Size(0, 15);
            this.lblServicio.TabIndex = 23;
            // 
            // txtNombreMascota
            // 
            this.txtNombreMascota.Location = new System.Drawing.Point(135, 293);
            this.txtNombreMascota.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNombreMascota.Name = "txtNombreMascota";
            this.txtNombreMascota.Size = new System.Drawing.Size(175, 21);
            this.txtNombreMascota.TabIndex = 24;
            // 
            // lbNombreMascota
            // 
            this.lbNombreMascota.AutoSize = true;
            this.lbNombreMascota.BackColor = System.Drawing.Color.Violet;
            this.lbNombreMascota.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNombreMascota.Location = new System.Drawing.Point(63, 297);
            this.lbNombreMascota.Name = "lbNombreMascota";
            this.lbNombreMascota.Size = new System.Drawing.Size(58, 15);
            this.lbNombreMascota.TabIndex = 27;
            this.lbNombreMascota.Text = "Nombre";
            // 
            // lbFecha
            // 
            this.lbFecha.AutoSize = true;
            this.lbFecha.BackColor = System.Drawing.Color.Violet;
            this.lbFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFecha.Location = new System.Drawing.Point(340, 95);
            this.lbFecha.Name = "lbFecha";
            this.lbFecha.Size = new System.Drawing.Size(55, 16);
            this.lbFecha.TabIndex = 30;
            this.lbFecha.Text = "Fecha:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(336, 322);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 15);
            this.label2.TabIndex = 31;
            this.label2.Text = "Subtotal:";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.PowderBlue;
            this.groupBox1.Controls.Add(this.chbBanioPeluqueria);
            this.groupBox1.Controls.Add(this.chbEstelirizacion);
            this.groupBox1.Controls.Add(this.chbVacunacion);
            this.groupBox1.Controls.Add(this.chbCuracion);
            this.groupBox1.Controls.Add(this.chbConsulta);
            this.groupBox1.Location = new System.Drawing.Point(331, 157);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(279, 147);
            this.groupBox1.TabIndex = 107;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Servicios realizados:";
            // 
            // chbBanioPeluqueria
            // 
            this.chbBanioPeluqueria.AutoSize = true;
            this.chbBanioPeluqueria.Location = new System.Drawing.Point(13, 114);
            this.chbBanioPeluqueria.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chbBanioPeluqueria.Name = "chbBanioPeluqueria";
            this.chbBanioPeluqueria.Size = new System.Drawing.Size(202, 19);
            this.chbBanioPeluqueria.TabIndex = 4;
            this.chbBanioPeluqueria.Text = "Baño y peluquería = 130Bs.";
            this.chbBanioPeluqueria.UseVisualStyleBackColor = true;
            // 
            // chbEstelirizacion
            // 
            this.chbEstelirizacion.AutoSize = true;
            this.chbEstelirizacion.Location = new System.Drawing.Point(13, 90);
            this.chbEstelirizacion.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chbEstelirizacion.Name = "chbEstelirizacion";
            this.chbEstelirizacion.Size = new System.Drawing.Size(177, 19);
            this.chbEstelirizacion.TabIndex = 3;
            this.chbEstelirizacion.Text = "Esterelización = 120Bs.";
            this.chbEstelirizacion.UseVisualStyleBackColor = true;
            // 
            // chbVacunacion
            // 
            this.chbVacunacion.AutoSize = true;
            this.chbVacunacion.Location = new System.Drawing.Point(13, 67);
            this.chbVacunacion.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chbVacunacion.Name = "chbVacunacion";
            this.chbVacunacion.Size = new System.Drawing.Size(152, 19);
            this.chbVacunacion.TabIndex = 2;
            this.chbVacunacion.Text = "Vacunación = 50Bs.";
            this.chbVacunacion.UseVisualStyleBackColor = true;
            // 
            // chbCuracion
            // 
            this.chbCuracion.AutoSize = true;
            this.chbCuracion.Location = new System.Drawing.Point(13, 43);
            this.chbCuracion.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chbCuracion.Name = "chbCuracion";
            this.chbCuracion.Size = new System.Drawing.Size(135, 19);
            this.chbCuracion.TabIndex = 1;
            this.chbCuracion.Text = "Curación = 50Bs.";
            this.chbCuracion.UseVisualStyleBackColor = true;
            // 
            // chbConsulta
            // 
            this.chbConsulta.AutoSize = true;
            this.chbConsulta.Location = new System.Drawing.Point(13, 20);
            this.chbConsulta.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chbConsulta.Name = "chbConsulta";
            this.chbConsulta.Size = new System.Drawing.Size(134, 19);
            this.chbConsulta.TabIndex = 0;
            this.chbConsulta.Text = "Consulta = 30Bs.";
            this.chbConsulta.UseVisualStyleBackColor = true;
            // 
            // cbTipoPago
            // 
            this.cbTipoPago.FormattingEnabled = true;
            this.cbTipoPago.Items.AddRange(new object[] {
            "Efectivo",
            "Tarjeta de credito o Debito"});
            this.cbTipoPago.Location = new System.Drawing.Point(65, 367);
            this.cbTipoPago.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbTipoPago.Name = "cbTipoPago";
            this.cbTipoPago.Size = new System.Drawing.Size(217, 23);
            this.cbTipoPago.TabIndex = 109;
            // 
            // lbTipoPago
            // 
            this.lbTipoPago.AutoSize = true;
            this.lbTipoPago.BackColor = System.Drawing.Color.Violet;
            this.lbTipoPago.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTipoPago.Location = new System.Drawing.Point(63, 348);
            this.lbTipoPago.Name = "lbTipoPago";
            this.lbTipoPago.Size = new System.Drawing.Size(182, 15);
            this.lbTipoPago.TabIndex = 108;
            this.lbTipoPago.Text = "Seleccione el tipo de pago:";
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.BackColor = System.Drawing.Color.Thistle;
            this.btnRegistrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.Location = new System.Drawing.Point(66, 396);
            this.btnRegistrar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(147, 23);
            this.btnRegistrar.TabIndex = 110;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnImprimir
            // 
            this.btnImprimir.BackColor = System.Drawing.Color.Violet;
            this.btnImprimir.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImprimir.ForeColor = System.Drawing.Color.White;
            this.btnImprimir.Location = new System.Drawing.Point(66, 425);
            this.btnImprimir.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(147, 32);
            this.btnImprimir.TabIndex = 111;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.UseVisualStyleBackColor = false;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Violet;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(63, 322);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 15);
            this.label3.TabIndex = 114;
            this.label3.Text = "Especie";
            // 
            // txtEspecie
            // 
            this.txtEspecie.Location = new System.Drawing.Point(135, 320);
            this.txtEspecie.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtEspecie.Name = "txtEspecie";
            this.txtEspecie.Size = new System.Drawing.Size(175, 21);
            this.txtEspecie.TabIndex = 113;
            // 
            // lblFechaVenta
            // 
            this.lblFechaVenta.AutoSize = true;
            this.lblFechaVenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaVenta.Location = new System.Drawing.Point(415, 97);
            this.lblFechaVenta.Name = "lblFechaVenta";
            this.lblFechaVenta.Size = new System.Drawing.Size(0, 16);
            this.lblFechaVenta.TabIndex = 115;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblSubTotal
            // 
            this.lblSubTotal.AutoSize = true;
            this.lblSubTotal.Location = new System.Drawing.Point(435, 324);
            this.lblSubTotal.Name = "lblSubTotal";
            this.lblSubTotal.Size = new System.Drawing.Size(0, 15);
            this.lblSubTotal.TabIndex = 116;
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(435, 365);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(0, 15);
            this.lblPrecio.TabIndex = 117;
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(454, 409);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(76, 31);
            this.btnSalir.TabIndex = 118;
            this.btnSalir.Text = "SALIR";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(62, 129);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(25, 16);
            this.label4.TabIndex = 119;
            this.label4.Text = "Id:";
            // 
            // lblIdHistoriaClinica
            // 
            this.lblIdHistoriaClinica.AutoSize = true;
            this.lblIdHistoriaClinica.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIdHistoriaClinica.Location = new System.Drawing.Point(99, 130);
            this.lblIdHistoriaClinica.Name = "lblIdHistoriaClinica";
            this.lblIdHistoriaClinica.Size = new System.Drawing.Size(0, 16);
            this.lblIdHistoriaClinica.TabIndex = 120;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(343, 137);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 15);
            this.label5.TabIndex = 121;
            this.label5.Text = "idServicio:";
            // 
            // lblIdServicio
            // 
            this.lblIdServicio.AutoSize = true;
            this.lblIdServicio.Location = new System.Drawing.Point(424, 137);
            this.lblIdServicio.Name = "lblIdServicio";
            this.lblIdServicio.Size = new System.Drawing.Size(0, 15);
            this.lblIdServicio.TabIndex = 122;
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Visible = false;
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // lbRutaFoto
            // 
            this.lbRutaFoto.AutoSize = true;
            this.lbRutaFoto.Location = new System.Drawing.Point(147, 674);
            this.lbRutaFoto.Name = "lbRutaFoto";
            this.lbRutaFoto.Size = new System.Drawing.Size(0, 15);
            this.lbRutaFoto.TabIndex = 123;
            // 
            // btnAgregarDescuento
            // 
            this.btnAgregarDescuento.BackColor = System.Drawing.Color.Thistle;
            this.btnAgregarDescuento.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarDescuento.ForeColor = System.Drawing.Color.White;
            this.btnAgregarDescuento.Location = new System.Drawing.Point(331, 396);
            this.btnAgregarDescuento.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnAgregarDescuento.Name = "btnAgregarDescuento";
            this.btnAgregarDescuento.Size = new System.Drawing.Size(115, 44);
            this.btnAgregarDescuento.TabIndex = 124;
            this.btnAgregarDescuento.Text = "Agregar Descuento";
            this.btnAgregarDescuento.UseVisualStyleBackColor = false;
            this.btnAgregarDescuento.Click += new System.EventHandler(this.btnAgregarDescuento_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(336, 345);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 15);
            this.label6.TabIndex = 125;
            this.label6.Text = "Descuento:";
            // 
            // lblDescuento
            // 
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescuento.Location = new System.Drawing.Point(436, 344);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Size = new System.Drawing.Size(15, 15);
            this.lblDescuento.TabIndex = 126;
            this.lblDescuento.Text = "0";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(496, 322);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(27, 15);
            this.label7.TabIndex = 127;
            this.label7.Text = "Bs.";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(495, 344);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(27, 15);
            this.label8.TabIndex = 128;
            this.label8.Text = "Bs.";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(495, 367);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(27, 15);
            this.label9.TabIndex = 129;
            this.label9.Text = "Bs.";
            // 
            // btHistialCliente
            // 
            this.btHistialCliente.BackColor = System.Drawing.Color.Thistle;
            this.btHistialCliente.Location = new System.Drawing.Point(55, 70);
            this.btHistialCliente.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btHistialCliente.Name = "btHistialCliente";
            this.btHistialCliente.Size = new System.Drawing.Size(243, 22);
            this.btHistialCliente.TabIndex = 130;
            this.btHistialCliente.Text = "Historial de clientes";
            this.btHistialCliente.UseVisualStyleBackColor = false;
            this.btHistialCliente.Click += new System.EventHandler(this.btHistialCliente_Click);
            // 
            // FormVentas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::VeterinariaPawsAndClaws.Properties.Resources._1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(617, 472);
            this.Controls.Add(this.btHistialCliente);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lblDescuento);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnAgregarDescuento);
            this.Controls.Add(this.lbRutaFoto);
            this.Controls.Add(this.lblIdServicio);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblIdHistoriaClinica);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.lblPrecio);
            this.Controls.Add(this.lblSubTotal);
            this.Controls.Add(this.lblFechaVenta);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtEspecie);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.cbTipoPago);
            this.Controls.Add(this.lbTipoPago);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbFecha);
            this.Controls.Add(this.lbNombreMascota);
            this.Controls.Add(this.txtNombreMascota);
            this.Controls.Add(this.lblServicio);
            this.Controls.Add(this.lblPrecioTotal);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.precio);
            this.Controls.Add(this.lbMotivoVicita);
            this.Controls.Add(this.lbCI);
            this.Controls.Add(this.lbTelefono);
            this.Controls.Add(this.lbNombre);
            this.Controls.Add(this.txtCarnet);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.txtCliente);
            this.Controls.Add(this.btnBuscarHistorialClinico);
            this.Controls.Add(this.lbDatosDuenio);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximumSize = new System.Drawing.Size(633, 511);
            this.MinimumSize = new System.Drawing.Size(633, 511);
            this.Name = "FormVentas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ventas";
            this.Load += new System.EventHandler(this.FormVentas_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormVentas_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnBuscarHistorialClinico;
        private System.Windows.Forms.Label precio;
        private System.Windows.Forms.Label lbMotivoVicita;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbDatosDuenio;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.TextBox txtCarnet;
        private System.Windows.Forms.Label lbNombre;
        private System.Windows.Forms.Label lbTelefono;
        private System.Windows.Forms.Label lbCI;
        private System.Windows.Forms.Label lblPrecioTotal;
        private System.Windows.Forms.Label lblServicio;
        private System.Windows.Forms.TextBox txtNombreMascota;
        private System.Windows.Forms.Label lbNombreMascota;
        private System.Windows.Forms.Label lbFecha;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chbBanioPeluqueria;
        private System.Windows.Forms.CheckBox chbEstelirizacion;
        private System.Windows.Forms.CheckBox chbVacunacion;
        private System.Windows.Forms.CheckBox chbCuracion;
        private System.Windows.Forms.CheckBox chbConsulta;
        private System.Windows.Forms.ComboBox cbTipoPago;
        private System.Windows.Forms.Label lbTipoPago;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtEspecie;
        private System.Windows.Forms.Label lblFechaVenta;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblSubTotal;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblIdHistoriaClinica;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblIdServicio;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.Label lbRutaFoto;
        private System.Windows.Forms.Button btnAgregarDescuento;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btHistialCliente;
    }
}