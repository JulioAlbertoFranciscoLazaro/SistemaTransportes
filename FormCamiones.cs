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
    public partial class FormCamiones : Form
    {
        int fila = -1;
        internal static int totalCamiones =0; 
        internal static int camionesActivos =0;

        public FormCamiones()
        {
            InitializeComponent();
        }

        private void FormCamiones_Load(object sender, EventArgs e)
        {
            cmbEstado.Items.Add("ACTIVO");
            cmbEstado.Items.Add("EN RUTA");
            cmbEstado.Items.Add("MANTENIMIENTO");
        }

        private void lblPlaca_Click(object sender, EventArgs e)
        {

        }

        private void lblModelo_Click(object sender, EventArgs e)
        {

        }

        private void lblMarca_Click(object sender, EventArgs e)
        {

        }

        private void lblNumero_Click(object sender, EventArgs e)
        {

        }

        private void txtPlaca_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtModelo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMarca_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNCamion_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblEstado_Click(object sender, EventArgs e)
        {

        }

        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            fila = e.RowIndex;

            if (fila >= 0)
            {
                txtPlaca.Text = dataGridView1.Rows[fila].Cells[0].Value.ToString();
                txtModelo.Text = dataGridView1.Rows[fila].Cells[1].Value.ToString();
                txtMarca.Text = dataGridView1.Rows[fila].Cells[2].Value.ToString();
                txtNCamion.Text = dataGridView1.Rows[fila].Cells[3].Value.ToString();
                cmbEstado.Text = dataGridView1.Rows[fila].Cells[4].Value.ToString();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(
        txtPlaca.Text,
        txtModelo.Text,
        txtMarca.Text,
        txtNCamion.Text,
        cmbEstado.Text
    );

           totalCamiones++;

            if (cmbEstado.Text == "ACTIVO")
            {
                camionesActivos++;
            } 
            
            txtPlaca.Clear();
            txtModelo.Clear();
            txtMarca.Clear();
            txtNCamion.Clear();
            cmbEstado.Text = "";

          
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (fila >= 0)
            {
                dataGridView1.Rows[fila].Cells[0].Value = txtPlaca.Text;
                dataGridView1.Rows[fila].Cells[1].Value = txtModelo.Text;
                dataGridView1.Rows[fila].Cells[2].Value = txtMarca.Text;
                dataGridView1.Rows[fila].Cells[3].Value = txtNCamion.Text;
                dataGridView1.Rows[fila].Cells[4].Value = cmbEstado.Text;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtPlaca.Clear();
            txtModelo.Clear();
            txtMarca.Clear();
            txtNCamion.Clear();
            cmbEstado.Text = "";
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblPlaca_Click_1(object sender, EventArgs e)
        {

        }

        private void lblModelo_Click_1(object sender, EventArgs e)
        {

        }

        private void lblMarca_Click_1(object sender, EventArgs e)
        {

        }

        private void lblCamion_Click(object sender, EventArgs e)
        {

        }

        private void lblEstado_Click_1(object sender, EventArgs e)
        {

        }
    }
}
