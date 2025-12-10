namespace FMSReportProject
{
    partial class Baskool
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Baskool));
            this.report1 = new FastReport.Report();
            this.rasaFMSDBDataSet = new FMSReportProject.rasaFMSDBDataSet();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.spr_GetDateTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.spr_GetDateTableAdapter();
            this.report2 = new FastReport.Report();
            this.bindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.rasaFMSDaramad = new FMSReportProject.RasaFMSDaramad();
            this.spr_RptFishTableAdapter = new FMSReportProject.RasaFMSDaramadTableAdapters.spr_RptFishTableAdapter();
            this.report3 = new FastReport.Report();
            this.report4 = new FastReport.Report();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSDaramad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report4)).BeginInit();
            this.SuspendLayout();
            // 
            // report1
            // 
            this.report1.ReportResourceString = resources.GetString("report1.ReportResourceString");
            this.report1.RegisterData(this.rasaFMSDBDataSet, "rasaFMSDBDataSet");
            // 
            // rasaFMSDBDataSet
            // 
            this.rasaFMSDBDataSet.DataSetName = "rasaFMSDBDataSet";
            this.rasaFMSDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataMember = "spr_GetDate";
            this.bindingSource1.DataSource = this.rasaFMSDBDataSet;
            // 
            // spr_GetDateTableAdapter
            // 
            this.spr_GetDateTableAdapter.ClearBeforeFill = true;
            // 
            // report2
            // 
            this.report2.ReportResourceString = resources.GetString("report2.ReportResourceString");
            this.report2.RegisterData(this.rasaFMSDBDataSet, "rasaFMSDBDataSet");
            // 
            // bindingSource2
            // 
            this.bindingSource2.DataMember = "spr_RptFish";
            this.bindingSource2.DataSource = this.rasaFMSDaramad;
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
            // report3
            // 
            this.report3.ReportResourceString = resources.GetString("report3.ReportResourceString");
            this.report3.RegisterData(this.rasaFMSDaramad, "rasaFMSDaramad");
            // 
            // report4
            // 
            this.report4.ReportResourceString = resources.GetString("report4.ReportResourceString");
            this.report4.RegisterData(this.rasaFMSDBDataSet, "rasaFMSDBDataSet");
            // 
            // Baskool
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "Baskool";
            this.Text = "Baskool";
            this.Load += new System.EventHandler(this.Baskool_Load);
            ((System.ComponentModel.ISupportInitialize)(this.report1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSDaramad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report4)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private FastReport.Report report1;
        private System.Windows.Forms.BindingSource bindingSource1;
        private rasaFMSDBDataSet rasaFMSDBDataSet;
        private rasaFMSDBDataSetTableAdapters.spr_GetDateTableAdapter spr_GetDateTableAdapter;
        private FastReport.Report report2;
        private System.Windows.Forms.BindingSource bindingSource2;
        private RasaFMSDaramad rasaFMSDaramad;
        private RasaFMSDaramadTableAdapters.spr_RptFishTableAdapter spr_RptFishTableAdapter;
        private FastReport.Report report3;
        private FastReport.Report report4;
    }
}