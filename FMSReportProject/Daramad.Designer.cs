namespace FMSReportProject
{
    partial class Daramad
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Daramad));
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.rasaFMSDaramad = new FMSReportProject.RasaFMSDaramad();
            this.spr_RptFishTableAdapter = new FMSReportProject.RasaFMSDaramadTableAdapters.spr_RptFishTableAdapter();
            this.report1 = new FastReport.Report();
            this.rptcheck = new FastReport.Report();
            this.bindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.spr_RptCheckTableAdapter = new FMSReportProject.RasaFMSDaramadTableAdapters.spr_RptCheckTableAdapter();
            this.bindingSource3 = new System.Windows.Forms.BindingSource(this.components);
            this.spr_GetDateTableAdapter = new FMSReportProject.RasaFMSDaramadTableAdapters.spr_GetDateTableAdapter();
            this.bindingSource4 = new System.Windows.Forms.BindingSource(this.components);
            this.spr_tblTanzimateDaramadSelectTableAdapter = new FMSReportProject.RasaFMSDaramadTableAdapters.spr_tblTanzimateDaramadSelectTableAdapter();
            this.report2 = new FastReport.Report();
            this.report3 = new FastReport.Report();
            this.report4 = new FastReport.Report();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSDaramad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rptcheck)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report4)).BeginInit();
            this.SuspendLayout();
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataMember = "spr_RptFish";
            this.bindingSource1.DataSource = this.rasaFMSDaramad;
            // 
            // rasaFMSDaramad
            // 
            this.rasaFMSDaramad.DataSetName = "RasaFMSDaramad";
            this.rasaFMSDaramad.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // spr_RptFishTableAdapter
            // 
            this.spr_RptFishTableAdapter.ClearBeforeFill = true;
            // 
            // report1
            // 
            this.report1.NeedRefresh = false;
            this.report1.ReportResourceString = resources.GetString("report1.ReportResourceString");
            this.report1.Tag = null;
            this.report1.RegisterData(this.rasaFMSDaramad, "rasaFMSDaramad");
            // 
            // rptcheck
            // 
            this.rptcheck.NeedRefresh = false;
            this.rptcheck.ReportResourceString = resources.GetString("rptcheck.ReportResourceString");
            this.rptcheck.Tag = null;
            this.rptcheck.RegisterData(this.rasaFMSDaramad, "rasaFMSDaramad");
            // 
            // bindingSource2
            // 
            this.bindingSource2.DataMember = "spr_RptCheck";
            this.bindingSource2.DataSource = this.rasaFMSDaramad;
            // 
            // spr_RptCheckTableAdapter
            // 
            this.spr_RptCheckTableAdapter.ClearBeforeFill = true;
            // 
            // bindingSource3
            // 
            this.bindingSource3.DataMember = "spr_GetDate";
            this.bindingSource3.DataSource = this.rasaFMSDaramad;
            // 
            // spr_GetDateTableAdapter
            // 
            this.spr_GetDateTableAdapter.ClearBeforeFill = true;
            // 
            // bindingSource4
            // 
            this.bindingSource4.DataMember = "spr_tblTanzimateDaramadSelect";
            this.bindingSource4.DataSource = this.rasaFMSDaramad;
            // 
            // spr_tblTanzimateDaramadSelectTableAdapter
            // 
            this.spr_tblTanzimateDaramadSelectTableAdapter.ClearBeforeFill = true;
            // 
            // report2
            // 
            this.report2.NeedRefresh = false;
            this.report2.ReportResourceString = resources.GetString("report2.ReportResourceString");
            this.report2.Tag = null;
            this.report2.RegisterData(this.rasaFMSDaramad, "rasaFMSDaramad");
            // 
            // report3
            // 
            this.report3.NeedRefresh = false;
            this.report3.ReportResourceString = resources.GetString("report3.ReportResourceString");
            this.report3.Tag = null;
            this.report3.RegisterData(this.rasaFMSDaramad, "rasaFMSDaramad");
            // 
            // report4
            // 
            this.report4.NeedRefresh = false;
            this.report4.ReportResourceString = resources.GetString("report4.ReportResourceString");
            this.report4.Tag = null;
            this.report4.RegisterData(this.rasaFMSDaramad, "rasaFMSDaramad");
            // 
            // Daramad
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "Daramad";
            this.Load += new System.EventHandler(this.Daramad_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSDaramad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rptcheck)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report4)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource binGetDate;
        private RasaFMSDaramad rasaDaramad;
       // private RasaDaramadTableAdapters.spr_tblMeasureUnitSelectTableAdapter spr_tblMeasureUnitSelectTableAdapter;
       // private RasaDaramadTableAdapters.spr_GetDateTableAdapter spr_GetDateTableAdapter;
        //private RasaDaramadTableAdapters.spr_LogoReportWithUserIdTableAdapter spr_LogoReportWithUserIdTableAdapter;
        private FastReport.Report MeasureUnit;
        private FastReport.Report ComboBox;
        private FastReport.Report ComboboxValue;
        //private RasaDaramadTableAdapters.spr_tblComboBoxSelectTableAdapter spr_tblComboBoxSelectTableAdapter;
        //private RasaDaramadTableAdapters.spr_tblComboBoxValueSelectTableAdapter spr_tblComboBoxValueSelectTableAdapter;
        private FastReport.Report ParametrOmoomi;
        //private RasaDaramadTableAdapters.spr_tblParametreOmoomiSelectTableAdapter spr_tblParametreOmoomiSelectTableAdapter;
        private FastReport.Report ParametrOmoomiValue;
        private System.Windows.Forms.BindingSource bindingSource1;
        private RasaFMSDaramad rasaFMSDaramad;
        private RasaFMSDaramadTableAdapters.spr_RptFishTableAdapter spr_RptFishTableAdapter;
        private FastReport.Report report1;
        private FastReport.Report rptcheck;
        private System.Windows.Forms.BindingSource bindingSource2;
        private RasaFMSDaramadTableAdapters.spr_RptCheckTableAdapter spr_RptCheckTableAdapter;
        private System.Windows.Forms.BindingSource bindingSource3;
        private RasaFMSDaramadTableAdapters.spr_GetDateTableAdapter spr_GetDateTableAdapter;
        private System.Windows.Forms.BindingSource bindingSource4;
        private RasaFMSDaramadTableAdapters.spr_tblTanzimateDaramadSelectTableAdapter spr_tblTanzimateDaramadSelectTableAdapter;
        private FastReport.Report report2;
        private FastReport.Report report3;
        private FastReport.Report report4;
        //private RasaDaramadTableAdapters.spr_tblParametreOmoomi_ValueSelectTableAdapter spr_tblParametreOmoomi_ValueSelectTableAdapter;
    }
}