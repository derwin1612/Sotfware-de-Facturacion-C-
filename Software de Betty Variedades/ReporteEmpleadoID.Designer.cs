namespace Software_de_Betty_Variedades
{
    partial class ReporteEmpleadoID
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReporteEmpleadoID));
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.empleadosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet1 = new Software_de_Betty_Variedades.DataSet1();
            this.gunaGradientPanel1 = new Guna.UI.WinForms.GunaGradientPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtEmpleadoID = new Guna.UI.WinForms.GunaTextBox();
            this.btnGenerarInforme = new Guna.UI.WinForms.GunaButton();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.empleadosTableAdapter = new Software_de_Betty_Variedades.DataSet1TableAdapters.EmpleadosTableAdapter();
            this.empleadosBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet2 = new Software_de_Betty_Variedades.DataSet2();
            this.gunaButton1 = new Guna.UI.WinForms.GunaButton();
            ((System.ComponentModel.ISupportInitialize)(this.empleadosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            this.gunaGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.empleadosBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet2)).BeginInit();
            this.SuspendLayout();
            // 
            // empleadosBindingSource
            // 
            this.empleadosBindingSource.DataMember = "Empleados";
            this.empleadosBindingSource.DataSource = this.dataSet1BindingSource;
            // 
            // dataSet1BindingSource
            // 
            this.dataSet1BindingSource.DataSource = this.dataSet1;
            this.dataSet1BindingSource.Position = 0;
            // 
            // dataSet1
            // 
            this.dataSet1.DataSetName = "DataSet1";
            this.dataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gunaGradientPanel1
            // 
            this.gunaGradientPanel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("gunaGradientPanel1.BackgroundImage")));
            this.gunaGradientPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.gunaGradientPanel1.Controls.Add(this.label1);
            this.gunaGradientPanel1.Controls.Add(this.txtEmpleadoID);
            this.gunaGradientPanel1.GradientColor1 = System.Drawing.Color.FloralWhite;
            this.gunaGradientPanel1.GradientColor2 = System.Drawing.Color.Black;
            this.gunaGradientPanel1.GradientColor3 = System.Drawing.Color.DarkBlue;
            this.gunaGradientPanel1.GradientColor4 = System.Drawing.Color.Navy;
            this.gunaGradientPanel1.Location = new System.Drawing.Point(0, 1);
            this.gunaGradientPanel1.Name = "gunaGradientPanel1";
            this.gunaGradientPanel1.Size = new System.Drawing.Size(982, 104);
            this.gunaGradientPanel1.TabIndex = 0;
            this.gunaGradientPanel1.Text = "gunaGradientPanel1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(95, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(121, 25);
            this.label1.TabIndex = 16;
            this.label1.Text = "Id Empleado";
            // 
            // txtEmpleadoID
            // 
            this.txtEmpleadoID.BackColor = System.Drawing.Color.Transparent;
            this.txtEmpleadoID.BaseColor = System.Drawing.Color.White;
            this.txtEmpleadoID.BorderColor = System.Drawing.Color.Silver;
            this.txtEmpleadoID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmpleadoID.FocusedBaseColor = System.Drawing.Color.White;
            this.txtEmpleadoID.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtEmpleadoID.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtEmpleadoID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmpleadoID.Location = new System.Drawing.Point(90, 44);
            this.txtEmpleadoID.Name = "txtEmpleadoID";
            this.txtEmpleadoID.PasswordChar = '\0';
            this.txtEmpleadoID.Radius = 10;
            this.txtEmpleadoID.SelectedText = "";
            this.txtEmpleadoID.Size = new System.Drawing.Size(190, 34);
            this.txtEmpleadoID.TabIndex = 0;
            // 
            // btnGenerarInforme
            // 
            this.btnGenerarInforme.AnimationHoverSpeed = 0.07F;
            this.btnGenerarInforme.AnimationSpeed = 0.03F;
            this.btnGenerarInforme.BackColor = System.Drawing.Color.Transparent;
            this.btnGenerarInforme.BaseColor = System.Drawing.Color.Gray;
            this.btnGenerarInforme.BorderColor = System.Drawing.Color.Black;
            this.btnGenerarInforme.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnGenerarInforme.FocusedColor = System.Drawing.Color.Empty;
            this.btnGenerarInforme.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnGenerarInforme.ForeColor = System.Drawing.Color.White;
            this.btnGenerarInforme.Image = ((System.Drawing.Image)(resources.GetObject("btnGenerarInforme.Image")));
            this.btnGenerarInforme.ImageSize = new System.Drawing.Size(20, 20);
            this.btnGenerarInforme.Location = new System.Drawing.Point(618, 562);
            this.btnGenerarInforme.Name = "btnGenerarInforme";
            this.btnGenerarInforme.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnGenerarInforme.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnGenerarInforme.OnHoverForeColor = System.Drawing.Color.White;
            this.btnGenerarInforme.OnHoverImage = null;
            this.btnGenerarInforme.OnPressedColor = System.Drawing.Color.Black;
            this.btnGenerarInforme.Radius = 10;
            this.btnGenerarInforme.Size = new System.Drawing.Size(160, 42);
            this.btnGenerarInforme.TabIndex = 1;
            this.btnGenerarInforme.Text = "Generar";
            this.btnGenerarInforme.Click += new System.EventHandler(this.btnGenerarInforme_Click);
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.empleadosBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Software_de_Betty_Variedades.Report5.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 106);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(982, 429);
            this.reportViewer1.TabIndex = 1;
            // 
            // empleadosTableAdapter
            // 
            this.empleadosTableAdapter.ClearBeforeFill = true;
            // 
            // empleadosBindingSource1
            // 
            this.empleadosBindingSource1.DataMember = "Empleados";
            this.empleadosBindingSource1.DataSource = this.dataSet1BindingSource;
            // 
            // dataSet2
            // 
            this.dataSet2.DataSetName = "DataSet2";
            this.dataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gunaButton1
            // 
            this.gunaButton1.AnimationHoverSpeed = 0.07F;
            this.gunaButton1.AnimationSpeed = 0.03F;
            this.gunaButton1.BackColor = System.Drawing.Color.Transparent;
            this.gunaButton1.BaseColor = System.Drawing.Color.Brown;
            this.gunaButton1.BorderColor = System.Drawing.Color.Black;
            this.gunaButton1.DialogResult = System.Windows.Forms.DialogResult.None;
            this.gunaButton1.FocusedColor = System.Drawing.Color.Empty;
            this.gunaButton1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.gunaButton1.ForeColor = System.Drawing.Color.White;
            this.gunaButton1.Image = ((System.Drawing.Image)(resources.GetObject("gunaButton1.Image")));
            this.gunaButton1.ImageSize = new System.Drawing.Size(20, 20);
            this.gunaButton1.Location = new System.Drawing.Point(798, 562);
            this.gunaButton1.Name = "gunaButton1";
            this.gunaButton1.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.gunaButton1.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaButton1.OnHoverForeColor = System.Drawing.Color.White;
            this.gunaButton1.OnHoverImage = null;
            this.gunaButton1.OnPressedColor = System.Drawing.Color.Black;
            this.gunaButton1.Radius = 10;
            this.gunaButton1.Size = new System.Drawing.Size(160, 42);
            this.gunaButton1.TabIndex = 2;
            this.gunaButton1.Text = "Salir";
            this.gunaButton1.Click += new System.EventHandler(this.gunaButton1_Click);
            // 
            // ReporteEmpleadoID
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(983, 630);
            this.Controls.Add(this.gunaButton1);
            this.Controls.Add(this.btnGenerarInforme);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.gunaGradientPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ReporteEmpleadoID";
            this.Text = "ReporteEmpleadoID";
            this.Load += new System.EventHandler(this.ReporteEmpleadoID_Load);
            ((System.ComponentModel.ISupportInitialize)(this.empleadosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            this.gunaGradientPanel1.ResumeLayout(false);
            this.gunaGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.empleadosBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI.WinForms.GunaGradientPanel gunaGradientPanel1;
        private Guna.UI.WinForms.GunaButton btnGenerarInforme;
        private Guna.UI.WinForms.GunaTextBox txtEmpleadoID;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource empleadosBindingSource;
        private System.Windows.Forms.BindingSource dataSet1BindingSource;
        private DataSet1 dataSet1;
        private DataSet1TableAdapters.EmpleadosTableAdapter empleadosTableAdapter;
        private System.Windows.Forms.BindingSource empleadosBindingSource1;
        private DataSet2 dataSet2;
        private System.Windows.Forms.Label label1;
        private Guna.UI.WinForms.GunaButton gunaButton1;
    }
}