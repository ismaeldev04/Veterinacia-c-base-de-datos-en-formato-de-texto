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
    public partial class FormDescuento : Form
    {
        public string subTotal { get; set; }
        public FormDescuento(string subTotal)
        {
            this.subTotal = subTotal;
            InitializeComponent();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            //valida que solo se ingresen numeros
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void btnAgregarDescuento_Click(object sender, EventArgs e)
        {
            //logica para descuento
            double conversion = (double.Parse(subTotal) / 100) * double.Parse(txtDescuento.Text);
            subTotal = conversion.ToString();
            MessageBox.Show("Descuento aplicado!", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //este dialog devuelve un booleano
            this.DialogResult = DialogResult.OK;
            this.Close();

        }
    }
}
