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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void btnRegistrarPaciente_Click(object sender, EventArgs e)
        {
            this.Close();
            Form4 form4 = new Form4();
            form4.Show();   
        }

        private void btnModificarRegistro_Click(object sender, EventArgs e)
        {
            this.Close();
            FormHistoriaClinica Form5 = new FormHistoriaClinica();
            Form5.Show();
        }

        private void btnFacturacion_Click(object sender, EventArgs e)
        {
            this.Close();
            FormVentas Form9 = new FormVentas();
            Form9.Show();
        }
        private void Form3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Alt)
            {
                this.Close();
                Form4 form4 = new Form4();
                form4.Show();
            }
        }
    }
}
