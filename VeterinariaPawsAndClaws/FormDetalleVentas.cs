using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VeterinariaPawsAndClaws
{
    public partial class FormDetalleVentas : Form
    {
        public string historiaClinica { get; set; }
        public string servicio { get; set; }
        public string cliente { get; set; }
        public string venta { get; set; }

        public FormDetalleVentas(string cliente, string historiaClinica, string servicio, string venta)
        {
            InitializeComponent();
            this.cliente = cliente;
            this.servicio = servicio;
            this.historiaClinica = historiaClinica;
            this.venta = venta;
        }

        private void FormDetalleVentas_Load(object sender, EventArgs e)
        {
            lblIdHistoriaClinica.Text = cliente.Split(',')[0];
            txtCliente.Text = cliente.Split(';')[1];
            txtTelefono.Text = cliente.Split(';')[2];
            txtCarnet.Text = cliente.Split(';')[3];

            lblServicio.Text = historiaClinica.Split(';')[0];
            txtNombreMascota.Text = historiaClinica.Split(';')[2];
            txtEspecie.Text = historiaClinica.Split(';')[3];

            lblIdServicio.Text = servicio.Split(';')[0];
            cargarCheckboxes(servicio);

            cbTipoPago.Text = venta.Split(';')[2];
            lblSubTotal.Text = venta.Split(';')[3];
            lblDescuento.Text = venta.Split(';')[4];
            lblPrecio.Text = venta.Split(';')[5];
        }
        void cargarCheckboxes(string servicio)
        {
            //cargar los checkboxes
            chbConsulta.Checked = servicio.Split(';')[1].Contains("0") ? false : true;
            chbCuracion.Checked = servicio.Split(';')[2].Contains("0") ? false : true;
            chbVacunacion.Checked = servicio.Split(';')[3].Contains("0") ? false : true;
            chbEstelirizacion.Checked = servicio.Split(';')[4].Contains("0") ? false : true;
            chbBanioPeluqueria.Checked = servicio.Split(';')[5].Contains("0") ? false : true;
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
