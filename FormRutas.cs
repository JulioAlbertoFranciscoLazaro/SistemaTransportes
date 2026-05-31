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
    public partial class FormRutas : Form
    {
        public FormRutas()
        {
            InitializeComponent();
        }

        private void FormRutas_Load(object sender, EventArgs e)
        {
            cmbRuta.Items.Add("ZARAGOZA - COACOTLA");
            cmbRuta.Items.Add("JALTIPAN - AGRARIA");
            cmbRuta.Items.Add("CHINAMECA - OTEAPAN");
            cmbRuta.Items.Add("AREA RURAL");
            cmbRuta.Items.Add("COMODIN");

            cmbEstado.Items.Add("A tiempo");
            cmbEstado.Items.Add("Retrasado");
            cmbEstado.Items.Add("Durmiendo");
        }
        private void lblRuta_Click(object sender, EventArgs e)
        {

        }
        private void lblHoraSalida_Click(object sender, EventArgs e)
        {

        }

        private void lblHoraLlegada_Click(object sender, EventArgs e)
        {

        }

        private void lblEstado_Click(object sender, EventArgs e)
        {

        }

        private void lblObservaciones_Click(object sender, EventArgs e)
        {

        }

        private void cmbRuta_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dtSalida_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtLlegada_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtObservacion_TextChanged(object sender, EventArgs e)
        {

        }

         private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

                cmbRuta.Text = fila.Cells[0].Value.ToString();
                dtSalida.Text = fila.Cells[1].Value.ToString();
                dtLlegada.Text = fila.Cells[2].Value.ToString();
                cmbEstado.Text = fila.Cells[3].Value.ToString();
                txtObservacion.Text = fila.Cells[4].Value.ToString();
            }
        }
   private void btnGuardar_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(
     cmbRuta.Text,
     dtSalida.Text,
     dtLlegada.Text,
     cmbEstado.Text,
     txtObservacion.Text
 );
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.CurrentRow.Cells[0].Value = cmbRuta.Text;
                dataGridView1.CurrentRow.Cells[1].Value = dtSalida.Text;
                dataGridView1.CurrentRow.Cells[2].Value = dtLlegada.Text;
                dataGridView1.CurrentRow.Cells[3].Value = cmbEstado.Text;
                dataGridView1.CurrentRow.Cells[4].Value = txtObservacion.Text;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            }
        }

        private void btnImprimirTicket_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "===== TICKET DE RUTA =====" +
        "\nRuta: " + cmbRuta.Text +
        "\nSalida: " + dtSalida.Text +
        "\nLlegada: " + dtLlegada.Text +
        "\nEstado: " + cmbEstado.Text +
        "\nObservacion: " + txtObservacion.Text +
        "\n\nParadas:" +
        "\n- Terminal Central" +
        "\n- Caseta 1" +
        "\n- Caseta 2" +
        "\n- Destino Final" +
        "\n\nSELLO AUTORIZADO"
    );
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cmbRuta.SelectedIndex = -1;
            cmbEstado.SelectedIndex = -1;
            txtObservacion.Clear();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
       
}
