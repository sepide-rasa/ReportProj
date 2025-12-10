namespace FMSReportProject
{
    partial class Form5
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form5));
            this.binPersonalStatus = new System.Windows.Forms.BindingSource(this.components);
            this.rasaFMSDBDataSet = new FMSReportProject.rasaFMSDBDataSet();
            this.sp_Prs_rptPersonalStatusTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Prs_rptPersonalStatusTableAdapter();
            this.PersonalStatus = new FastReport.Report();
            this.button1 = new System.Windows.Forms.Button();
            this.sp_Com_tblPictureSelectTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Com_tblPictureSelectTableAdapter();
            this.sp_GetReportSignersTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_GetReportSignersTableAdapter();
            this.sp_Com_tblSettingSelectTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Com_tblSettingSelectTableAdapter();
            this.binKosurtBank = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Pay_rptKosuratBankTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptKosuratBankTableAdapter();
            this.Rpt_SanadMovaghatKarPardazi = new FastReport.Report();
            this.binُSanadMovaghatKarpardazi = new System.Windows.Forms.BindingSource(this.components);
            this.aCC_rptSanadMovaghatKarpardaziTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.ACC_rptSanadMovaghatKarpardaziTableAdapter();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.binPersonalStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PersonalStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binKosurtBank)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Rpt_SanadMovaghatKarPardazi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binُSanadMovaghatKarpardazi)).BeginInit();
            this.SuspendLayout();
            // 
            // binPersonalStatus
            // 
            this.binPersonalStatus.DataMember = "sp_Com_tblSettingSelect";
            this.binPersonalStatus.DataSource = this.rasaFMSDBDataSet;
            // 
            // rasaFMSDBDataSet
            // 
            this.rasaFMSDBDataSet.DataSetName = "rasaFMSDBDataSet";
            this.rasaFMSDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // sp_Prs_rptPersonalStatusTableAdapter
            // 
            this.sp_Prs_rptPersonalStatusTableAdapter.ClearBeforeFill = true;
            // 
            // PersonalStatus
            // 
            this.PersonalStatus.ReportResourceString = resources.GetString("PersonalStatus.ReportResourceString");
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(100, 38);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(114, 55);
            this.button1.TabIndex = 0;
            this.button1.Text = "وضعیت پرسنل";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // sp_Com_tblPictureSelectTableAdapter
            // 
            this.sp_Com_tblPictureSelectTableAdapter.ClearBeforeFill = true;
            // 
            // sp_GetReportSignersTableAdapter
            // 
            this.sp_GetReportSignersTableAdapter.ClearBeforeFill = true;
            // 
            // sp_Com_tblSettingSelectTableAdapter
            // 
            this.sp_Com_tblSettingSelectTableAdapter.ClearBeforeFill = true;
            // 
            // binKosurtBank
            // 
            this.binKosurtBank.DataMember = "sp_Pay_rptKosuratBank";
            this.binKosurtBank.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Pay_rptKosuratBankTableAdapter
            // 
            this.sp_Pay_rptKosuratBankTableAdapter.ClearBeforeFill = true;
            // 
            // Rpt_SanadMovaghatKarPardazi
            // 
            this.Rpt_SanadMovaghatKarPardazi.ReportResourceString = resources.GetString("Rpt_SanadMovaghatKarPardazi.ReportResourceString");
            this.Rpt_SanadMovaghatKarPardazi.RegisterData(this.rasaFMSDBDataSet, "rasaFMSDBDataSet");
            // 
            // binُSanadMovaghatKarpardazi
            // 
            this.binُSanadMovaghatKarpardazi.DataMember = "ACC_rptSanadMovaghatKarpardazi";
            this.binُSanadMovaghatKarpardazi.DataSource = this.rasaFMSDBDataSet;
            this.binُSanadMovaghatKarpardazi.CurrentChanged += new System.EventHandler(this.bindingSource1_CurrentChanged);
            // 
            // aCC_rptSanadMovaghatKarpardaziTableAdapter
            // 
            this.aCC_rptSanadMovaghatKarpardaziTableAdapter.ClearBeforeFill = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(246, 38);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(114, 55);
            this.button2.TabIndex = 1;
            this.button2.Text = "سند موقت کارپردازی";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(414, 288);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Name = "Form5";
            this.Text = "Form5";
            this.Load += new System.EventHandler(this.Form5_Load);
            ((System.ComponentModel.ISupportInitialize)(this.binPersonalStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PersonalStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binKosurtBank)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Rpt_SanadMovaghatKarPardazi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binُSanadMovaghatKarpardazi)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource binPersonalStatus;
        private rasaFMSDBDataSet rasaFMSDBDataSet;
        private rasaFMSDBDataSetTableAdapters.sp_Prs_rptPersonalStatusTableAdapter sp_Prs_rptPersonalStatusTableAdapter;
        private FastReport.Report PersonalStatus;
        private System.Windows.Forms.Button button1;
        private rasaFMSDBDataSetTableAdapters.sp_Com_tblPictureSelectTableAdapter sp_Com_tblPictureSelectTableAdapter;
        private rasaFMSDBDataSetTableAdapters.sp_GetReportSignersTableAdapter sp_GetReportSignersTableAdapter;
        private rasaFMSDBDataSetTableAdapters.sp_Com_tblSettingSelectTableAdapter sp_Com_tblSettingSelectTableAdapter;
        private System.Windows.Forms.BindingSource binKosurtBank;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptKosuratBankTableAdapter sp_Pay_rptKosuratBankTableAdapter;
        private FastReport.Report Rpt_SanadMovaghatKarPardazi;
        private System.Windows.Forms.BindingSource binُSanadMovaghatKarpardazi;
        private rasaFMSDBDataSetTableAdapters.ACC_rptSanadMovaghatKarpardaziTableAdapter aCC_rptSanadMovaghatKarpardaziTableAdapter;
        private System.Windows.Forms.Button button2;
    }
}