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
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VeterinariaPawsAndClaws
{
    public partial class Form4 : Form
    {
        public static string clienteData { get; set; }
        public Form4()
        {
            InitializeComponent();
        }

        private void btRegistrar_Click(object sender, EventArgs e)
        {
            List<string> dbHistoriaClinica = leerDatos(Globales.DIRECTORIO_LOCAL + Globales.RUTA_HISTORIA_CLINICA);
            guardarDatos(dbHistoriaClinica);
        }
        private void guardarDatos(List<string> historiaClinica)
        {
            bool hayErrores = validarCamposRequeridos();
            //si la variable es falsa entonces puedo guardar los datos
            if (hayErrores == false)
            {
                //asigno el ultimo id a mi variable aux id
                int id = int.Parse(obtenerUltimoId(historiaClinica));
                id += 1;

                //leo el archivo y añado el nuevo archivo a la bd de clientes
                historiaClinica.Add(id + ";" + txtClienteSeleccionado.Text.Split(';')[0] + ";" + txtMascota.Text + ";" + cbEspecie.Text +
                    ";" + txtRaza.Text + ";" + txtEdad.Text + ";" + cbGenero.Text + ";" + txtPeso.Text + ";" + lbRutaImagenMascota.Text + ";" + txtDescripcion.Text + ";" + DateTime.Now + ";" + "0" + ";" + "No archivado");

                StreamWriter dbHistoriaClinica = File.CreateText(Globales.DIRECTORIO_LOCAL + Globales.RUTA_HISTORIA_CLINICA);
                foreach (var x in historiaClinica)
                {
                    dbHistoriaClinica.WriteLine(x);
                };
                dbHistoriaClinica.Close();
                //guardo los datos de los servicios en blanco
                guardarDatosServicio(id.ToString());

                MessageBox.Show("El archivo ha sido creado correctamente!!!", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form3 form3 = new Form3();
                this.Close();
                form3.Show();
            }
            else
            {
                MessageBox.Show("Todos los campos son requeridos!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        public List<string> leerDatos(string ruta)
        {
            //leo los datos de mi archivo
            List<string> db = File.ReadAllLines(ruta).ToList();
            return db;
        }
        bool validarCamposRequeridos()
        {
            bool error = false;
            //si algun campo esta vacio devuelvo true
            if (txtCliente.Text.Trim() == string.Empty || txtTelefono.Text.Trim() == string.Empty ||
                txtCarnet.Text.Trim() == string.Empty || cbEspecie.SelectedIndex == -1 ||
                txtMascota.Text.Trim() == string.Empty || txtRaza.Text.Trim() == string.Empty
                || txtPeso.Text.Trim() == string.Empty || cbGenero.SelectedIndex == -1 ||
                lbRutaImagenMascota.Text.Trim() == "" || txtDescripcion.Text.Trim() == string.Empty)
            {
                error = true;
            }
            return error;
        }
        public string obtenerUltimoId(List<string> bd)
        {//obtengo el id del ultimo registro de mi archivo
            string id = "";
            if (bd.Count > 0)
            {
                foreach (var item in bd)
                {
                    id = item[0].ToString();
                }
            }
            else
            {
                //si es que mi bd esta vacia devuelvo id de 0
                return "0";
            }
            //devuelvo el id del ultimo registro
            return id;
        }

        private void btnCargarImagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog F = new OpenFileDialog();
            F.Filter = "Foto del Personal (*.png)|*.png|Otros formatos (*.jpg)|*.jpg";
            F.Title = "Elija una fotografía";
            //cargo la imagen de una ruta estatica
            F.InitialDirectory = Globales.DIRECTORIO_LOCAL + Globales.RUTA_FOTO;
            if (F.ShowDialog() == DialogResult.OK)
            {
                lbRutaImagenMascota.Text = F.FileName;
                pbMascota.ImageLocation = lbRutaImagenMascota.Text;
            }
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            this.Close();
            form3.Show();
        }

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            using (var formListaClientes = new FormListaClientes())
            {
                var result = formListaClientes.ShowDialog();
                if (result == DialogResult.OK)
                {
                    string val = formListaClientes.clienteSeleccionado;
                    this.txtClienteSeleccionado.Text = val;
                }
            }
        }

        private void txtClienteSeleccionado_TextChanged(object sender, EventArgs e)
        {
            if (txtClienteSeleccionado.Text.Trim() != string.Empty)
            {
                txtCliente.Text = txtClienteSeleccionado.Text.Split(';')[1];
                txtTelefono.Text = txtClienteSeleccionado.Text.Split(';')[2];
                txtCarnet.Text = txtClienteSeleccionado.Text.Split(';')[3];
            }
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            txtCliente.Enabled = false;
            txtTelefono.Enabled = false;
            txtCarnet.Enabled = false;
        }

        private void guardarDatosServicio(string idHistoriaClinica)
        {
            List<string> dbServicios = leerDatos(Globales.DIRECTORIO_LOCAL + Globales.RUTA_SERVICIOS);

            //asigno el ultimo id a mi variable aux id
            int id = int.Parse(obtenerUltimoId(dbServicios));
            id += 1;
            //leo el archivo y añado el nuevo archivo a la bd de clientes
            dbServicios.Add(id +  ";" + "0" + ";" + "0" + ";" + "0" + ";" + "0" + ";" + "0" + ";" + idHistoriaClinica);

            StreamWriter newDb = File.CreateText(Globales.DIRECTORIO_LOCAL + Globales.RUTA_SERVICIOS);
            foreach (var x in dbServicios)
            {
                newDb.WriteLine(x);
            };
            newDb.Close();
        }

        private void Form4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Form3 form3 = new Form3();
                this.Close();
                form3.Show();
            }
        }
    }
}
