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
    public partial class FormHistorialVentas : Form
    {
        public string clienteSeleccionado { get; set; }
        public FormHistorialVentas()
        {
            InitializeComponent();
        }

        private void FormHistorialVentas_Load(object sender, EventArgs e)
        {
            setHeaders();
            cargarVista();
        }
        public void setHeaders()
        {
            lvHistorialVentas.View = View.Details;
            lvHistorialVentas.Columns.Add("ID Historial venta");
            lvHistorialVentas.Columns.Add("Fecha");
            lvHistorialVentas.Columns.Add("Metodo de pago");
            lvHistorialVentas.Columns.Add("SubTotal");
            lvHistorialVentas.Columns.Add("Descuento");
            lvHistorialVentas.Columns.Add("Total");
            lvHistorialVentas.Columns.Add("ID cliente");
            lvHistorialVentas.Columns.Add("ID historial clinico");
        }
        public void cargarVista()
        {
            //vacio el contenido del listview
            lvHistorialVentas.Items.Clear();
            List<string> dbHistoriaClinica = leerHistoriasClinicas();
            formatListView(dbHistoriaClinica);
        }
        public static List<string> leerHistoriasClinicas()
        {
            //leo los datos de mi archivo
            List<string> db = File.ReadAllLines(Globales.DIRECTORIO_LOCAL + Globales.RUTA_VENTAS).ToList();
            return db;
        }
        void formatListView(List<string> list)
        {
            //leo los datos de mi archivo y lo cargo en el listview
            foreach (string obj in list)
            {
                string[] items = obj.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                lvHistorialVentas.Items.Add(new ListViewItem(items));
                
            }
        }
        private void lvHistorialVentas_DoubleClick(object sender, EventArgs e)
        {
            string idcliente = lvHistorialVentas.SelectedItems[0].SubItems[7].Text;
            string clienteEncontrado = Cliente.obtenerClienteById(idcliente);
            string idHistoria = lvHistorialVentas.SelectedItems[0].SubItems[6].Text;
            string HistoriaEncontrada = obtenerHistoriaClinicaById(idHistoria);
            string idServicios = lvHistorialVentas.SelectedItems[0].SubItems[6].Text;
            string servicioHistoriaEncontrada = obtenerServicioHistoriaClinicaById(idServicios);
            string idVentas = lvHistorialVentas.SelectedItems[0].SubItems[6].Text;
            string ventaEncontrada = obtenerVentaById(idVentas);
            using (var formDetalleVentas = new FormDetalleVentas(clienteEncontrado, HistoriaEncontrada, servicioHistoriaEncontrada, ventaEncontrada))
            {
                var result = formDetalleVentas.ShowDialog();
            }
        }
        public string obtenerVentaById(string id)
        {
            string ventaEncontrada = "";
            using (StreamReader sr = new StreamReader(Globales.DIRECTORIO_LOCAL + Globales.RUTA_VENTAS))
            {
                string venta;
                //leo los datos linea por linea
                while ((venta = sr.ReadLine()) != null)
                {
                    int idObj = int.Parse(venta.Split(';')[0]);
                    if (idObj == int.Parse(id))
                    {
                        ventaEncontrada = venta;
                    }
                }
            }
            return ventaEncontrada;
        }
        public string obtenerHistoriaClinicaById(string id)
        {
            string HistoriaClinicaEncontrada = "";
            using (StreamReader sr = new StreamReader(Globales.DIRECTORIO_LOCAL + Globales.RUTA_HISTORIA_CLINICA))
            {
                string historia;
                //leo los datos linea por linea
                while ((historia = sr.ReadLine()) != null)
                {
                    int idObj = int.Parse(historia.Split(';')[0]);
                    if (idObj == int.Parse(id))
                    {
                        HistoriaClinicaEncontrada = historia;
                    }
                }
            }
            return HistoriaClinicaEncontrada;
        }
        public string obtenerServicioHistoriaClinicaById(string id)
        {
            string HistoriaClinicaEncontrada = "";
            using (StreamReader sr = new StreamReader(Globales.DIRECTORIO_LOCAL + Globales.RUTA_SERVICIOS))
            {
                string historia;
                //leo los datos linea por linea
                while ((historia = sr.ReadLine()) != null)
                {
                    int idObj = int.Parse(historia.Split(';')[0]);
                    if (idObj == int.Parse(id))
                    {
                        HistoriaClinicaEncontrada = historia;
                    }
                }
            }
            return HistoriaClinicaEncontrada;
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            FormVentas FormVentas = new FormVentas();
            this.Close();
            FormVentas.Show();
        }
    }
}
