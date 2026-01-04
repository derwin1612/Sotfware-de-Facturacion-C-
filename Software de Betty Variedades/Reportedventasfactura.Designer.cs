namespace Software_de_Betty_Variedades
{
    partial class Reportedventasfactura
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Reportedventasfactura));
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.buscarFacturasPorFechaYClienteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet5 = new Software_de_Betty_Variedades.DataSet5();
            this.dateTimePickerFechaInicio = new Guna.UI.WinForms.GunaDateTimePicker();
            this.dateTimePickerFechaFin = new Guna.UI.WinForms.GunaDateTimePicker();
            this.txtNombreCliente = new Guna.UI.WinForms.GunaTextBox();
            this.Button1 = new Guna.UI.WinForms.GunaButton();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.buscarFacturasPorFechaYClienteTableAdapter = new Software_de_Betty_Variedades.DataSet5TableAdapters.BuscarFacturasPorFechaYClienteTableAdapter();
            this.gunaGradientPanel1 = new Guna.UI.WinForms.GunaGradientPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gunaButton1 = new Guna.UI.WinForms.GunaButton();
            ((System.ComponentModel.ISupportInitialize)(this.buscarFacturasPorFechaYClienteBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet5)).BeginInit();
            this.gunaGradientPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // buscarFacturasPorFechaYClienteBindingSource
            // 
            this.buscarFacturasPorFechaYClienteBindingSource.DataMember = "BuscarFacturasPorFechaYCliente";
            this.buscarFacturasPorFechaYClienteBindingSource.DataSource = this.dataSet5;
            // 
            // dataSet5
            // 
            this.dataSet5.DataSetName = "DataSet5";
            this.dataSet5.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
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
            this.dateTimePickerFechaInicio.Location = new System.Drawing.Point(61, 47);
            this.dateTimePickerFechaInicio.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dateTimePickerFechaInicio.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dateTimePickerFechaInicio.Name = "dateTimePickerFechaInicio";
            this.dateTimePickerFechaInicio.OnHoverBaseColor = System.Drawing.Color.White;
            this.dateTimePickerFechaInicio.OnHoverBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dateTimePickerFechaInicio.OnHoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dateTimePickerFechaInicio.OnPressedColor = System.Drawing.Color.Black;
            this.dateTimePickerFechaInicio.Radius = 10;
            this.dateTimePickerFechaInicio.Size = new System.Drawing.Size(223, 30);
            this.dateTimePickerFechaInicio.TabIndex = 0;
            this.dateTimePickerFechaInicio.Text = "Tuesday, April 16, 2024";
            this.dateTimePickerFechaInicio.Value = new System.DateTime(2024, 4, 16, 9, 3, 35, 11);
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
            this.dateTimePickerFechaFin.Location = new System.Drawing.Point(358, 47);
            this.dateTimePickerFechaFin.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dateTimePickerFechaFin.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dateTimePickerFechaFin.Name = "dateTimePickerFechaFin";
            this.dateTimePickerFechaFin.OnHoverBaseColor = System.Drawing.Color.White;
            this.dateTimePickerFechaFin.OnHoverBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dateTimePickerFechaFin.OnHoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dateTimePickerFechaFin.OnPressedColor = System.Drawing.Color.Black;
            this.dateTimePickerFechaFin.Radius = 10;
            this.dateTimePickerFechaFin.Size = new System.Drawing.Size(223, 30);
            this.dateTimePickerFechaFin.TabIndex = 1;
            this.dateTimePickerFechaFin.Text = "Tuesday, April 16, 2024";
            this.dateTimePickerFechaFin.Value = new System.DateTime(2024, 4, 16, 9, 3, 35, 11);
            // 
            // txtNombreCliente
            // 
            this.txtNombreCliente.BackColor = System.Drawing.Color.Transparent;
            this.txtNombreCliente.BaseColor = System.Drawing.Color.White;
            this.txtNombreCliente.BorderColor = System.Drawing.Color.Silver;
            this.txtNombreCliente.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNombreCliente.FocusedBaseColor = System.Drawing.Color.White;
            this.txtNombreCliente.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtNombreCliente.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtNombreCliente.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNombreCliente.Location = new System.Drawing.Point(52, 584);
            this.txtNombreCliente.Name = "txtNombreCliente";
            this.txtNombreCliente.PasswordChar = '\0';
            this.txtNombreCliente.Radius = 10;
            this.txtNombreCliente.SelectedText = "";
            this.txtNombreCliente.Size = new System.Drawing.Size(203, 32);
            this.txtNombreCliente.TabIndex = 2;
            // 
            // Button1
            // 
            this.Button1.AnimationHoverSpeed = 0.07F;
            this.Button1.AnimationSpeed = 0.03F;
            this.Button1.BackColor = System.Drawing.Color.Transparent;
            this.Button1.BaseColor = System.Drawing.Color.DimGray;
            this.Button1.BorderColor = System.Drawing.Color.Black;
            this.Button1.DialogResult = System.Windows.Forms.DialogResult.None;
            this.Button1.FocusedColor = System.Drawing.Color.Empty;
            this.Button1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Button1.ForeColor = System.Drawing.Color.White;
            this.Button1.Image = ((System.Drawing.Image)(resources.GetObject("Button1.Image")));
            this.Button1.ImageSize = new System.Drawing.Size(20, 20);
            this.Button1.Location = new System.Drawing.Point(461, 580);
            this.Button1.Name = "Button1";
            this.Button1.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.Button1.OnHoverBorderColor = System.Drawing.Color.Black;
            this.Button1.OnHoverForeColor = System.Drawing.Color.White;
            this.Button1.OnHoverImage = null;
            this.Button1.OnPressedColor = System.Drawing.Color.Black;
            this.Button1.Radius = 13;
            this.Button1.Size = new System.Drawing.Size(160, 42);
            this.Button1.TabIndex = 3;
            this.Button1.Text = "Generar";
            this.Button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.buscarFacturasPorFechaYClienteBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Software_de_Betty_Variedades.Report9.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(1, 104);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(847, 437);
            this.reportViewer1.TabIndex = 4;
            // 
            // buscarFacturasPorFechaYClienteTableAdapter
            // 
            this.buscarFacturasPorFechaYClienteTableAdapter.ClearBeforeFill = true;
            // 
            // gunaGradientPanel1
            // 
            this.gunaGradientPanel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("gunaGradientPanel1.BackgroundImage")));
            this.gunaGradientPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.gunaGradientPanel1.Controls.Add(this.label3);
            this.gunaGradientPanel1.Controls.Add(this.dateTimePickerFechaInicio);
            this.gunaGradientPanel1.Controls.Add(this.label2);
            this.gunaGradientPanel1.Controls.Add(this.dateTimePickerFechaFin);
            this.gunaGradientPanel1.GradientColor1 = System.Drawing.Color.ForestGreen;
            this.gunaGradientPanel1.GradientColor2 = System.Drawing.Color.DarkSlateGray;
            this.gunaGradientPanel1.GradientColor3 = System.Drawing.Color.DarkSlateGray;
            this.gunaGradientPanel1.GradientColor4 = System.Drawing.Color.DarkSlateGray;
            this.gunaGradientPanel1.Location = new System.Drawing.Point(1, 0);
            this.gunaGradientPanel1.Name = "gunaGradientPanel1";
            this.gunaGradientPanel1.Size = new System.Drawing.Size(824, 110);
            this.gunaGradientPanel1.TabIndex = 5;
            this.gunaGradientPanel1.Text = "gunaGradientPanel1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(58, 558);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(147, 22);
            this.label1.TabIndex = 6;
            this.label1.Text = "Nombre cliente";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(366, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 25);
            this.label3.TabIndex = 19;
            this.label3.Text = "Hasta";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(67, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 25);
            this.label2.TabIndex = 18;
            this.label2.Text = "Desde";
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
            this.gunaButton1.Location = new System.Drawing.Point(644, 580);
            this.gunaButton1.Name = "gunaButton1";
            this.gunaButton1.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.gunaButton1.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaButton1.OnHoverForeColor = System.Drawing.Color.White;
            this.gunaButton1.OnHoverImage = null;
            this.gunaButton1.OnPressedColor = System.Drawing.Color.Black;
            this.gunaButton1.Radius = 13;
            this.gunaButton1.Size = new System.Drawing.Size(160, 42);
            this.gunaButton1.TabIndex = 7;
            this.gunaButton1.Text = "Cerrar";
            this.gunaButton1.Click += new System.EventHandler(this.gunaButton1_Click);
            // 
            // Reportedventasfactura
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(845, 654);
            this.Controls.Add(this.gunaButton1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.Button1);
            this.Controls.Add(this.txtNombreCliente);
            this.Controls.Add(this.gunaGradientPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Reportedventasfactura";
            this.Text = "Reportedventasfactura";
            this.Load += new System.EventHandler(this.Reportedventasfactura_Load);
            ((System.ComponentModel.ISupportInitialize)(this.buscarFacturasPorFechaYClienteBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet5)).EndInit();
            this.gunaGradientPanel1.ResumeLayout(false);
            this.gunaGradientPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI.WinForms.GunaDateTimePicker dateTimePickerFechaInicio;
        private Guna.UI.WinForms.GunaDateTimePicker dateTimePickerFechaFin;
        private Guna.UI.WinForms.GunaTextBox txtNombreCliente;
        private Guna.UI.WinForms.GunaButton Button1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource buscarFacturasPorFechaYClienteBindingSource;
        private DataSet5 dataSet5;
        private DataSet5TableAdapters.BuscarFacturasPorFechaYClienteTableAdapter buscarFacturasPorFechaYClienteTableAdapter;
        private Guna.UI.WinForms.GunaGradientPanel gunaGradientPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private Guna.UI.WinForms.GunaButton gunaButton1;
    }
}