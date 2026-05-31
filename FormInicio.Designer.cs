namespace SistemaTransportes
{
    partial class FormInicio
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnCamion = new System.Windows.Forms.Button();
            this.btnEntrar = new System.Windows.Forms.Button();
            this.panelHora = new System.Windows.Forms.Panel();
            this.lblHora = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btnChofer = new System.Windows.Forms.Button();
            this.btnReporte = new System.Windows.Forms.Button();
            this.btnGrafica = new System.Windows.Forms.Button();
            this.btnRuta = new System.Windows.Forms.Button();
            this.panelHora.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCamion
            // 
            this.btnCamion.BackColor = System.Drawing.Color.Transparent;
            this.btnCamion.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCamion.ForeColor = System.Drawing.Color.Black;
            this.btnCamion.Location = new System.Drawing.Point(55, 235);
            this.btnCamion.Name = "btnCamion";
            this.btnCamion.Size = new System.Drawing.Size(135, 104);
            this.btnCamion.TabIndex = 6;
            this.btnCamion.Text = "Gestionar Camiones";
            this.btnCamion.UseVisualStyleBackColor = false;
            this.btnCamion.Click += new System.EventHandler(this.btnCamion_Click);
            // 
            // btnEntrar
            // 
            this.btnEntrar.BackColor = System.Drawing.Color.Transparent;
            this.btnEntrar.Font = new System.Drawing.Font("Impact", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEntrar.ForeColor = System.Drawing.Color.Black;
            this.btnEntrar.Location = new System.Drawing.Point(132, 392);
            this.btnEntrar.Name = "btnEntrar";
            this.btnEntrar.Size = new System.Drawing.Size(391, 81);
            this.btnEntrar.TabIndex = 9;
            this.btnEntrar.Text = "Entrar al Sistema";
            this.btnEntrar.UseVisualStyleBackColor = false;
            this.btnEntrar.Click += new System.EventHandler(this.btnEntrar_Click);
            // 
            // panelHora
            // 
            this.panelHora.BackColor = System.Drawing.Color.Transparent;
            this.panelHora.Controls.Add(this.lblHora);
            this.panelHora.Font = new System.Drawing.Font("Mistral", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelHora.Location = new System.Drawing.Point(320, 140);
            this.panelHora.Name = "panelHora";
            this.panelHora.Size = new System.Drawing.Size(393, 57);
            this.panelHora.TabIndex = 10;
            this.panelHora.Paint += new System.Windows.Forms.PaintEventHandler(this.panelHora_Paint);
            // 
            // lblHora
            // 
            this.lblHora.AutoSize = true;
            this.lblHora.Font = new System.Drawing.Font("Mistral", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHora.Location = new System.Drawing.Point(0, 0);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(0, 33);
            this.lblHora.TabIndex = 0;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btnChofer
            // 
            this.btnChofer.BackColor = System.Drawing.Color.Transparent;
            this.btnChofer.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChofer.ForeColor = System.Drawing.Color.Black;
            this.btnChofer.Location = new System.Drawing.Point(235, 235);
            this.btnChofer.Name = "btnChofer";
            this.btnChofer.Size = new System.Drawing.Size(135, 104);
            this.btnChofer.TabIndex = 11;
            this.btnChofer.Text = "Gestionar Choferes";
            this.btnChofer.UseVisualStyleBackColor = false;
            this.btnChofer.Click += new System.EventHandler(this.btnChofer_Click);
            // 
            // btnReporte
            // 
            this.btnReporte.BackColor = System.Drawing.Color.Transparent;
            this.btnReporte.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReporte.ForeColor = System.Drawing.Color.Black;
            this.btnReporte.Location = new System.Drawing.Point(428, 235);
            this.btnReporte.Name = "btnReporte";
            this.btnReporte.Size = new System.Drawing.Size(135, 104);
            this.btnReporte.TabIndex = 12;
            this.btnReporte.Text = "Gestionar Reportes";
            this.btnReporte.UseVisualStyleBackColor = false;
            this.btnReporte.Click += new System.EventHandler(this.btnReporte_Click_1);
            // 
            // btnGrafica
            // 
            this.btnGrafica.BackColor = System.Drawing.Color.Transparent;
            this.btnGrafica.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGrafica.ForeColor = System.Drawing.Color.Black;
            this.btnGrafica.Location = new System.Drawing.Point(612, 235);
            this.btnGrafica.Name = "btnGrafica";
            this.btnGrafica.Size = new System.Drawing.Size(153, 104);
            this.btnGrafica.TabIndex = 13;
            this.btnGrafica.Text = "Ver Estadisticas del Sistema";
            this.btnGrafica.UseVisualStyleBackColor = false;
            this.btnGrafica.Click += new System.EventHandler(this.btnGrafica_Click_1);
            // 
            // btnRuta
            // 
            this.btnRuta.BackColor = System.Drawing.Color.Transparent;
            this.btnRuta.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRuta.ForeColor = System.Drawing.Color.Black;
            this.btnRuta.Location = new System.Drawing.Point(810, 235);
            this.btnRuta.Name = "btnRuta";
            this.btnRuta.Size = new System.Drawing.Size(135, 104);
            this.btnRuta.TabIndex = 14;
            this.btnRuta.Text = "Gestionar Rutas y Recorridos\r\n";
            this.btnRuta.UseVisualStyleBackColor = false;
            this.btnRuta.Click += new System.EventHandler(this.btnRuta_Click_1);
            // 
            // FormInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Aqua;
            this.BackgroundImage = global::SistemaTransportes.Properties.Resources.WhatsApp_Image_2026_05_31_at_4_37__PM;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1020, 658);
            this.Controls.Add(this.btnRuta);
            this.Controls.Add(this.btnGrafica);
            this.Controls.Add(this.btnReporte);
            this.Controls.Add(this.btnChofer);
            this.Controls.Add(this.panelHora);
            this.Controls.Add(this.btnEntrar);
            this.Controls.Add(this.btnCamion);
            this.Font = new System.Drawing.Font("Mistral", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormInicio";
            this.Text = "FormInicio";
            this.Load += new System.EventHandler(this.FormInicio_Load);
            this.panelHora.ResumeLayout(false);
            this.panelHora.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnCamion;
        private System.Windows.Forms.Button btnEntrar;
        private System.Windows.Forms.Panel panelHora;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnChofer;
        private System.Windows.Forms.Button btnReporte;
        private System.Windows.Forms.Button btnGrafica;
        private System.Windows.Forms.Button btnRuta;
    }
}