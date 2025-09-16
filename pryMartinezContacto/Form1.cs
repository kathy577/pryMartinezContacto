namespace pryMartinezContacto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string vTelefono;
        string vContacto;

        string[] vecTelefono = new string[5];
        string[] vecContacto = new string[5];

        int indice = 0;
        DateTime vFecha = DateTime.Now;
        int vContador = 0;
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            vContacto = txtContacto.Text;
            vTelefono = txtNumero.Text;
            lstResumen.Items.Add("Contacto: " + vContacto + " - Numero: " + vTelefono);

            vecContacto[indice] = txtContacto.Text;
            vecTelefono[indice] = txtNumero.Text;

            txtContacto.Text = "";
            txtNumero.Text = "";
            lblResultadoCantidad.Focus();

            lblResultadoCantidad.Text = Convert.ToString(vContador);
            lblResultadoFechaHora.Text = Convert.ToString(vFecha);

            vContador = vContador + 1;
            txtNumero.Text = ("Cantidad de contactos" + vContador);
            indice++;

        }

        private void txtNumero_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            if (txtNumero.MaskFull == true)
            {
                btnAgendar.Enabled = true;
            }
            else
            {
                btnAgendar.Enabled = false;
            }
        }

        private void btnVerContactos_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.vecNombre = vecContacto;
            form2.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}       