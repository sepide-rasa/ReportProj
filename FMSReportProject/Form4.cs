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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void btnFishHogh_Click(object sender, EventArgs e)
        {
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_Com_tblImagesSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblImagesSelect, "fldBankFixedId", "1", 1);
            sp_Com_tblTasvirShakhsSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblTasvirShakhsSelect, "fldAshkhasId", "4", 1);
            sp_Pay_rptFishHoghoghiTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi, "",1,1,1394,4 );
            sp_Pay_rptFishHoghoghi_MotalebatTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat,1, 1, 1394, 4);
            sp_Pay_rptFishHoghoghi_KosuratParam_BankTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_KosuratParam_Bank, 1394, 4, 1, 1);
            
            var count = rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat.Count;
            if (count > 19)
                count = 19;
            for (int i = 0; i<count ; i++)
            {
                DataRow a = rasaFMSDBDataSet.rptFishHoghoghi_Motalebat1.NewRow();
                a["fldItemsHoghughiTitle"] = rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat[i].fldTitle;
                a["fldMablagh"] = rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat[i].fldMablagh;
                a["fldPersonalId"] = rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat[i].fldPersonalId;
                rasaFMSDBDataSet.rptFishHoghoghi_Motalebat1.Rows.Add(a);
            }
            if (rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat.Count>= 19)
                for (int i = 19; i <= rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat.Count; i++)
            {
                DataRow a = rasaFMSDBDataSet.rptFishHoghoghi_Motalebat2.NewRow();
                a["fldItemsHoghughiTitle"] = rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat[i].fldTitle;
                a["fldMablagh"] = rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat[i].fldMablagh;
                a["fldPersonalId"] = rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat[i].fldPersonalId;
                
                rasaFMSDBDataSet.rptFishHoghoghi_Motalebat2.Rows.Add(a);
            }
            for (int i = 0; i < 2; i++)
            {
                DataRow b = rasaFMSDBDataSet.rptFishHoghoghi_Motalebat2.NewRow();
                b["fldItemsHoghughiTitle"] = "همه";
                b["fldMablagh"] = 1000;
                b["fldPersonalId"] =5;
                rasaFMSDBDataSet.rptFishHoghoghi_Motalebat2.Rows.Add(b);
            }
            RptFishHoghoghi.RegisterData(rasaFMSDBDataSet);
            RptFishHoghoghi.Show();
        }

        private void binFish_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void btnFish1_Click(object sender, EventArgs e)
        {
            sp_Com_tblSettingSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblSettingSelect, "", "", 0);
            sp_Com_tblPictureSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblPictureSelect, "", "", 1);
            sp_Com_tblImagesSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblImagesSelect, "fldBankFixedId", "1", 1);
            sp_Com_tblTasvirShakhsSelectTableAdapter.Fill(rasaFMSDBDataSet.sp_Com_tblTasvirShakhsSelect, "fldAshkhasId", "4", 1);
            sp_Pay_rptFishHoghoghiTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi, "", 1, 1, 1394, 4);
            sp_Pay_rptFishHoghoghi_MotalebatTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat, 1, 1, 1394, 4);
            sp_Pay_rptFishHoghoghi_KosuratParam_BankTableAdapter.Fill(rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_KosuratParam_Bank, 1394, 4, 1, 1);
            var c = rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi.Count;
            var count = rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat.Count;
            if (count > 19)
                count = 19;
            for (int i = 0; i < count; i++)
            {
                DataRow a = rasaFMSDBDataSet.rptFishHoghoghi_Motalebat1.NewRow();
                a["fldItemsHoghughiTitle"] = rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat[i].fldTitle;
                a["fldMablagh"] = rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat[i].fldMablagh;
                a["fldPersonalId"] = rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat[i].fldPersonalId;
                rasaFMSDBDataSet.rptFishHoghoghi_Motalebat1.Rows.Add(a);
            }
            if (rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat.Count >= 19)
                for (int i = 19; i <= rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat.Count; i++)
                {
                    DataRow a = rasaFMSDBDataSet.rptFishHoghoghi_Motalebat2.NewRow();
                    a["fldItemsHoghughiTitle"] = rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat[i].fldTitle;
                    a["fldMablagh"] = rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat[i].fldMablagh;
                    a["fldPersonalId"] = rasaFMSDBDataSet.sp_Pay_rptFishHoghoghi_Motalebat[i].fldPersonalId;

                    rasaFMSDBDataSet.rptFishHoghoghi_Motalebat2.Rows.Add(a);
                }
            for (int i = 0; i < 2; i++)
            {
                DataRow b = rasaFMSDBDataSet.rptFishHoghoghi_Motalebat2.NewRow();
                b["fldItemsHoghughiTitle"] = "همه";
                b["fldMablagh"] = 1000;
                b["fldPersonalId"] = 1;
                rasaFMSDBDataSet.rptFishHoghoghi_Motalebat2.Rows.Add(b);
            }
            RptFishHoghoghi1.RegisterData(rasaFMSDBDataSet);
            RptFishHoghoghi1.Show();
        }
    }
}
