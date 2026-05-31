namespace SistemaTransportes
{
    partial class FormChoferes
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
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtLicencia = new System.Windows.Forms.TextBox();
            this.cbRuta = new System.Windows.Forms.ComboBox();
            this.cbCamion = new System.Windows.Forms.ComboBox();
            this.cbEstado = new System.Windows.Forms.ComboBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.NOMBRE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LICENCIA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ASGINADO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CAMION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ESTADO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnNombre = new System.Windows.Forms.Button();
            this.btnLicencia = new System.Windows.Forms.Button();
            this.btnRutaAsginada = new System.Windows.Forms.Button();
            this.btnCamionAsginado = new System.Windows.Forms.Button();
            this.btnEstado = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(133, 138);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(277, 20);
            this.txtNombre.TabIndex = 5;
            this.txtNombre.TextChanged += new System.EventHandler(this.txtNombre_TextChanged);
            // 
            // txtLicencia
            // 
            this.txtLicencia.Location = new System.Drawing.Point(133, 164);
            this.txtLicencia.Name = "txtLicencia";
            this.txtLicencia.Size = new System.Drawing.Size(277, 20);
            this.txtLicencia.TabIndex = 6;
            this.txtLicencia.TextChanged += new System.EventHandler(this.txtLicencia_TextChanged);
            // 
            // cbRuta
            // 
            this.cbRuta.FormattingEnabled = true;
            this.cbRuta.Items.AddRange(new object[] {
            "CHINAMECA-OTEAPAN",
            "JALTIPAN-AGRARIA",
            "ZARAGOZA-COACOTLA",
            "AREA RURAL",
            "COMODIN"});
            this.cbRuta.Location = new System.Drawing.Point(133, 201);
            this.cbRuta.Name = "cbRuta";
            this.cbRuta.Size = new System.Drawing.Size(277, 21);
            this.cbRuta.TabIndex = 7;
            this.cbRuta.SelectedIndexChanged += new System.EventHandler(this.cbRuta_SelectedIndexChanged);
            // 
            // cbCamion
            // 
            this.cbCamion.FormattingEnabled = true;
            this.cbCamion.Items.AddRange(new object[] {
            "120",
            "U70",
            "207",
            "F5",
            "341"});
            this.cbCamion.Location = new System.Drawing.Point(133, 243);
            this.cbCamion.Name = "cbCamion";
            this.cbCamion.Size = new System.Drawing.Size(277, 21);
            this.cbCamion.TabIndex = 8;
            this.cbCamion.SelectedIndexChanged += new System.EventHandler(this.cbCamion_SelectedIndexChanged);
            // 
            // cbEstado
            // 
            this.cbEstado.FormattingEnabled = true;
            this.cbEstado.Items.AddRange(new object[] {
            "ACTIVO",
            "DESCANSO",
            "CASTIGADO"});
            this.cbEstado.Location = new System.Drawing.Point(133, 275);
            this.cbEstado.Name = "cbEstado";
            this.cbEstado.Size = new System.Drawing.Size(277, 21);
            this.cbEstado.TabIndex = 9;
            this.cbEstado.SelectedIndexChanged += new System.EventHandler(this.cbEstado_SelectedIndexChanged);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(534, 138);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(72, 26);
            this.btnGuardar.TabIndex = 10;
            this.btnGuardar.Text = "GUARDAR";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.Location = new System.Drawing.Point(534, 185);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(72, 22);
            this.btnEditar.TabIndex = 11;
            this.btnEditar.Text = "EDITAR";
            this.btnEditar.UseVisualStyleBackColor = true;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(534, 224);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(69, 26);
            this.btnEliminar.TabIndex = 12;
            this.btnEliminar.Text = "ELIMINAR";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.NOMBRE,
            this.LICENCIA,
            this.ASGINADO,
            this.CAMION,
            this.ESTADO});
            this.dataGridView1.Location = new System.Drawing.Point(107, 315);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(544, 189);
            this.dataGridView1.TabIndex = 13;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // NOMBRE
            // 
            this.NOMBRE.HeaderText = "NOMBRE";
            this.NOMBRE.Name = "NOMBRE";
            // 
            // LICENCIA
            // 
            this.LICENCIA.HeaderText = "LICENCIA";
            this.LICENCIA.Name = "LICENCIA";
            // 
            // ASGINADO
            // 
            this.ASGINADO.HeaderText = "RUTA";
            this.ASGINADO.Name = "ASGINADO";
            // 
            // CAMION
            // 
            this.CAMION.HeaderText = "CAMION";
            this.CAMION.Name = "CAMION";
            // 
            // ESTADO
            // 
            this.ESTADO.HeaderText = "ESTADO";
            this.ESTADO.Name = "ESTADO";
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(534, 272);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(76, 23);
            this.btnSalir.TabIndex = 14;
            this.btnSalir.Text = "SALIR";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnNombre
            // 
            this.btnNombre.Location = new System.Drawing.Point(52, 135);
            this.btnNombre.Name = "btnNombre";
            this.btnNombre.Size = new System.Drawing.Size(75, 23);
            this.btnNombre.TabIndex = 15;
            this.btnNombre.Text = "NOMBRE";
            this.btnNombre.UseVisualStyleBackColor = true;
            this.btnNombre.Click += new System.EventHandler(this.btnNombre_Click);
            // 
            // btnLicencia
            // 
            this.btnLicencia.Location = new System.Drawing.Point(52, 172);
            this.btnLicencia.Name = "btnLicencia";
            this.btnLicencia.Size = new System.Drawing.Size(75, 23);
            this.btnLicencia.TabIndex = 16;
            this.btnLicencia.Text = "LICENCIA";
            this.btnLicencia.UseVisualStyleBackColor = true;
            this.btnLicencia.Click += new System.EventHandler(this.btnLicencia_Click);
            // 
            // btnRutaAsginada
            // 
            this.btnRutaAsginada.Location = new System.Drawing.Point(52, 201);
            this.btnRutaAsginada.Name = "btnRutaAsginada";
            this.btnRutaAsginada.Size = new System.Drawing.Size(75, 22);
            this.btnRutaAsginada.TabIndex = 17;
            this.btnRutaAsginada.Text = "RUTA";
            this.btnRutaAsginada.UseVisualStyleBackColor = true;
            this.btnRutaAsginada.Click += new System.EventHandler(this.btnRutaAsginada_Click);
            // 
            // btnCamionAsginado
            // 
            this.btnCamionAsginado.Location = new System.Drawing.Point(52, 241);
            this.btnCamionAsginado.Name = "btnCamionAsginado";
            this.btnCamionAsginado.Size = new System.Drawing.Size(75, 22);
            this.btnCamionAsginado.TabIndex = 18;
            this.btnCamionAsginado.Text = "CAMION";
            this.btnCamionAsginado.UseVisualStyleBackColor = true;
            this.btnCamionAsginado.Click += new System.EventHandler(this.btnCamionAsginado_Click);
            // 
            // btnEstado
            // 
            this.btnEstado.Location = new System.Drawing.Point(52, 273);
            this.btnEstado.Name = "btnEstado";
            this.btnEstado.Size = new System.Drawing.Size(75, 22);
            this.btnEstado.TabIndex = 19;
            this.btnEstado.Text = "NOMBRE";
            this.btnEstado.UseVisualStyleBackColor = true;
            this.btnEstado.Click += new System.EventHandler(this.btnEstado_Click);
            // 
            // FormChoferes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::SistemaTransportes.Properties.Resources.WhatsApp_Image_2026_05_31_at_4_37_2_PM;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 516);
            this.Controls.Add(this.btnEstado);
            this.Controls.Add(this.btnCamionAsginado);
            this.Controls.Add(this.btnRutaAsginada);
            this.Controls.Add(this.btnLicencia);
            this.Controls.Add(this.btnNombre);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.cbEstado);
            this.Controls.Add(this.cbCamion);
            this.Controls.Add(this.cbRuta);
            this.Controls.Add(this.txtLicencia);
            this.Controls.Add(this.txtNombre);
            this.Name = "FormChoferes";
            this.Text = "FormChoferes";
            this.Load += new System.EventHandler(this.FormChoferes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtLicencia;
        private System.Windows.Forms.ComboBox cbRuta;
        private System.Windows.Forms.ComboBox cbCamion;
        private System.Windows.Forms.ComboBox cbEstado;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn NOMBRE;
        private System.Windows.Forms.DataGridViewTextBoxColumn LICENCIA;
        private System.Windows.Forms.DataGridViewTextBoxColumn ASGINADO;
        private System.Windows.Forms.DataGridViewTextBoxColumn CAMION;
        private System.Windows.Forms.DataGridViewTextBoxColumn ESTADO;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnNombre;
        private System.Windows.Forms.Button btnLicencia;
        private System.Windows.Forms.Button btnRutaAsginada;
        private System.Windows.Forms.Button btnCamionAsginado;
        private System.Windows.Forms.Button btnEstado;
    }
}