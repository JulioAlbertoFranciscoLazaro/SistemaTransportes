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
    public partial class FormChoferes : Form
    {
        int fila = -1;
        internal static int totalChoferes =0;
        

        public FormChoferes()
        {
            InitializeComponent();
        }

        private void lblNombre_Click(object sender, EventArgs e)
        {

        }

        private void lblLicencia_Click(object sender, EventArgs e)
        {

        }

        private void lblRuta_Click(object sender, EventArgs e)
        {

        }

        private void lblCamion_Click(object sender, EventArgs e)
        {

        }

        private void lblEstado_Click(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLicencia_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbRuta_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbCamion_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(
       txtNombre.Text,
       txtLicencia.Text,
       cbRuta.Text,
       cbCamion.Text,
       cbEstado.Text
   );

            totalChoferes++;

            MessageBox.Show("Chofer guardado correctamente");

            txtNombre.Clear();
            txtLicencia.Clear();
            cbRuta.SelectedIndex = -1;
            cbCamion.SelectedIndex = -1;
            cbEstado.SelectedIndex = -1;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (fila >= 0)
            {
                dataGridView1.Rows[fila].Cells[0].Value = txtNombre.Text;
                dataGridView1.Rows[fila].Cells[1].Value = txtLicencia.Text;
                dataGridView1.Rows[fila].Cells[2].Value = cbRuta.Text;
                dataGridView1.Rows[fila].Cells[3].Value = cbCamion.Text;
                dataGridView1.Rows[fila].Cells[4].Value = cbEstado.Text;

                MessageBox.Show("Registro actualizado");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);

                MessageBox.Show("Registro eliminado");
            }
        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            fila = e.RowIndex;

            if (fila >= 0)
            {
                txtNombre.Text = dataGridView1.Rows[fila].Cells[0].Value.ToString();
                txtLicencia.Text = dataGridView1.Rows[fila].Cells[1].Value.ToString();
                cbRuta.Text = dataGridView1.Rows[fila].Cells[2].Value.ToString();
                cbCamion.Text = dataGridView1.Rows[fila].Cells[3].Value.ToString();
                cbEstado.Text = dataGridView1.Rows[fila].Cells[4].Value.ToString();
            }
        }

        private void FormChoferes_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns[0].HeaderText = "NOMBRE";
            dataGridView1.Columns[1].HeaderText = "LICENCIA";
            dataGridView1.Columns[2].HeaderText = "RUTA";
            dataGridView1.Columns[3].HeaderText = "CAMIÓN";
            dataGridView1.Columns[4].HeaderText = "ESTADO";
        }

        private void btnNombre_Click(object sender, EventArgs e)
        {

        }

        private void btnLicencia_Click(object sender, EventArgs e)
        {

        }

        private void btnRutaAsginada_Click(object sender, EventArgs e)
        {

        }

        private void btnCamionAsginado_Click(object sender, EventArgs e)
        {

        }

        private void btnEstado_Click(object sender, EventArgs e)
        {

        }
    }
}
