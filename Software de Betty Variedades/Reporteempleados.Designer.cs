namespace Software_de_Betty_Variedades
{
    partial class Reporteempleados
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Reporteempleados));
            this.empleadosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.betty_VariedadesOficialDataSet1 = new Software_de_Betty_Variedades.Betty_VariedadesOficialDataSet1();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.button1 = new Guna.UI.WinForms.GunaButton();
            this.cmbEstadoEmpleado = new Guna.UI.WinForms.GunaComboBox();
            this.bettyVariedadesOficialDataSet1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.empleadosTableAdapter = new Software_de_Betty_Variedades.Betty_VariedadesOficialDataSet1TableAdapters.EmpleadosTableAdapter();
            this.gunaButton1 = new Guna.UI.WinForms.GunaButton();
            ((System.ComponentModel.ISupportInitialize)(this.empleadosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.betty_VariedadesOficialDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bettyVariedadesOficialDataSet1BindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // empleadosBindingSource
            // 
            this.empleadosBindingSource.DataMember = "Empleados";
            this.empleadosBindingSource.DataSource = this.betty_VariedadesOficialDataSet1;
            // 
            // betty_VariedadesOficialDataSet1
            // 
            this.betty_VariedadesOficialDataSet1.DataSetName = "Betty_VariedadesOficialDataSet1";
            this.betty_VariedadesOficialDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.empleadosBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Software_de_Betty_Variedades.Report2.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(-3, 71);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(944, 531);
            this.reportViewer1.TabIndex = 0;
            this.reportViewer1.Load += new System.EventHandler(this.reportViewer1_Load);
            // 
            // button1
            // 
            this.button1.AnimationHoverSpeed = 0.07F;
            this.button1.AnimationSpeed = 0.03F;
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.BaseColor = System.Drawing.Color.Brown;
            this.button1.BorderColor = System.Drawing.Color.Black;
            this.button1.DialogResult = System.Windows.Forms.DialogResult.None;
            this.button1.FocusedColor = System.Drawing.Color.Empty;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageSize = new System.Drawing.Size(20, 20);
            this.button1.Location = new System.Drawing.Point(728, 624);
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
            // cmbEstadoEmpleado
            // 
            this.cmbEstadoEmpleado.BackColor = System.Drawing.Color.Transparent;
            this.cmbEstadoEmpleado.BaseColor = System.Drawing.Color.White;
            this.cmbEstadoEmpleado.BorderColor = System.Drawing.Color.Silver;
            this.cmbEstadoEmpleado.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbEstadoEmpleado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstadoEmpleado.FocusedColor = System.Drawing.Color.Empty;
            this.cmbEstadoEmpleado.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbEstadoEmpleado.ForeColor = System.Drawing.Color.Black;
            this.cmbEstadoEmpleado.FormattingEnabled = true;
            this.cmbEstadoEmpleado.Items.AddRange(new object[] {
            "Activo",
            "No Activos"});
            this.cmbEstadoEmpleado.Location = new System.Drawing.Point(44, 22);
            this.cmbEstadoEmpleado.Name = "cmbEstadoEmpleado";
            this.cmbEstadoEmpleado.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.cmbEstadoEmpleado.OnHoverItemForeColor = System.Drawing.Color.White;
            this.cmbEstadoEmpleado.Radius = 10;
            this.cmbEstadoEmpleado.Size = new System.Drawing.Size(230, 31);
            this.cmbEstadoEmpleado.TabIndex = 3;
            // 
            // bettyVariedadesOficialDataSet1BindingSource
            // 
            this.bettyVariedadesOficialDataSet1BindingSource.DataSource = this.betty_VariedadesOficialDataSet1;
            this.bettyVariedadesOficialDataSet1BindingSource.Position = 0;
            // 
            // empleadosTableAdapter
            // 
            this.empleadosTableAdapter.ClearBeforeFill = true;
            // 
            // gunaButton1
            // 
            this.gunaButton1.AnimationHoverSpeed = 0.07F;
            this.gunaButton1.AnimationSpeed = 0.03F;
            this.gunaButton1.BackColor = System.Drawing.Color.Transparent;
            this.gunaButton1.BaseColor = System.Drawing.Color.DarkSlateGray;
            this.gunaButton1.BorderColor = System.Drawing.Color.Black;
            this.gunaButton1.DialogResult = System.Windows.Forms.DialogResult.None;
            this.gunaButton1.FocusedColor = System.Drawing.Color.Empty;
            this.gunaButton1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.gunaButton1.ForeColor = System.Drawing.Color.White;
            this.gunaButton1.Image = ((System.Drawing.Image)(resources.GetObject("gunaButton1.Image")));
            this.gunaButton1.ImageSize = new System.Drawing.Size(20, 20);
            this.gunaButton1.Location = new System.Drawing.Point(553, 624);
            this.gunaButton1.Name = "gunaButton1";
            this.gunaButton1.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.gunaButton1.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaButton1.OnHoverForeColor = System.Drawing.Color.White;
            this.gunaButton1.OnHoverImage = null;
            this.gunaButton1.OnPressedColor = System.Drawing.Color.Black;
            this.gunaButton1.Radius = 15;
            this.gunaButton1.Size = new System.Drawing.Size(160, 42);
            this.gunaButton1.TabIndex = 4;
            this.gunaButton1.Text = "Generar";
            this.gunaButton1.Click += new System.EventHandler(this.gunaButton1_Click);
            // 
            // Reporteempleados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SlateGray;
            this.ClientSize = new System.Drawing.Size(942, 692);
            this.Controls.Add(this.gunaButton1);
            this.Controls.Add(this.cmbEstadoEmpleado);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.reportViewer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Reporteempleados";
            this.Text = "Reporteempleados";
            this.Load += new System.EventHandler(this.Reporteempleados_Load);
            ((System.ComponentModel.ISupportInitialize)(this.empleadosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.betty_VariedadesOficialDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bettyVariedadesOficialDataSet1BindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource bettyVariedadesOficialDataSet1BindingSource;
        private Betty_VariedadesOficialDataSet1 betty_VariedadesOficialDataSet1;
        private System.Windows.Forms.BindingSource empleadosBindingSource;
        private Betty_VariedadesOficialDataSet1TableAdapters.EmpleadosTableAdapter empleadosTableAdapter;
        private Guna.UI.WinForms.GunaButton button1;
        private Guna.UI.WinForms.GunaComboBox cmbEstadoEmpleado;
        private Guna.UI.WinForms.GunaButton gunaButton1;
    }
}