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
    public partial class FormServicio : Form
    {
        FormHistoriaClinica ownerForm = null;
        public FormServicio(FormHistoriaClinica ownerForm, string idHistoriaClinica)
        {
            InitializeComponent();
            this.ownerForm = ownerForm;
            lblIdHistoriaClinica.Text = idHistoriaClinica;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            actualizarServicios();
        }
        void actualizarServicios()
        {
            List<string> dbServicios = leerDatos(Globales.DIRECTORIO_LOCAL + Globales.RUTA_SERVICIOS);
            int indice = 0;

            //recorro la lista 
            foreach (string s in dbServicios)
            {
                //transformo el idHistoriacliente del obj a entero
                int idDbHistoriaClinica = int.Parse(s.Split(';')[6]);
                //valido si es que el id del elemento del archivo es igual al que acabo de seleccionar en el listview
                if (idDbHistoriaClinica == int.Parse(lblIdHistoriaClinica.Text))
                {
                    string consulta = chbConsulta.Checked == true ? chbConsulta.Text : "0";
                    string curacion = chbCuracion.Checked == true ? chbCuracion.Text : "0";
                    string vacunacion = chbVacunacion.Checked == true ? chbVacunacion.Text : "0";
                    string estelirizacion = chbEstelirizacion.Checked == true ? chbEstelirizacion.Text : "0";
                    string peluqueria = chbBanioPeluqueria.Checked == true ? chbBanioPeluqueria.Text : "0";

                    //asigno un string aux al nuevo dato actualizado
                    string objActualizado = s.Split(';')[0] + ";" + consulta + ";" + curacion + ";" + vacunacion + ";" + estelirizacion + ";" + peluqueria + ";" + lblIdHistoriaClinica.Text;

                    //reemplazo el dato donde esta la posicion de la lista
                    dbServicios[indice] = objActualizado;
                    //reemplazo el archivo con la nueva data
                    StreamWriter A = File.CreateText(Globales.DIRECTORIO_LOCAL + Globales.RUTA_SERVICIOS);
                    foreach (var x in dbServicios)
                    {
                        A.WriteLine(x);
                    }
                    A.Close();
                    MessageBox.Show("El archivo ha sido actualizado correctamente!!!", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                    return;
                }
                indice++;
            }
        }
        public List<string> leerDatos(string ruta)
        {
            //leo los datos de mi archivo
            List<string> db = File.ReadAllLines(ruta).ToList();
            return db;
        }
        public string obtenerUltimoId(List<string> bd)
        {//obtengo el id del ultimo registro en mi archivo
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

        private void FormServicio_Load(object sender, EventArgs e)
        {
            //cargo checkboxes
            cargarCheckboxes();
        }
        void cargarCheckboxes()
        {
            string servicio = obtenerServiciosByIdHistoriaClinica(lblIdHistoriaClinica.Text);
            //cargar los checkboxes
            chbConsulta.Checked = servicio.Split(';')[1].Contains("0")?false:true;
            chbCuracion.Checked = servicio.Split(';')[2].Contains("0")?false:true;
            chbVacunacion.Checked = servicio.Split(';')[3].Contains("0")?false:true;
            chbEstelirizacion.Checked = servicio.Split(';')[4].Contains("0")?false:true;
            chbBanioPeluqueria.Checked = servicio.Split(';')[5].Contains("0")?false:true;
        }
        string obtenerServiciosByIdHistoriaClinica(string idHistoriaClinica)
        {
            string servicioEncontrado = "";
            using (StreamReader sr = new StreamReader(Globales.DIRECTORIO_LOCAL + Globales.RUTA_SERVICIOS))
            {
                string servicio;
                //leo los datos linea por linea
                while ((servicio = sr.ReadLine()) != null)
                {
                    int idDbHistoriaClinica = int.Parse(servicio.Split(';')[6]);
                    if (idDbHistoriaClinica == int.Parse(idHistoriaClinica))
                    {
                        servicioEncontrado = servicio;
                    }
                }
            }
            return servicioEncontrado;
        }
    }
}
