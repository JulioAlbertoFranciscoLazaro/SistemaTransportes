using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaTransportes
{
    public partial class FormInicio : Form
    {
        public FormInicio()
        {
            InitializeComponent();
        }

        private void lblIncio_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lblSistema_Click(object sender, EventArgs e)
        {

        }

        private void lblGestion_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();

            DialogResult resultado;

            resultado = MessageBox.Show(
                "¿Deseas salir del sistema?",
                "Salir",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnInfo_Click(object sender, EventArgs e)
        {

        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
        }

        private void panelHora_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FormInicio_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblHora.Text = DateTime.Now.ToString("dd/MM/yyyy  hh:mm:ss tt");
        }

        private void btnCamion_Click(object sender, EventArgs e)
        {
            FormCamiones frm = new FormCamiones();
            frm.Show();
        }

        private void btnChofer_Click(object sender, EventArgs e)
        {
            FormChoferes frm = new FormChoferes();
            frm.Show();
        }

        private void btnReporte_Click_1(object sender, EventArgs e)
        {
            FormReporte fr = new FormReporte();
            fr.Show();
        }

        private void btnGrafica_Click_1(object sender, EventArgs e)
        {
            FormGrafica fg = new FormGrafica();
            fg.Show();
        }

        private void btnRuta_Click_1(object sender, EventArgs e)
        {
            FormRutas frm = new FormRutas();
            frm.Show();
        }
    }
}
