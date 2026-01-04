namespace Software_de_Betty_Variedades
{
    partial class ReporteventasxEmpleados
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReporteventasxEmpleados));
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.dataTable1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet2 = new Software_de_Betty_Variedades.DataSet2();
            this.gunaGradientPanel1 = new Guna.UI.WinForms.GunaGradientPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dateTimePickerFechaFin = new Guna.UI.WinForms.GunaDateTimePicker();
            this.dateTimePickerFechaInicio = new Guna.UI.WinForms.GunaDateTimePicker();
            this.txtEmpleadoID = new Guna.UI.WinForms.GunaTextBox();
            this.button1 = new Guna.UI.WinForms.GunaButton();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.dataSet2BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataTable1TableAdapter = new Software_de_Betty_Variedades.DataSet2TableAdapters.DataTable1TableAdapter();
            this.betty_VariedadesOficialDataSet1 = new Software_de_Betty_Variedades.Betty_VariedadesOficialDataSet();
            this.gunaButton1 = new Guna.UI.WinForms.GunaButton();
            ((System.ComponentModel.ISupportInitialize)(this.dataTable1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet2)).BeginInit();
            this.gunaGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet2BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.betty_VariedadesOficialDataSet1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataTable1BindingSource
            // 
            this.dataTable1BindingSource.DataMember = "DataTable1";
            this.dataTable1BindingSource.DataSource = this.dataSet2;
            // 
            // dataSet2
            // 
            this.dataSet2.DataSetName = "DataSet2";
            this.dataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gunaGradientPanel1
            // 
            this.gunaGradientPanel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("gunaGradientPanel1.BackgroundImage")));
            this.gunaGradientPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.gunaGradientPanel1.Controls.Add(this.label3);
            this.gunaGradientPanel1.Controls.Add(this.label2);
            this.gunaGradientPanel1.Controls.Add(this.label1);
            this.gunaGradientPanel1.Controls.Add(this.dateTimePickerFechaFin);
            this.gunaGradientPanel1.Controls.Add(this.dateTimePickerFechaInicio);
            this.gunaGradientPanel1.Controls.Add(this.txtEmpleadoID);
            this.gunaGradientPanel1.GradientColor1 = System.Drawing.Color.SteelBlue;
            this.gunaGradientPanel1.GradientColor2 = System.Drawing.Color.SteelBlue;
            this.gunaGradientPanel1.GradientColor3 = System.Drawing.Color.SteelBlue;
            this.gunaGradientPanel1.GradientColor4 = System.Drawing.Color.Black;
            this.gunaGradientPanel1.Location = new System.Drawing.Point(0, 2);
            this.gunaGradientPanel1.Name = "gunaGradientPanel1";
            this.gunaGradientPanel1.Size = new System.Drawing.Size(998, 108);
            this.gunaGradientPanel1.TabIndex = 0;
            this.gunaGradientPanel1.Text = "gunaGradientPanel1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(507, 21);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 25);
            this.label3.TabIndex = 17;
            this.label3.Text = "Hasta";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(250, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 25);
            this.label2.TabIndex = 16;
            this.label2.Text = "Desde";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(40, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(121, 25);
            this.label1.TabIndex = 15;
            this.label1.Text = "Id Empleado";
            // 
            // dateTimePickerFechaFin
            // 
            this.dateTimePickerFechaFin.BackColor = System.Drawing.Color.Transparent;
            this.dateTimePickerFechaFin.BaseColor = System.Drawing.Color.White;
            this.dateTimePickerFechaFin.BorderColor = System.Drawing.Color.Silver;
            this.dateTimePickerFechaFin.CustomFormat = null;
            this.dateTimePickerFechaFin.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.dateTimePickerFechaFin.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dateTimePickerFechaFin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dateTimePickerFechaFin.ForeColor = System.Drawing.Color.Black;
            this.dateTimePickerFechaFin.Location = new System.Drawing.Point(503, 49);
            this.dateTimePickerFechaFin.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dateTimePickerFechaFin.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dateTimePickerFechaFin.Name = "dateTimePickerFechaFin";
            this.dateTimePickerFechaFin.OnHoverBaseColor = System.Drawing.Color.White;
            this.dateTimePickerFechaFin.OnHoverBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dateTimePickerFechaFin.OnHoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dateTimePickerFechaFin.OnPressedColor = System.Drawing.Color.Black;
            this.dateTimePickerFechaFin.Radius = 10;
            this.dateTimePickerFechaFin.Size = new System.Drawing.Size(223, 30);
            this.dateTimePickerFechaFin.TabIndex = 3;
            this.dateTimePickerFechaFin.Text = "Sunday, April 14, 2024";
            this.dateTimePickerFechaFin.Value = new System.DateTime(2024, 4, 14, 18, 8, 37, 889);
            // 
            // dateTimePickerFechaInicio
            // 
            this.dateTimePickerFechaInicio.BackColor = System.Drawing.Color.Transparent;
            this.dateTimePickerFechaInicio.BaseColor = System.Drawing.Color.White;
            this.dateTimePickerFechaInicio.BorderColor = System.Drawing.Color.Silver;
            this.dateTimePickerFechaInicio.CustomFormat = null;
            this.dateTimePickerFechaInicio.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.dateTimePickerFechaInicio.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dateTimePickerFechaInicio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dateTimePickerFechaInicio.ForeColor = System.Drawing.Color.Black;
            this.dateTimePickerFechaInicio.Location = new System.Drawing.Point(255, 49);
            this.dateTimePickerFechaInicio.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dateTimePickerFechaInicio.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dateTimePickerFechaInicio.Name = "dateTimePickerFechaInicio";
            this.dateTimePickerFechaInicio.OnHoverBaseColor = System.Drawing.Color.White;
            this.dateTimePickerFechaInicio.OnHoverBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dateTimePickerFechaInicio.OnHoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dateTimePickerFechaInicio.OnPressedColor = System.Drawing.Color.Black;
            this.dateTimePickerFechaInicio.Radius = 10;
            this.dateTimePickerFechaInicio.Size = new System.Drawing.Size(223, 30);
            this.dateTimePickerFechaInicio.TabIndex = 2;
            this.dateTimePickerFechaInicio.Text = "Sunday, April 14, 2024";
            this.dateTimePickerFechaInicio.Value = new System.DateTime(2024, 4, 14, 18, 8, 35, 221);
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
            this.txtEmpleadoID.Location = new System.Drawing.Point(34, 49);
            this.txtEmpleadoID.Name = "txtEmpleadoID";
            this.txtEmpleadoID.PasswordChar = '\0';
            this.txtEmpleadoID.Radius = 10;
            this.txtEmpleadoID.SelectedText = "";
            this.txtEmpleadoID.Size = new System.Drawing.Size(160, 32);
            this.txtEmpleadoID.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.AnimationHoverSpeed = 0.07F;
            this.button1.AnimationSpeed = 0.03F;
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.BaseColor = System.Drawing.Color.DarkSlateGray;
            this.button1.BorderColor = System.Drawing.Color.Black;
            this.button1.DialogResult = System.Windows.Forms.DialogResult.None;
            this.button1.FocusedColor = System.Drawing.Color.Empty;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageSize = new System.Drawing.Size(20, 20);
            this.button1.Location = new System.Drawing.Point(620, 612);
            this.button1.Name = "button1";
            this.button1.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.button1.OnHoverBorderColor = System.Drawing.Color.Black;
            this.button1.OnHoverForeColor = System.Drawing.Color.White;
            this.button1.OnHoverImage = null;
            this.button1.OnPressedColor = System.Drawing.Color.Black;
            this.button1.Radius = 15;
            this.button1.Size = new System.Drawing.Size(160, 42);
            this.button1.TabIndex = 1;
            this.button1.Text = "Generar";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.dataTable1BindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Software_de_Betty_Variedades.Report6.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 109);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(998, 474);
            this.reportViewer1.TabIndex = 1;
            // 
            // dataSet2BindingSource
            // 
            this.dataSet2BindingSource.DataSource = this.dataSet2;
            this.dataSet2BindingSource.Position = 0;
            // 
            // dataTable1TableAdapter
            // 
            this.dataTable1TableAdapter.ClearBeforeFill = true;
            // 
            // betty_VariedadesOficialDataSet1
            // 
            this.betty_VariedadesOficialDataSet1.DataSetName = "Betty_VariedadesOficialDataSet";
            this.betty_VariedadesOficialDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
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
            this.gunaButton1.Location = new System.Drawing.Point(797, 612);
            this.gunaButton1.Name = "gunaButton1";
            this.gunaButton1.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.gunaButton1.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaButton1.OnHoverForeColor = System.Drawing.Color.White;
            this.gunaButton1.OnHoverImage = null;
            this.gunaButton1.OnPressedColor = System.Drawing.Color.Black;
            this.gunaButton1.Radius = 15;
            this.gunaButton1.Size = new System.Drawing.Size(160, 42);
            this.gunaButton1.TabIndex = 2;
            this.gunaButton1.Text = "Salir";
            this.gunaButton1.Click += new System.EventHandler(this.gunaButton1_Click);
            // 
            // ReporteventasxEmpleados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(994, 678);
            this.Controls.Add(this.gunaButton1);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.gunaGradientPanel1);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ReporteventasxEmpleados";
            this.Text = "ReporteventasxEmpleados";
            this.Load += new System.EventHandler(this.ReporteventasxEmpleados_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataTable1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet2)).EndInit();
            this.gunaGradientPanel1.ResumeLayout(false);
            this.gunaGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet2BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.betty_VariedadesOficialDataSet1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI.WinForms.GunaGradientPanel gunaGradientPanel1;
        private Guna.UI.WinForms.GunaButton button1;
        private Guna.UI.WinForms.GunaTextBox txtEmpleadoID;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private Guna.UI.WinForms.GunaDateTimePicker dateTimePickerFechaFin;
        private Guna.UI.WinForms.GunaDateTimePicker dateTimePickerFechaInicio;
        private System.Windows.Forms.BindingSource dataTable1BindingSource;
        private DataSet2 dataSet2;
        private System.Windows.Forms.BindingSource dataSet2BindingSource;
        private DataSet2TableAdapters.DataTable1TableAdapter dataTable1TableAdapter;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private Betty_VariedadesOficialDataSet betty_VariedadesOficialDataSet1;
        private Guna.UI.WinForms.GunaButton gunaButton1;
    }
}