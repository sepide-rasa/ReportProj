namespace FMSReportProject
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.binPicture = new System.Windows.Forms.BindingSource(this.components);
            this.rasaFMSDBDataSet = new FMSReportProject.rasaFMSDBDataSet();
            this.sp_Com_tblPictureSelectTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Com_tblPictureSelectTableAdapter();
            this.binSigners = new System.Windows.Forms.BindingSource(this.components);
            this.sp_GetReportSignersTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_GetReportSignersTableAdapter();
            this.binListKhadamtDarmani = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Pay_rptListKhadamtDarmaniTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptListKhadamtDarmaniTableAdapter();
            this.binListPasAndaz = new System.Windows.Forms.BindingSource(this.components);
            this.sp_PAy_rptListPasAndazTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_PAy_rptListPasAndazTableAdapter();
            this.binListSayerPardakht = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Pay_rptListSayerPardakhtTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptListSayerPardakhtTableAdapter();
            this.ListKhadamatDarmani = new FastReport.Report();
            this.ListPasAndaz = new FastReport.Report();
            this.ListSayerPardakht = new FastReport.Report();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.BimeTakmili = new FastReport.Report();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.BimeOmr = new FastReport.Report();
            this.binListBimeTakmili = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Pay_rptListBimeTakmiliTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptListBimeTakmiliTableAdapter();
            this.binListBimeOmr = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Pay_rptListAghsatVamTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptListAghsatVamTableAdapter();
            this.sp_Pay_rptListBimeOmrTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptListBimeOmrTableAdapter();
            this.AghsatVam = new FastReport.Report();
            this.binListAghsatVam = new System.Windows.Forms.BindingSource(this.components);
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.binVamReport = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Pay_rptVamReportTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptVamReportTableAdapter();
            this.VamReport = new FastReport.Report();
            this.Kosorat_MotalebatParametri = new FastReport.Report();
            this.button8 = new System.Windows.Forms.Button();
            this.binKosorat_MotalebatParametri = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Pay_rptKosorat_MotalebatParametriTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptKosorat_MotalebatParametriTableAdapter();
            this.binSetting = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Com_tblSettingSelectTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Com_tblSettingSelectTableAdapter();
            this.button9 = new System.Windows.Forms.Button();
            this.ListEzafekariTatilkari = new FastReport.Report();
            this.binListPardakhtEzafekari_Tatilkari = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Pay_rptListPardakhtEzafekari_TatilkariTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptListPardakhtEzafekari_TatilkariTableAdapter();
            this.ListPardakhtMamuriat = new FastReport.Report();
            this.binListPardakhtMamuriyat = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Pay_rptListPardakhtMamuriyatTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptListPardakhtMamuriyatTableAdapter();
            this.button10 = new System.Windows.Forms.Button();
            this.PatternChek_Empty = new FastReport.Report();
            this.ListGhobuz = new FastReport.Report();
            this.binAsnadMovaghat = new System.Windows.Forms.BindingSource(this.components);
            this.sp_ACC_tblAsnadMovaghatSelectTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_ACC_tblAsnadMovaghatSelectTableAdapter();
            this.binSanadMovaghatGhoboz = new System.Windows.Forms.BindingSource(this.components);
            this.sp_ACC_tblSanadMovaghatGhobozSelectTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_ACC_tblSanadMovaghatGhobozSelectTableAdapter();
            this.button11 = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.SanadMovaghatGhobuz = new FastReport.Report();
            this.binrpt_ACC_SanadMovaghatGhoboz = new System.Windows.Forms.BindingSource(this.components);
            this.rpt_ACC_SanadMovaghatGhobozTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.rpt_ACC_SanadMovaghatGhobozTableAdapter();
            this.ListParvandeGhobuz = new FastReport.Report();
            this.button13 = new System.Windows.Forms.Button();
            this.binParvandeGhoboz = new System.Windows.Forms.BindingSource(this.components);
            this.sp_ACC_tblParvandeGhobozSelectTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_ACC_tblParvandeGhobozSelectTableAdapter();
            this.MandeKosuratJameKosurat = new FastReport.Report();
            this.binMandeKosuratJameKosurat = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Pay_rptMandeAndSumKosuratTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptMandeAndSumKosuratTableAdapter();
            this.button14 = new System.Windows.Forms.Button();
            this.binKosuratParam_bank = new System.Windows.Forms.BindingSource(this.components);
            this.Kosuratparam_bank = new FastReport.Report();
            this.button15 = new System.Windows.Forms.Button();
            this.sp_Pay_rptKosuratParam_BankTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptKosuratParam_BankTableAdapter();
            this.binListMaliyateKarmandi = new System.Windows.Forms.BindingSource(this.components);
            this.ListMaliyateKarmandi = new FastReport.Report();
            this.sp_Pay_rptListMaliyatKarmandiTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptListMaliyatKarmandiTableAdapter();
            this.button16 = new System.Windows.Forms.Button();
            this.bintListMaliyatKargari = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Pay_rptListMaliyatKargariTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptListMaliyatKargariTableAdapter();
            this.ListMaliyateKargari = new FastReport.Report();
            this.button17 = new System.Windows.Forms.Button();
            this.binMotalebateKolli = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Pay_rptMotalebatKoliTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptMotalebatKoliTableAdapter();
            this.MotalebateKolli = new FastReport.Report();
            this.button18 = new System.Windows.Forms.Button();
            this.binListMendePasandaz = new System.Windows.Forms.BindingSource(this.components);
            this.sp_Pay_rptListMandePasAndazTableAdapter = new FMSReportProject.rasaFMSDBDataSetTableAdapters.sp_Pay_rptListMandePasAndazTableAdapter();
            this.ListMandePasandaz = new FastReport.Report();
            this.button19 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.binPicture)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binSigners)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListKhadamtDarmani)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListPasAndaz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListSayerPardakht)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListKhadamatDarmani)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListPasAndaz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListSayerPardakht)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BimeTakmili)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BimeOmr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListBimeTakmili)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListBimeOmr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AghsatVam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListAghsatVam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binVamReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.VamReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Kosorat_MotalebatParametri)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binKosorat_MotalebatParametri)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binSetting)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListEzafekariTatilkari)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListPardakhtEzafekari_Tatilkari)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListPardakhtMamuriat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListPardakhtMamuriyat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PatternChek_Empty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListGhobuz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binAsnadMovaghat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binSanadMovaghatGhoboz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SanadMovaghatGhobuz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binrpt_ACC_SanadMovaghatGhoboz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListParvandeGhobuz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binParvandeGhoboz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MandeKosuratJameKosurat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binMandeKosuratJameKosurat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binKosuratParam_bank)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Kosuratparam_bank)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListMaliyateKarmandi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListMaliyateKarmandi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bintListMaliyatKargari)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListMaliyateKargari)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binMotalebateKolli)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MotalebateKolli)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListMendePasandaz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListMandePasandaz)).BeginInit();
            this.SuspendLayout();
            // 
            // binPicture
            // 
            this.binPicture.DataMember = "sp_Com_tblPictureSelect";
            this.binPicture.DataSource = this.rasaFMSDBDataSet;
            // 
            // rasaFMSDBDataSet
            // 
            this.rasaFMSDBDataSet.DataSetName = "rasaFMSDBDataSet";
            this.rasaFMSDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // sp_Com_tblPictureSelectTableAdapter
            // 
            this.sp_Com_tblPictureSelectTableAdapter.ClearBeforeFill = true;
            // 
            // binSigners
            // 
            this.binSigners.DataMember = "sp_GetReportSigners";
            this.binSigners.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_GetReportSignersTableAdapter
            // 
            this.sp_GetReportSignersTableAdapter.ClearBeforeFill = true;
            // 
            // binListKhadamtDarmani
            // 
            this.binListKhadamtDarmani.DataMember = "sp_Pay_rptListKhadamtDarmani";
            this.binListKhadamtDarmani.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Pay_rptListKhadamtDarmaniTableAdapter
            // 
            this.sp_Pay_rptListKhadamtDarmaniTableAdapter.ClearBeforeFill = true;
            // 
            // binListPasAndaz
            // 
            this.binListPasAndaz.DataMember = "sp_PAy_rptListPasAndaz";
            this.binListPasAndaz.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_PAy_rptListPasAndazTableAdapter
            // 
            this.sp_PAy_rptListPasAndazTableAdapter.ClearBeforeFill = true;
            // 
            // binListSayerPardakht
            // 
            this.binListSayerPardakht.DataMember = "sp_Pay_rptListSayerPardakht";
            this.binListSayerPardakht.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Pay_rptListSayerPardakhtTableAdapter
            // 
            this.sp_Pay_rptListSayerPardakhtTableAdapter.ClearBeforeFill = true;
            // 
            // ListKhadamatDarmani
            // 
            this.ListKhadamatDarmani.ReportResourceString = resources.GetString("ListKhadamatDarmani.ReportResourceString");
            // 
            // ListPasAndaz
            // 
            this.ListPasAndaz.ReportResourceString = resources.GetString("ListPasAndaz.ReportResourceString");
            // 
            // ListSayerPardakht
            // 
            this.ListSayerPardakht.ReportResourceString = resources.GetString("ListSayerPardakht.ReportResourceString");
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(31, 88);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(126, 22);
            this.button3.TabIndex = 5;
            this.button3.Text = "سایر پرداخت ها";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(31, 57);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(126, 22);
            this.button2.TabIndex = 4;
            this.button2.Text = "لیست پس انداز";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(31, 28);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(126, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "لیست خدمات درمانی";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // BimeTakmili
            // 
            this.BimeTakmili.ReportResourceString = resources.GetString("BimeTakmili.ReportResourceString");
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(31, 116);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(126, 22);
            this.button4.TabIndex = 6;
            this.button4.Text = "بیمه تکمیلی";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(31, 144);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(126, 22);
            this.button5.TabIndex = 7;
            this.button5.Text = "بیمه عمر";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // BimeOmr
            // 
            this.BimeOmr.ReportResourceString = resources.GetString("BimeOmr.ReportResourceString");
            // 
            // binListBimeTakmili
            // 
            this.binListBimeTakmili.DataMember = "sp_Pay_rptListBimeTakmili";
            this.binListBimeTakmili.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Pay_rptListBimeTakmiliTableAdapter
            // 
            this.sp_Pay_rptListBimeTakmiliTableAdapter.ClearBeforeFill = true;
            // 
            // binListBimeOmr
            // 
            this.binListBimeOmr.DataMember = "sp_Pay_rptListBimeOmr";
            this.binListBimeOmr.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Pay_rptListAghsatVamTableAdapter
            // 
            this.sp_Pay_rptListAghsatVamTableAdapter.ClearBeforeFill = true;
            // 
            // sp_Pay_rptListBimeOmrTableAdapter
            // 
            this.sp_Pay_rptListBimeOmrTableAdapter.ClearBeforeFill = true;
            // 
            // AghsatVam
            // 
            this.AghsatVam.ReportResourceString = resources.GetString("AghsatVam.ReportResourceString");
            // 
            // binListAghsatVam
            // 
            this.binListAghsatVam.DataMember = "sp_Pay_rptListAghsatVam";
            this.binListAghsatVam.DataSource = this.rasaFMSDBDataSet;
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(31, 172);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(126, 22);
            this.button6.TabIndex = 8;
            this.button6.Text = "اقساط وام";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(187, 29);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(126, 22);
            this.button7.TabIndex = 9;
            this.button7.Text = "وام";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // binVamReport
            // 
            this.binVamReport.DataMember = "sp_Pay_rptVamReport";
            this.binVamReport.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Pay_rptVamReportTableAdapter
            // 
            this.sp_Pay_rptVamReportTableAdapter.ClearBeforeFill = true;
            // 
            // VamReport
            // 
            this.VamReport.ReportResourceString = resources.GetString("VamReport.ReportResourceString");
            // 
            // Kosorat_MotalebatParametri
            // 
            this.Kosorat_MotalebatParametri.ReportResourceString = resources.GetString("Kosorat_MotalebatParametri.ReportResourceString");
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(187, 57);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(126, 36);
            this.button8.TabIndex = 10;
            this.button8.Text = "کسورات_مطالبات پارامتری";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // binKosorat_MotalebatParametri
            // 
            this.binKosorat_MotalebatParametri.DataMember = "sp_Pay_rptKosorat_MotalebatParametri";
            this.binKosorat_MotalebatParametri.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Pay_rptKosorat_MotalebatParametriTableAdapter
            // 
            this.sp_Pay_rptKosorat_MotalebatParametriTableAdapter.ClearBeforeFill = true;
            // 
            // binSetting
            // 
            this.binSetting.DataMember = "sp_Com_tblSettingSelect";
            this.binSetting.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Com_tblSettingSelectTableAdapter
            // 
            this.sp_Com_tblSettingSelectTableAdapter.ClearBeforeFill = true;
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(187, 102);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(126, 36);
            this.button9.TabIndex = 10;
            this.button9.Text = "لیست اضافه کاری تعطیل کاری";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // ListEzafekariTatilkari
            // 
            this.ListEzafekariTatilkari.ReportResourceString = resources.GetString("ListEzafekariTatilkari.ReportResourceString");
            // 
            // binListPardakhtEzafekari_Tatilkari
            // 
            this.binListPardakhtEzafekari_Tatilkari.DataMember = "sp_Pay_rptListPardakhtEzafekari_Tatilkari";
            this.binListPardakhtEzafekari_Tatilkari.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Pay_rptListPardakhtEzafekari_TatilkariTableAdapter
            // 
            this.sp_Pay_rptListPardakhtEzafekari_TatilkariTableAdapter.ClearBeforeFill = true;
            // 
            // ListPardakhtMamuriat
            // 
            this.ListPardakhtMamuriat.ReportResourceString = resources.GetString("ListPardakhtMamuriat.ReportResourceString");
            // 
            // binListPardakhtMamuriyat
            // 
            this.binListPardakhtMamuriyat.DataMember = "sp_Pay_rptListPardakhtMamuriyat";
            this.binListPardakhtMamuriyat.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Pay_rptListPardakhtMamuriyatTableAdapter
            // 
            this.sp_Pay_rptListPardakhtMamuriyatTableAdapter.ClearBeforeFill = true;
            // 
            // button10
            // 
            this.button10.Location = new System.Drawing.Point(187, 144);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(126, 36);
            this.button10.TabIndex = 10;
            this.button10.Text = "لیست پرداخت ماموریت";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.button10_Click);
            // 
            // PatternChek_Empty
            // 
            this.PatternChek_Empty.ReportResourceString = resources.GetString("PatternChek_Empty.ReportResourceString");
            // 
            // ListGhobuz
            // 
            this.ListGhobuz.ReportResourceString = resources.GetString("ListGhobuz.ReportResourceString");
            // 
            // binAsnadMovaghat
            // 
            this.binAsnadMovaghat.DataMember = "sp_ACC_tblAsnadMovaghatSelect";
            this.binAsnadMovaghat.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_ACC_tblAsnadMovaghatSelectTableAdapter
            // 
            this.sp_ACC_tblAsnadMovaghatSelectTableAdapter.ClearBeforeFill = true;
            // 
            // binSanadMovaghatGhoboz
            // 
            this.binSanadMovaghatGhoboz.DataMember = "sp_ACC_tblSanadMovaghatGhobozSelect";
            this.binSanadMovaghatGhoboz.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_ACC_tblSanadMovaghatGhobozSelectTableAdapter
            // 
            this.sp_ACC_tblSanadMovaghatGhobozSelectTableAdapter.ClearBeforeFill = true;
            // 
            // button11
            // 
            this.button11.Location = new System.Drawing.Point(336, 29);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(131, 22);
            this.button11.TabIndex = 11;
            this.button11.Text = "لیست قبوض";
            this.button11.UseVisualStyleBackColor = true;
            this.button11.Click += new System.EventHandler(this.button11_Click);
            // 
            // button12
            // 
            this.button12.Location = new System.Drawing.Point(336, 57);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(131, 22);
            this.button12.TabIndex = 11;
            this.button12.Text = "سند موقت قبوض";
            this.button12.UseVisualStyleBackColor = true;
            this.button12.Click += new System.EventHandler(this.button12_Click);
            // 
            // SanadMovaghatGhobuz
            // 
            this.SanadMovaghatGhobuz.ReportResourceString = resources.GetString("SanadMovaghatGhobuz.ReportResourceString");
            // 
            // binrpt_ACC_SanadMovaghatGhoboz
            // 
            this.binrpt_ACC_SanadMovaghatGhoboz.DataMember = "rpt_ACC_SanadMovaghatGhoboz";
            this.binrpt_ACC_SanadMovaghatGhoboz.DataSource = this.rasaFMSDBDataSet;
            // 
            // rpt_ACC_SanadMovaghatGhobozTableAdapter
            // 
            this.rpt_ACC_SanadMovaghatGhobozTableAdapter.ClearBeforeFill = true;
            // 
            // ListParvandeGhobuz
            // 
            this.ListParvandeGhobuz.ReportResourceString = resources.GetString("ListParvandeGhobuz.ReportResourceString");
            // 
            // button13
            // 
            this.button13.Location = new System.Drawing.Point(336, 85);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(131, 22);
            this.button13.TabIndex = 11;
            this.button13.Text = "لیست پرونده قبوض";
            this.button13.UseVisualStyleBackColor = true;
            this.button13.Click += new System.EventHandler(this.button13_Click);
            // 
            // binParvandeGhoboz
            // 
            this.binParvandeGhoboz.DataMember = "sp_ACC_tblParvandeGhobozSelect";
            this.binParvandeGhoboz.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_ACC_tblParvandeGhobozSelectTableAdapter
            // 
            this.sp_ACC_tblParvandeGhobozSelectTableAdapter.ClearBeforeFill = true;
            // 
            // MandeKosuratJameKosurat
            // 
            this.MandeKosuratJameKosurat.ReportResourceString = resources.GetString("MandeKosuratJameKosurat.ReportResourceString");
            this.MandeKosuratJameKosurat.RegisterData(this.rasaFMSDBDataSet, "rasaFMSDBDataSet");
            // 
            // binMandeKosuratJameKosurat
            // 
            this.binMandeKosuratJameKosurat.DataMember = "sp_Pay_rptMandeAndSumKosurat";
            this.binMandeKosuratJameKosurat.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Pay_rptMandeAndSumKosuratTableAdapter
            // 
            this.sp_Pay_rptMandeAndSumKosuratTableAdapter.ClearBeforeFill = true;
            // 
            // button14
            // 
            this.button14.Location = new System.Drawing.Point(336, 116);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(131, 23);
            this.button14.TabIndex = 12;
            this.button14.Text = "مانده و جمع کسورات";
            this.button14.UseVisualStyleBackColor = true;
            this.button14.Click += new System.EventHandler(this.button14_Click);
            // 
            // binKosuratParam_bank
            // 
            this.binKosuratParam_bank.DataMember = "sp_Pay_rptKosuratParam_Bank";
            this.binKosuratParam_bank.DataSource = this.rasaFMSDBDataSet;
            this.binKosuratParam_bank.CurrentChanged += new System.EventHandler(this.bindingSource1_CurrentChanged);
            // 
            // Kosuratparam_bank
            // 
            this.Kosuratparam_bank.ReportResourceString = resources.GetString("Kosuratparam_bank.ReportResourceString");
            this.Kosuratparam_bank.RegisterData(this.rasaFMSDBDataSet, "rasaFMSDBDataSet");
            // 
            // button15
            // 
            this.button15.Location = new System.Drawing.Point(336, 145);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(131, 23);
            this.button15.TabIndex = 13;
            this.button15.Text = "گزارش کسورات بانک";
            this.button15.UseVisualStyleBackColor = true;
            this.button15.Click += new System.EventHandler(this.button15_Click);
            // 
            // sp_Pay_rptKosuratParam_BankTableAdapter
            // 
            this.sp_Pay_rptKosuratParam_BankTableAdapter.ClearBeforeFill = true;
            // 
            // binListMaliyateKarmandi
            // 
            this.binListMaliyateKarmandi.DataMember = "sp_Pay_rptListMaliyatKarmandi";
            this.binListMaliyateKarmandi.DataSource = this.rasaFMSDBDataSet;
            // 
            // ListMaliyateKarmandi
            // 
            this.ListMaliyateKarmandi.ReportResourceString = resources.GetString("ListMaliyateKarmandi.ReportResourceString");
            this.ListMaliyateKarmandi.RegisterData(this.rasaFMSDBDataSet, "rasaFMSDBDataSet");
            // 
            // sp_Pay_rptListMaliyatKarmandiTableAdapter
            // 
            this.sp_Pay_rptListMaliyatKarmandiTableAdapter.ClearBeforeFill = true;
            // 
            // button16
            // 
            this.button16.Location = new System.Drawing.Point(336, 174);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(131, 23);
            this.button16.TabIndex = 14;
            this.button16.Text = "مالیات کارمندی";
            this.button16.UseVisualStyleBackColor = true;
            this.button16.Click += new System.EventHandler(this.button16_Click);
            // 
            // bintListMaliyatKargari
            // 
            this.bintListMaliyatKargari.DataMember = "sp_Pay_rptListMaliyatKargari";
            this.bintListMaliyatKargari.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Pay_rptListMaliyatKargariTableAdapter
            // 
            this.sp_Pay_rptListMaliyatKargariTableAdapter.ClearBeforeFill = true;
            // 
            // ListMaliyateKargari
            // 
            this.ListMaliyateKargari.ReportResourceString = resources.GetString("ListMaliyateKargari.ReportResourceString");
            this.ListMaliyateKargari.RegisterData(this.rasaFMSDBDataSet, "rasaFMSDBDataSet");
            // 
            // button17
            // 
            this.button17.Location = new System.Drawing.Point(336, 204);
            this.button17.Name = "button17";
            this.button17.Size = new System.Drawing.Size(131, 23);
            this.button17.TabIndex = 15;
            this.button17.Text = "مالیات کارگری";
            this.button17.UseVisualStyleBackColor = true;
            this.button17.Click += new System.EventHandler(this.button17_Click);
            // 
            // binMotalebateKolli
            // 
            this.binMotalebateKolli.DataMember = "sp_Pay_rptMotalebatKoli";
            this.binMotalebateKolli.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Pay_rptMotalebatKoliTableAdapter
            // 
            this.sp_Pay_rptMotalebatKoliTableAdapter.ClearBeforeFill = true;
            // 
            // MotalebateKolli
            // 
            this.MotalebateKolli.ReportResourceString = resources.GetString("MotalebateKolli.ReportResourceString");
            this.MotalebateKolli.RegisterData(this.rasaFMSDBDataSet, "rasaFMSDBDataSet");
            // 
            // button18
            // 
            this.button18.Location = new System.Drawing.Point(474, 29);
            this.button18.Name = "button18";
            this.button18.Size = new System.Drawing.Size(130, 23);
            this.button18.TabIndex = 16;
            this.button18.Text = "مطالبات کلی";
            this.button18.UseVisualStyleBackColor = true;
            this.button18.Click += new System.EventHandler(this.button18_Click);
            // 
            // binListMendePasandaz
            // 
            this.binListMendePasandaz.DataMember = "sp_Pay_rptListMandePasAndaz";
            this.binListMendePasandaz.DataSource = this.rasaFMSDBDataSet;
            // 
            // sp_Pay_rptListMandePasAndazTableAdapter
            // 
            this.sp_Pay_rptListMandePasAndazTableAdapter.ClearBeforeFill = true;
            // 
            // ListMandePasandaz
            // 
            this.ListMandePasandaz.ReportResourceString = resources.GetString("ListMandePasandaz.ReportResourceString");
            this.ListMandePasandaz.RegisterData(this.rasaFMSDBDataSet, "rasaFMSDBDataSet");
            // 
            // button19
            // 
            this.button19.Location = new System.Drawing.Point(474, 57);
            this.button19.Name = "button19";
            this.button19.Size = new System.Drawing.Size(130, 23);
            this.button19.TabIndex = 17;
            this.button19.Text = "مانده پس انداز";
            this.button19.UseVisualStyleBackColor = true;
            this.button19.Click += new System.EventHandler(this.button19_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(642, 232);
            this.Controls.Add(this.button19);
            this.Controls.Add(this.button18);
            this.Controls.Add(this.button17);
            this.Controls.Add(this.button16);
            this.Controls.Add(this.button15);
            this.Controls.Add(this.button14);
            this.Controls.Add(this.button13);
            this.Controls.Add(this.button12);
            this.Controls.Add(this.button11);
            this.Controls.Add(this.button10);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.binPicture)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binSigners)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListKhadamtDarmani)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListPasAndaz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListSayerPardakht)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListKhadamatDarmani)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListPasAndaz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListSayerPardakht)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BimeTakmili)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BimeOmr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListBimeTakmili)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListBimeOmr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AghsatVam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListAghsatVam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binVamReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.VamReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Kosorat_MotalebatParametri)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binKosorat_MotalebatParametri)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binSetting)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListEzafekariTatilkari)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListPardakhtEzafekari_Tatilkari)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListPardakhtMamuriat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListPardakhtMamuriyat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PatternChek_Empty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListGhobuz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binAsnadMovaghat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binSanadMovaghatGhoboz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SanadMovaghatGhobuz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binrpt_ACC_SanadMovaghatGhoboz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListParvandeGhobuz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binParvandeGhoboz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MandeKosuratJameKosurat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binMandeKosuratJameKosurat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binKosuratParam_bank)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Kosuratparam_bank)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListMaliyateKarmandi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListMaliyateKarmandi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bintListMaliyatKargari)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListMaliyateKargari)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binMotalebateKolli)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MotalebateKolli)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.binListMendePasandaz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ListMandePasandaz)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource binPicture;
        private rasaFMSDBDataSet rasaFMSDBDataSet;
        private rasaFMSDBDataSetTableAdapters.sp_Com_tblPictureSelectTableAdapter sp_Com_tblPictureSelectTableAdapter;
        private System.Windows.Forms.BindingSource binSigners;
        private rasaFMSDBDataSetTableAdapters.sp_GetReportSignersTableAdapter sp_GetReportSignersTableAdapter;
        private System.Windows.Forms.BindingSource binListKhadamtDarmani;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptListKhadamtDarmaniTableAdapter sp_Pay_rptListKhadamtDarmaniTableAdapter;
        private System.Windows.Forms.BindingSource binListPasAndaz;
        private rasaFMSDBDataSetTableAdapters.sp_PAy_rptListPasAndazTableAdapter sp_PAy_rptListPasAndazTableAdapter;
        private System.Windows.Forms.BindingSource binListSayerPardakht;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptListSayerPardakhtTableAdapter sp_Pay_rptListSayerPardakhtTableAdapter;
        private FastReport.Report ListKhadamatDarmani;
        private FastReport.Report ListPasAndaz;
        private FastReport.Report ListSayerPardakht;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private FastReport.Report BimeTakmili;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private FastReport.Report BimeOmr;
        private System.Windows.Forms.BindingSource binListBimeTakmili;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptListBimeTakmiliTableAdapter sp_Pay_rptListBimeTakmiliTableAdapter;
        private System.Windows.Forms.BindingSource binListBimeOmr;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptListAghsatVamTableAdapter sp_Pay_rptListAghsatVamTableAdapter;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptListBimeOmrTableAdapter sp_Pay_rptListBimeOmrTableAdapter;
        private FastReport.Report AghsatVam;
        private System.Windows.Forms.BindingSource binListAghsatVam;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.BindingSource binVamReport;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptVamReportTableAdapter sp_Pay_rptVamReportTableAdapter;
        private FastReport.Report VamReport;
        private FastReport.Report Kosorat_MotalebatParametri;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.BindingSource binKosorat_MotalebatParametri;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptKosorat_MotalebatParametriTableAdapter sp_Pay_rptKosorat_MotalebatParametriTableAdapter;
        private System.Windows.Forms.BindingSource binSetting;
        private rasaFMSDBDataSetTableAdapters.sp_Com_tblSettingSelectTableAdapter sp_Com_tblSettingSelectTableAdapter;
        private System.Windows.Forms.Button button9;
        private FastReport.Report ListEzafekariTatilkari;
        private System.Windows.Forms.BindingSource binListPardakhtEzafekari_Tatilkari;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptListPardakhtEzafekari_TatilkariTableAdapter sp_Pay_rptListPardakhtEzafekari_TatilkariTableAdapter;
        private FastReport.Report ListPardakhtMamuriat;
        private System.Windows.Forms.BindingSource binListPardakhtMamuriyat;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptListPardakhtMamuriyatTableAdapter sp_Pay_rptListPardakhtMamuriyatTableAdapter;
        private System.Windows.Forms.Button button10;
        private FastReport.Report PatternChek_Empty;
        private FastReport.Report ListGhobuz;
        private System.Windows.Forms.BindingSource binAsnadMovaghat;
        private rasaFMSDBDataSetTableAdapters.sp_ACC_tblAsnadMovaghatSelectTableAdapter sp_ACC_tblAsnadMovaghatSelectTableAdapter;
        private System.Windows.Forms.BindingSource binSanadMovaghatGhoboz;
        private rasaFMSDBDataSetTableAdapters.sp_ACC_tblSanadMovaghatGhobozSelectTableAdapter sp_ACC_tblSanadMovaghatGhobozSelectTableAdapter;
        private System.Windows.Forms.Button button11;
        private System.Windows.Forms.Button button12;
        private FastReport.Report SanadMovaghatGhobuz;
        private System.Windows.Forms.BindingSource binrpt_ACC_SanadMovaghatGhoboz;
        private rasaFMSDBDataSetTableAdapters.rpt_ACC_SanadMovaghatGhobozTableAdapter rpt_ACC_SanadMovaghatGhobozTableAdapter;
        private FastReport.Report ListParvandeGhobuz;
        private System.Windows.Forms.Button button13;
        private System.Windows.Forms.BindingSource binParvandeGhoboz;
        private rasaFMSDBDataSetTableAdapters.sp_ACC_tblParvandeGhobozSelectTableAdapter sp_ACC_tblParvandeGhobozSelectTableAdapter;
        private FastReport.Report MandeKosuratJameKosurat;
        private System.Windows.Forms.BindingSource binMandeKosuratJameKosurat;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptMandeAndSumKosuratTableAdapter sp_Pay_rptMandeAndSumKosuratTableAdapter;
        private System.Windows.Forms.Button button14;
        private System.Windows.Forms.BindingSource binKosuratParam_bank;
        private FastReport.Report Kosuratparam_bank;
        private System.Windows.Forms.Button button15;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptKosuratParam_BankTableAdapter sp_Pay_rptKosuratParam_BankTableAdapter;
        private System.Windows.Forms.BindingSource binListMaliyateKarmandi;
        private FastReport.Report ListMaliyateKarmandi;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptListMaliyatKarmandiTableAdapter sp_Pay_rptListMaliyatKarmandiTableAdapter;
        private System.Windows.Forms.Button button16;
        private System.Windows.Forms.BindingSource bintListMaliyatKargari;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptListMaliyatKargariTableAdapter sp_Pay_rptListMaliyatKargariTableAdapter;
        private FastReport.Report ListMaliyateKargari;
        private System.Windows.Forms.Button button17;
        private System.Windows.Forms.BindingSource binMotalebateKolli;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptMotalebatKoliTableAdapter sp_Pay_rptMotalebatKoliTableAdapter;
        private FastReport.Report MotalebateKolli;
        private System.Windows.Forms.Button button18;
        private System.Windows.Forms.BindingSource binListMendePasandaz;
        private rasaFMSDBDataSetTableAdapters.sp_Pay_rptListMandePasAndazTableAdapter sp_Pay_rptListMandePasAndazTableAdapter;
        private FastReport.Report ListMandePasandaz;
        private System.Windows.Forms.Button button19;
    }
}

