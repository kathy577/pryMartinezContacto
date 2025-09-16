using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryMartinezContacto
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        int indice;
       public string[] vecNombre = new string[3];


        private void lblContacto_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
           // vecNombre[0] = "Juan";
          //  vecNombre[1] = "Elisa";
          //  vecNombre[2] = "Catalina";

            lblContacto.Text = vecNombre[0];
        }

        private void btnSeguir_Click(object sender, EventArgs e)
        {
            indice++;
            lblContacto.Text = vecNombre[indice];

            if (vecNombre.Length <= (indice + 1))
            {
                btnSeguir.Enabled = false;
            }
            else
            {
                btnRegresar.Enabled = true;
            }

        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            indice--;
            lblContacto.Text = vecNombre[indice];
            if (indice == 0)
            {
                btnRegresar.Enabled = false;
            }
            else
            {
                btnSeguir.Enabled = true;
            }
        }
    }
}
