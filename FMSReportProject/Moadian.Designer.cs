namespace FMSReportProject
{
    partial class Moadian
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Moadian));
            this.amanat = new FastReport.Report();
            this.moadianDataSet = new FMSReportProject.MoadianDataSet();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.prs_tblSooratHesab_HeaderSelectTableAdapter = new FMSReportProject.MoadianDataSetTableAdapters.prs_tblSooratHesab_HeaderSelectTableAdapter();
            this.report1 = new FastReport.Report();
            ((System.ComponentModel.ISupportInitialize)(this.amanat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.moadianDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).BeginInit();
            this.SuspendLayout();
            // 
            // amanat
            // 
            this.amanat.NeedRefresh = false;
            this.amanat.ReportResourceString = resources.GetString("amanat.ReportResourceString");
            this.amanat.Tag = null;
            this.amanat.RegisterData(this.moadianDataSet, "moadianDataSet");
            // 
            // moadianDataSet
            // 
            this.moadianDataSet.DataSetName = "MoadianDataSet";
            this.moadianDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataMember = "prs_tblSooratHesab_HeaderSelect";
            this.bindingSource1.DataSource = this.moadianDataSet;
            this.bindingSource1.CurrentChanged += new System.EventHandler(this.bindingSource1_CurrentChanged);
            // 
            // prs_tblSooratHesab_HeaderSelectTableAdapter
            // 
            this.prs_tblSooratHesab_HeaderSelectTableAdapter.ClearBeforeFill = true;
            // 
            // report1
            // 
            this.report1.NeedRefresh = false;
            this.report1.ReportResourceString = resources.GetString("report1.ReportResourceString");
            this.report1.Tag = null;
            this.report1.RegisterData(this.moadianDataSet, "moadianDataSet");
            // 
            // Moadian
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "Moadian";
            this.Text = "Moadian";
            ((System.ComponentModel.ISupportInitialize)(this.amanat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.moadianDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private FastReport.Report amanat;
        private System.Windows.Forms.BindingSource bindingSource1;
        private MoadianDataSet moadianDataSet;
        private MoadianDataSetTableAdapters.prs_tblSooratHesab_HeaderSelectTableAdapter prs_tblSooratHesab_HeaderSelectTableAdapter;
        private FastReport.Report report1;
    }
}