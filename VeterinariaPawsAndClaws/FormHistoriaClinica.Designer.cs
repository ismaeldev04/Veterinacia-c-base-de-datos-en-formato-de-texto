namespace VeterinariaPawsAndClaws
{
    partial class FormHistoriaClinica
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormHistoriaClinica));
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lbDescripcion = new System.Windows.Forms.Label();
            this.btnCargarImagen = new System.Windows.Forms.Button();
            this.lbFoto = new System.Windows.Forms.Label();
            this.pbMascota = new System.Windows.Forms.PictureBox();
            this.lbGenero = new System.Windows.Forms.Label();
            this.cbGenero = new System.Windows.Forms.ComboBox();
            this.lbEspecie = new System.Windows.Forms.Label();
            this.cbEspecie = new System.Windows.Forms.ComboBox();
            this.txtMascota = new System.Windows.Forms.TextBox();
            this.txtRaza = new System.Windows.Forms.TextBox();
            this.txtEdad = new System.Windows.Forms.TextBox();
            this.lbEdad = new System.Windows.Forms.Label();
            this.lbRaza = new System.Windows.Forms.Label();
            this.lbMascota = new System.Windows.Forms.Label();
            this.txtCliente = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtCarnet = new System.Windows.Forms.TextBox();
            this.lbCarnet = new System.Windows.Forms.Label();
            this.lbNumeroTel = new System.Windows.Forms.Label();
            this.lbDueño = new System.Windows.Forms.Label();
            this.pbDatosMascota = new System.Windows.Forms.PictureBox();
            this.pbHumano = new System.Windows.Forms.PictureBox();
            this.lbDatosMascotas = new System.Windows.Forms.Label();
            this.lbDatosDueño = new System.Windows.Forms.Label();
            this.txtCriterio = new System.Windows.Forms.TextBox();
            this.lvHistoriaClinica = new System.Windows.Forms.ListView();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.txtDiagnostico = new System.Windows.Forms.TextBox();
            this.lbDiagnostico = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbRutaImagenMascota = new System.Windows.Forms.Label();
            this.raza = new System.Windows.Forms.Label();
            this.txtPeso = new System.Windows.Forms.TextBox();
            this.btnAgregarServicio = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)(this.pbMascota)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDatosMascota)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHumano)).BeginInit();
            this.SuspendLayout();
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Location = new System.Drawing.Point(694, 356);
            this.txtDescripcion.Margin = new System.Windows.Forms.Padding(2);
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(213, 20);
            this.txtDescripcion.TabIndex = 93;
            // 
            // lbDescripcion
            // 
            this.lbDescripcion.AutoSize = true;
            this.lbDescripcion.BackColor = System.Drawing.Color.PaleTurquoise;
            this.lbDescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDescripcion.Location = new System.Drawing.Point(692, 339);
            this.lbDescripcion.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbDescripcion.Name = "lbDescripcion";
            this.lbDescripcion.Size = new System.Drawing.Size(135, 16);
            this.lbDescripcion.TabIndex = 92;
            this.lbDescripcion.Text = "Brebe descripcion";
            // 
            // btnCargarImagen
            // 
            this.btnCargarImagen.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btnCargarImagen.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCargarImagen.Location = new System.Drawing.Point(575, 331);
            this.btnCargarImagen.Margin = new System.Windows.Forms.Padding(2);
            this.btnCargarImagen.Name = "btnCargarImagen";
            this.btnCargarImagen.Size = new System.Drawing.Size(62, 32);
            this.btnCargarImagen.TabIndex = 83;
            this.btnCargarImagen.Text = "Cargar ";
            this.btnCargarImagen.UseVisualStyleBackColor = false;
            this.btnCargarImagen.Click += new System.EventHandler(this.btnCargarImagen_Click);
            // 
            // lbFoto
            // 
            this.lbFoto.AutoSize = true;
            this.lbFoto.BackColor = System.Drawing.Color.Violet;
            this.lbFoto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFoto.Location = new System.Drawing.Point(460, 271);
            this.lbFoto.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbFoto.Name = "lbFoto";
            this.lbFoto.Size = new System.Drawing.Size(145, 16);
            this.lbFoto.TabIndex = 82;
            this.lbFoto.Text = "Foto de la mascota:";
            // 
            // pbMascota
            // 
            this.pbMascota.BackColor = System.Drawing.Color.Transparent;
            this.pbMascota.Image = ((System.Drawing.Image)(resources.GetObject("pbMascota.Image")));
            this.pbMascota.Location = new System.Drawing.Point(476, 301);
            this.pbMascota.Margin = new System.Windows.Forms.Padding(2);
            this.pbMascota.Name = "pbMascota";
            this.pbMascota.Size = new System.Drawing.Size(94, 75);
            this.pbMascota.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbMascota.TabIndex = 81;
            this.pbMascota.TabStop = false;
            // 
            // lbGenero
            // 
            this.lbGenero.AutoSize = true;
            this.lbGenero.BackColor = System.Drawing.Color.PaleTurquoise;
            this.lbGenero.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGenero.Location = new System.Drawing.Point(692, 256);
            this.lbGenero.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbGenero.Name = "lbGenero";
            this.lbGenero.Size = new System.Drawing.Size(63, 16);
            this.lbGenero.TabIndex = 80;
            this.lbGenero.Text = "Genero:";
            // 
            // cbGenero
            // 
            this.cbGenero.FormattingEnabled = true;
            this.cbGenero.Items.AddRange(new object[] {
            "Macho",
            "Hembra"});
            this.cbGenero.Location = new System.Drawing.Point(694, 271);
            this.cbGenero.Margin = new System.Windows.Forms.Padding(2);
            this.cbGenero.Name = "cbGenero";
            this.cbGenero.Size = new System.Drawing.Size(213, 21);
            this.cbGenero.TabIndex = 79;
            // 
            // lbEspecie
            // 
            this.lbEspecie.AutoSize = true;
            this.lbEspecie.BackColor = System.Drawing.Color.PaleTurquoise;
            this.lbEspecie.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbEspecie.Location = new System.Drawing.Point(692, 145);
            this.lbEspecie.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbEspecie.Name = "lbEspecie";
            this.lbEspecie.Size = new System.Drawing.Size(69, 16);
            this.lbEspecie.TabIndex = 78;
            this.lbEspecie.Text = "Especie:";
            // 
            // cbEspecie
            // 
            this.cbEspecie.FormattingEnabled = true;
            this.cbEspecie.Items.AddRange(new object[] {
            "Rutera",
            "Montain"});
            this.cbEspecie.Location = new System.Drawing.Point(694, 161);
            this.cbEspecie.Margin = new System.Windows.Forms.Padding(2);
            this.cbEspecie.Name = "cbEspecie";
            this.cbEspecie.Size = new System.Drawing.Size(213, 21);
            this.cbEspecie.TabIndex = 77;
            // 
            // txtMascota
            // 
            this.txtMascota.Location = new System.Drawing.Point(694, 127);
            this.txtMascota.Margin = new System.Windows.Forms.Padding(2);
            this.txtMascota.Name = "txtMascota";
            this.txtMascota.Size = new System.Drawing.Size(213, 20);
            this.txtMascota.TabIndex = 76;
            // 
            // txtRaza
            // 
            this.txtRaza.Location = new System.Drawing.Point(694, 199);
            this.txtRaza.Margin = new System.Windows.Forms.Padding(2);
            this.txtRaza.Name = "txtRaza";
            this.txtRaza.Size = new System.Drawing.Size(213, 20);
            this.txtRaza.TabIndex = 75;
            // 
            // txtEdad
            // 
            this.txtEdad.Location = new System.Drawing.Point(694, 236);
            this.txtEdad.Margin = new System.Windows.Forms.Padding(2);
            this.txtEdad.Name = "txtEdad";
            this.txtEdad.Size = new System.Drawing.Size(213, 20);
            this.txtEdad.TabIndex = 74;
            // 
            // lbEdad
            // 
            this.lbEdad.AutoSize = true;
            this.lbEdad.BackColor = System.Drawing.Color.PaleTurquoise;
            this.lbEdad.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbEdad.Location = new System.Drawing.Point(692, 220);
            this.lbEdad.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbEdad.Name = "lbEdad";
            this.lbEdad.Size = new System.Drawing.Size(49, 16);
            this.lbEdad.TabIndex = 73;
            this.lbEdad.Text = "Edad:";
            // 
            // lbRaza
            // 
            this.lbRaza.AutoSize = true;
            this.lbRaza.BackColor = System.Drawing.Color.PaleTurquoise;
            this.lbRaza.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRaza.Location = new System.Drawing.Point(692, 184);
            this.lbRaza.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbRaza.Name = "lbRaza";
            this.lbRaza.Size = new System.Drawing.Size(48, 16);
            this.lbRaza.TabIndex = 72;
            this.lbRaza.Text = "Raza:";
            // 
            // lbMascota
            // 
            this.lbMascota.AutoSize = true;
            this.lbMascota.BackColor = System.Drawing.Color.PaleTurquoise;
            this.lbMascota.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMascota.Location = new System.Drawing.Point(692, 111);
            this.lbMascota.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbMascota.Name = "lbMascota";
            this.lbMascota.Size = new System.Drawing.Size(156, 16);
            this.lbMascota.TabIndex = 71;
            this.lbMascota.Text = "Nombre de el animal:";
            // 
            // txtCliente
            // 
            this.txtCliente.Location = new System.Drawing.Point(460, 112);
            this.txtCliente.Margin = new System.Windows.Forms.Padding(2);
            this.txtCliente.Name = "txtCliente";
            this.txtCliente.Size = new System.Drawing.Size(222, 20);
            this.txtCliente.TabIndex = 70;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(460, 154);
            this.txtTelefono.Margin = new System.Windows.Forms.Padding(2);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(222, 20);
            this.txtTelefono.TabIndex = 69;
            // 
            // txtCarnet
            // 
            this.txtCarnet.Location = new System.Drawing.Point(463, 194);
            this.txtCarnet.Margin = new System.Windows.Forms.Padding(2);
            this.txtCarnet.Name = "txtCarnet";
            this.txtCarnet.Size = new System.Drawing.Size(222, 20);
            this.txtCarnet.TabIndex = 68;
            // 
            // lbCarnet
            // 
            this.lbCarnet.AutoSize = true;
            this.lbCarnet.BackColor = System.Drawing.Color.Violet;
            this.lbCarnet.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCarnet.Location = new System.Drawing.Point(463, 176);
            this.lbCarnet.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbCarnet.Name = "lbCarnet";
            this.lbCarnet.Size = new System.Drawing.Size(26, 16);
            this.lbCarnet.TabIndex = 67;
            this.lbCarnet.Text = "CI:";
            // 
            // lbNumeroTel
            // 
            this.lbNumeroTel.AutoSize = true;
            this.lbNumeroTel.BackColor = System.Drawing.Color.Violet;
            this.lbNumeroTel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNumeroTel.Location = new System.Drawing.Point(460, 136);
            this.lbNumeroTel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbNumeroTel.Name = "lbNumeroTel";
            this.lbNumeroTel.Size = new System.Drawing.Size(148, 16);
            this.lbNumeroTel.TabIndex = 66;
            this.lbNumeroTel.Text = "Numero de telefono:";
            // 
            // lbDueño
            // 
            this.lbDueño.AutoSize = true;
            this.lbDueño.BackColor = System.Drawing.Color.Violet;
            this.lbDueño.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDueño.Location = new System.Drawing.Point(460, 96);
            this.lbDueño.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbDueño.Name = "lbDueño";
            this.lbDueño.Size = new System.Drawing.Size(56, 16);
            this.lbDueño.TabIndex = 65;
            this.lbDueño.Text = "Cliente";
            // 
            // pbDatosMascota
            // 
            this.pbDatosMascota.BackColor = System.Drawing.Color.Transparent;
            this.pbDatosMascota.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbDatosMascota.BackgroundImage")));
            this.pbDatosMascota.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbDatosMascota.Location = new System.Drawing.Point(694, 21);
            this.pbDatosMascota.Margin = new System.Windows.Forms.Padding(2);
            this.pbDatosMascota.Name = "pbDatosMascota";
            this.pbDatosMascota.Size = new System.Drawing.Size(76, 67);
            this.pbDatosMascota.TabIndex = 64;
            this.pbDatosMascota.TabStop = false;
            // 
            // pbHumano
            // 
            this.pbHumano.BackColor = System.Drawing.Color.Transparent;
            this.pbHumano.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbHumano.BackgroundImage")));
            this.pbHumano.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbHumano.Location = new System.Drawing.Point(460, 21);
            this.pbHumano.Margin = new System.Windows.Forms.Padding(2);
            this.pbHumano.Name = "pbHumano";
            this.pbHumano.Size = new System.Drawing.Size(76, 67);
            this.pbHumano.TabIndex = 63;
            this.pbHumano.TabStop = false;
            // 
            // lbDatosMascotas
            // 
            this.lbDatosMascotas.AutoSize = true;
            this.lbDatosMascotas.BackColor = System.Drawing.Color.PaleTurquoise;
            this.lbDatosMascotas.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDatosMascotas.Location = new System.Drawing.Point(774, 46);
            this.lbDatosMascotas.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbDatosMascotas.Name = "lbDatosMascotas";
            this.lbDatosMascotas.Size = new System.Drawing.Size(151, 16);
            this.lbDatosMascotas.TabIndex = 62;
            this.lbDatosMascotas.Text = "Datos de la mascota";
            // 
            // lbDatosDueño
            // 
            this.lbDatosDueño.AutoSize = true;
            this.lbDatosDueño.BackColor = System.Drawing.Color.PaleTurquoise;
            this.lbDatosDueño.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDatosDueño.Location = new System.Drawing.Point(541, 53);
            this.lbDatosDueño.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbDatosDueño.Name = "lbDatosDueño";
            this.lbDatosDueño.Size = new System.Drawing.Size(122, 16);
            this.lbDatosDueño.TabIndex = 61;
            this.lbDatosDueño.Text = "Datos del dueño";
            // 
            // txtCriterio
            // 
            this.txtCriterio.Location = new System.Drawing.Point(52, 65);
            this.txtCriterio.Margin = new System.Windows.Forms.Padding(2);
            this.txtCriterio.Name = "txtCriterio";
            this.txtCriterio.Size = new System.Drawing.Size(396, 20);
            this.txtCriterio.TabIndex = 95;
            this.txtCriterio.TextChanged += new System.EventHandler(this.txtCriterio_TextChanged);
            // 
            // lvHistoriaClinica
            // 
            this.lvHistoriaClinica.HideSelection = false;
            this.lvHistoriaClinica.Location = new System.Drawing.Point(9, 96);
            this.lvHistoriaClinica.Margin = new System.Windows.Forms.Padding(2);
            this.lvHistoriaClinica.Name = "lvHistoriaClinica";
            this.lvHistoriaClinica.Size = new System.Drawing.Size(439, 362);
            this.lvHistoriaClinica.TabIndex = 94;
            this.lvHistoriaClinica.UseCompatibleStateImageBehavior = false;
            this.lvHistoriaClinica.DoubleClick += new System.EventHandler(this.lvHistoriaClinica_DoubleClick);
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.Color.Thistle;
            this.btnActualizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnActualizar.Location = new System.Drawing.Point(694, 438);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(212, 43);
            this.btnActualizar.TabIndex = 98;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.Thistle;
            this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.Color.Black;
            this.btnSalir.Location = new System.Drawing.Point(12, 463);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(110, 34);
            this.btnSalir.TabIndex = 97;
            this.btnSalir.Text = "SALIR";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // txtDiagnostico
            // 
            this.txtDiagnostico.Location = new System.Drawing.Point(460, 239);
            this.txtDiagnostico.Margin = new System.Windows.Forms.Padding(2);
            this.txtDiagnostico.Name = "txtDiagnostico";
            this.txtDiagnostico.Size = new System.Drawing.Size(222, 20);
            this.txtDiagnostico.TabIndex = 99;
            // 
            // lbDiagnostico
            // 
            this.lbDiagnostico.AutoSize = true;
            this.lbDiagnostico.BackColor = System.Drawing.Color.Violet;
            this.lbDiagnostico.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDiagnostico.Location = new System.Drawing.Point(460, 220);
            this.lbDiagnostico.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbDiagnostico.Name = "lbDiagnostico";
            this.lbDiagnostico.Size = new System.Drawing.Size(91, 16);
            this.lbDiagnostico.TabIndex = 100;
            this.lbDiagnostico.Text = "Diagnostico";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.PaleTurquoise;
            this.label1.Location = new System.Drawing.Point(9, 65);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 13);
            this.label1.TabIndex = 101;
            this.label1.Text = "Buscar:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.PaleTurquoise;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(143, 21);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(172, 25);
            this.label2.TabIndex = 102;
            this.label2.Text = "Historia Clinica";
            // 
            // lbRutaImagenMascota
            // 
            this.lbRutaImagenMascota.AutoSize = true;
            this.lbRutaImagenMascota.Location = new System.Drawing.Point(493, 537);
            this.lbRutaImagenMascota.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbRutaImagenMascota.Name = "lbRutaImagenMascota";
            this.lbRutaImagenMascota.Size = new System.Drawing.Size(0, 13);
            this.lbRutaImagenMascota.TabIndex = 105;
            // 
            // raza
            // 
            this.raza.AutoSize = true;
            this.raza.BackColor = System.Drawing.Color.PaleTurquoise;
            this.raza.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.raza.Location = new System.Drawing.Point(692, 297);
            this.raza.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.raza.Name = "raza";
            this.raza.Size = new System.Drawing.Size(48, 16);
            this.raza.TabIndex = 112;
            this.raza.Text = "Peso:";
            // 
            // txtPeso
            // 
            this.txtPeso.Location = new System.Drawing.Point(694, 313);
            this.txtPeso.Margin = new System.Windows.Forms.Padding(2);
            this.txtPeso.Name = "txtPeso";
            this.txtPeso.Size = new System.Drawing.Size(222, 20);
            this.txtPeso.TabIndex = 111;
            // 
            // btnAgregarServicio
            // 
            this.btnAgregarServicio.BackColor = System.Drawing.Color.Thistle;
            this.btnAgregarServicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarServicio.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAgregarServicio.Location = new System.Drawing.Point(694, 389);
            this.btnAgregarServicio.Name = "btnAgregarServicio";
            this.btnAgregarServicio.Size = new System.Drawing.Size(212, 43);
            this.btnAgregarServicio.TabIndex = 113;
            this.btnAgregarServicio.Text = "Agregar/Modificar Servicios";
            this.btnAgregarServicio.UseVisualStyleBackColor = false;
            this.btnAgregarServicio.Click += new System.EventHandler(this.btnAgregarServicio_Click);
            // 
            // FormHistoriaClinica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::VeterinariaPawsAndClaws.Properties.Resources.fondo;
            this.ClientSize = new System.Drawing.Size(936, 509);
            this.Controls.Add(this.btnAgregarServicio);
            this.Controls.Add(this.raza);
            this.Controls.Add(this.txtPeso);
            this.Controls.Add(this.lbRutaImagenMascota);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbDiagnostico);
            this.Controls.Add(this.txtDiagnostico);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.txtCriterio);
            this.Controls.Add(this.lvHistoriaClinica);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.lbDescripcion);
            this.Controls.Add(this.btnCargarImagen);
            this.Controls.Add(this.lbFoto);
            this.Controls.Add(this.pbMascota);
            this.Controls.Add(this.lbGenero);
            this.Controls.Add(this.cbGenero);
            this.Controls.Add(this.lbEspecie);
            this.Controls.Add(this.cbEspecie);
            this.Controls.Add(this.txtMascota);
            this.Controls.Add(this.txtRaza);
            this.Controls.Add(this.txtEdad);
            this.Controls.Add(this.lbEdad);
            this.Controls.Add(this.lbRaza);
            this.Controls.Add(this.lbMascota);
            this.Controls.Add(this.txtCliente);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.txtCarnet);
            this.Controls.Add(this.lbCarnet);
            this.Controls.Add(this.lbNumeroTel);
            this.Controls.Add(this.lbDueño);
            this.Controls.Add(this.pbDatosMascota);
            this.Controls.Add(this.pbHumano);
            this.Controls.Add(this.lbDatosMascotas);
            this.Controls.Add(this.lbDatosDueño);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximumSize = new System.Drawing.Size(952, 548);
            this.MinimumSize = new System.Drawing.Size(952, 548);
            this.Name = "FormHistoriaClinica";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Historia Clinica";
            this.Load += new System.EventHandler(this.FormHistoriaClinica_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormHistoriaClinica_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.pbMascota)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDatosMascota)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHumano)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lbDescripcion;
        private System.Windows.Forms.Button btnCargarImagen;
        private System.Windows.Forms.Label lbFoto;
        private System.Windows.Forms.PictureBox pbMascota;
        private System.Windows.Forms.Label lbGenero;
        private System.Windows.Forms.ComboBox cbGenero;
        private System.Windows.Forms.Label lbEspecie;
        private System.Windows.Forms.ComboBox cbEspecie;
        private System.Windows.Forms.TextBox txtMascota;
        private System.Windows.Forms.TextBox txtRaza;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.Label lbEdad;
        private System.Windows.Forms.Label lbRaza;
        private System.Windows.Forms.Label lbMascota;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.TextBox txtCarnet;
        private System.Windows.Forms.Label lbCarnet;
        private System.Windows.Forms.Label lbNumeroTel;
        private System.Windows.Forms.Label lbDueño;
        private System.Windows.Forms.PictureBox pbDatosMascota;
        private System.Windows.Forms.PictureBox pbHumano;
        private System.Windows.Forms.Label lbDatosMascotas;
        private System.Windows.Forms.Label lbDatosDueño;
        private System.Windows.Forms.TextBox txtCriterio;
        private System.Windows.Forms.ListView lvHistoriaClinica;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.TextBox txtDiagnostico;
        private System.Windows.Forms.Label lbDiagnostico;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbRutaImagenMascota;
        private System.Windows.Forms.Label raza;
        private System.Windows.Forms.TextBox txtPeso;
        private System.Windows.Forms.Button btnAgregarServicio;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}