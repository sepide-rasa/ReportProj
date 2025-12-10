namespace FMSReportProject
{
    partial class FormAutomation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAutomation));
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.dataSetAutomation = new FMSReportProject.DataSetAutomation();
            this.report24 = new FastReport.Report();
            this.spr_LogoReportWithUserIdTableAdapter = new FMSReportProject.DataSetAutomationTableAdapters.spr_LogoReportWithUserIdTableAdapter();
            this.report1 = new FastReport.Report();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSetAutomation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report24)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).BeginInit();
            this.SuspendLayout();
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataMember = "spr_LogoReportWithUserId";
            this.bindingSource1.DataSource = this.dataSetAutomation;
            // 
            // dataSetAutomation
            // 
            this.dataSetAutomation.DataSetName = "DataSetAutomation";
            this.dataSetAutomation.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // report24
            // 
            this.report24.ReportResourceString = resources.GetString("report24.ReportResourceString");
            this.report24.RegisterData(this.dataSetAutomation, "dataSetAutomation");
            // 
            // spr_LogoReportWithUserIdTableAdapter
            // 
            this.spr_LogoReportWithUserIdTableAdapter.ClearBeforeFill = true;
            // 
            // report1
            // 
            this.report1.ReportResourceString = resources.GetString("report1.ReportResourceString");
            this.report1.RegisterData(this.dataSetAutomation, "dataSetAutomation");
            // 
            // FormAutomation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "FormAutomation";
            this.Text = "FormAutomation";
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSetAutomation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report24)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource bindingSource1;
        private FastReport.Report report24;
        private DataSetAutomation dataSetAutomation;
        private DataSetAutomationTableAdapters.spr_LogoReportWithUserIdTableAdapter spr_LogoReportWithUserIdTableAdapter;
        private FastReport.Report report1;
    }
}