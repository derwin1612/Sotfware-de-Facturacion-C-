namespace Software_de_Betty_Variedades
{
    partial class Reportegeneral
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Reportegeneral));
            this.clientesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.betty_VariedadesOficialDataSet = new Software_de_Betty_Variedades.Betty_VariedadesOficialDataSet();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.bettyVariedadesOficialDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.clientesTableAdapter = new Software_de_Betty_Variedades.Betty_VariedadesOficialDataSetTableAdapters.ClientesTableAdapter();
            this.button1 = new Guna.UI.WinForms.GunaButton();
            ((System.ComponentModel.ISupportInitialize)(this.clientesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.betty_VariedadesOficialDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bettyVariedadesOficialDataSetBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // clientesBindingSource
            // 
            this.clientesBindingSource.DataMember = "Clientes";
            this.clientesBindingSource.DataSource = this.betty_VariedadesOficialDataSet;
            // 
            // betty_VariedadesOficialDataSet
            // 
            this.betty_VariedadesOficialDataSet.DataSetName = "Betty_VariedadesOficialDataSet";
            this.betty_VariedadesOficialDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.clientesBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Software_de_Betty_Variedades.Report1.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(930, 516);
            this.reportViewer1.TabIndex = 0;
            this.reportViewer1.Load += new System.EventHandler(this.reportViewer1_Load);
            // 
            // bettyVariedadesOficialDataSetBindingSource
            // 
            this.bettyVariedadesOficialDataSetBindingSource.DataSource = this.betty_VariedadesOficialDataSet;
            this.bettyVariedadesOficialDataSetBindingSource.Position = 0;
            // 
            // clientesTableAdapter
            // 
            this.clientesTableAdapter.ClearBeforeFill = true;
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
            this.button1.Location = new System.Drawing.Point(721, 547);
            this.button1.Name = "button1";
            this.button1.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.button1.OnHoverBorderColor = System.Drawing.Color.Black;
            this.button1.OnHoverForeColor = System.Drawing.Color.White;
            this.button1.OnHoverImage = null;
            this.button1.OnPressedColor = System.Drawing.Color.Black;
            this.button1.Radius = 15;
            this.button1.Size = new System.Drawing.Size(160, 42);
            this.button1.TabIndex = 2;
            this.button1.Text = "Cerrar";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Reportegeneral
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SlateGray;
            this.ClientSize = new System.Drawing.Size(931, 615);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.reportViewer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Reportegeneral";
            this.Text = "Reportegeneral";
            this.Load += new System.EventHandler(this.Reportegeneral_Load);
            ((System.ComponentModel.ISupportInitialize)(this.clientesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.betty_VariedadesOficialDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bettyVariedadesOficialDataSetBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource bettyVariedadesOficialDataSetBindingSource;
        private Betty_VariedadesOficialDataSet betty_VariedadesOficialDataSet;
        private System.Windows.Forms.BindingSource clientesBindingSource;
        private Betty_VariedadesOficialDataSetTableAdapters.ClientesTableAdapter clientesTableAdapter;
        private Guna.UI.WinForms.GunaButton button1;
    }
}