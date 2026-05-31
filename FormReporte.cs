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
    public partial class FormReporte : Form
    {
        int fila = -1;
        internal static int totalReportes = 0;

        public FormReporte()
        {
            InitializeComponent();

        }

        private void FormReporte_Load(object sender, EventArgs e)
        {

        }

        private void lblCamion_Click(object sender, EventArgs e)
        {

        }

        private void lblChofer_Click(object sender, EventArgs e)
        {

        }

        private void lblMotivo_Click(object sender, EventArgs e)
        {

        }

        private void lblEstado_Click(object sender, EventArgs e)
        {

        }

        private void lblFecha_Click(object sender, EventArgs e)
        {

        }

        private void lblCastigo_Click(object sender, EventArgs e)
        {

        }

        private void txtCamion_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtChofer_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbMotivo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbCastigo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {

        }

        private void rtxtDescripcion_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            fila = e.RowIndex;

            if (fila >= 0)
            {
                txtCamion.Text = dataGridView1.Rows[fila].Cells[0].Value.ToString();
                txtChofer.Text = dataGridView1.Rows[fila].Cells[1].Value.ToString();
                cmbMotivo.Text = dataGridView1.Rows[fila].Cells[2].Value.ToString();
                cmbEstado.Text = dataGridView1.Rows[fila].Cells[3].Value.ToString();
                dtpFecha.Text = dataGridView1.Rows[fila].Cells[4].Value.ToString();
                cmbCastigo.Text = dataGridView1.Rows[fila].Cells[5].Value.ToString();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(
            txtCamion.Text,
            txtChofer.Text,
            cmbMotivo.Text,
            cmbEstado.Text,
            dtpFecha.Text,
            cmbCastigo.Text
            );

            totalReportes++;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (fila >= 0)
            {
                dataGridView1.Rows[fila].Cells[0].Value = txtCamion.Text;
                dataGridView1.Rows[fila].Cells[1].Value = txtChofer.Text;
                dataGridView1.Rows[fila].Cells[2].Value = cmbMotivo.Text;
                dataGridView1.Rows[fila].Cells[3].Value = cmbEstado.Text;
                dataGridView1.Rows[fila].Cells[4].Value = dtpFecha.Text;
                dataGridView1.Rows[fila].Cells[5].Value = cmbCastigo.Text;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (fila >= 0)
            {
                dataGridView1.Rows.RemoveAt(fila);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCamion.Clear();
            txtChofer.Clear();

            cmbMotivo.SelectedIndex = -1;
            cmbEstado.SelectedIndex = -1;
            cmbCastigo.SelectedIndex = -1;

            rtxtDescripcion.Clear();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
