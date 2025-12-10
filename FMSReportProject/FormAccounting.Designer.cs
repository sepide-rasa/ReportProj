namespace FMSReportProject
{
    partial class FormAccounting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAccounting));
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.dataSetAccounting = new FMSReportProject.DataSetAccounting();
            this.report24 = new FastReport.Report();
            this.spr_RptCodingStatusTableAdapter = new FMSReportProject.DataSetAccountingTableAdapters.spr_RptCodingStatusTableAdapter();
            this.RptSanadHesabdari = new FastReport.Report();
            this.RptDaftarRozname = new FastReport.Report();
            this.report1 = new FastReport.Report();
            this.report2 = new FastReport.Report();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSetAccounting)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report24)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptSanadHesabdari)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptDaftarRozname)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report2)).BeginInit();
            this.SuspendLayout();
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataMember = "spr_RptCodingStatus";
            this.bindingSource1.DataSource = this.dataSetAccounting;
            // 
            // dataSetAccounting
            // 
            this.dataSetAccounting.DataSetName = "DataSetAccounting";
            this.dataSetAccounting.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // report24
            // 
            this.report24.ReportResourceString = resources.GetString("report24.ReportResourceString");
            this.report24.RegisterData(this.dataSetAccounting, "dataSetAccounting");
            // 
            // spr_RptCodingStatusTableAdapter
            // 
            this.spr_RptCodingStatusTableAdapter.ClearBeforeFill = true;
            // 
            // RptSanadHesabdari
            // 
            this.RptSanadHesabdari.ReportResourceString = resources.GetString("RptSanadHesabdari.ReportResourceString");
            this.RptSanadHesabdari.RegisterData(this.dataSetAccounting, "dataSetAccounting");
            // 
            // RptDaftarRozname
            // 
            this.RptDaftarRozname.ReportResourceString = resources.GetString("RptDaftarRozname.ReportResourceString");
            this.RptDaftarRozname.RegisterData(this.dataSetAccounting, "dataSetAccounting");
            // 
            // report1
            // 
            this.report1.ReportResourceString = resources.GetString("report1.ReportResourceString");
            this.report1.RegisterData(this.dataSetAccounting, "dataSetAccounting");
            // 
            // report2
            // 
            this.report2.ReportResourceString = resources.GetString("report2.ReportResourceString");
            this.report2.RegisterData(this.dataSetAccounting, "dataSetAccounting");
            // 
            // FormAccounting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "FormAccounting";
            this.Text = "FormAccounting";
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSetAccounting)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report24)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptSanadHesabdari)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptDaftarRozname)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource bindingSource1;
        private FastReport.Report report24;
        private DataSetAccounting dataSetAccounting;
        private DataSetAccountingTableAdapters.spr_RptCodingStatusTableAdapter spr_RptCodingStatusTableAdapter;
        private FastReport.Report RptSanadHesabdari;
        private FastReport.Report RptDaftarRozname;
        private FastReport.Report report1;
        private FastReport.Report report2;
    }
}