using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VeterinariaPawsAndClaws
{
    public partial class Form1 : Form
    {
        public string fechalogin = string.Empty;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ////seteo el focus en nombre de usuario
            this.ActiveControl = txtUsuario;
            //seteo el combobox a administrador por defecto
            cbRol.SelectedIndex = 0;

            //crea un archivo si este no existe en la ruta especificada
            if (!File.Exists(Globales.DIRECTORIO_LOCAL + Globales.RUTA_EMPLEADO)
                && !File.Exists(Globales.DIRECTORIO_LOCAL + Globales.RUTA_LOG)
                && !File.Exists(Globales.DIRECTORIO_LOCAL + Globales.RUTA_CLIENTES)
                && !File.Exists(Globales.DIRECTORIO_LOCAL + Globales.RUTA_SERVICIOS)
                && !File.Exists(Globales.DIRECTORIO_LOCAL + Globales.RUTA_VENTAS)
                && !File.Exists(Globales.DIRECTORIO_LOCAL + Globales.RUTA_HISTORIA_CLINICA))
            {
                //creo los archivos y luego elimino sus procesos
                File.Create(Globales.DIRECTORIO_LOCAL + Globales.RUTA_EMPLEADO).Dispose();
                File.Create(Globales.DIRECTORIO_LOCAL + Globales.RUTA_LOG).Dispose();
                File.Create(Globales.DIRECTORIO_LOCAL + Globales.RUTA_CLIENTES).Dispose();
                File.Create(Globales.DIRECTORIO_LOCAL + Globales.RUTA_SERVICIOS).Dispose();
                File.Create(Globales.DIRECTORIO_LOCAL + Globales.RUTA_VENTAS).Dispose();
                File.Create(Globales.DIRECTORIO_LOCAL + Globales.RUTA_HISTORIA_CLINICA).Dispose();
            }
            return;
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            this.Hide();
            form2.Show();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            validarLogin(txtUsuario.Text, txtPass.Text, cbRol.Text);
        }
        void validarLogin(string usuario, string pass, string rol)
        {
            bool existeUsuario = false;
            List<string> usuariosDB = File.ReadAllLines(Globales.DIRECTORIO_LOCAL + Globales.RUTA_EMPLEADO).ToList();
            if (usuariosDB.Count() > 0)
            {
                //leo cada linea de la ruta de acuerdo al rol
                foreach (var linea in usuariosDB)
                {
                    //separo cada string donde haya un ; y lo coloco en un arreglo
                    string[] usuarioDb = linea.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                    //valido si el usuario es igual al de la db
                    if (usuarioDb[2] == usuario && usuarioDb[3] == pass && usuarioDb[4] == rol)
                    {
                        existeUsuario = true;
                    }
                }
                if (existeUsuario)
                {   
                    MessageBox.Show("Bienvenido", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //guardo el usuario y la hora en el archivo log
                    StreamWriter G = File.AppendText(Globales.DIRECTORIO_LOCAL + Globales.RUTA_LOG);
                    G.WriteLine(rol + ";" + usuario + ";" + fechalogin.ToString());
                    G.Close();
                    this.Hide();
                    Form3 form3 = new Form3();
                    form3.Show();
                }
                else
                {
                    MessageBox.Show("Acceso rechazado");
                }
            }
            else
            {
                MessageBox.Show("No se ha encontrado el usuario");
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void timerIngreso_Tick(object sender, EventArgs e)
        {
            fechalogin = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt");
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Application.Exit();
            }
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
