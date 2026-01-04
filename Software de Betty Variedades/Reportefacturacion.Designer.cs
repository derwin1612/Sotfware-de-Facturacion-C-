namespace Software_de_Betty_Variedades
{
    partial class Reportefacturacion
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Reportefacturacion));
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.obtenerReporteFacturaBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet6 = new Software_de_Betty_Variedades.DataSet6();
            this.obtenerReporteFacturaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.obtenerReporteFacturaTableAdapter = new Software_de_Betty_Variedades.DataSet6TableAdapters.ObtenerReporteFacturaTableAdapter();
            this.gunaButton1 = new Guna.UI.WinForms.GunaButton();
            ((System.ComponentModel.ISupportInitialize)(this.obtenerReporteFacturaBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.obtenerReporteFacturaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.obtenerReporteFacturaBindingSource1;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Software_de_Betty_Variedades.Report10.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(898, 704);
            this.reportViewer1.TabIndex = 0;
            this.reportViewer1.Load += new System.EventHandler(this.reportViewer1_Load);
            // 
            // obtenerReporteFacturaBindingSource1
            // 
            this.obtenerReporteFacturaBindingSource1.DataMember = "ObtenerReporteFactura";
            this.obtenerReporteFacturaBindingSource1.DataSource = this.dataSet6;
            // 
            // dataSet6
            // 
            this.dataSet6.DataSetName = "DataSet6";
            this.dataSet6.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // obtenerReporteFacturaBindingSource
            // 
            this.obtenerReporteFacturaBindingSource.DataMember = "ObtenerReporteFactura";
            this.obtenerReporteFacturaBindingSource.DataSource = this.dataSet6;
            // 
            // obtenerReporteFacturaTableAdapter
            // 
            this.obtenerReporteFacturaTableAdapter.ClearBeforeFill = true;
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
            this.gunaButton1.Location = new System.Drawing.Point(688, 737);
            this.gunaButton1.Name = "gunaButton1";
            this.gunaButton1.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.gunaButton1.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaButton1.OnHoverForeColor = System.Drawing.Color.White;
            this.gunaButton1.OnHoverImage = null;
            this.gunaButton1.OnPressedColor = System.Drawing.Color.Black;
            this.gunaButton1.Radius = 15;
            this.gunaButton1.Size = new System.Drawing.Size(160, 42);
            this.gunaButton1.TabIndex = 3;
            this.gunaButton1.Text = "Salir";
            this.gunaButton1.Click += new System.EventHandler(this.gunaButton1_Click);
            // 
            // Reportefacturacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GrayText;
            this.ClientSize = new System.Drawing.Size(898, 812);
            this.Controls.Add(this.gunaButton1);
            this.Controls.Add(this.reportViewer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Reportefacturacion";
            this.Text = "Reportefacturacion";
            this.Load += new System.EventHandler(this.Reportefacturacion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.obtenerReporteFacturaBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.obtenerReporteFacturaBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private DataSet6 dataSet6;
        private System.Windows.Forms.BindingSource obtenerReporteFacturaBindingSource;
        private DataSet6TableAdapters.ObtenerReporteFacturaTableAdapter obtenerReporteFacturaTableAdapter;
        private System.Windows.Forms.BindingSource obtenerReporteFacturaBindingSource1;
        private Guna.UI.WinForms.GunaButton gunaButton1;
    }
}