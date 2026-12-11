namespace MyProject
{
    partial class Formreport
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource3 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource4 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.Table2BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mydbDataSet4 = new MyProject.mydbDataSet4();
            this.Table2TableAdapter = new MyProject.mydbDataSet4TableAdapters.Table2TableAdapter();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.mydbDataSet6 = new MyProject.mydbDataSet6();
            this.Table1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.Table1TableAdapter = new MyProject.mydbDataSet6TableAdapters.Table1TableAdapter();
            this.mydbDataSet7 = new MyProject.mydbDataSet7();
            ((System.ComponentModel.ISupportInitialize)(this.Table2BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mydbDataSet4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mydbDataSet6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Table1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mydbDataSet7)).BeginInit();
            this.SuspendLayout();
            // 
            // Table2BindingSource
            // 
            this.Table2BindingSource.DataMember = "Table2";
            this.Table2BindingSource.DataSource = this.mydbDataSet4;
            // 
            // mydbDataSet4
            // 
            this.mydbDataSet4.DataSetName = "mydbDataSet4";
            this.mydbDataSet4.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // Table2TableAdapter
            // 
            this.Table2TableAdapter.ClearBeforeFill = true;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource3.Name = "DataSet1";
            reportDataSource3.Value = this.Table1BindingSource;
            reportDataSource4.Name = "DataSet2";
            reportDataSource4.Value = this.Table2BindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource3);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource4);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "MyProject.Report1.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(1277, 708);
            this.reportViewer1.TabIndex = 0;
            // 
            // mydbDataSet6
            // 
            this.mydbDataSet6.DataSetName = "mydbDataSet6";
            this.mydbDataSet6.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // Table1BindingSource
            // 
            this.Table1BindingSource.DataMember = "Table1";
            this.Table1BindingSource.DataSource = this.mydbDataSet6;
            // 
            // Table1TableAdapter
            // 
            this.Table1TableAdapter.ClearBeforeFill = true;
            // 
            // mydbDataSet7
            // 
            this.mydbDataSet7.DataSetName = "mydbDataSet7";
            this.mydbDataSet7.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // Formreport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1277, 708);
            this.Controls.Add(this.reportViewer1);
            this.Name = "Formreport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Formreport";
            this.Load += new System.EventHandler(this.Formreport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Table2BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mydbDataSet4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mydbDataSet6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Table1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mydbDataSet7)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource Table2BindingSource;
        private mydbDataSet4 mydbDataSet4;
        private mydbDataSet4TableAdapters.Table2TableAdapter Table2TableAdapter;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource Table1BindingSource;
        private mydbDataSet6 mydbDataSet6;
        private mydbDataSet6TableAdapters.Table1TableAdapter Table1TableAdapter;
        private mydbDataSet7 mydbDataSet7;
    }
}