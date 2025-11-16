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

namespace VeterinariaPawsAndClaws
{
    public partial class FormNuevoCliente : Form
    {
        FormListaClientes ownerForm = null;
        public FormNuevoCliente(FormListaClientes ownerForm)
        {
            InitializeComponent();
            this.ownerForm = ownerForm;
        }

        private void btRegistrar_Click(object sender, EventArgs e)
        {
            bool hayErrores = validarCamposRequeridos();
            if (hayErrores)
            {
                MessageBox.Show("Todos los campos son requeridos!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                DialogResult RES;
                RES = MessageBox.Show("¿Está seguro de guardar este usuario en la Base de Datos?.", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (RES == DialogResult.Yes)
                {
                    Cliente nuevoCliente = new Cliente(txtCliente.Text,txtTelefono.Text,txtCarnet.Text);
                    //llamo al metodo de la clase cliente para registrar un nuevo cliente
                    bool isOk = nuevoCliente.guardarCliente(nuevoCliente);
                    if (isOk)
                    {
                        MessageBox.Show("El archivo ha sido creado correctamente!!!", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                        this.ownerForm.cargarVista();
                    }
                    else {
                        MessageBox.Show("El cliente con ci: " + txtCarnet.Text + " ya esta registrado en la base de datos!", "Información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("No se ha realizado ningún registro.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
             
        }
        bool validarCamposRequeridos()
        {
            bool error = false;
            //si algun campo esta vacio devuelvo true
            if (txtCliente.Text.Trim() == string.Empty || txtTelefono.Text.Trim() == string.Empty || txtCarnet.Text.Trim() == string.Empty )
            {
                error = true;
            }
            return error;
        }
    }
}
