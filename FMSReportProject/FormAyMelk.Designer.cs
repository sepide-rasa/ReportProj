namespace FMSReportProject
{
    partial class FormAyMelk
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAyMelk));
            this.RptEjareName = new FastReport.Report();
            this.ayMelk = new FMSReportProject.AyMelk();
            this.RptForosh = new FastReport.Report();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.prs_RptGhardadEjareTableAdapter = new FMSReportProject.AyMelkTableAdapters.prs_RptGhardadEjareTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.RptEjareName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ayMelk)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptForosh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // RptEjareName
            // 
            this.RptEjareName.ReportResourceString = resources.GetString("RptEjareName.ReportResourceString");
            this.RptEjareName.RegisterData(this.ayMelk, "ayMelk");
            // 
            // ayMelk
            // 
            this.ayMelk.DataSetName = "AyMelk";
            this.ayMelk.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // RptForosh
            // 
            this.RptForosh.ReportResourceString = resources.GetString("RptForosh.ReportResourceString");
            this.RptForosh.RegisterData(this.ayMelk, "ayMelk");
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataMember = "prs_RptGhardadEjare";
            this.bindingSource1.DataSource = this.ayMelk;
            // 
            // prs_RptGhardadEjareTableAdapter
            // 
            this.prs_RptGhardadEjareTableAdapter.ClearBeforeFill = true;
            // 
            // FormAyMelk
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "FormAyMelk";
            this.Text = "FormAyMelk";
            this.Load += new System.EventHandler(this.FormAyMelk_Load);
            ((System.ComponentModel.ISupportInitialize)(this.RptEjareName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ayMelk)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptForosh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private FastReport.Report RptEjareName;
        private FastReport.Report RptForosh;
        private System.Windows.Forms.BindingSource bindingSource1;
        private AyMelk ayMelk;
        private AyMelkTableAdapters.prs_RptGhardadEjareTableAdapter prs_RptGhardadEjareTableAdapter;
    }
}