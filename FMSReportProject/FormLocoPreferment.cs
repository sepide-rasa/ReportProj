using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FMSReportProject
{
    public partial class FormLocoPreferment : Form
    {
        public FormLocoPreferment()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            prs_RptCountLoc_Nahi_ReportTableAdapter.Fill(locoPreferment.prs_RptCountLoc_Nahi_Report, "1;2;3", "", "", "", "35", "", "1;2;3;4;5;6;7;8;9;12;13;15;16;18;19;20;21;22;23;24;25;26;27;28;90");
            stiReport1.RegData(locoPreferment);
            Stimulsoft.Report.Export.StiPdfExportService k=new Stimulsoft.Report.Export.StiPdfExportService();
            stiReport1.ExportDocument(k, "d:\\e.pdf");
            //report6.RegisterData(locoPreferment, "locoPreferment");
            //FastReport.Export.Image.ImageExport pdf = new FastReport.Export.Image.ImageExport();
            ////pdf.EmbeddingFonts = true;
            
            //MemoryStream stream = new MemoryStream();
            //report6.SetParameterValue("UserName", "");
            //report6.Prepare();

            //report6.Export(pdf, "d:\\e.jpeg");
            //report6.Show();
        }
    }
}
