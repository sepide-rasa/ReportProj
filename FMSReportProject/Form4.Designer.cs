namespace FMSReportProject
{
    partial class Form4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            this.RptFishHoghoghi = new FastReport.Report();
            this.rasaFMSDBDataSet = new FMSReportProject.rasaFMSDBDataSet();
            this.binFish = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Pay_rptFishHoghoghiTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptFishHoghoghiTableAdapter();
            this.sp_Pay_rptFishHoghoghi_KosuratParam_BankTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptFishHoghoghi_KosuratParam_BankTableAdapter();
            this.sp_Pay_rptFishHoghoghi_MotalebatTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptFishHoghoghi_MotalebatTableAdapter();
            this.btnFishHogh = new System.Windows.Forms.Button();
            this.sp_Com_tblPictureSelectTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Com_tblPictureSelectTableAdapter();
            this.binSetting = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Pay_rptListPardakhtEzafekari_TatilkariTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptListPardakhtEzafekari_TatilkariTableAdapter();
            this.sp_Com_tblSettingSelectTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Com_tblSettingSelectTableAdapter();
            this.sp_Com_tblImagesSelectTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Com_tblImagesSelectTableAdapter();
            this.sp_Com_tblTasvirShakhsSelectTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Com_tblTasvirShakhsSelectTableAdapter();
            this.RptFishHoghoghi1 = new FastReport.Report();
            this.btnFish1 = new System.Windows.Forms.Button();
            this.rasaFMSPayRoll = new FMSReportProject.RasaFMSPayRoll();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.spr_Pay_rptFishHoghoghiTableAdapter = new FMSReportProject.RasaFMSPayRollTableAdapters.spr_Pay_rptFishHoghoghiTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.RptFishHoghoghi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binFish)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binSetting)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptFishHoghoghi1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSPayRoll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // RptFishHoghoghi
            // 
            this.RptFishHoghoghi.NeedRefresh = false;
            this.RptFishHoghoghi.ReportResourceString = resources.GetString("RptFishHoghoghi.ReportResourceString");
            this.RptFishHoghoghi.Tag = null;
            this.RptFishHoghoghi.RegisterData(this.rasaFMSDBDataSet, "rasaFMSDBDataSet");
            this.RptFishHoghoghi.RegisterData(this.rasaFMSPayRoll, "rasaFMSPayRoll");
            // 
            // rasaFMSDBDataSet
            // 
            this.rasaFMSDBDataSet.DataSetName = "rasaFMSDBDataSet";
            this.rasaFMSDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // binFish
            // 
            this.binFish.DataMember = "sp_Com_tblTasvirShakhsSelect";
            this.binFish.DataSource = this.rasaFMSDBDataSet;
            this.binFish.CurrentChanged += new System.EventHandler(this.binFish_CurrentChanged);
            // 
            // sp_Pay_rptFishHoghoghiTableAdapter
            // 
            this.sp_Pay_rptFishHoghoghiTableAdapter.ClearBeforeFill = true;
            // 
            // sp_Pay_rptFishHoghoghi_KosuratParam_BankTableAdapter
            // 
            this.sp_Pay_rptFishHoghoghi_KosuratParam_BankTableAdapter.ClearBeforeFill = true;
            // 
            // sp_Pay_rptFishHoghoghi_MotalebatTableAdapter
            // 
            this.sp_Pay_rptFishHoghoghi_MotalebatTableAdapter.ClearBeforeFill = true;
            // 
            // btnFishHogh
            // 
            this.btnFishHogh.Location = new System.Drawing.Point(12, 12);
            this.btnFishHogh.Name = "btnFishHogh";
            this.btnFishHogh.Size = new System.Drawing.Size(131, 23);
            this.btnFishHogh.TabIndex = 0;
            this.btnFishHogh.Text = "گزارش فیش حقوقی";
            this.btnFishHogh.UseVisualStyleBackColor = true;
            this.btnFishHogh.Click += new System.EventHandler(this.btnFishHogh_Click);
            // 
            // sp_Com_tblPictureSelectTableAdapter
            // 
            this.sp_Com_tblPictureSelectTableAdapter.ClearBeforeFill = true;
            // 
            // binSetting
            // 
            this.binSetting.DataMember = "sp_Com_tblSettingSelect";
            this.binSetting.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Pay_rptListPardakhtEzafekari_TatilkariTableAdapter
            // 
            this.sp_Pay_rptListPardakhtEzafekari_TatilkariTableAdapter.ClearBeforeFill = true;
            // 
            // sp_Com_tblSettingSelectTableAdapter
            // 
            this.sp_Com_tblSettingSelectTableAdapter.ClearBeforeFill = true;
            // 
            // sp_Com_tblImagesSelectTableAdapter
            // 
            this.sp_Com_tblImagesSelectTableAdapter.ClearBeforeFill = true;
            // 
            // sp_Com_tblTasvirShakhsSelectTableAdapter
            // 
            this.sp_Com_tblTasvirShakhsSelectTableAdapter.ClearBeforeFill = true;
            // 
            // RptFishHoghoghi1
            // 
            this.RptFishHoghoghi1.NeedRefresh = false;
            this.RptFishHoghoghi1.ReportResourceString = resources.GetString("RptFishHoghoghi1.ReportResourceString");
            this.RptFishHoghoghi1.Tag = null;
            this.RptFishHoghoghi1.RegisterData(this.rasaFMSDBDataSet, "rasaFMSDBDataSet");
            // 
            // btnFish1
            // 
            this.btnFish1.Location = new System.Drawing.Point(12, 41);
            this.btnFish1.Name = "btnFish1";
            this.btnFish1.Size = new System.Drawing.Size(131, 23);
            this.btnFish1.TabIndex = 1;
            this.btnFish1.Text = "گزارش فیش حقوقی1";
            this.btnFish1.UseVisualStyleBackColor = true;
            this.btnFish1.Click += new System.EventHandler(this.btnFish1_Click);
            // 
            // rasaFMSPayRoll
            // 
            this.rasaFMSPayRoll.DataSetName = "RasaFMSPayRoll";
            this.rasaFMSPayRoll.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataMember = "spr_Pay_rptFishHoghoghi";
            this.bindingSource1.DataSource = this.rasaFMSPayRoll;
            // 
            // spr_Pay_rptFishHoghoghiTableAdapter
            // 
            this.spr_Pay_rptFishHoghoghiTableAdapter.ClearBeforeFill = true;
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 262);
            this.Controls.Add(this.btnFish1);
            this.Controls.Add(this.btnFishHogh);
            this.Name = "Form4";
            this.Text = "Form4";
            ((System.ComponentModel.ISupportInitialize)(this.RptFishHoghoghi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binFish)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binSetting)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptFishHoghoghi1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSPayRoll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private FastReport.Report RptFishHoghoghi;
        private rasaFMSDBDataSet rasaFMSDBDataSet;
        private System.Windows.Forms.BindingSource binFish;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptFishHoghoghiTableAdapter sp_Pay_rptFishHoghoghiTableAdapter;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptFishHoghoghi_KosuratParam_BankTableAdapter sp_Pay_rptFishHoghoghi_KosuratParam_BankTableAdapter;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptFishHoghoghi_MotalebatTableAdapter sp_Pay_rptFishHoghoghi_MotalebatTableAdapter;
        private System.Windows.Forms.Button btnFishHogh;
        private rasaFMSDBDataSetTableAdapters.sp_Com_tblPictureSelectTableAdapter sp_Com_tblPictureSelectTableAdapter;
        private System.Windows.Forms.BindingSource binSetting;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptListPardakhtEzafekari_TatilkariTableAdapter sp_Pay_rptListPardakhtEzafekari_TatilkariTableAdapter;
        private rasaFMSDBDataSetTableAdapters.sp_Com_tblSettingSelectTableAdapter sp_Com_tblSettingSelectTableAdapter;
        private rasaFMSDBDataSetTableAdapters.sp_Com_tblImagesSelectTableAdapter sp_Com_tblImagesSelectTableAdapter;
        private rasaFMSDBDataSetTableAdapters.sp_Com_tblTasvirShakhsSelectTableAdapter sp_Com_tblTasvirShakhsSelectTableAdapter;
        private FastReport.Report RptFishHoghoghi1;
        private System.Windows.Forms.Button btnFish1;
        private System.Windows.Forms.BindingSource bindingSource1;
        private RasaFMSPayRoll rasaFMSPayRoll;
        private RasaFMSPayRollTableAdapters.spr_Pay_rptFishHoghoghiTableAdapter spr_Pay_rptFishHoghoghiTableAdapter;
    }
}