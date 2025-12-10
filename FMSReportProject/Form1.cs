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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            rasaFMSDBDataSet.EnforceConstraints = false;
            sp_Pay_rptListKhadamtDarmaniTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptListKhadamtDarmani, "fldYear_M_n", 1394, 4, 1);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            ListKhadamatDarmani.RegisterData(rasaFMSDBDataSet);
            ListKhadamatDarmani.Show();
        }
        
        private void button2_Click_1(object sender, EventArgs e)
        {
            sp_PAy_rptListPasAndazTableAdapter.Fill(rasaFMSDBDataSet.sp_PAy_rptListPasAndaz, "", 1394, 4, 1);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            ListPasAndaz.RegisterData(rasaFMSDBDataSet);
            ListPasAndaz.Show();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            sp_Pay_rptListSayerPardakhtTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptListSayerPardakht, "", 1394, 4, 1, 1, 1);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            ListSayerPardakht.RegisterData(rasaFMSDBDataSet);
            ListSayerPardakht.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            sp_Pay_rptListBimeTakmiliTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptListBimeTakmili, 1394, 4);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            BimeTakmili.RegisterData(rasaFMSDBDataSet);
            BimeTakmili.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            sp_Pay_rptListBimeOmrTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptListBimeOmr, 1394, 4);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            BimeOmr.RegisterData(rasaFMSDBDataSet);
            BimeOmr.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            sp_Pay_rptListAghsatVamTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptListAghsatVam, 1394, 4);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            AghsatVam.RegisterData(rasaFMSDBDataSet);
            AghsatVam.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            sp_Pay_rptVamReportTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptVamReport, "1394/01/01", "1394/04/04");
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            VamReport.RegisterData(rasaFMSDBDataSet);
            VamReport.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            sp_Pay_rptKosorat_MotalebatParametriTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptKosorat_MotalebatParametri, "1394/01/01", "1394/04/04", 1, "Kosorat");
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            Kosorat_MotalebatParametri.RegisterData(rasaFMSDBDataSet);
            Kosorat_MotalebatParametri.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            sp_Pay_rptListPardakhtEzafekari_TatilkariTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptListPardakhtEzafekari_Tatilkari, "", 1394, 4, 1, 1, 1);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            ListEzafekariTatilkari.RegisterData(rasaFMSDBDataSet);
            ListEzafekariTatilkari.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            sp_Pay_rptListPardakhtMamuriyatTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptListPardakhtMamuriyat, "", 1394, 4, 1, 1);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            ListPardakhtMamuriat.RegisterData(rasaFMSDBDataSet);
            ListPardakhtMamuriat.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            sp_ACC_tblAsnadMovaghatSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_ACC_tblAsnadMovaghatSelect, "fldId", "1",1);
            sp_ACC_tblSanadMovaghatGhobozSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_ACC_tblSanadMovaghatGhobozSelect, "fldAsnadMovaghatId", "1", 0);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            ListGhobuz.RegisterData(rasaFMSDBDataSet);
            ListGhobuz.Show();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            sp_ACC_tblAsnadMovaghatSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_ACC_tblAsnadMovaghatSelect, "fldId", "1", 1);
            rpt_ACC_SanadMovaghatGhobozTableAdapter.Fill(rasaFMSDBDataSet.rpt_ACC_SanadMovaghatGhoboz, 1);
            sp_ACC_tblSanadMovaghatGhobozSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_ACC_tblSanadMovaghatGhobozSelect, "fldAsnadMovaghatId", "1", 0);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 5, 11, 1);
            SanadMovaghatGhobuz.RegisterData(rasaFMSDBDataSet);
            SanadMovaghatGhobuz.Show();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            sp_ACC_tblParvandeGhobozSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_ACC_tblParvandeGhobozSelect, "", "", 1);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            ListParvandeGhobuz.RegisterData(rasaFMSDBDataSet);
            ListParvandeGhobuz.Show();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            sp_Pay_rptMandeAndSumKosuratTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptMandeAndSumKosurat, "Mande_Kosorat", 1394, 4, 1, 1);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            MandeKosuratJameKosurat.RegisterData(rasaFMSDBDataSet);
            MandeKosuratJameKosurat.Show();
        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {
            sp_Pay_rptKosuratParam_BankTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptKosuratParam_Bank,1394,4,1);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            Kosuratparam_bank.RegisterData(rasaFMSDBDataSet);
            Kosuratparam_bank.Show();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            sp_Pay_rptListMaliyatKarmandiTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptListMaliyatKarmandi, 1, 1394, 2);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            ListMaliyateKarmandi.RegisterData(rasaFMSDBDataSet);
            ListMaliyateKarmandi.Show();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            sp_Pay_rptListMaliyatKargariTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptListMaliyatKargari, 1, 1394, 4);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            ListMaliyateKargari.RegisterData(rasaFMSDBDataSet);
            ListMaliyateKargari.Show();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            sp_Pay_rptMotalebatKoliTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptMotalebatKoli, 1394, 4, 1);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            MotalebateKolli.RegisterData(rasaFMSDBDataSet);
            MotalebateKolli.Show();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            sp_Pay_rptListMandePasAndazTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptListMandePasAndaz, 1394, 4);
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_GetReportSignersTableAdapter.Fill(rasaFMSDBDataSet.sp_GetReportSigners, 1394, 4, 1, 1);
            ListMandePasandaz.RegisterData(rasaFMSDBDataSet);
            ListMandePasandaz.Show();
        }
    }
}
