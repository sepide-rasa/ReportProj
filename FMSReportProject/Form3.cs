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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            sp_ACC_tblSanadMovaghatSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_ACC_tblSanadMovaghatSelect, "fldAsnadMovaghatId", "6", 1);
            sp_ACC_RptSanadMovaghatHesabdariTableAdapter.Fill(rasaFMSDBDataSet.sp_ACC_RptSanadMovaghatHesabdari, 6);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 5, 11, 1);
            SanadMovaghatHesabdari.RegisterData(rasaFMSDBDataSet);
            SanadMovaghatHesabdari.Show();
        }
    }
}
