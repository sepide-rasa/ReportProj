using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FMSReportProject
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'rasaFMSDaramad.spr_RptListCodeDaramad3' table. You can move, or remove it, as needed.
            //this.spr_RptListCodeDaramad3TableAdapter.Fill(this.rasaFMSDaramad.spr_RptListCodeDaramad3,"","",0,0,1);
            // TODO: This line of code loads data into the 'rasaFMSDaramad.spr_RptListCodeDaramad2' table. You can move, or remove it, as needed.
            //this.spr_RptListCodeDaramad2TableAdapter.Fill(this.rasaFMSDaramad.spr_RptListCodeDaramad2, "", "", 0, 0, 1);
            // TODO: This line of code loads data into the 'rasaFMSDaramad.spr_RptListCodeDaramad1' table. You can move, or remove it, as needed.
           // this.spr_RptListCodeDaramad1TableAdapter.Fill(this.rasaFMSDaramad.spr_RptListCodeDaramad1);
            // TODO: This line of code loads data into the 'rasaFMSDaramad.spr_RptListCodeDaramad' table. You can move, or remove it, as needed.
            //this.spr_RptListCodeDaramadTableAdapter.Fill(this.rasaFMSDaramad.spr_RptListCodeDaramad);
            // TODO: This line of code loads data into the 'rasaFMSCommon.spr_GetDate' table. You can move, or remove it, as needed.
            this.spr_GetDateTableAdapter.Fill(this.rasaFMSCommon.spr_GetDate);
            // TODO: This line of code loads data into the 'rasaFMSDBDataSet.sp_GetDate' table. You can move, or remove it, as needed.
            //this.sp_GetDateTableAdapter.Fill(this.rasaFMSDBDataSet.sp_GetDate);

        }

        private void فرزندان_Click(object sender, EventArgs e)
        {
            spr_tblAfradTahtePoosheshSelectTableAdapter.Fill(rasaFMSPayRoll.spr_tblAfradTahtePoosheshSelect, "", "",0, 0);
            spr_GetDateTableAdapter.Fill(rasaFMSCommon.spr_GetDate);
            spr_LogoReportWithUserIdTableAdapter.Fill(rasaFMSCommon.spr_LogoReportWithUserId, 2);
            RptFarzandan.RegisterData(rasaFMSCommon, "rasaFMSCommon");
            RptFarzandan.RegisterData(rasaFMSPayRoll, "rasaFMSPayRoll");
            RptFarzandan.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //spr_RptListCodeDaramadTableAdapter.Fill(rasaFMSDaramad.spr_RptListCodeDaramad,"1397/01/01","1397/07/30",0,3,1);
            report5.RegisterData(rasaFMSPayRoll, "rasaFMSDaramad");
            report5.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            spr_RptFishTableAdapter.Fill(rasaFMSDaramad.spr_RptFish, 109);
            spr_RptMablaghDaramdTableAdapter.Fill(rasaFMSDaramad.spr_RptMablaghDaramd, 109);
            spr_tblPcPosTransactionSelectTableAdapter.Fill(rasaFMSDaramad.spr_tblPcPosTransactionSelect, "fldId", "1", 0);
            report19.RegisterData(rasaFMSPayRoll, "rasaFMSDaramad");
            report19.SetParameterValue("PCPosCount", 1);
            report19.SetParameterValue("CodeSh", 23652145);
            report19.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
