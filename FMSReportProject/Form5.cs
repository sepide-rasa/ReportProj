using FMSReportProject.rasaFMSDBDataSetTableAdapters;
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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'rasaFMSDBDataSet.sp_Prs_rptPersonalStatus' table. You can move, or remove it, as needed.
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //sp_Prs_rptPersonalStatusTableAdapter.Fill(rasaFMSDBDataSet.sp_Prs_rptPersonalStatus,);
            //sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            //sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            //sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            //PersonalStatus.RegisterData(rasaFMSDBDataSet);
            //PersonalStatus.Show();
        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            aCC_rptSanadMovaghatKarpardaziTableAdapter.Fill(rasaFMSDBDataSet.ACC_rptSanadMovaghatKarpardazi ,10);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            Rpt_SanadMovaghatKarPardazi .RegisterData(rasaFMSDBDataSet);
            Rpt_SanadMovaghatKarPardazi.Show();
        }
    }
}
