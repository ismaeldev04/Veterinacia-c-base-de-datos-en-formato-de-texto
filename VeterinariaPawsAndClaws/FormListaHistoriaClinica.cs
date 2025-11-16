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
    public partial class FormListaHistoriaClinica : Form
    {
        public string historiaClinicaSeleccionado { get; set; }
        public FormListaHistoriaClinica()
        {
            InitializeComponent();
        }

        private void FormListaHistoriaClinica_Load(object sender, EventArgs e)
        {
            //seteo los headers
            setHeaders();
            //cargo la vista
            cargarVista();
        }
        public void setHeaders()
        {
            listView1.View = View.Details;
            listView1.Columns.Add("ID");
            listView1.Columns.Add("ID cliente");
            listView1.Columns.Add("Nombre");
            listView1.Columns.Add("Especie");
            listView1.Columns.Add("Raza");
            listView1.Columns.Add("Edad");
            listView1.Columns.Add("Genero");
            listView1.Columns.Add("Peso");
            listView1.Columns.Add("Ruta foto");
            listView1.Columns.Add("Descripcion");
            listView1.Columns.Add("Fecha");
            listView1.Columns.Add("Diagnostico");
            listView1.Columns.Add("Estado");
        }
        public void cargarVista()
        {
            //vacio el contenido del listview
            listView1.Items.Clear();
            List<string> dbHistoriaClinica = leerDatos();
            formatListView(dbHistoriaClinica);
        }
        public static List<string> leerDatos()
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
                    listView1.Items.Add(new ListViewItem(items));
                }
            }
        }
        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            string x =
                listView1.SelectedItems[0].SubItems[0].Text + ";" +
                listView1.SelectedItems[0].SubItems[1].Text + ";" +
                listView1.SelectedItems[0].SubItems[2].Text + ";" +
                listView1.SelectedItems[0].SubItems[3].Text + ";" +
                listView1.SelectedItems[0].SubItems[4].Text + ";" +
                listView1.SelectedItems[0].SubItems[5].Text + ";" +
                listView1.SelectedItems[0].SubItems[6].Text + ";" +
                listView1.SelectedItems[0].SubItems[7].Text + ";" +
                listView1.SelectedItems[0].SubItems[8].Text + ";" +
                listView1.SelectedItems[0].SubItems[9].Text + ";" +
                listView1.SelectedItems[0].SubItems[10].Text + ";" +
                listView1.SelectedItems[0].SubItems[11].Text + ";" +
                listView1.SelectedItems[0].SubItems[12].Text;
            this.historiaClinicaSeleccionado = x;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
