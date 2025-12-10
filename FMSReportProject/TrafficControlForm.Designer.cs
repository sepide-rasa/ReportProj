namespace FMSReportProject
{
    partial class TrafficControlForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TrafficControlForm));
            this.RptVorood = new FastReport.Report();
            this.dataSet1 = new FMSReportProject.DataSet1();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.prs_tblVoroodiSelectTableAdapter = new FMSReportProject.DataSet1TableAdapters.prs_tblVoroodiSelectTableAdapter();
            this.report1 = new FastReport.Report();
            ((System.ComponentModel.ISupportInitialize)(this.RptVorood)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).BeginInit();
            this.SuspendLayout();
            // 
            // RptVorood
            // 
            this.RptVorood.ReportResourceString = resources.GetString("RptVorood.ReportResourceString");
            this.RptVorood.RegisterData(this.dataSet1, "dataSet1");
            // 
            // dataSet1
            // 
            this.dataSet1.DataSetName = "DataSet1";
            this.dataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataMember = "prs_tblVoroodiSelect";
            this.bindingSource1.DataSource = this.dataSet1;
            // 
            // prs_tblVoroodiSelectTableAdapter
            // 
            this.prs_tblVoroodiSelectTableAdapter.ClearBeforeFill = true;
            // 
            // report1
            // 
            this.report1.ReportResourceString = resources.GetString("report1.ReportResourceString");
            this.report1.RegisterData(this.dataSet1, "dataSet1");
            // 
            // TrafficControlForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "TrafficControlForm";
            this.Text = "TrafficControlForm";
            ((System.ComponentModel.ISupportInitialize)(this.RptVorood)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private FastReport.Report RptVorood;
        private System.Windows.Forms.BindingSource bindingSource1;
        private DataSet1 dataSet1;
        private DataSet1TableAdapters.prs_tblVoroodiSelectTableAdapter prs_tblVoroodiSelectTableAdapter;
        private FastReport.Report report1;
    }
}