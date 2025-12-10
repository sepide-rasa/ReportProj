namespace FMSReportProject
{
    partial class Motevafiat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Motevafiat));
            this.bindingSourceDeceased = new System.Windows.Forms.BindingSource(this.components);
            this.rasaFMSDeceased = new FMSReportProject.RasaFMSDeceased();
            this.RptGhete = new FastReport.Report();
            this.RptTabagheKhali = new FastReport.Report();
            this.shamelKali = new FastReport.Report();
            this.amanat = new FastReport.Report();
            this.report1 = new FastReport.Report();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceDeceased)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSDeceased)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptGhete)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptTabagheKhali)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.shamelKali)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.amanat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).BeginInit();
            this.SuspendLayout();
            // 
            // bindingSourceDeceased
            // 
            this.bindingSourceDeceased.DataSource = this.rasaFMSDeceased;
            this.bindingSourceDeceased.Position = 0;
            // 
            // rasaFMSDeceased
            // 
            this.rasaFMSDeceased.DataSetName = "RasaFMSDeceased";
            this.rasaFMSDeceased.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // RptGhete
            // 
            this.RptGhete.NeedRefresh = false;
            this.RptGhete.ReportResourceString = resources.GetString("RptGhete.ReportResourceString");
            this.RptGhete.Tag = null;
            this.RptGhete.RegisterData(this.rasaFMSDeceased, "rasaFMSDeceased");
            // 
            // RptTabagheKhali
            // 
            this.RptTabagheKhali.NeedRefresh = false;
            this.RptTabagheKhali.ReportResourceString = resources.GetString("RptTabagheKhali.ReportResourceString");
            this.RptTabagheKhali.Tag = null;
            this.RptTabagheKhali.RegisterData(this.rasaFMSDeceased, "rasaFMSDeceased");
            // 
            // shamelKali
            // 
            this.shamelKali.NeedRefresh = false;
            this.shamelKali.ReportResourceString = resources.GetString("shamelKali.ReportResourceString");
            this.shamelKali.Tag = null;
            this.shamelKali.RegisterData(this.rasaFMSDeceased, "rasaFMSDeceased");
            // 
            // amanat
            // 
            this.amanat.NeedRefresh = false;
            this.amanat.ReportResourceString = resources.GetString("amanat.ReportResourceString");
            this.amanat.Tag = null;
            this.amanat.RegisterData(this.rasaFMSDeceased, "rasaFMSDeceased");
            // 
            // report1
            // 
            this.report1.NeedRefresh = false;
            this.report1.ReportResourceString = resources.GetString("report1.ReportResourceString");
            this.report1.Tag = null;
            this.report1.RegisterData(this.rasaFMSDeceased, "rasaFMSDeceased");
            // 
            // Motevafiat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "Motevafiat";
            this.Text = "Motevafiat";
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceDeceased)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rasaFMSDeceased)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptGhete)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptTabagheKhali)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.shamelKali)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.amanat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource bindingSourceDeceased;
        private RasaFMSDeceased rasaFMSDeceased;
        private FastReport.Report RptGhete;
        private FastReport.Report RptTabagheKhali;
        private FastReport.Report shamelKali;
        private FastReport.Report amanat;
        private FastReport.Report report1;
    }
}