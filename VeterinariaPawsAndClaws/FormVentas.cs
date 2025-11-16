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
    public partial class FormVentas : Form
    {
        public FormVentas()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (cbTipoPago.SelectedIndex == -1)
            {
                MessageBox.Show("Todos los campos son requeridos!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                //registra la venta
                List<string> dbVentas = leerDatos();
                guardarVenta(dbVentas);
                actualizarHistoriaCLinica();
            }
        }
        void actualizarHistoriaCLinica()
        {
            List<string> dbHistorias = File.ReadAllLines(Globales.DIRECTORIO_LOCAL + Globales.RUTA_HISTORIA_CLINICA).ToList();
            int indice = 0;
            //recorro la lista 
            foreach (string c in dbHistorias)
            {
                //transformo el id del obj a entero
                int id = int.Parse(c.Split(';')[0]);
                //valido si es que el id del elemento del archivo es igual al que acabo de seleccionar en el listview
                if (id == int.Parse(lblIdHistoriaClinica.Text))
                {
                    //asigno un string aux al nuevo dato actualizado
                    string objActualizado = id + ";" + c.Split(';')[1] + ";" + c.Split(';')[2] + ";" + c.Split(';')[3] + ";" + 
                        c.Split(';')[4] + ";" + c.Split(';')[5] + ";" + c.Split(';')[6] + ";" + c.Split(';')[7] + ";" + c.Split(';')[8] +
                        ";" + c.Split(';')[9] + ";" + c.Split(';')[10] + ";" + c.Split(';')[11] + ";" + "Archivado";

                    //reemplazo el dato donde esta la posicion de la lista
                    dbHistorias[indice] = objActualizado;
                    //reemplazo el archivo con la nueva data
                    StreamWriter A = File.CreateText(Globales.DIRECTORIO_LOCAL + Globales.RUTA_HISTORIA_CLINICA);
                    foreach (var x in dbHistorias)
                    {
                        A.WriteLine(x);
                    }
                    A.Close();
                    return;
                }
                indice++;
            }
        }
        public List<string> leerDatos()
        {
            //leo los datos de mi archivo
            List<string> db = File.ReadAllLines(Globales.DIRECTORIO_LOCAL + Globales.RUTA_VENTAS).ToList();
            return db;
        }
        private void guardarVenta(List<string> newDbVentas)
        {
            //asigno el ultimo id a mi variable aux id
            int id = int.Parse(obtenerUltimoId(newDbVentas));
            id += 1;

            //leo el archivo y añado el nuevo archivo a la bd 
            newDbVentas.Add(id + ";" + lblFechaVenta.Text + ";" + cbTipoPago.Text + ";" + lblSubTotal.Text + ";" + lblDescuento.Text + ";" + lblPrecio.Text + ";" + lblIdHistoriaClinica.Text + ";" + lblIdServicio.Text);

            StreamWriter dbVentas = File.CreateText(Globales.DIRECTORIO_LOCAL + Globales.RUTA_VENTAS);
            foreach (var x in newDbVentas)
            {
                dbVentas.WriteLine(x);
            };
            dbVentas.Close();
            MessageBox.Show("La venta ha sido guardada correctamente!!!", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnRegistrar.Hide();
            btnImprimir.Show();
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
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void btnBuscarHistorialClinico_Click(object sender, EventArgs e)
        {
            using (var formListaHistoriaClinica = new FormListaHistoriaClinica())
            {
                var result = formListaHistoriaClinica.ShowDialog();
                if (result == DialogResult.OK)
                {
                    //seteo los labels de precio en blanco
                    lblSubTotal.Text = string.Empty;
                    lblPrecioTotal.Text = string.Empty;
                    //seteo datos de la mascota
                    string val = formListaHistoriaClinica.historiaClinicaSeleccionado;
                    lblIdHistoriaClinica.Text = val.Split(';')[0];
                    txtNombreMascota.Text = val.Split(';')[2];
                    txtEspecie.Text = val.Split(';')[3];
                    lbRutaFoto.Text = val.Split(';')[8];    
                    //seteo datos del cliente
                    string cliente = Cliente.obtenerClienteById(val.Split(';')[1]);
                    txtCliente.Text = cliente.Split(';')[1];
                    txtTelefono.Text = cliente.Split(';')[2];
                    txtCarnet.Text = cliente.Split(';')[3];
                    //seteo datos del servicio
                    string servicio = obtenerServicioByIdHistoriaClinica(val.Split(';')[0]);
                    lblIdServicio.Text = servicio.Split(';')[0];
                    cargarCheckboxes(servicio);
                    //setear subtotal y total
                    cargarTotal();
                }
            }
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
        void cargarTotal()
        {
            int total = 0;
            //Consulta = 30Bs, Curacion = 50Bs, Vacunacion = 50Bs, Esterilizacion = 120Bs, Baño ypeluqueria 130Bs
            if (chbConsulta.Checked == true)
            {
                total += 30;
            }
            if (chbCuracion.Checked == true)
            {
                total += 50;
            }
            if (chbVacunacion.Checked == true)
            {
                total += 50;
            }
            if (chbEstelirizacion.Checked == true)
            {
                total += 120;
            }
            if (chbBanioPeluqueria.Checked == true)
            {
                total += 130;
            }
            lblSubTotal.Text = total.ToString();
            lblPrecio.Text = total.ToString();
        }
        void disableCampos()
        {
            txtCliente.Enabled = false;
            txtTelefono.Enabled = false;
            txtCarnet.Enabled = false;
            txtNombreMascota.Enabled = false;
            txtEspecie.Enabled = false;
            groupBox1.Enabled = false;
            btnImprimir.Hide();
        }
        private void FormVentas_Load(object sender, EventArgs e)
        {
            disableCampos();
        }
        public string obtenerServicioByIdHistoriaClinica(string id)
        {
            string servicioEncontrado = "";
            using (StreamReader sr = new StreamReader(Globales.DIRECTORIO_LOCAL + Globales.RUTA_SERVICIOS))
            {
                string servicio;
                //leo los datos linea por linea
                while ((servicio = sr.ReadLine()) != null)
                {
                    int idObj = int.Parse(servicio.Split(';')[6]);
                    if (idObj == int.Parse(id))
                    {
                        servicioEncontrado = servicio;
                    }
                }
            }
            return servicioEncontrado;
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblFechaVenta.Text = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt");
        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            this.Close();
            form3.Show();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            //Crear la hoja de impresión
            // 1.poner un fondo
            // 2.poner sobre el fondo la fotografía del personal
            // 3.poner los datos del personal elegido sobre el fondo

            Image Foto = Image.FromFile(Globales.DIRECTORIO_LOCAL + Globales.RUTA_IMAGENES + "\\FACTURA.png");
            e.Graphics.DrawImage(Foto, 0, 0, 850, 1100);

            Image Foto2 = Image.FromFile(lbRutaFoto.Text);
            e.Graphics.DrawImage(Foto2, 400, 130, 200, 200);

            string servicios = "";
            var consulta = chbConsulta.Checked ? "Consulta," : "";
            var curacion = chbCuracion.Checked ? "Curacion," : "";
            var esterili = chbEstelirizacion.Checked ? "Esterilizacion," : "";
            var peluqueria = chbBanioPeluqueria.Checked ? "BanoYpeluqueria," : "";
            var vacunacion = chbVacunacion.Checked ? "Vacunacion," : "";
            servicios = consulta + curacion + esterili + peluqueria + vacunacion;

            string Datos = "\n\n\nNombre del cliente: " + txtCliente.Text + "\n\nNumero de cliente: " + txtTelefono.Text + "\n\nCI cliente: " + txtCarnet.Text +
                "\n\nNombre de la mascota: " + txtNombreMascota.Text + "\n\nEspecie de la mascote: " + txtEspecie.Text + "\n\nTipo de pago: " + cbTipoPago.SelectedItem.ToString() +
                "\n\nServicios Realizados: " + servicios + "\n\nSubTotal: " + lblSubTotal.Text + "Bs." + "\n\nDescuento: " + lblDescuento.Text + "Bs." + "\n\nTotal: " + lblPrecio.Text + "Bs.";
            e.Graphics.DrawString(Datos, new Font("Arial", 15, FontStyle.Regular), Brushes.Black, new Point(25, 150));
        }
        private void btnAgregarDescuento_Click(object sender, EventArgs e)
        {
            using (var formDescuento = new FormDescuento(lblSubTotal.Text))
            {
                var result = formDescuento.ShowDialog();
                if (result == DialogResult.OK)
                {
                    //asigno el valor del descuento del FormDescuento en val
                    string val = formDescuento.subTotal;
                    agregarDescuento(val);
                }
            }
        }
        public void agregarDescuento(string descuentoEntero)
        {
            //actualizo los labels de descuento y precio total
            lblDescuento.Text = descuentoEntero;
            lblPrecio.Text = (double.Parse(lblSubTotal.Text) - double.Parse(lblDescuento.Text)).ToString();
        }

        private void btHistialCliente_Click(object sender, EventArgs e)
        {
            FormHistorialVentas FormHistorialVentas = new FormHistorialVentas();
            this.Close();
            FormHistorialVentas.Show();
        }

        private void FormVentas_KeyDown(object sender, KeyEventArgs e)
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
