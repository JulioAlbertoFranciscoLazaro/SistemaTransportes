using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SistemaTransportes
{
    public partial class FormGrafica : Form
    {
        public FormGrafica()
        {
            InitializeComponent();
        }

        private void CargarGrafica()
        {
             chart1.Series.Clear();

            Series serie = new Series("Datos");
            serie.ChartType = SeriesChartType.Column;

            int autobuses = FormCamiones.totalCamiones;
            int choferes = FormChoferes.totalChoferes;
            int reportes = FormReporte.totalReportes;
            int activos = FormCamiones.camionesActivos;

            serie.Points.AddXY("Autobuses", autobuses);
            serie.Points.AddXY("Choferes", choferes);
            serie.Points.AddXY("Reportes", reportes);
            serie.Points.AddXY("Activos", activos);

            chart1.Series.Add(serie);

            chart1.ChartAreas[0].AxisY.Minimum = 0;
            chart1.ChartAreas[0].AxisY.Maximum = 10;
        }

        private void FormGrafica_Load(object sender, EventArgs e)
        {
            CargarGrafica();
        }
        private void chart1_Click(object sender, EventArgs e)
        {

        }

      
    }
}
