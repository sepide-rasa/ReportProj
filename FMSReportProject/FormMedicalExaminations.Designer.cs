namespace FMSReportProject
{
    partial class FormMedicalExaminations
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMedicalExaminations));
            this.report1 = new FastReport.Report();
            this.medicalExaminations = new FMSReportProject.MedicalExaminations();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.RptKartabl = new FastReport.Report();
            this.RptSpecializedKartabl = new FastReport.Report();
            this.RptAshkhasHoghoghi = new FastReport.Report();
            this.RptAmadegiGhablMoayenat = new FastReport.Report();
            this.RptAnvaMoayen_Azmayesh = new FastReport.Report();
            this.RptMarakezTeb = new FastReport.Report();
            this.RptAnvaMoayenat = new FastReport.Report();
            this.RptAnvaPaye = new FastReport.Report();
            this.RptShoghleAmaliyati = new FastReport.Report();
            this.RptDastoorAmal = new FastReport.Report();
            this.RptMaghadirEllat = new FastReport.Report();
            this.RptKarshenasanBehdasht = new FastReport.Report();
            this.RptPezeshkan = new FastReport.Report();
            this.RptAnavinGhabelCharkhesh = new FastReport.Report();
            this.RptParametrs = new FastReport.Report();
            this.RptPorseshname = new FastReport.Report();
            this.RptComboBoxValue = new FastReport.Report();
            this.RptMoayenatDynamic_Parametr = new FastReport.Report();
            this.report2 = new FastReport.Report();
            this.report3 = new FastReport.Report();
            this.report4 = new FastReport.Report();
            this.report5 = new FastReport.Report();
            this.report6 = new FastReport.Report();
            this.RptKholaseTebKar = new FastReport.Report();
            this.RptForm2 = new FastReport.Report();
            this.report7 = new FastReport.Report();
            this.report8 = new FastReport.Report();
            this.report9 = new FastReport.Report();
            this.report10 = new FastReport.Report();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.medicalExaminations)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptKartabl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptSpecializedKartabl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptAshkhasHoghoghi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptAmadegiGhablMoayenat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptAnvaMoayen_Azmayesh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptMarakezTeb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptAnvaMoayenat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptAnvaPaye)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptShoghleAmaliyati)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptDastoorAmal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptMaghadirEllat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptKarshenasanBehdasht)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptPezeshkan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptAnavinGhabelCharkhesh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptParametrs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptPorseshname)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptComboBoxValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptMoayenatDynamic_Parametr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptKholaseTebKar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptForm2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report10)).BeginInit();
            this.SuspendLayout();
            // 
            // report1
            // 
            this.report1.ReportResourceString = resources.GetString("report1.ReportResourceString");
            this.report1.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // medicalExaminations
            // 
            this.medicalExaminations.DataSetName = "MedicalExaminations";
            this.medicalExaminations.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataSource = this.medicalExaminations;
            this.bindingSource1.Position = 0;
            // 
            // RptKartabl
            // 
            this.RptKartabl.ReportResourceString = resources.GetString("RptKartabl.ReportResourceString");
            this.RptKartabl.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptSpecializedKartabl
            // 
            this.RptSpecializedKartabl.ReportResourceString = resources.GetString("RptSpecializedKartabl.ReportResourceString");
            this.RptSpecializedKartabl.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptAshkhasHoghoghi
            // 
            this.RptAshkhasHoghoghi.ReportResourceString = resources.GetString("RptAshkhasHoghoghi.ReportResourceString");
            this.RptAshkhasHoghoghi.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptAmadegiGhablMoayenat
            // 
            this.RptAmadegiGhablMoayenat.ReportResourceString = resources.GetString("RptAmadegiGhablMoayenat.ReportResourceString");
            this.RptAmadegiGhablMoayenat.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptAnvaMoayen_Azmayesh
            // 
            this.RptAnvaMoayen_Azmayesh.ReportResourceString = resources.GetString("RptAnvaMoayen_Azmayesh.ReportResourceString");
            this.RptAnvaMoayen_Azmayesh.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptMarakezTeb
            // 
            this.RptMarakezTeb.ReportResourceString = resources.GetString("RptMarakezTeb.ReportResourceString");
            this.RptMarakezTeb.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptAnvaMoayenat
            // 
            this.RptAnvaMoayenat.ReportResourceString = resources.GetString("RptAnvaMoayenat.ReportResourceString");
            this.RptAnvaMoayenat.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptAnvaPaye
            // 
            this.RptAnvaPaye.ReportResourceString = resources.GetString("RptAnvaPaye.ReportResourceString");
            this.RptAnvaPaye.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptShoghleAmaliyati
            // 
            this.RptShoghleAmaliyati.ReportResourceString = resources.GetString("RptShoghleAmaliyati.ReportResourceString");
            this.RptShoghleAmaliyati.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptDastoorAmal
            // 
            this.RptDastoorAmal.ReportResourceString = resources.GetString("RptDastoorAmal.ReportResourceString");
            this.RptDastoorAmal.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptMaghadirEllat
            // 
            this.RptMaghadirEllat.ReportResourceString = resources.GetString("RptMaghadirEllat.ReportResourceString");
            this.RptMaghadirEllat.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptKarshenasanBehdasht
            // 
            this.RptKarshenasanBehdasht.ReportResourceString = resources.GetString("RptKarshenasanBehdasht.ReportResourceString");
            this.RptKarshenasanBehdasht.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptPezeshkan
            // 
            this.RptPezeshkan.ReportResourceString = resources.GetString("RptPezeshkan.ReportResourceString");
            this.RptPezeshkan.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptAnavinGhabelCharkhesh
            // 
            this.RptAnavinGhabelCharkhesh.ReportResourceString = resources.GetString("RptAnavinGhabelCharkhesh.ReportResourceString");
            this.RptAnavinGhabelCharkhesh.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptParametrs
            // 
            this.RptParametrs.ReportResourceString = resources.GetString("RptParametrs.ReportResourceString");
            this.RptParametrs.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptPorseshname
            // 
            this.RptPorseshname.ReportResourceString = resources.GetString("RptPorseshname.ReportResourceString");
            this.RptPorseshname.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptComboBoxValue
            // 
            this.RptComboBoxValue.ReportResourceString = resources.GetString("RptComboBoxValue.ReportResourceString");
            this.RptComboBoxValue.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptMoayenatDynamic_Parametr
            // 
            this.RptMoayenatDynamic_Parametr.ReportResourceString = resources.GetString("RptMoayenatDynamic_Parametr.ReportResourceString");
            this.RptMoayenatDynamic_Parametr.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // report2
            // 
            this.report2.ReportResourceString = resources.GetString("report2.ReportResourceString");
            // 
            // report3
            // 
            this.report3.ReportResourceString = resources.GetString("report3.ReportResourceString");
            this.report3.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // report4
            // 
            this.report4.ReportResourceString = resources.GetString("report4.ReportResourceString");
            this.report4.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // report5
            // 
            this.report5.ReportResourceString = resources.GetString("report5.ReportResourceString");
            this.report5.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // report6
            // 
            this.report6.ReportResourceString = resources.GetString("report6.ReportResourceString");
            this.report6.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptKholaseTebKar
            // 
            this.RptKholaseTebKar.ReportResourceString = resources.GetString("RptKholaseTebKar.ReportResourceString");
            this.RptKholaseTebKar.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // RptForm2
            // 
            this.RptForm2.ReportResourceString = resources.GetString("RptForm2.ReportResourceString");
            // 
            // report7
            // 
            this.report7.ReportResourceString = resources.GetString("report7.ReportResourceString");
            // 
            // report8
            // 
            this.report8.ReportResourceString = resources.GetString("report8.ReportResourceString");
            this.report8.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // report9
            // 
            this.report9.ReportResourceString = resources.GetString("report9.ReportResourceString");
            this.report9.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // report10
            // 
            this.report10.ReportResourceString = resources.GetString("report10.ReportResourceString");
            this.report10.RegisterData(this.medicalExaminations, "medicalExaminations");
            // 
            // FormMedicalExaminations
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "FormMedicalExaminations";
            this.Text = "FormMedicalExaminations";
            ((System.ComponentModel.ISupportInitialize)(this.report1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.medicalExaminations)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptKartabl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptSpecializedKartabl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptAshkhasHoghoghi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptAmadegiGhablMoayenat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptAnvaMoayen_Azmayesh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptMarakezTeb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptAnvaMoayenat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptAnvaPaye)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptShoghleAmaliyati)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptDastoorAmal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptMaghadirEllat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptKarshenasanBehdasht)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptPezeshkan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptAnavinGhabelCharkhesh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptParametrs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptPorseshname)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptComboBoxValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptMoayenatDynamic_Parametr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptKholaseTebKar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptForm2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report10)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private FastReport.Report report1;
        private System.Windows.Forms.BindingSource bindingSource1;
        private MedicalExaminations medicalExaminations;
        private FastReport.Report RptKartabl;
        private FastReport.Report RptSpecializedKartabl;
        private FastReport.Report RptAshkhasHoghoghi;
        private FastReport.Report RptAmadegiGhablMoayenat;
        private FastReport.Report RptAnvaMoayen_Azmayesh;
        private FastReport.Report RptMarakezTeb;
        private FastReport.Report RptAnvaMoayenat;
        private FastReport.Report RptAnvaPaye;
        private FastReport.Report RptShoghleAmaliyati;
        private FastReport.Report RptDastoorAmal;
        private FastReport.Report RptMaghadirEllat;
        private FastReport.Report RptKarshenasanBehdasht;
        private FastReport.Report RptPezeshkan;
        private FastReport.Report RptAnavinGhabelCharkhesh;
        private FastReport.Report RptParametrs;
        private FastReport.Report RptPorseshname;
        private FastReport.Report RptComboBoxValue;
        private FastReport.Report RptMoayenatDynamic_Parametr;
        private FastReport.Report report2;
        private FastReport.Report report3;
        private FastReport.Report report4;
        private FastReport.Report report5;
        private FastReport.Report report6;
        private FastReport.Report RptKholaseTebKar;
        private FastReport.Report RptForm2;
        private FastReport.Report report7;
        private FastReport.Report report8;
        private FastReport.Report report9;
        private FastReport.Report report10;
    }
}