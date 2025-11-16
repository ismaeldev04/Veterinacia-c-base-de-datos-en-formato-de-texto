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
    public partial class FormHistoriaClinica : Form
    {
        public FormHistoriaClinica()
        {
            InitializeComponent();
        }

        private void FormHistoriaClinica_Load(object sender, EventArgs e)
        {
            //coloco en disable los campos
            disableCampos();
            //seteo los headers
            setHeaders();
            //cargo la vista
            cargarVista();
        }
        public void setHeaders()
        {
            lvHistoriaClinica.View = View.Details;
            lvHistoriaClinica.Columns.Add("ID");
            lvHistoriaClinica.Columns.Add("ID cliente");
            lvHistoriaClinica.Columns.Add("Nombre");
            lvHistoriaClinica.Columns.Add("Especie");
            lvHistoriaClinica.Columns.Add("Raza");
            lvHistoriaClinica.Columns.Add("Edad");
            lvHistoriaClinica.Columns.Add("Genero");
            lvHistoriaClinica.Columns.Add("Peso");
            lvHistoriaClinica.Columns.Add("Ruta foto");
            lvHistoriaClinica.Columns.Add("Descripcion");
            lvHistoriaClinica.Columns.Add("Fecha");
            lvHistoriaClinica.Columns.Add("Diagnostico");
            lvHistoriaClinica.Columns.Add("Estado");
        }
        public void cargarVista()
        {
            //vacio el contenido del listview
            lvHistoriaClinica.Items.Clear();
            List<string> dbHistoriaClinica = leerHistoriasClinicas();
            formatListView(dbHistoriaClinica);
        }
        public static List<string> leerHistoriasClinicas()
        {
            //leo los datos de mi archivo
            List<string> db = File.ReadAllLines(Globales.DIRECTORIO_LOCAL + Globales.RUTA_HISTORIA_CLINICA).ToList();
            return db;
        }
        void formatListView(List<string> list)
        {
            //leo los datos de mi archivo y lo cargo en el listview
            foreach (string obj in list)
            {
                string[] items = obj.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                if (items[12] == "No archivado")
                {
                    lvHistoriaClinica.Items.Add(new ListViewItem(items));
                }
            }
        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            this.Close();
            form3.Show();
        }

        private void lvHistoriaClinica_DoubleClick(object sender, EventArgs e)
        {
            //coloco en enable los campos para poder editar
            enableCampos();
            //trae los datos del cliente
            string cliente = Cliente.obtenerClienteById(lvHistoriaClinica.SelectedItems[0].SubItems[1].Text);
            //seteo los datos del cliente
            txtCliente.Text = cliente.Split(';')[1];
            txtTelefono.Text = cliente.Split(';')[2];
            txtCarnet.Text = cliente.Split(';')[3];
            //seteo los datos de la historia clinica
            txtMascota.Text = lvHistoriaClinica.SelectedItems[0].SubItems[2].Text;
            cbEspecie.Text = lvHistoriaClinica.SelectedItems[0].SubItems[3].Text;
            txtRaza.Text = lvHistoriaClinica.SelectedItems[0].SubItems[4].Text;
            txtEdad.Text = lvHistoriaClinica.SelectedItems[0].SubItems[5].Text;
            cbGenero.Text = lvHistoriaClinica.SelectedItems[0].SubItems[6].Text;
            txtPeso.Text = lvHistoriaClinica.SelectedItems[0].SubItems[7].Text;
            pbMascota.ImageLocation = lvHistoriaClinica.SelectedItems[0].SubItems[8].Text;
            txtDescripcion.Text = lvHistoriaClinica.SelectedItems[0].SubItems[9].Text;
            txtDiagnostico.Text = lvHistoriaClinica.SelectedItems[0].SubItems[11].Text;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            //actualizarCliente();
            actualizarHistoriaClinica();
        }
        void actualizarCliente()
        {
            string cliente = Cliente.obtenerClienteByCi(txtCarnet.Text);
            List<string> dbClientes = Cliente.leerClientes();
            int indice = 0;

            //recorro la lista 
            foreach (string c in dbClientes)
            {
                //transformo el id del obj a entero
                int ciDb = int.Parse(c.Split(';')[3]);
                //valido si es que el id del elemento del archivo es igual al que acabo de seleccionar en el listview
                if (ciDb == int.Parse(cliente.Split(';')[3]))
                {
                    //asigno un string aux al nuevo dato actualizado
                    string objActualizado = c.Split(';')[0] + ";" + txtCliente.Text + ";" + txtTelefono.Text + ";" + txtCarnet.Text;
                    //reemplazo el dato donde esta la posicion de la lista
                    dbClientes[indice] = objActualizado;
                    //reemplazo el archivo del bloc de notas con la nueva data
                    StreamWriter A = File.CreateText(Globales.DIRECTORIO_LOCAL + Globales.RUTA_CLIENTES);
                    foreach (var x in dbClientes)
                    {
                        A.WriteLine(x);
                    }
                    A.Close();
                    return;
                }
                indice++;
            }
        }
        void actualizarHistoriaClinica() {
            List<string> dbHistorias = leerHistoriasClinicas();
            int indice = 0;

            //recorro la lista 
            foreach (string c in dbHistorias)
            {
                //transformo el id del obj a entero
                int id = int.Parse(c.Split(';')[0]);
                //valido si es que el id del elemento del archivo es igual al que acabo de seleccionar en el listview
                if (id == int.Parse(lvHistoriaClinica.SelectedItems[0].SubItems[0].Text))
                {
                    //asigno un string aux al nuevo dato actualizado
                    string objActualizado = id + ";" + lvHistoriaClinica.SelectedItems[0].SubItems[1].Text + ";" + txtMascota.Text +
                        ";" + cbEspecie.Text + ";" + txtRaza.Text + ";"+ txtEdad.Text + ";" + cbGenero.Text + ";" + txtPeso.Text + ";" + pbMascota.ImageLocation +
                        ";" + txtDescripcion.Text + ";" + lvHistoriaClinica.SelectedItems[0].SubItems[10].Text + ";" + txtDiagnostico.Text + ";" + lvHistoriaClinica.SelectedItems[0].SubItems[12].Text;

                    //reemplazo el dato donde esta la posicion de la lista
                    dbHistorias[indice] = objActualizado;
                    //reemplazo el archivo con la nueva data
                    StreamWriter A = File.CreateText(Globales.DIRECTORIO_LOCAL + Globales.RUTA_HISTORIA_CLINICA);
                    foreach (var x in dbHistorias)
                    {
                        A.WriteLine(x);
                    }
                    A.Close();
                    MessageBox.Show("El archivo ha sido actualizado correctamente!!!", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarVista();
                    disableCampos();
                    return;
                }
                indice++;
            }
        }
        void enableCampos()
        {
            txtMascota.Enabled = true;
            cbEspecie.Enabled = true;
            txtRaza.Enabled = true;
            txtEdad.Enabled = true;
            cbGenero.Enabled = true;
            txtDescripcion.Enabled = true;
            lbRutaImagenMascota.Enabled = true;
            txtDiagnostico.Enabled = true;
            btnCargarImagen.Enabled = true;
            txtPeso.Enabled = true;
            btnActualizar.Show();
            btnAgregarServicio.Show();
        }
        void disableCampos()
        {
            txtCliente.Enabled = false;
            txtTelefono.Enabled = false;
            txtCarnet.Enabled = false;
            txtMascota.Enabled = false;
            cbEspecie.Enabled = false;
            txtRaza.Enabled = false;
            txtEdad.Enabled = false;
            cbGenero.Enabled = false;
            txtDescripcion.Enabled = false;
            lbRutaImagenMascota.Enabled = false;
            txtDiagnostico.Enabled = false;
            btnCargarImagen.Enabled = false;
            txtPeso.Enabled = false;
            btnActualizar.Hide();
            btnAgregarServicio.Hide();
        }
        private void txtCriterio_TextChanged(object sender, EventArgs e)
        {
            //cada vez que haya un cambio en el text de criterio,
            //llamo a este metodo para hacer la busqueda de acuerdo al criterio que haya en el textbox
            buscarCliente(txtCriterio.Text);
        }
        void buscarCliente(string criterio)
        {
            var dbAux = new List<string>();
            //leo los datos de mi ruta local
            using (StreamReader sr = new StreamReader(Globales.DIRECTORIO_LOCAL + Globales.RUTA_HISTORIA_CLINICA))
            {
                string historia;
                //leo los datos linea por linea
                while ((historia = sr.ReadLine()) != null)
                {
                    string historiaLower = historia.ToLower();
                    bool existeHistoria = historiaLower.Contains(criterio.ToLower());
                    //si existe el producto lo agrego a mi bd de bicis
                    if (existeHistoria)
                    {
                        dbAux.Add(historia);
                    }
                }
            }
            //vacio el contenido del listview
            lvHistoriaClinica.Items.Clear();
            formatListView(dbAux);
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
        private void btnAgregarServicio_Click(object sender, EventArgs e)
        {
            FormServicio formServicio = new FormServicio(this, lvHistoriaClinica.SelectedItems[0].SubItems[0].Text);
            formServicio.Show();
        }

        private void FormHistoriaClinica_KeyDown(object sender, KeyEventArgs e)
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
