using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VeterinariaPawsAndClaws
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            bool hayErrores = validarCamposRequeridos();
            if (hayErrores) {
                MessageBox.Show("Todos los campos son requeridos!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else {
                DialogResult RES;

                RES = MessageBox.Show("¿Está seguro de guardar este usuario en la Base de Datos?.", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (RES == DialogResult.Yes)
                {
                    StreamWriter bdUsuario = File.AppendText(Globales.DIRECTORIO_LOCAL + Globales.RUTA_EMPLEADO); //Adiciona una línea al archivo sin borrar las líneas que contenga.
                    DateTime EsteDia = DateTime.Today;
                    //nuevo empleado
                    Empleado empleado = new Empleado(txtNombre.Text, txtTelefono.Text, txtNombreUsuario.Text, txtPass.Text, cbRol.Text);
                    bdUsuario.WriteLine(empleado.nombre + ";" + empleado.telefono + ";" + empleado.usuario + ";" + empleado.password + ";" + empleado.rol);
                    bdUsuario.Close();
                    MessageBox.Show("El usuario se ha registrado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se ha realizado ningún registro.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            this.ActiveControl = txtNombre;
        }
        bool validarCamposRequeridos()
        {
            bool error = false;
            //si algun campo esta vacio devuelvo true
            if (txtNombre.Text.Trim() == string.Empty || txtTelefono.Text.Trim() == string.Empty || txtNombreUsuario.Text.Trim() == string.Empty || txtPass.Text.Trim() == string.Empty || cbRol.SelectedIndex == -1)
            {
                error = true;
            }
            return error;
        }
    }
}
