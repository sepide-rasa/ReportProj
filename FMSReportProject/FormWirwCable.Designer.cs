namespace FMSReportProject
{
    partial class FormWirwCable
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormWirwCable));
            this.report1 = new FastReport.Report();
            this.wireCable = new FMSReportProject.WireCable();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.prs_tblQRSelectTableAdapter = new FMSReportProject.WireCableTableAdapters.prs_tblQRSelectTableAdapter();
            this.report2 = new FastReport.Report();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.wireCable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report2)).BeginInit();
            this.SuspendLayout();
            // 
            // report1
            // 
            this.report1.ReportResourceString = resources.GetString("report1.ReportResourceString");
            this.report1.RegisterData(this.wireCable, "wireCable");
            // 
            // wireCable
            // 
            this.wireCable.DataSetName = "WireCable";
            this.wireCable.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataMember = "prs_tblQRSelect";
            this.bindingSource1.DataSource = this.wireCable;
            // 
            // prs_tblQRSelectTableAdapter
            // 
            this.prs_tblQRSelectTableAdapter.ClearBeforeFill = true;
            // 
            // report2
            // 
            this.report2.ReportResourceString = resources.GetString("report2.ReportResourceString");
            // 
            // FormWirwCable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "FormWirwCable";
            this.Text = "FormWirwCable";
            ((System.ComponentModel.ISupportInitialize)(this.report1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.wireCable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private FastReport.Report report1;
        private WireCable wireCable;
        private System.Windows.Forms.BindingSource bindingSource1;
        private WireCableTableAdapters.prs_tblQRSelectTableAdapter prs_tblQRSelectTableAdapter;
        private FastReport.Report report2;
    }
}