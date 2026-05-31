using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;

namespace SistemaTransportes
{
    public partial class Form1 : Form
    {
        List<Chofer> listaChoferes = new List<Chofer>();
        int id = 1;
        private object panel1Contenedor;

        public Form1()
        {
            InitializeComponent();
            {
                {
                    listaChoferes = new List<Chofer>()
    {
        new Chofer()
        {
            Numero = "292",
            Nombre = "Mario Torres",
            Camion = "207",
            Ruta = "Zaragoza-Coacotla"
        },

        new Chofer()
        {
            Numero = "450",
            Nombre = "Miguel Torres",
            Camion = "120",
            Ruta = "Chinameca-Oteapan"
        },

        new Chofer()
        {
            Numero = "545",
            Nombre = "Miguel Torres",
            Camion = "U70",
            Ruta = "Jaltipan-Agraria"
        },


        new Chofer()
        {
            Numero = "141",
            Nombre = "Miguel Torres",
            Camion = "F5",
            Ruta = "Area Rural"
        },


        new Chofer()
        {
            Numero = "321",
            Nombre = "Ramon Martinez",
            Camion = "341",
            Ruta = "Comodin"
        }
    };

                    cbChofer.Items.Clear();

                    foreach (Chofer c in listaChoferes)
                    {
                        cbChofer.Items.Add(c.Numero);
                    }
                }
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void PanelMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            FormInicio inicio = new FormInicio();
            inicio.Show();

            this.Hide();
        }
        

        private void btnRegistro_Click(object sender, EventArgs e)
        {
            FormRegistro registro = new FormRegistro();
            registro.Show();

            this.Hide();
        }

        private void btnChoferes_Click(object sender, EventArgs e)
        {
            FormChoferes frm = new FormChoferes();
            frm.Show();
        }

        private void btnCamiones_Click(object sender, EventArgs e)
        {
            FormCamiones frm = new FormCamiones();
            frm.Show();
        }

        private void btnRutas_Click(object sender, EventArgs e)
        {
            FormRutas frm = new FormRutas();
            frm.Show();
        }
        private void btnReporte_Click_1(object sender, EventArgs e)
        {
            FormReporte fr = new FormReporte();
            fr.Show();
        }
      
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panelSuperior_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblRESGISTRO_Click(object sender, EventArgs e)
        {

        }

        private void lblHora_Click(object sender, EventArgs e)
        {
            lblHora.Text = DateTime.Now.ToLongTimeString();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
           
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lblNombre_Click(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblChofer_Click(object sender, EventArgs e)
        {

        }

        private void cbChofer_SelectedIndexChanged(object sender, EventArgs e)
        {
            Chofer choferEncontrado = listaChoferes
                .FirstOrDefault(c => c.Numero == cbChofer.Text);

            if (choferEncontrado != null)
            {
                txtNombre.Text = choferEncontrado.Nombre;
                txtCamion.Text = choferEncontrado.Camion;
                cbRuta.Text = choferEncontrado.Ruta;
            }
        }
        private void lblRuta_Click(object sender, EventArgs e)
        {
            string ruta = "";

            if (cbRuta.SelectedItem != null)
            {
                ruta = cbRuta.SelectedItem.ToString();
            }
        }

        private void cbRuta_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblCamion_Click(object sender, EventArgs e)
        {

        }

        private void txtCamion_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text != "" &&
                cbChofer.Text != "" &&
                txtCamion.Text != "" &&
                cbRuta.Text != "")
            {
                V.Rows.Add(
                    id,
                    txtNombre.Text,
                    cbChofer.Text,
                    txtCamion.Text,
                    cbRuta.Text,
                    DateTime.Now.ToShortTimeString()
                );

                id++;
            }
            else
            {
                MessageBox.Show("Completa todos los campos");
            }

        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtCamion.Clear();

            cbChofer.SelectedIndex = -1;
            cbRuta.Text = "";

            txtNombre.Focus();

        }
        private void dgvRegistro_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void Form1_Load_1(object sender, EventArgs e)
        {
            cbChofer.DataSource = listaChoferes;

            cbChofer.DisplayMember = "Numero";
            cbChofer.ValueMember = "Numero";
        }
        private void bntLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtCamion.Clear();

            cbChofer.SelectedIndex = -1;
            cbRuta.Text = "";

            V.Rows.Clear();
            id = 1;
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            lblHora.Text = DateTime.Now.ToLongTimeString();
        }

        private void btnGrafica_Click(object sender, EventArgs e)
        {
            FormGrafica fg = new FormGrafica();
            fg.Show();

        }

        
    }

}

