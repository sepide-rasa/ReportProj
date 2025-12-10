namespace FMSReportProject
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            this.binRptSanadMovaghatHesabdari = new System.Windows.Forms.BindingSource(this.components);
            this.rasaFMSDBDataSet = new FMSReportProject.rasaFMSDBDataSet();
            this.sp_ACC_RptSanadMovaghatHesabdariTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_ACC_RptSanadMovaghatHesabdariTableAdapter();
            this.SanadMovaghatHesabdari = new FastReport.Report();
            this.binSanadMovaghatSelect = new System.Windows.Forms.BindingSource(this.components);
            this.sp_ACC_tblSanadMovaghatSelectTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_ACC_tblSanadMovaghatSelectTableAdapter();
            this.button1 = new System.Windows.Forms.Button();
            this.binPictureSelect = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Com_tblPictureSelectTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Com_tblPictureSelectTableAdapter();
            this.binGetReportSigners = new System.Windows.Forms.BindingSource(this.components);
            this.sp_GetReportSignersTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_GetReportSignersTableAdapter();
            this.binSettingSelect = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Com_tblSettingSelectTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Com_tblSettingSelectTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.binRptSanadMovaghatHesabdari)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SanadMovaghatHesabdari)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binSanadMovaghatSelect)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binPictureSelect)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binGetReportSigners)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binSettingSelect)).BeginInit();
            this.SuspendLayout();
            // 
            // binRptSanadMovaghatHesabdari
            // 
            this.binRptSanadMovaghatHesabdari.DataMember = "sp_ACC_RptSanadMovaghatHesabdari";
            this.binRptSanadMovaghatHesabdari.DataSource = this.rasaFMSDBDataSet;
            // 
            // rasaFMSDBDataSet
            // 
            this.rasaFMSDBDataSet.DataSetName = "rasaFMSDBDataSet";
            this.rasaFMSDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // sp_ACC_RptSanadMovaghatHesabdariTableAdapter
            // 
            this.sp_ACC_RptSanadMovaghatHesabdariTableAdapter.ClearBeforeFill = true;
            // 
            // SanadMovaghatHesabdari
            // 
            this.SanadMovaghatHesabdari.ReportResourceString = resources.GetString("SanadMovaghatHesabdari.ReportResourceString");
            this.SanadMovaghatHesabdari.RegisterData(this.rasaFMSDBDataSet, "rasaFMSDBDataSet");
            // 
            // binSanadMovaghatSelect
            // 
            this.binSanadMovaghatSelect.DataMember = "sp_ACC_tblSanadMovaghatSelect";
            this.binSanadMovaghatSelect.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_ACC_tblSanadMovaghatSelectTableAdapter
            // 
            this.sp_ACC_tblSanadMovaghatSelectTableAdapter.ClearBeforeFill = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(123, 25);
            this.button1.TabIndex = 0;
            this.button1.Text = "سند موقت حسابداری";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // binPictureSelect
            // 
            this.binPictureSelect.DataMember = "sp_Com_tblPictureSelect";
            this.binPictureSelect.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Com_tblPictureSelectTableAdapter
            // 
            this.sp_Com_tblPictureSelectTableAdapter.ClearBeforeFill = true;
            // 
            // binGetReportSigners
            // 
            this.binGetReportSigners.DataMember = "sp_GetReportSigners";
            this.binGetReportSigners.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_GetReportSignersTableAdapter
            // 
            this.sp_GetReportSignersTableAdapter.ClearBeforeFill = true;
            // 
            // binSettingSelect
            // 
            this.binSettingSelect.DataMember = "sp_Com_tblSettingSelect";
            this.binSettingSelect.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Com_tblSettingSelectTableAdapter
            // 
            this.sp_Com_tblSettingSelectTableAdapter.ClearBeforeFill = true;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 262);
            this.Controls.Add(this.button1);
            this.Name = "Form3";
            this.Text = "Form3";
            ((System.ComponentModel.ISupportInitialize)(this.binRptSanadMovaghatHesabdari)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SanadMovaghatHesabdari)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binSanadMovaghatSelect)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binPictureSelect)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binGetReportSigners)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binSettingSelect)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource binRptSanadMovaghatHesabdari;
        private rasaFMSDBDataSet rasaFMSDBDataSet;
        private rasaFMSDBDataSetTableAdapters.sp_ACC_RptSanadMovaghatHesabdariTableAdapter sp_ACC_RptSanadMovaghatHesabdariTableAdapter;
        private FastReport.Report SanadMovaghatHesabdari;
        private System.Windows.Forms.BindingSource binSanadMovaghatSelect;
        private rasaFMSDBDataSetTableAdapters.sp_ACC_tblSanadMovaghatSelectTableAdapter sp_ACC_tblSanadMovaghatSelectTableAdapter;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.BindingSource binPictureSelect;
        private rasaFMSDBDataSetTableAdapters.sp_Com_tblPictureSelectTableAdapter sp_Com_tblPictureSelectTableAdapter;
        private System.Windows.Forms.BindingSource binGetReportSigners;
        private rasaFMSDBDataSetTableAdapters.sp_GetReportSignersTableAdapter sp_GetReportSignersTableAdapter;
        private System.Windows.Forms.BindingSource binSettingSelect;
        private rasaFMSDBDataSetTableAdapters.sp_Com_tblSettingSelectTableAdapter sp_Com_tblSettingSelectTableAdapter;
    }
}