namespace FMSReportProject
{
    partial class FormPIS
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPIS));
            this.RptListGhatarVoroodi = new FastReport.Report();
            this.pIS = new FMSReportProject.PIS();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.prs_GetDateTableAdapter = new FMSReportProject.PISTableAdapters.prs_GetDateTableAdapter();
            this.RptListGhatarVoroodi_Khoroji = new FastReport.Report();
            this.report1 = new FastReport.Report();
            ((System.ComponentModel.ISupportInitialize)(this.RptListGhatarVoroodi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pIS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptListGhatarVoroodi_Khoroji)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).BeginInit();
            this.SuspendLayout();
            // 
            // RptListGhatarVoroodi
            // 
            this.RptListGhatarVoroodi.ReportResourceString = resources.GetString("RptListGhatarVoroodi.ReportResourceString");
            this.RptListGhatarVoroodi.RegisterData(this.pIS, "pIS");
            // 
            // pIS
            // 
            this.pIS.DataSetName = "PIS";
            this.pIS.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataMember = "prs_GetDate";
            this.bindingSource1.DataSource = this.pIS;
            // 
            // prs_GetDateTableAdapter
            // 
            this.prs_GetDateTableAdapter.ClearBeforeFill = true;
            // 
            // RptListGhatarVoroodi_Khoroji
            // 
            this.RptListGhatarVoroodi_Khoroji.ReportResourceString = resources.GetString("RptListGhatarVoroodi_Khoroji.ReportResourceString");
            this.RptListGhatarVoroodi_Khoroji.RegisterData(this.pIS, "pIS");
            // 
            // report1
            // 
            this.report1.ReportResourceString = resources.GetString("report1.ReportResourceString");
            this.report1.RegisterData(this.pIS, "pIS");
            // 
            // FormPIS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "FormPIS";
            this.Text = "FormPIS";
            this.Load += new System.EventHandler(this.FormPIS_Load);
            ((System.ComponentModel.ISupportInitialize)(this.RptListGhatarVoroodi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pIS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptListGhatarVoroodi_Khoroji)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private FastReport.Report RptListGhatarVoroodi;
        private System.Windows.Forms.BindingSource bindingSource1;
        private PIS pIS;
        private PISTableAdapters.prs_GetDateTableAdapter prs_GetDateTableAdapter;
        private FastReport.Report RptListGhatarVoroodi_Khoroji;
        private FastReport.Report report1;
    }
}