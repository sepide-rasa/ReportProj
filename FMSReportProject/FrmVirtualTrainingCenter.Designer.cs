namespace FMSReportProject
{
    partial class FrmVirtualTrainingCenter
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmVirtualTrainingCenter));
            this.RptTeacher = new FastReport.Report();
            this.virtualTrainingCenter = new FMSReportProject.VirtualTrainingCenter();
            this.bindingTeachers = new System.Windows.Forms.BindingSource(this.components);
            this.prs_tblTeachersSelectTableAdapter = new FMSReportProject.VirtualTrainingCenterTableAdapters.prs_tblTeachersSelectTableAdapter();
            this.RptDepartmentOfEducation = new FastReport.Report();
            this.RptFormatFile = new FastReport.Report();
            this.RptStudent = new FastReport.Report();
            this.RptFieldOfStudy = new FastReport.Report();
            this.RptLessons = new FastReport.Report();
            this.RptUniversity = new FastReport.Report();
            this.report1 = new FastReport.Report();
            this.RptHistoryDownloadS = new FastReport.Report();
            this.report3 = new FastReport.Report();
            this.RptTeacherOnlineClasses = new FastReport.Report();
            this.RptOnlineExams = new FastReport.Report();
            this.report2 = new FastReport.Report();
            ((System.ComponentModel.ISupportInitialize)(this.RptTeacher)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.virtualTrainingCenter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingTeachers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptDepartmentOfEducation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptFormatFile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptStudent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptFieldOfStudy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptLessons)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptUniversity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptHistoryDownloadS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptTeacherOnlineClasses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptOnlineExams)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.report2)).BeginInit();
            this.SuspendLayout();
            // 
            // RptTeacher
            // 
            this.RptTeacher.ReportResourceString = resources.GetString("RptTeacher.ReportResourceString");
            this.RptTeacher.RegisterData(this.virtualTrainingCenter, "virtualTrainingCenter");
            // 
            // virtualTrainingCenter
            // 
            this.virtualTrainingCenter.DataSetName = "VirtualTrainingCenter";
            this.virtualTrainingCenter.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bindingTeachers
            // 
            this.bindingTeachers.DataMember = "prs_tblTeachersSelect";
            this.bindingTeachers.DataSource = this.virtualTrainingCenter;
            // 
            // prs_tblTeachersSelectTableAdapter
            // 
            this.prs_tblTeachersSelectTableAdapter.ClearBeforeFill = true;
            // 
            // RptDepartmentOfEducation
            // 
            this.RptDepartmentOfEducation.ReportResourceString = resources.GetString("RptDepartmentOfEducation.ReportResourceString");
            this.RptDepartmentOfEducation.RegisterData(this.virtualTrainingCenter, "virtualTrainingCenter");
            // 
            // RptFormatFile
            // 
            this.RptFormatFile.ReportResourceString = resources.GetString("RptFormatFile.ReportResourceString");
            this.RptFormatFile.RegisterData(this.virtualTrainingCenter, "virtualTrainingCenter");
            // 
            // RptStudent
            // 
            this.RptStudent.ReportResourceString = resources.GetString("RptStudent.ReportResourceString");
            this.RptStudent.RegisterData(this.virtualTrainingCenter, "virtualTrainingCenter");
            // 
            // RptFieldOfStudy
            // 
            this.RptFieldOfStudy.ReportResourceString = resources.GetString("RptFieldOfStudy.ReportResourceString");
            this.RptFieldOfStudy.RegisterData(this.virtualTrainingCenter, "virtualTrainingCenter");
            // 
            // RptLessons
            // 
            this.RptLessons.ReportResourceString = resources.GetString("RptLessons.ReportResourceString");
            this.RptLessons.RegisterData(this.virtualTrainingCenter, "virtualTrainingCenter");
            // 
            // RptUniversity
            // 
            this.RptUniversity.ReportResourceString = resources.GetString("RptUniversity.ReportResourceString");
            this.RptUniversity.RegisterData(this.virtualTrainingCenter, "virtualTrainingCenter");
            // 
            // report1
            // 
            this.report1.ReportResourceString = resources.GetString("report1.ReportResourceString");
            this.report1.RegisterData(this.virtualTrainingCenter, "virtualTrainingCenter");
            // 
            // RptHistoryDownloadS
            // 
            this.RptHistoryDownloadS.ReportResourceString = resources.GetString("RptHistoryDownloadS.ReportResourceString");
            this.RptHistoryDownloadS.RegisterData(this.virtualTrainingCenter, "virtualTrainingCenter");
            // 
            // report3
            // 
            this.report3.ReportResourceString = resources.GetString("report3.ReportResourceString");
            this.report3.RegisterData(this.virtualTrainingCenter, "virtualTrainingCenter");
            // 
            // RptTeacherOnlineClasses
            // 
            this.RptTeacherOnlineClasses.ReportResourceString = resources.GetString("RptTeacherOnlineClasses.ReportResourceString");
            this.RptTeacherOnlineClasses.RegisterData(this.virtualTrainingCenter, "virtualTrainingCenter");
            // 
            // RptOnlineExams
            // 
            this.RptOnlineExams.ReportResourceString = resources.GetString("RptOnlineExams.ReportResourceString");
            this.RptOnlineExams.RegisterData(this.virtualTrainingCenter, "virtualTrainingCenter");
            // 
            // report2
            // 
            this.report2.ReportResourceString = resources.GetString("report2.ReportResourceString");
            // 
            // FrmVirtualTrainingCenter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "FrmVirtualTrainingCenter";
            this.Text = "FrmVirtualTrainingCenter";
            ((System.ComponentModel.ISupportInitialize)(this.RptTeacher)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.virtualTrainingCenter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingTeachers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptDepartmentOfEducation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptFormatFile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptStudent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptFieldOfStudy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptLessons)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptUniversity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptHistoryDownloadS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptTeacherOnlineClasses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RptOnlineExams)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.report2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private FastReport.Report RptTeacher;
        private System.Windows.Forms.BindingSource bindingTeachers;
        private VirtualTrainingCenter virtualTrainingCenter;
        private VirtualTrainingCenterTableAdapters.prs_tblTeachersSelectTableAdapter prs_tblTeachersSelectTableAdapter;
        private FastReport.Report RptDepartmentOfEducation;
        private FastReport.Report RptFormatFile;
        private FastReport.Report RptStudent;
        private FastReport.Report RptFieldOfStudy;
        private FastReport.Report RptLessons;
        private FastReport.Report RptUniversity;
        private FastReport.Report report1;
        private FastReport.Report RptHistoryDownloadS;
        private FastReport.Report report3;
        private FastReport.Report RptTeacherOnlineClasses;
        private FastReport.Report RptOnlineExams;
        private FastReport.Report report2;
    }
}