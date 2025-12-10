namespace FMSReportProject
{
    partial class FormRaiSam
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRaiSam));
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.raiSamDataSet = new FMSReportProject.RaiSamDataSet();
            this.prs_ReportCompanyTableAdapter = new FMSReportProject.RaiSamDataSetTableAdapters.prs_ReportCompanyTableAdapter();
            this.report1 = new FastReport.Report();
            this.RptBarname = new FastReport.Report();
            this.RptKoliBarname = new FastReport.Report();
            this.report2 = new FastReport.Report();
            this.report3 = new FastReport.Report();
            this.report4 = new FastReport.Report();
            this.report5 = new FastReport.Report();
            this.RptBarnameMosaferi = new FastReport.Report();
            this.RptKoliBarnameMosaferi = new FastReport.Report();
            this.bindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.prs_tblUploadFileCompanySelectTableAdapter = new FMSReportProject.RaiSamDataSetTableAdapters.prs_tblUploadFileCompanySelectTableAdapter();
            this.rptKartabl = new FastReport.Report();
            this.RptKhat = new FastReport.Report();
            this.RptKoliKhat = new FastReport.Report();
            this.RptLoco = new FastReport.Report();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.raiSamDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptBarname)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptKoliBarname)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptBarnameMosaferi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptKoliBarnameMosaferi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rptKartabl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptKhat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptKoliKhat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptLoco)).BeginInit();
            this.SuspendLayout();
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataMember = "prs_ReportCompany";
            this.bindingSource1.DataSource = this.raiSamDataSet;
            // 
            // raiSamDataSet
            // 
            this.raiSamDataSet.DataSetName = "RaiSamDataSet";
            this.raiSamDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // prs_ReportCompanyTableAdapter
            // 
            this.prs_ReportCompanyTableAdapter.ClearBeforeFill = true;
            // 
            // report1
            // 
            this.report1.NeedRefresh = false;
            this.report1.ReportResourceString = resources.GetString("report1.ReportResourceString");
            this.report1.Tag = null;
            this.report1.RegisterData(this.raiSamDataSet, "raiSamDataSet");
            // 
            // RptBarname
            // 
            this.RptBarname.NeedRefresh = false;
            this.RptBarname.ReportResourceString = resources.GetString("RptBarname.ReportResourceString");
            this.RptBarname.Tag = null;
            this.RptBarname.RegisterData(this.raiSamDataSet, "raiSamDataSet");
            // 
            // RptKoliBarname
            // 
            this.RptKoliBarname.NeedRefresh = false;
            this.RptKoliBarname.ReportResourceString = resources.GetString("RptKoliBarname.ReportResourceString");
            this.RptKoliBarname.Tag = null;
            this.RptKoliBarname.RegisterData(this.raiSamDataSet, "raiSamDataSet");
            // 
            // report2
            // 
            this.report2.NeedRefresh = false;
            this.report2.ReportResourceString = resources.GetString("report2.ReportResourceString");
            this.report2.Tag = null;
            this.report2.RegisterData(this.raiSamDataSet, "raiSamDataSet");
            // 
            // report3
            // 
            this.report3.NeedRefresh = false;
            this.report3.ReportResourceString = resources.GetString("report3.ReportResourceString");
            this.report3.Tag = null;
            this.report3.RegisterData(this.raiSamDataSet, "raiSamDataSet");
            // 
            // report4
            // 
            this.report4.NeedRefresh = false;
            this.report4.ReportResourceString = resources.GetString("report4.ReportResourceString");
            this.report4.Tag = null;
            this.report4.RegisterData(this.raiSamDataSet, "raiSamDataSet");
            // 
            // report5
            // 
            this.report5.NeedRefresh = false;
            this.report5.ReportResourceString = resources.GetString("report5.ReportResourceString");
            this.report5.Tag = null;
            this.report5.RegisterData(this.raiSamDataSet, "raiSamDataSet");
            // 
            // RptBarnameMosaferi
            // 
            this.RptBarnameMosaferi.NeedRefresh = false;
            this.RptBarnameMosaferi.ReportResourceString = resources.GetString("RptBarnameMosaferi.ReportResourceString");
            this.RptBarnameMosaferi.Tag = null;
            this.RptBarnameMosaferi.RegisterData(this.raiSamDataSet, "raiSamDataSet");
            // 
            // RptKoliBarnameMosaferi
            // 
            this.RptKoliBarnameMosaferi.NeedRefresh = false;
            this.RptKoliBarnameMosaferi.ReportResourceString = resources.GetString("RptKoliBarnameMosaferi.ReportResourceString");
            this.RptKoliBarnameMosaferi.Tag = null;
            this.RptKoliBarnameMosaferi.RegisterData(this.raiSamDataSet, "raiSamDataSet");
            // 
            // bindingSource2
            // 
            this.bindingSource2.DataMember = "prs_tblUploadFileCompanySelect";
            this.bindingSource2.DataSource = this.raiSamDataSet;
            // 
            // prs_tblUploadFileCompanySelectTableAdapter
            // 
            this.prs_tblUploadFileCompanySelectTableAdapter.ClearBeforeFill = true;
            // 
            // rptKartabl
            // 
            this.rptKartabl.NeedRefresh = false;
            this.rptKartabl.ReportResourceString = resources.GetString("rptKartabl.ReportResourceString");
            this.rptKartabl.Tag = null;
            this.rptKartabl.RegisterData(this.raiSamDataSet, "raiSamDataSet");
            // 
            // RptKhat
            // 
            this.RptKhat.NeedRefresh = false;
            this.RptKhat.ReportResourceString = resources.GetString("RptKhat.ReportResourceString");
            this.RptKhat.Tag = null;
            this.RptKhat.RegisterData(this.raiSamDataSet, "raiSamDataSet");
            // 
            // RptKoliKhat
            // 
            this.RptKoliKhat.NeedRefresh = false;
            this.RptKoliKhat.ReportResourceString = resources.GetString("RptKoliKhat.ReportResourceString");
            this.RptKoliKhat.Tag = null;
            this.RptKoliKhat.RegisterData(this.raiSamDataSet, "raiSamDataSet");
            // 
            // RptLoco
            // 
            this.RptLoco.NeedRefresh = false;
            this.RptLoco.ReportResourceString = resources.GetString("RptLoco.ReportResourceString");
            this.RptLoco.Tag = null;
            this.RptLoco.RegisterData(this.raiSamDataSet, "raiSamDataSet");
            // 
            // FormRaiSam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "FormRaiSam";
            this.Text = "FormRaiSam";
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.raiSamDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptBarname)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptKoliBarname)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptBarnameMosaferi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptKoliBarnameMosaferi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rptKartabl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptKhat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptKoliKhat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptLoco)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource bindingSource1;
        private RaiSamDataSet raiSamDataSet;
        private RaiSamDataSetTableAdapters.prs_ReportCompanyTableAdapter prs_ReportCompanyTableAdapter;
        private FastReport.Report report1;
        private FastReport.Report RptBarname;
        private FastReport.Report RptKoliBarname;
        private FastReport.Report report2;
        private FastReport.Report report3;
        private FastReport.Report report4;
        private FastReport.Report report5;
        private FastReport.Report RptBarnameMosaferi;
        private FastReport.Report RptKoliBarnameMosaferi;
        private System.Windows.Forms.BindingSource bindingSource2;
        private RaiSamDataSetTableAdapters.prs_tblUploadFileCompanySelectTableAdapter prs_tblUploadFileCompanySelectTableAdapter;
        private FastReport.Report rptKartabl;
        private FastReport.Report RptKhat;
        private FastReport.Report RptKoliKhat;
        private FastReport.Report RptLoco;
    }
}