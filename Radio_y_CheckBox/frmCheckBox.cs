using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Radio_y_CheckBox
{
    public partial class frmCheckBox : Form
    {
        public frmCheckBox()
        {
            InitializeComponent();
        }

        private void btnTotal_Click(object sender, EventArgs e)
        {
            int total = 0;
            string servicios = "";
            if (chkAgua.Checked)
            {
                total += 15;
                servicios += "Agua";
            }
            if (chkRefresco.Checked)
            {
                total += 25;
                servicios += "Refresco";
            }
            if (chkChocolate.Checked)
            {
                total += 35;
                servicios += "Chocolate";
            }
            

            MessageBox.Show("Servicios seleccionados" + 
                servicios + "\nTotal a pagar" +
                total, "Uso Checkbox",
                MessageBoxButtons.OK,
                MessageBoxIcon.Exclamation);
           
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            chkAgua.Checked = false;
            chkRefresco.Checked = false;
            chkChocolate.Checked = false;
        }
    }

}
