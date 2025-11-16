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
    public partial class FormListaClientes : Form
    {
        public string clienteSeleccionado { get; set; }
        public FormListaClientes()
        {
            InitializeComponent();
        }

        private void btnNuevoCliente_Click(object sender, EventArgs e)
        {
            FormNuevoCliente formNuevoCliente = new FormNuevoCliente(this);
            formNuevoCliente.Show();
        }

        private void FormListaClientes_Load(object sender, EventArgs e)
        {
            //seteo los headers
            setHeadersClientes();
            //cargo la vista
            cargarVista();
        }
        public void setHeadersClientes()
        {
            lvClientes.View = View.Details;
            lvClientes.Columns.Add("ID");
            lvClientes.Columns.Add("Nombre");
            lvClientes.Columns.Add("Telefono");
            lvClientes.Columns.Add("CI");
        }
        public void cargarVista()
        {
            //vacio el contenido del listview
            lvClientes.Items.Clear();
            List<string> dbClientes = Cliente.leerClientes();
            formatListView(dbClientes);
        }

        private void txtBuscarClientes_TextChanged(object sender, EventArgs e)
        {
            //cada vez que haya un cambio en el text de criterio, llamo a este metodo para hacer la busqueda de acuerdo al criterio que haya en el textbox
            buscarCliente(txtBuscarClientes.Text);
        }
        void buscarCliente(string criterio)
        {
            var dbAux = new List<string>();
            //leo los datos de mi ruta local
            using (StreamReader sr = new StreamReader(Globales.DIRECTORIO_LOCAL + Globales.RUTA_CLIENTES))
            {
                string cliente;
                //leo los datos linea por linea
                while ((cliente = sr.ReadLine()) != null)
                {
                    string clienteLower = cliente.ToLower();
                    bool existeCliente = clienteLower.Contains(criterio.ToLower());
                    //si existe el producto lo agrego a mi bd de bicis
                    if (existeCliente)
                    {
                        dbAux.Add(cliente);
                    }
                }
            }
            //vacio el contenido del listview
            lvClientes.Items.Clear();
            formatListView(dbAux);
        }
        void formatListView(List<string> list)
        {
            //leo los datos de mi archivo y lo cargo en el listview
            foreach (string cliente in list)
            {
                string[] items = cliente.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                lvClientes.Items.Add(new ListViewItem(items));
            }
        }
        private void lvClientes_DoubleClick(object sender, EventArgs e)
        {
            string cliente = lvClientes.SelectedItems[0].SubItems[0].Text + ";" + lvClientes.SelectedItems[0].SubItems[1].Text + ";" + lvClientes.SelectedItems[0].SubItems[2].Text + ";" + lvClientes.SelectedItems[0].SubItems[3].Text;
            this.clienteSeleccionado = cliente;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
