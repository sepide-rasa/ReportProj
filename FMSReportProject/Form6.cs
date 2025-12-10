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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void binRptCosteCenter_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            spr_Pay_rptFishHoghoghiTableAdapter.Fill(rasaFMSPayRoll.spr_Pay_rptFishHoghoghi, "", 1, 1, 1396, 10);
            spr_Pay_RptFishHoghoghi_MotalebatTableAdapter.Fill(rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat, 0, 1, 1396, 10);
            spr_Pay_RptFishHoghoghi_KosuratParam_BankTableAdapter.Fill(rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_KosuratParam_Bank, 1396, 10, 1,0);
            spr_LogoReportWithUserIdTableAdapter.Fill(rasaFMSCommon.spr_LogoReportWithUserId, 1);
            spr_Pay_RptTasvirShakhTableAdapter.Fill(rasaFMSPayRoll.spr_Pay_RptTasvirShakh, 0,1);
           spr_tblFileSelectTableAdapter.Fill(rasaFMSCommon.spr_tblFileSelect, "fldId", "17", 1);

            var count = rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat.Count;
            if (count > 19)
                count = 19;
            rasaFMSPayRoll.rptFishHoghoghi_Motalebat1.Clear();
            for (int i = 0; i < count; i++)
            {
                DataRow a = rasaFMSPayRoll.rptFishHoghoghi_Motalebat1.NewRow();
                a["fldItemsHoghughiTitle"] = rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat[i].fldTitle;
                a["fldMablagh"] = rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat[i].fldMablagh;
                a["fldPersonalId"] = rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat[i].fldPersonalId;
                rasaFMSPayRoll.rptFishHoghoghi_Motalebat1.Rows.Add(a);
            }
            if (rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat.Count >= 19)
                rasaFMSPayRoll.rptFishHoghoghi_Motalebat2.Clear();
                for (int i = 19; i <= rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat.Count; i++)
                {
                    DataRow a = rasaFMSPayRoll.rptFishHoghoghi_Motalebat2.NewRow();
                    a["fldItemsHoghughiTitle"] = rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat[i].fldTitle;
                    a["fldMablagh"] = rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat[i].fldMablagh;
                    a["fldPersonalId"] = rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat[i].fldPersonalId;

                    rasaFMSPayRoll.rptFishHoghoghi_Motalebat2.Rows.Add(a);
                }
            
            Fish.RegisterData(rasaFMSPayRoll, "rasaFMSPayRoll");
            Fish.RegisterData(rasaFMSCommon, "rasaFMSCommon");
            Fish.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            spr_Pay_rptFishHoghoghiTableAdapter.Fill(rasaFMSPayRoll.spr_Pay_rptFishHoghoghi, "fldPersonalId", 1, 1, 1394, 4);
            spr_Pay_RptFishHoghoghi_MotalebatTableAdapter.Fill(rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat, 1, 1, 1394, 4);
            spr_Pay_RptFishHoghoghi_KosuratParam_BankTableAdapter.Fill(rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_KosuratParam_Bank, 1394, 4, 1, 1);
            spr_LogoReportWithUserIdTableAdapter.Fill(rasaFMSCommon.spr_LogoReportWithUserId, 1);
            spr_Pay_RptTasvirShakhTableAdapter.Fill(rasaFMSPayRoll.spr_Pay_RptTasvirShakh,1, 1);
            spr_tblFileSelectTableAdapter.Fill(rasaFMSCommon.spr_tblFileSelect, "fldId", "17", 1); 
            
            var c = rasaFMSPayRoll.spr_Pay_rptFishHoghoghi.Count;
            var count = rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat.Count;
            if (count > 19)
                count = 19;
            for (int i = 0; i < count; i++)
            {
                DataRow a = rasaFMSPayRoll.rptFishHoghoghi_Motalebat1.NewRow();
                a["fldItemsHoghughiTitle"] = rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat[i].fldTitle;
                a["fldMablagh"] = rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat[i].fldMablagh;
                a["fldPersonalId"] = rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat[i].fldPersonalId;
                rasaFMSPayRoll.rptFishHoghoghi_Motalebat1.Rows.Add(a);
            }
            if (rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat.Count >= 19)
                for (int i = 19; i <= rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat.Count; i++)
                {
                    DataRow a = rasaFMSPayRoll.rptFishHoghoghi_Motalebat2.NewRow();
                    a["fldItemsHoghughiTitle"] = rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat[i].fldTitle;
                    a["fldMablagh"] = rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat[i].fldMablagh;
                    a["fldPersonalId"] = rasaFMSPayRoll.spr_Pay_RptFishHoghoghi_Motalebat[i].fldPersonalId;

                    rasaFMSPayRoll.rptFishHoghoghi_Motalebat2.Rows.Add(a);
                }
            for (int i = 0; i < 2; i++)
            {
                DataRow b = rasaFMSPayRoll.rptFishHoghoghi_Motalebat2.NewRow();
                b["fldItemsHoghughiTitle"] = "همه";
                b["fldMablagh"] = 1000;
                b["fldPersonalId"] = 1;
                rasaFMSPayRoll.rptFishHoghoghi_Motalebat2.Rows.Add(b);
            }
            Fish1.RegisterData(rasaFMSPayRoll, "rasaFMSPayRoll");
            Fish1.RegisterData(rasaFMSCommon, "rasaFMSCommon");
            Fish1.Show();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            spr_Pay_RptFishEydiTableAdapter.Fill(rasaFMSPayRoll.spr_Pay_RptFishEydi, 1394, 4, 1, 1, 0,1);
            spr_Pay_RptFishEydi1TableAdapter.Fill(rasaFMSPayRoll.spr_Pay_RptFishEydi1, 1394, 4, 1, 1, 1,1);
            spr_Pay_RptFishEydi2TableAdapter.Fill(rasaFMSPayRoll.spr_Pay_RptFishEydi2, 1394, 4, 1, 1, 2,1);
            spr_LogoReportWithUserIdTableAdapter.Fill(rasaFMSCommon.spr_LogoReportWithUserId, 1);
            //spr_Pay_RptTasvirShakhTableAdapter.Fill(rasaFMSPayRoll.spr_Pay_RptTasvirShakh, 1);
           // spr_tblFileSelectTableAdapter.Fill(rasaFMSCommon.spr_tblFileSelect, "fldId", "17", 1);
            FishEydi.RegisterData(rasaFMSPayRoll, "rasaFMSPayRoll");
            FishEydi.RegisterData(rasaFMSCommon, "rasaFMSCommon");
            FishEydi.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            spr_LogoReportWithUserIdTableAdapter.Fill(rasaFMSCommon.spr_LogoReportWithUserId,2);
            spr_Pay_RptListBimeOmrTableAdapter.Fill(rasaFMSPayRoll.spr_Pay_RptListBimeOmr, 1396, 10,1);
            spr_GetDateTableAdapter.Fill(rasaFMSCommon.spr_GetDate);
            bimeOmr.RegisterData(rasaFMSPayRoll, "rasaFMSPayRoll");
            bimeOmr.RegisterData(rasaFMSCommon, "rasaFMSCommon");
            bimeOmr.Show();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'rasaFMSCommon.spr_GetDate' table. You can move, or remove it, as needed.
            this.spr_GetDateTableAdapter.Fill(this.rasaFMSCommon.spr_GetDate);

        }

        private void button5_Click(object sender, EventArgs e)
        {
            spr_LogoReportWithUserIdTableAdapter.Fill(rasaFMSCommon.spr_LogoReportWithUserId, 2);
            spr_Pay_RptListBimeTakmiliTableAdapter.Fill(rasaFMSPayRoll.spr_Pay_RptListBimeTakmili, 1396, 10,1);
            spr_GetDateTableAdapter.Fill(rasaFMSCommon.spr_GetDate);
            BimeTakmili.RegisterData(rasaFMSPayRoll, "rasaFMSPayRoll");
            BimeTakmili.RegisterData(rasaFMSCommon, "rasaFMSCommon");
            BimeTakmili.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            spr_LogoReportWithUserIdTableAdapter.Fill(rasaFMSCommon.spr_LogoReportWithUserId, 2);
            spr_Pay_RptKosuratParam_BankTableAdapter.Fill(rasaFMSPayRoll.spr_Pay_RptKosuratParam_Bank, 1394, 4,1);
            spr_GetDateTableAdapter.Fill(rasaFMSCommon.spr_GetDate);
            KosuratParam_Bank.RegisterData(rasaFMSPayRoll, "rasaFMSPayRoll");
            KosuratParam_Bank.RegisterData(rasaFMSCommon, "rasaFMSCommon");
            KosuratParam_Bank.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            spr_LogoReportWithUserIdTableAdapter.Fill(rasaFMSCommon.spr_LogoReportWithUserId, 2);
            spr_Pay_RptListPersonalTableAdapter.Fill(rasaFMSPayRoll.spr_Pay_RptListPersonal, 0, 0,1);
            spr_GetDateTableAdapter.Fill(rasaFMSCommon.spr_GetDate);
            ListPersonal.RegisterData(rasaFMSPayRoll, "rasaFMSPayRoll");
            ListPersonal.RegisterData(rasaFMSCommon, "rasaFMSCommon");
            ListPersonal.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            spr_LogoReportWithUserIdTableAdapter.Fill(rasaFMSCommon.spr_LogoReportWithUserId, 2);
            spr_Pay_RptVamTableAdapter.Fill(rasaFMSPayRoll.spr_Pay_RptVam, "1396/04/04", "1396/05/02",1);
            spr_GetDateTableAdapter.Fill(rasaFMSCommon.spr_GetDate);
            Vam.RegisterData(rasaFMSPayRoll, "rasaFMSPayRoll");
            Vam.RegisterData(rasaFMSCommon, "rasaFMSCommon");
            Vam.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            spr_LogoReportWithUserIdTableAdapter.Fill(rasaFMSCommon.spr_LogoReportWithUserId, 2);
            spr_Pay_RptKosorat_MotalebatParametriTableAdapter.Fill(rasaFMSPayRoll.spr_Pay_RptKosorat_MotalebatParametri, "1396/01/04", "1397/05/02", 3, "Motalebat",1);
            spr_GetDateTableAdapter.Fill(rasaFMSCommon.spr_GetDate);
            Kosurat_MotalebatParam.RegisterData(rasaFMSPayRoll, "rasaFMSPayRoll");
            Kosurat_MotalebatParam.RegisterData(rasaFMSCommon, "rasaFMSCommon");
            Kosurat_MotalebatParam.Show();

        }

        private void button10_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    string[] onvan_hoghugh = { "حقوق شهردار:", "حقوق کارمندان پیمانی:", "حقوق کارمندان رسمی:",
            //                         "دستمزد کارگران رسمی:", "دستمزد کارگران روزمزد:",
            //                         "حقوق کارکنان قراردادی:", "دستمزد کارگران ثابت:" };
            //    System.Data.DataSet dt_K_M = new System.Data.DataSet();
            //    dt_K_M.DataSetName = "DataSetKM";
            //    System.Data.DataTable sanad_2_1 = new System.Data.DataTable();
            //    sanad_2_1.TableName = "sanad_2_1";
            //    System.Data.DataTable sanad_2_2 = new System.Data.DataTable();
            //    sanad_2_2.TableName = "sanad_2_2";

            //    //ساختن ستونهای DataTable
            //    sanad_2_1.Columns.Add("onvan", typeof(string));
            //    sanad_2_1.Columns.Add("edari", typeof(int));
            //    sanad_2_1.Columns.Add("shahri", typeof(int));
            //    sanad_2_1.Columns.Add("omrani", typeof(int));
            //    sanad_2_1.Columns.Add("behsazi", typeof(int));

            //    sanad_2_2.Columns.Add("onvan", typeof(string));
            //    sanad_2_2.Columns.Add("edari", typeof(int));
            //    sanad_2_2.Columns.Add("shahri", typeof(int));
            //    sanad_2_2.Columns.Add("omrani", typeof(int));
            //    sanad_2_2.Columns.Add("behsazi", typeof(int));

            //    dt_K_M.Tables.Add(sanad_2_1);
            //    dt_K_M.Tables.Add(sanad_2_2);

            //    var q1=rpts

            //    for (int i = 0; i < 7; i++)
            //    {
            //        for (int j = 0; j < binsanad2.Count; j++)
            //        {
            //            DataRow sanad_2_1_Row = sanad_2_1.NewRow();
            //            if (Convert.ToInt32(v["no_estekhdam"]) == i && Convert.ToInt32(v["no_markaz"]) == 0)
            //            {
            //                hoghogh_edari += Convert.ToDecimal(v["hoghogh"]);
            //            }
            //            if (Convert.ToInt32(v["no_estekhdam"]) == i && Convert.ToInt32(v["no_markaz"]) == 1)
            //            {
            //                hoghogh_shahri += Convert.ToDecimal(v["hoghogh"]);
            //            }
            //            if (Convert.ToInt32(v["no_estekhdam"]) == i && Convert.ToInt32(v["no_markaz"]) == 2)
            //            {
            //                hoghogh_omrani += Convert.ToDecimal(v["hoghogh"]);
            //            }
            //            if (Convert.ToInt32(v["no_estekhdam"]) == i && Convert.ToInt32(v["no_markaz"]) == 3)
            //            {
            //                hoghogh_nosazi += Convert.ToDecimal(v["hoghogh"]);
            //            }
            //        }
            //        Kosourat.Rows.Add(K_Row);
            //    }

            //    rasaFMSPayRoll.sanad_2_1.Clear();
            //    rasaFMSPayRoll.sanad_2_2.Clear();
            //    Rptsanad2TableAdapter.Fill(rasaFMSPayRoll.Rptsanad2, mah, sal, nobat);
            //                 string[] onvan_hoghugh = { "حقوق شهردار:", "حقوق کارمندان پیمانی:", "حقوق کارمندان رسمی:",
            //                         "دستمزد کارگران رسمی:", "دستمزد کارگران روزمزد:",
            //                         "حقوق کارکنان قراردادی:", "دستمزد کارگران ثابت:" };
            //    decimal hoghogh_edari = 0, hoghogh_shahri = 0, hoghogh_omrani = 0, hoghogh_nosazi = 0;
            //    decimal khales_edari = 0, khales_shahri = 0, khales_omrani = 0, khales_nosazi = 0;
            //    for (int i = 0; i < 7; i++)
            //    {
            //        for (int j = 0; j < binsanad2.Count; j++)
            //        {
            //            binsanad2.Position = j;
            //            DataRowView v = (DataRowView)binsanad2.Current;
            //            if (Convert.ToInt32(v["no_estekhdam"]) == i && Convert.ToInt32(v["no_markaz"]) == 0)
            //            {
            //                hoghogh_edari += Convert.ToDecimal(v["hoghogh"]);
            //            }
            //            if (Convert.ToInt32(v["no_estekhdam"]) == i && Convert.ToInt32(v["no_markaz"]) == 1)
            //            {
            //                hoghogh_shahri += Convert.ToDecimal(v["hoghogh"]);
            //            }
            //            if (Convert.ToInt32(v["no_estekhdam"]) == i && Convert.ToInt32(v["no_markaz"]) == 2)
            //            {
            //                hoghogh_omrani += Convert.ToDecimal(v["hoghogh"]);
            //            }
            //            if (Convert.ToInt32(v["no_estekhdam"]) == i && Convert.ToInt32(v["no_markaz"]) == 3)
            //            {
            //                hoghogh_nosazi += Convert.ToDecimal(v["hoghogh"]);
            //            }
            //        }
                  
            //        khales_edari += hoghogh_edari;
            //        khales_shahri += hoghogh_shahri;
            //        khales_omrani += hoghogh_omrani;
            //        khales_nosazi += hoghogh_nosazi;
            //        DataRow da = rasaFMSPayRoll.sanad_2_1.NewRow();
            //        da["onvan"] = onvan_hoghugh[i];
            //        da["edari"] = hoghogh_edari;
            //        da["shahri"] = hoghogh_shahri;
            //        da["omrani"] = hoghogh_omrani;
            //        da["behsasi"] = hoghogh_nosazi;
            //        rasaFMSPayRoll.sanad_2_1.Rows.Add(da);
            //        rasaFMSPayRoll = hoghogh_shahri = hoghogh_omrani = hoghogh_nosazi = 0;
            //    }
            //    string[] onvan_mazaya = { "مزایای شهردار:", "مزایای کارمندان پیمانی:", "مزایای کارمندان رسمی:",
            //                         "مزایای کارگران رسمی:", "مزایای کارگران روزمزد:",
            //                         "مزایای کارکنان قراردادی:", "مزایای کارگران ثابت:" };
            //    decimal mazaya_edari = 0, mazaya_shahri = 0, mazaya_omrani = 0, mazaya_nosazi = 0;
            //    for (int i = 0; i < 7; i++)
            //    {
            //        for (int j = 0; j < binsanad2.Count; j++)
            //        {
            //            binsanad2.Position = j;
            //            DataRowView v = (DataRowView)binsanad2.Current;
            //            if (Convert.ToInt32(v["no_estekhdam"]) == i && Convert.ToInt32(v["no_markaz"]) == 0)
            //            {
            //                mazaya_edari += Convert.ToDecimal(v["mazaya"]);
            //            }
            //            if (Convert.ToInt32(v["no_estekhdam"]) == i && Convert.ToInt32(v["no_markaz"]) == 1)
            //            {
            //                mazaya_shahri += Convert.ToDecimal(v["mazaya"]);
            //            }
            //            if (Convert.ToInt32(v["no_estekhdam"]) == i && Convert.ToInt32(v["no_markaz"]) == 2)
            //            {
            //                mazaya_omrani += Convert.ToDecimal(v["mazaya"]);
            //            }
            //            if (Convert.ToInt32(v["no_estekhdam"]) == i && Convert.ToInt32(v["no_markaz"]) == 3)
            //            {
            //                mazaya_nosazi += Convert.ToDecimal(v["mazaya"]);
            //            }
            //        }
            //        for (int j = 0; j < binsanadmoavaghe.Count; j++)
            //        {
            //            binsanadmoavaghe.Position = j;
            //            DataRowView v = (DataRowView)binsanadmoavaghe.Current;
            //            if (Convert.ToInt32(v["no_estekhdam"]) == i && Convert.ToInt32(v["no_markaz"]) == 0)
            //            {
            //                mazaya_edari += Convert.ToDecimal(v["mazaya"]);
            //            }
            //            if (Convert.ToInt32(v["no_estekhdam"]) == i && Convert.ToInt32(v["no_markaz"]) == 1)
            //            {
            //                mazaya_shahri += Convert.ToDecimal(v["mazaya"]);
            //            }
            //            if (Convert.ToInt32(v["no_estekhdam"]) == i && Convert.ToInt32(v["no_markaz"]) == 2)
            //            {
            //                mazaya_omrani += Convert.ToDecimal(v["mazaya"]);
            //            }
            //            if (Convert.ToInt32(v["no_estekhdam"]) == i && Convert.ToInt32(v["no_markaz"]) == 3)
            //            {
            //                mazaya_nosazi += Convert.ToDecimal(v["mazaya"]);
            //            }
            //        }
            //        khales_edari += mazaya_edari;
            //        khales_shahri += mazaya_shahri;
            //        khales_omrani += mazaya_omrani;
            //        khales_nosazi += mazaya_nosazi;
            //        DataRow c = hoghughDataSet.sanad_2_1.NewRow();
            //        c["onvan"] = onvan_mazaya[i];
            //        c["edari"] = mazaya_edari;
            //        c["shahri"] = mazaya_shahri;
            //        c["omrani"] = mazaya_omrani;
            //        c["behsasi"] = mazaya_nosazi;
            //        hoghughDataSet.sanad_2_1.Rows.Add(c);
            //        mazaya_edari = mazaya_shahri = mazaya_omrani = mazaya_nosazi = 0;
            //    }
            //    string[] onvan_mazaya1 = { "اضافه کار و تعطیل کاری و نوبت کاری:", "عائله مندی و حق اولاد:", 
            //                         "حق بیمه و پس انداز سهم شهرداری:"};

            //    decimal ezafekari_edari = 0, ezafekari_shahri = 0, ezafekari_omrani = 0, ezafekari_nosazi = 0;
            //    for (int j = 0; j < binsanad2.Count; j++)
            //    {
            //        binsanad2.Position = j;
            //        DataRowView v = (DataRowView)binsanad2.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0)
            //        {
            //            ezafekari_edari += Convert.ToDecimal(v["ezafekar"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1)
            //        {
            //            ezafekari_shahri += Convert.ToDecimal(v["ezafekar"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2)
            //        {
            //            ezafekari_omrani += Convert.ToDecimal(v["ezafekar"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3)
            //        {
            //            ezafekari_nosazi += Convert.ToDecimal(v["ezafekar"]);
            //        }
            //    }
            //    for (int j = 0; j < binsanadmoavaghe.Count; j++)
            //    {
            //        binsanadmoavaghe.Position = j;
            //        DataRowView v = (DataRowView)binsanadmoavaghe.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0)
            //        {
            //            ezafekari_edari += Convert.ToDecimal(v["ezafekar"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1)
            //        {
            //            ezafekari_shahri += Convert.ToDecimal(v["ezafekar"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2)
            //        {
            //            ezafekari_omrani += Convert.ToDecimal(v["ezafekar"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3)
            //        {
            //            ezafekari_nosazi += Convert.ToDecimal(v["ezafekar"]);
            //        }
            //    }
            //    khales_edari += ezafekari_edari;
            //    khales_shahri += ezafekari_shahri;
            //    khales_omrani += ezafekari_omrani;
            //    khales_nosazi += ezafekari_nosazi;
            //    DataRow b = hoghughDataSet.sanad_2_1.NewRow();
            //    b["onvan"] = onvan_mazaya1[0];
            //    b["edari"] = ezafekari_edari;
            //    b["shahri"] = ezafekari_shahri;
            //    b["omrani"] = ezafekari_omrani;
            //    b["behsasi"] = ezafekari_nosazi;
            //    hoghughDataSet.sanad_2_1.Rows.Add(b);

            //    decimal olad_edari = 0, olad_shahri = 0, olad_omrani = 0, olad_nosazi = 0;
            //    for (int j = 0; j < binsanad2.Count; j++)
            //    {
            //        binsanad2.Position = j;
            //        DataRowView v = (DataRowView)binsanad2.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0)
            //        {
            //            olad_edari += Convert.ToDecimal(v["ayelemandi"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1)
            //        {
            //            olad_shahri += Convert.ToDecimal(v["ayelemandi"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2)
            //        {
            //            olad_omrani += Convert.ToDecimal(v["ayelemandi"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3)
            //        {
            //            olad_nosazi += Convert.ToDecimal(v["ayelemandi"]);
            //        }
            //    }
            //    for (int j = 0; j < binsanadmoavaghe.Count; j++)
            //    {
            //        binsanadmoavaghe.Position = j;
            //        DataRowView v = (DataRowView)binsanadmoavaghe.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0)
            //        {
            //            olad_edari += Convert.ToDecimal(v["ayelemandi"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1)
            //        {
            //            olad_shahri += Convert.ToDecimal(v["ayelemandi"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2)
            //        {
            //            olad_omrani += Convert.ToDecimal(v["ayelemandi"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3)
            //        {
            //            olad_nosazi += Convert.ToDecimal(v["ayelemandi"]);
            //        }
            //    }
            //    khales_edari += olad_edari;
            //    khales_shahri += olad_shahri;
            //    khales_omrani += olad_omrani;
            //    khales_nosazi += olad_nosazi;
            //    b = hoghughDataSet.sanad_2_1.NewRow();
            //    b["onvan"] = onvan_mazaya1[1];
            //    b["edari"] = olad_edari;
            //    b["shahri"] = olad_shahri;
            //    b["omrani"] = olad_omrani;
            //    b["behsasi"] = olad_nosazi;
            //    hoghughDataSet.sanad_2_1.Rows.Add(b);

            //    decimal bime_edari = 0, bime_shahri = 0, bime_omrani = 0, bime_nosazi = 0;
            //    for (int j = 0; j < binsanad2.Count; j++)
            //    {
            //        binsanad2.Position = j;
            //        DataRowView v = (DataRowView)binsanad2.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0)
            //        {
            //            bime_edari += Convert.ToDecimal(v["haghbime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1)
            //        {
            //            bime_shahri += Convert.ToDecimal(v["haghbime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2)
            //        {
            //            bime_omrani += Convert.ToDecimal(v["haghbime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3)
            //        {
            //            bime_nosazi += Convert.ToDecimal(v["haghbime"]);
            //        }
            //    }
            //    for (int j = 0; j < binsanadmoavaghe.Count; j++)
            //    {
            //        binsanadmoavaghe.Position = j;
            //        DataRowView v = (DataRowView)binsanadmoavaghe.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0)
            //        {
            //            bime_edari += Convert.ToDecimal(v["haghbime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1)
            //        {
            //            bime_shahri += Convert.ToDecimal(v["haghbime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2)
            //        {
            //            bime_omrani += Convert.ToDecimal(v["haghbime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3)
            //        {
            //            bime_nosazi += Convert.ToDecimal(v["haghbime"]);
            //        }
            //    }
            //    khales_edari += bime_edari;
            //    khales_shahri += bime_shahri;
            //    khales_omrani += bime_omrani;
            //    khales_nosazi += bime_nosazi;
            //    b = hoghughDataSet.sanad_2_1.NewRow();
            //    b["onvan"] = onvan_mazaya1[2];
            //    b["edari"] = bime_edari;
            //    b["shahri"] = bime_shahri;
            //    b["omrani"] = bime_omrani;
            //    b["behsasi"] = bime_nosazi;
            //    hoghughDataSet.sanad_2_1.Rows.Add(b);

            //    decimal mamoriat_edari = 0, mamoriat_shahri = 0, mamoriat_omrani = 0, mamoriat_nosazi = 0;
            //    for (int j = 0; j < binsanad2.Count; j++)
            //    {
            //        binsanad2.Position = j;
            //        DataRowView v = (DataRowView)binsanad2.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0)
            //        {
            //            mamoriat_edari += Convert.ToDecimal(v["mamoriat"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1)
            //        {
            //            mamoriat_shahri += Convert.ToDecimal(v["mamoriat"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2)
            //        {
            //            mamoriat_omrani += Convert.ToDecimal(v["mamoriat"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3)
            //        {
            //            mamoriat_nosazi += Convert.ToDecimal(v["mamoriat"]);
            //        }
            //    }
            //    khales_edari += mamoriat_edari;
            //    khales_shahri += mamoriat_shahri;
            //    khales_omrani += mamoriat_omrani;
            //    khales_nosazi += mamoriat_nosazi;
            //    b = hoghughDataSet.sanad_2_1.NewRow();
            //    b["onvan"] = "حق ماموریت";
            //    b["edari"] = mamoriat_edari;
            //    b["shahri"] = mamoriat_shahri;
            //    b["omrani"] = mamoriat_omrani;
            //    b["behsasi"] = mamoriat_nosazi;
            //    hoghughDataSet.sanad_2_1.Rows.Add(b);

            //    string[] onvan_kosorat = { "مالیات پرداختی:", "بیمه خدمات درمانی:", 
            //                         "بیمه تامین اجتماعی:","بازنشستگی:","پس انداز:"
            //                         ,"بیمه عمر:","بیمه تکمیلی:","سایر کسورات:","خالص پرداختی:"};

            //    decimal kosorat_edari = 0, kosorat_shahri = 0, kosorat_omrani = 0, kosorat_nosazi = 0;
            //    for (int j = 0; j < binsanad2.Count; j++)
            //    {
            //        binsanad2.Position = j;
            //        DataRowView v = (DataRowView)binsanad2.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0)
            //        {
            //            kosorat_edari += Convert.ToDecimal(v["maliat"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1)
            //        {
            //            kosorat_shahri += Convert.ToDecimal(v["maliat"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2)
            //        {
            //            kosorat_omrani += Convert.ToDecimal(v["maliat"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3)
            //        {
            //            kosorat_nosazi += Convert.ToDecimal(v["maliat"]);
            //        }
            //    }
            //    //for (int j = 0; j < binsanadmoavaghe.Count; j++)
            //    //{
            //    //    binsanadmoavaghe.Position = j;
            //    //    DataRowView v = (DataRowView)binsanadmoavaghe.Current;
            //    //    if (Convert.ToInt32(v["no_markaz"]) == 0)
            //    //    {
            //    //        kosorat_edari += Convert.ToDecimal(v["maliat"]);
            //    //    }
            //    //    if (Convert.ToInt32(v["no_markaz"]) == 1)
            //    //    {
            //    //        kosorat_shahri += Convert.ToDecimal(v["maliat"]);
            //    //    }
            //    //    if (Convert.ToInt32(v["no_markaz"]) == 2)
            //    //    {
            //    //        kosorat_omrani += Convert.ToDecimal(v["maliat"]);
            //    //    }
            //    //    if (Convert.ToInt32(v["no_markaz"]) == 3)
            //    //    {
            //    //        kosorat_nosazi += Convert.ToDecimal(v["maliat"]);
            //    //    }
            //    //}
            //    SqlConnection con_maliatmanfi = new SqlConnection(Program.connectiontext);
            //    SqlCommand com_maliatmanfi = new SqlCommand("(SELECT     ISNULL(SUM(mohasebe_moavaghe.maliyat), 0) AS maliat, mohasebe.nobime, markaz.no_markaz, dbo.FuncNo_markaz(markaz.no_markaz) AS nomarkaz, " +
            //        "markaz.no_estekhdam, dbo.FuncEstekhdam_markaz(markaz.no_estekhdam) AS Estekhdam_markaz" +
            //        " FROM mohasebe_moavaghe INNER JOIN mohasebe ON mohasebe_moavaghe.code = mohasebe.code " +
            //        "INNER JOIN markaz ON mohasebe.markaz = markaz.id WHERE mohasebe.nobat=" + nobat + " and (mohasebe_moavaghe.sal_p = " + sal + ") and (mohasebe.sal = " + sal + ") " +
            //        "AND (mohasebe_moavaghe.mah_p = " + mah + ")and (mohasebe.mah = " + mah + ") AND (mohasebe_moavaghe.code NOT IN " +
            //        "(SELECT code FROM p_maliatmanfi WHERE (sal = " + sal + ") AND (mah = " + mah + "))) " +
            //        "GROUP BY mohasebe.nobime, markaz.no_markaz, markaz.no_estekhdam" +
            //        ") UNION (SELECT     ISNULL(SUM(p_maliatmanfi.mablagh), 0) AS maliat, mohasebe.nobime," +
            //        " markaz.no_markaz, dbo.FuncNo_markaz(markaz.no_markaz) AS nomarkaz, markaz.no_estekhdam," +
            //        " dbo.FuncEstekhdam_markaz(markaz.no_estekhdam) AS Estekhdam_markaz FROM" +
            //        " p_maliatmanfi INNER JOIN mohasebe ON p_maliatmanfi.code = mohasebe.code INNER JOIN" +
            //        " markaz ON mohasebe.markaz = markaz.id WHERE     (p_maliatmanfi.sal = " + sal + ") and (mohasebe.sal = " + sal + ") AND" +
            //        " (p_maliatmanfi.mah = " + mah + ") and (mohasebe.mah = " + mah + ") AND (mohasebe.nobat=" + nobat + ")" + " GROUP BY mohasebe.nobime, markaz.no_markaz, markaz.no_estekhdam)", con_maliatmanfi);
            //    con_maliatmanfi.Open();
            //    SqlDataReader read_maliatmanfi = com_maliatmanfi.ExecuteReader();
            //    while (read_maliatmanfi.Read())
            //    {
            //        if (Convert.ToInt32(read_maliatmanfi["no_markaz"]) == 0)
            //        {
            //            kosorat_edari += Convert.ToDecimal(read_maliatmanfi["maliat"]);
            //        }
            //        if (Convert.ToInt32(read_maliatmanfi["no_markaz"]) == 1)
            //        {
            //            kosorat_shahri += Convert.ToDecimal(read_maliatmanfi["maliat"]);
            //        }
            //        if (Convert.ToInt32(read_maliatmanfi["no_markaz"]) == 2)
            //        {
            //            kosorat_omrani += Convert.ToDecimal(read_maliatmanfi["maliat"]);
            //        }
            //        if (Convert.ToInt32(read_maliatmanfi["no_markaz"]) == 3)
            //        {
            //            kosorat_nosazi += Convert.ToDecimal(read_maliatmanfi["maliat"]);
            //        }
            //    }
            //    khales_edari -= kosorat_edari;
            //    khales_shahri -= kosorat_shahri;
            //    khales_omrani -= kosorat_omrani;
            //    khales_nosazi -= kosorat_nosazi;
            //    con_maliatmanfi.Close();
            //    b = hoghughDataSet.sanad_2_2.NewRow();
            //    b["onvan"] = onvan_kosorat[0];
            //    b["edari"] = kosorat_edari;
            //    b["shahri"] = kosorat_shahri;
            //    b["omrani"] = kosorat_omrani;
            //    b["behsasi"] = kosorat_nosazi;
            //    hoghughDataSet.sanad_2_2.Rows.Add(b);

            //    kosorat_edari = kosorat_shahri = kosorat_omrani = kosorat_nosazi = 0;
            //    for (int j = 0; j < binsanad2.Count; j++)
            //    {
            //        binsanad2.Position = j;
            //        DataRowView v = (DataRowView)binsanad2.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0)
            //        {
            //            kosorat_edari += Convert.ToDecimal(v["darman"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1)
            //        {
            //            kosorat_shahri += Convert.ToDecimal(v["darman"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2)
            //        {
            //            kosorat_omrani += Convert.ToDecimal(v["darman"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3)
            //        {
            //            kosorat_nosazi += Convert.ToDecimal(v["darman"]);
            //        }
            //    }
            //    for (int j = 0; j < binsanadmoavaghe.Count; j++)
            //    {
            //        binsanadmoavaghe.Position = j;
            //        DataRowView v = (DataRowView)binsanadmoavaghe.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0)
            //        {
            //            kosorat_edari += Convert.ToDecimal(v["darman"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1)
            //        {
            //            kosorat_shahri += Convert.ToDecimal(v["darman"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2)
            //        {
            //            kosorat_omrani += Convert.ToDecimal(v["darman"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3)
            //        {
            //            kosorat_nosazi += Convert.ToDecimal(v["darman"]);
            //        }
            //    }
            //    khales_edari -= kosorat_edari;
            //    khales_shahri -= kosorat_shahri;
            //    khales_omrani -= kosorat_omrani;
            //    khales_nosazi -= kosorat_nosazi;
            //    b = hoghughDataSet.sanad_2_2.NewRow();
            //    b["onvan"] = onvan_kosorat[1];
            //    b["edari"] = kosorat_edari;
            //    b["shahri"] = kosorat_shahri;
            //    b["omrani"] = kosorat_omrani;
            //    b["behsasi"] = kosorat_nosazi;
            //    hoghughDataSet.sanad_2_2.Rows.Add(b);

            //    kosorat_edari = kosorat_shahri = kosorat_omrani = kosorat_nosazi = 0;
            //    for (int j = 0; j < binsanad2.Count; j++)
            //    {
            //        binsanad2.Position = j;
            //        DataRowView v = (DataRowView)binsanad2.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0 && Convert.ToInt32(v["nobime"]) == 1)
            //        {
            //            kosorat_edari += Convert.ToDecimal(v["bime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1 && Convert.ToInt32(v["nobime"]) == 1)
            //        {
            //            kosorat_shahri += Convert.ToDecimal(v["bime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2 && Convert.ToInt32(v["nobime"]) == 1)
            //        {
            //            kosorat_omrani += Convert.ToDecimal(v["bime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3 && Convert.ToInt32(v["nobime"]) == 1)
            //        {
            //            kosorat_nosazi += Convert.ToDecimal(v["bime"]);
            //        }
            //    }
            //    for (int j = 0; j < binsanadmoavaghe.Count; j++)
            //    {
            //        binsanadmoavaghe.Position = j;
            //        DataRowView v = (DataRowView)binsanadmoavaghe.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0 && Convert.ToInt32(v["nobime"]) == 1)
            //        {
            //            kosorat_edari += Convert.ToDecimal(v["bime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1 && Convert.ToInt32(v["nobime"]) == 1)
            //        {
            //            kosorat_shahri += Convert.ToDecimal(v["bime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2 && Convert.ToInt32(v["nobime"]) == 1)
            //        {
            //            kosorat_omrani += Convert.ToDecimal(v["bime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3 && Convert.ToInt32(v["nobime"]) == 1)
            //        {
            //            kosorat_nosazi += Convert.ToDecimal(v["bime"]);
            //        }
            //    }
            //    khales_edari -= kosorat_edari;
            //    khales_shahri -= kosorat_shahri;
            //    khales_omrani -= kosorat_omrani;
            //    khales_nosazi -= kosorat_nosazi;
            //    b = hoghughDataSet.sanad_2_2.NewRow();
            //    b["onvan"] = onvan_kosorat[2];
            //    b["edari"] = kosorat_edari;
            //    b["shahri"] = kosorat_shahri;
            //    b["omrani"] = kosorat_omrani;
            //    b["behsasi"] = kosorat_nosazi;
            //    hoghughDataSet.sanad_2_2.Rows.Add(b);

            //    kosorat_edari = kosorat_shahri = kosorat_omrani = kosorat_nosazi = 0;
            //    for (int j = 0; j < binsanad2.Count; j++)
            //    {
            //        binsanad2.Position = j;
            //        DataRowView v = (DataRowView)binsanad2.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0 && Convert.ToInt32(v["nobime"]) == 2)
            //        {
            //            kosorat_edari += Convert.ToDecimal(v["bime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1 && Convert.ToInt32(v["nobime"]) == 2)
            //        {
            //            kosorat_shahri += Convert.ToDecimal(v["bime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2 && Convert.ToInt32(v["nobime"]) == 2)
            //        {
            //            kosorat_omrani += Convert.ToDecimal(v["bime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3 && Convert.ToInt32(v["nobime"]) == 2)
            //        {
            //            kosorat_nosazi += Convert.ToDecimal(v["bime"]);
            //        }
            //    }
            //    for (int j = 0; j < binsanadmoavaghe.Count; j++)
            //    {
            //        binsanadmoavaghe.Position = j;
            //        DataRowView v = (DataRowView)binsanadmoavaghe.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0 && Convert.ToInt32(v["nobime"]) == 2)
            //        {
            //            kosorat_edari += Convert.ToDecimal(v["bime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1 && Convert.ToInt32(v["nobime"]) == 2)
            //        {
            //            kosorat_shahri += Convert.ToDecimal(v["bime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2 && Convert.ToInt32(v["nobime"]) == 2)
            //        {
            //            kosorat_omrani += Convert.ToDecimal(v["bime"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3 && Convert.ToInt32(v["nobime"]) == 2)
            //        {
            //            kosorat_nosazi += Convert.ToDecimal(v["bime"]);
            //        }
            //    }
            //    khales_edari -= kosorat_edari;
            //    khales_shahri -= kosorat_shahri;
            //    khales_omrani -= kosorat_omrani;
            //    khales_nosazi -= kosorat_nosazi;
            //    b = hoghughDataSet.sanad_2_2.NewRow();
            //    b["onvan"] = onvan_kosorat[3];
            //    b["edari"] = kosorat_edari;
            //    b["shahri"] = kosorat_shahri;
            //    b["omrani"] = kosorat_omrani;
            //    b["behsasi"] = kosorat_nosazi;
            //    hoghughDataSet.sanad_2_2.Rows.Add(b);

            //    kosorat_edari = kosorat_shahri = kosorat_omrani = kosorat_nosazi = 0;
            //    for (int j = 0; j < binsanad2.Count; j++)
            //    {
            //        binsanad2.Position = j;
            //        DataRowView v = (DataRowView)binsanad2.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0)
            //        {
            //            kosorat_edari += Convert.ToDecimal(v["pasandaz"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1)
            //        {
            //            kosorat_shahri += Convert.ToDecimal(v["pasandaz"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2)
            //        {
            //            kosorat_omrani += Convert.ToDecimal(v["pasandaz"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3)
            //        {
            //            kosorat_nosazi += Convert.ToDecimal(v["pasandaz"]);
            //        }
            //    }
            //    for (int j = 0; j < binsanadmoavaghe.Count; j++)
            //    {
            //        binsanadmoavaghe.Position = j;
            //        DataRowView v = (DataRowView)binsanadmoavaghe.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0)
            //        {
            //            kosorat_edari += Convert.ToDecimal(v["pasandaz"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1)
            //        {
            //            kosorat_shahri += Convert.ToDecimal(v["pasandaz"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2)
            //        {
            //            kosorat_omrani += Convert.ToDecimal(v["pasandaz"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3)
            //        {
            //            kosorat_nosazi += Convert.ToDecimal(v["pasandaz"]);
            //        }
            //    }
            //    khales_edari -= kosorat_edari;
            //    khales_shahri -= kosorat_shahri;
            //    khales_omrani -= kosorat_omrani;
            //    khales_nosazi -= kosorat_nosazi;
            //    b = hoghughDataSet.sanad_2_2.NewRow();
            //    b["onvan"] = onvan_kosorat[4];
            //    b["edari"] = kosorat_edari;
            //    b["shahri"] = kosorat_shahri;
            //    b["omrani"] = kosorat_omrani;
            //    b["behsasi"] = kosorat_nosazi;
            //    hoghughDataSet.sanad_2_2.Rows.Add(b);

            //    kosorat_edari = kosorat_shahri = kosorat_omrani = kosorat_nosazi = 0;
            //    for (int j = 0; j < binsanad2.Count; j++)
            //    {
            //        binsanad2.Position = j;
            //        DataRowView v = (DataRowView)binsanad2.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0)
            //        {
            //            kosorat_edari += Convert.ToDecimal(v["omr"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1)
            //        {
            //            kosorat_shahri += Convert.ToDecimal(v["omr"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2)
            //        {
            //            kosorat_omrani += Convert.ToDecimal(v["omr"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3)
            //        {
            //            kosorat_nosazi += Convert.ToDecimal(v["omr"]);
            //        }
            //    }
            //    khales_edari -= kosorat_edari;
            //    khales_shahri -= kosorat_shahri;
            //    khales_omrani -= kosorat_omrani;
            //    khales_nosazi -= kosorat_nosazi;
            //    b = hoghughDataSet.sanad_2_2.NewRow();
            //    b["onvan"] = onvan_kosorat[5];
            //    b["edari"] = kosorat_edari;
            //    b["shahri"] = kosorat_shahri;
            //    b["omrani"] = kosorat_omrani;
            //    b["behsasi"] = kosorat_nosazi;
            //    hoghughDataSet.sanad_2_2.Rows.Add(b);

            //    kosorat_edari = kosorat_shahri = kosorat_omrani = kosorat_nosazi = 0;
            //    for (int j = 0; j < binsanad2.Count; j++)
            //    {
            //        binsanad2.Position = j;
            //        DataRowView v = (DataRowView)binsanad2.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0)
            //        {
            //            kosorat_edari += Convert.ToDecimal(v["takmili"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1)
            //        {
            //            kosorat_shahri += Convert.ToDecimal(v["takmili"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2)
            //        {
            //            kosorat_omrani += Convert.ToDecimal(v["takmili"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3)
            //        {
            //            kosorat_nosazi += Convert.ToDecimal(v["takmili"]);
            //        }
            //    }
            //    khales_edari -= kosorat_edari;
            //    khales_shahri -= kosorat_shahri;
            //    khales_omrani -= kosorat_omrani;
            //    khales_nosazi -= kosorat_nosazi;
            //    b = hoghughDataSet.sanad_2_2.NewRow();
            //    b["onvan"] = onvan_kosorat[6];
            //    b["edari"] = kosorat_edari;
            //    b["shahri"] = kosorat_shahri;
            //    b["omrani"] = kosorat_omrani;
            //    b["behsasi"] = kosorat_nosazi;
            //    hoghughDataSet.sanad_2_2.Rows.Add(b);

            //    kosorat_edari = kosorat_shahri = kosorat_omrani = kosorat_nosazi = 0;
            //    for (int j = 0; j < binsanad2.Count; j++)
            //    {
            //        binsanad2.Position = j;
            //        DataRowView v = (DataRowView)binsanad2.Current;
            //        if (Convert.ToInt32(v["no_markaz"]) == 0)
            //        {
            //            kosorat_edari += Convert.ToDecimal(v["kosorat"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 1)
            //        {
            //            kosorat_shahri += Convert.ToDecimal(v["kosorat"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 2)
            //        {
            //            kosorat_omrani += Convert.ToDecimal(v["kosorat"]);
            //        }
            //        if (Convert.ToInt32(v["no_markaz"]) == 3)
            //        {
            //            kosorat_nosazi += Convert.ToDecimal(v["kosorat"]);
            //        }
            //    }
            //    khales_edari -= kosorat_edari;
            //    khales_shahri -= kosorat_shahri;
            //    khales_omrani -= kosorat_omrani;
            //    khales_nosazi -= kosorat_nosazi;
            //    b = hoghughDataSet.sanad_2_2.NewRow();
            //    b["onvan"] = onvan_kosorat[7];
            //    b["edari"] = kosorat_edari;
            //    b["shahri"] = kosorat_shahri;
            //    b["omrani"] = kosorat_omrani;
            //    b["behsasi"] = kosorat_nosazi;
            //    hoghughDataSet.sanad_2_2.Rows.Add(b);

            //    kosorat_edari = kosorat_shahri = kosorat_omrani = kosorat_nosazi = 0;
            //    //for (int j = 0; j < binsanad2.Count; j++)
            //    //{
            //    //    binsanad2.Position = j;
            //    //    DataRowView v = (DataRowView)binsanad2.Current;
            //    //    if (Convert.ToInt32(v["no_markaz"]) == 0)
            //    //    {
            //    //        kosorat_edari += Convert.ToDecimal(v["khales"]);
            //    //    }
            //    //    if (Convert.ToInt32(v["no_markaz"]) == 1)
            //    //    {
            //    //        kosorat_shahri += Convert.ToDecimal(v["khales"]);
            //    //    }
            //    //    if (Convert.ToInt32(v["no_markaz"]) == 2)
            //    //    {
            //    //        kosorat_omrani += Convert.ToDecimal(v["khales"]);
            //    //    }
            //    //    if (Convert.ToInt32(v["no_markaz"]) == 3)
            //    //    {
            //    //        kosorat_nosazi += Convert.ToDecimal(v["khales"]);
            //    //    }
            //    //}
            //    //for (int j = 0; j < binsanadmoavaghe.Count; j++)
            //    //{
            //    //    binsanadmoavaghe.Position = j;
            //    //    DataRowView v = (DataRowView)binsanadmoavaghe.Current;
            //    //    if (Convert.ToInt32(v["no_markaz"]) == 0)
            //    //    {
            //    //        if (Convert.ToDecimal(v["maliat"]) < 0)
            //    //            kosorat_edari += (Convert.ToDecimal(v["khales"]) + Convert.ToDecimal(v["maliat"]));
            //    //        else
            //    //            kosorat_edari += (Convert.ToDecimal(v["khales"]) - Convert.ToDecimal(v["maliat"]));
            //    //    }
            //    //    if (Convert.ToInt32(v["no_markaz"]) == 1)
            //    //    {
            //    //        if (Convert.ToDecimal(v["maliat"]) < 0)
            //    //            kosorat_shahri += (Convert.ToDecimal(v["khales"]) + Convert.ToDecimal(v["maliat"]));
            //    //        else
            //    //            kosorat_shahri += (Convert.ToDecimal(v["khales"]) - Convert.ToDecimal(v["maliat"]));
            //    //    }
            //    //    if (Convert.ToInt32(v["no_markaz"]) == 2)
            //    //    {
            //    //        if (Convert.ToDecimal(v["maliat"]) < 0)
            //    //            kosorat_omrani += (Convert.ToDecimal(v["khales"]) + Convert.ToDecimal(v["maliat"]));
            //    //        else
            //    //            kosorat_omrani += (Convert.ToDecimal(v["khales"]) - Convert.ToDecimal(v["maliat"]));
            //    //    }
            //    //    if (Convert.ToInt32(v["no_markaz"]) == 3)
            //    //    {
            //    //        if (Convert.ToDecimal(v["maliat"]) < 0)
            //    //            kosorat_nosazi += (Convert.ToDecimal(v["khales"]) + Convert.ToDecimal(v["maliat"]));
            //    //        else
            //    //            kosorat_nosazi += (Convert.ToDecimal(v["khales"]) - Convert.ToDecimal(v["maliat"]));
            //    //    }
            //    //}
            //    //con_maliatmanfi = new SqlConnection(Program.connectiontext);
            //    //com_maliatmanfi = new SqlCommand("(SELECT ISNULL(SUM(mohasebe_moavaghe.maliyat), 0) AS maliat," +
            //    //    " personel.nobime, markaz.no_markaz, dbo.FuncNo_markaz(markaz.no_markaz) AS nomarkaz, markaz.no_estekhdam," +
            //    //    " dbo.FuncEstekhdam_markaz(markaz.no_estekhdam) AS Estekhdam_markaz FROM mohasebe_moavaghe INNER JOIN" +
            //    //    " personel ON mohasebe_moavaghe.code = personel.code INNER JOIN markaz ON personel.markaz_hazine = markaz.id" +
            //    //    " WHERE     (mohasebe_moavaghe.sal_p = " + sal + ") AND (mohasebe_moavaghe.mah_p = " + mah + ")AND mohasebe_moavaghe.code NOT" +
            //    //    " IN (SELECT code FROM dbo.p_maliatmanfi WHERE sal=" + sal + " AND mah=" + mah + ") GROUP BY personel.nobime, markaz.no_markaz," +
            //    //    " markaz.no_estekhdam) UNION (SELECT ISNULL(SUM(p_maliatmanfi.mablagh), 0) AS maliat, personel.nobime," +
            //    //    " markaz.no_markaz, dbo.FuncNo_markaz(markaz.no_markaz) AS nomarkaz, markaz.no_estekhdam, " +
            //    //    "dbo.FuncEstekhdam_markaz(markaz.no_estekhdam) AS Estekhdam_markaz FROM dbo.p_maliatmanfi INNER" +
            //    //    " JOIN personel ON p_maliatmanfi.code = personel.code INNER JOIN markaz ON personel.markaz_hazine =" +
            //    //    " markaz.id WHERE (p_maliatmanfi.sal = " + sal + ") AND (p_maliatmanfi.mah = " + mah + ") GROUP BY personel.nobime," +
            //    //    " markaz.no_markaz, markaz.no_estekhdam)", con_maliatmanfi);
            //    //con_maliatmanfi.Open();
            //    //read_maliatmanfi = com_maliatmanfi.ExecuteReader();
            //    //while (read_maliatmanfi.Read())
            //    //{
            //    //    if (Convert.ToInt32(read_maliatmanfi["no_markaz"]) == 0)
            //    //    {
            //    //        if (Convert.ToDecimal(read_maliatmanfi["maliat"]) < 0)
            //    //            kosorat_edari += -Convert.ToDecimal(read_maliatmanfi["maliat"]);
            //    //        else
            //    //            kosorat_edari += Convert.ToDecimal(read_maliatmanfi["maliat"]);
            //    //    }
            //    //    if (Convert.ToInt32(read_maliatmanfi["no_markaz"]) == 1)
            //    //    {
            //    //        if (Convert.ToDecimal(read_maliatmanfi["maliat"]) < 0)
            //    //            kosorat_shahri += -Convert.ToDecimal(read_maliatmanfi["maliat"]);
            //    //        else
            //    //            kosorat_shahri += Convert.ToDecimal(read_maliatmanfi["maliat"]);
            //    //    }
            //    //    if (Convert.ToInt32(read_maliatmanfi["no_markaz"]) == 2)
            //    //    {
            //    //        if (Convert.ToDecimal(read_maliatmanfi["maliat"]) < 0)
            //    //            kosorat_omrani += -Convert.ToDecimal(read_maliatmanfi["maliat"]);
            //    //        else
            //    //            kosorat_omrani += Convert.ToDecimal(read_maliatmanfi["maliat"]);
            //    //    }
            //    //    if (Convert.ToInt32(read_maliatmanfi["no_markaz"]) == 3)
            //    //    {
            //    //        if (Convert.ToDecimal(read_maliatmanfi["maliat"]) < 0)
            //    //            kosorat_nosazi += -Convert.ToDecimal(read_maliatmanfi["maliat"]);
            //    //        else
            //    //            kosorat_nosazi += Convert.ToDecimal(read_maliatmanfi["maliat"]);
            //    //    }
            //    //}
            //    //con_maliatmanfi.Close();
            //    b = hoghughDataSet.sanad_2_2.NewRow();
            //    b["onvan"] = onvan_kosorat[8];
            //    b["edari"] = khales_edari;
            //    b["shahri"] = khales_shahri;
            //    b["omrani"] = khales_omrani;
            //    b["behsasi"] = khales_nosazi;
            //    hoghughDataSet.sanad_2_2.Rows.Add(b);

            //    for (int i = 0; i < 9; i++)
            //    {
            //        b = hoghughDataSet.sanad_2_2.NewRow();
            //        b["onvan"] = "";
            //        b["edari"] = "0";
            //        b["shahri"] = "0";
            //        b["omrani"] = "0";
            //        b["behsasi"] = "0";
            //        hoghughDataSet.sanad_2_2.Rows.Add(b);
            //    }
            //    string t1 = "", t2 = "", t3 = "", t4 = "", t5 = "";
            //    string s1 = "", s2 = "", s3 = "", s4 = "", s5 = "";
            //    ClsRptGenerator.FuncTitle(25, sal.ToString(), mah.ToString());
            //    if (ClsRptGenerator.arTitle.Count == 1)
            //    {
            //        t1 = ClsRptGenerator.arTitle[0].ToString();
            //    }
            //    if (ClsRptGenerator.arTitle.Count == 2)
            //    {
            //        t1 = ClsRptGenerator.arTitle[0].ToString();
            //        t4 = ClsRptGenerator.arTitle[1].ToString();
            //    }
            //    if (ClsRptGenerator.arTitle.Count == 3)
            //    {
            //        t1 = ClsRptGenerator.arTitle[0].ToString();
            //        t3 = ClsRptGenerator.arTitle[1].ToString();
            //        t5 = ClsRptGenerator.arTitle[2].ToString();
            //    }
            //    if (ClsRptGenerator.arTitle.Count == 4)
            //    {
            //        t1 = ClsRptGenerator.arTitle[0].ToString();
            //        t2 = ClsRptGenerator.arTitle[1].ToString();
            //        t3 = ClsRptGenerator.arTitle[2].ToString();
            //        t4 = ClsRptGenerator.arTitle[3].ToString();
            //    }
            //    if (ClsRptGenerator.arTitle.Count == 5)
            //    {
            //        t1 = ClsRptGenerator.arTitle[0].ToString();
            //        t2 = ClsRptGenerator.arTitle[1].ToString();
            //        t3 = ClsRptGenerator.arTitle[2].ToString();
            //        t4 = ClsRptGenerator.arTitle[3].ToString();
            //        t5 = ClsRptGenerator.arTitle[4].ToString();
            //    }
            //    ClsRptGenerator.FuncSiner(25, sal.ToString(), mah.ToString());
            //    if (ClsRptGenerator.arSiner.Count == 1)
            //    {
            //        s1 = ClsRptGenerator.arSiner[0].ToString();
            //    }
            //    if (ClsRptGenerator.arSiner.Count == 2)
            //    {
            //        s1 = ClsRptGenerator.arSiner[0].ToString();
            //        s4 = ClsRptGenerator.arSiner[1].ToString();
            //    }
            //    if (ClsRptGenerator.arSiner.Count == 3)
            //    {
            //        s1 = ClsRptGenerator.arSiner[0].ToString();
            //        s3 = ClsRptGenerator.arSiner[1].ToString();
            //        s5 = ClsRptGenerator.arSiner[2].ToString();
            //    }
            //    if (ClsRptGenerator.arSiner.Count == 4)
            //    {
            //        s1 = ClsRptGenerator.arSiner[0].ToString();
            //        s2 = ClsRptGenerator.arSiner[1].ToString();
            //        s3 = ClsRptGenerator.arSiner[2].ToString();
            //        s4 = ClsRptGenerator.arSiner[3].ToString();
            //    }
            //    if (ClsRptGenerator.arSiner.Count == 5)
            //    {
            //        s1 = ClsRptGenerator.arSiner[0].ToString();
            //        s2 = ClsRptGenerator.arSiner[1].ToString();
            //        s3 = ClsRptGenerator.arSiner[2].ToString();
            //        s4 = ClsRptGenerator.arSiner[3].ToString();
            //        s5 = ClsRptGenerator.arSiner[4].ToString();
            //    }
            //    Program.FillTanzimat(hoghughDataSet);
            //    sanad.RegisterData(hoghughDataSet);
            //    sanad.SetParameterValue("sal", sal.ToString());
            //    sanad.SetParameterValue("mah1", mah1);
            //    sanad.SetParameterValue("t1", t1);
            //    sanad.SetParameterValue("t2", t2);
            //    sanad.SetParameterValue("t3", t3);
            //    sanad.SetParameterValue("t4", t4);
            //    sanad.SetParameterValue("t5", t5);
            //    sanad.SetParameterValue("s1", s1);
            //    sanad.SetParameterValue("s2", s2);
            //    sanad.SetParameterValue("s3", s3);
            //    sanad.SetParameterValue("s4", s4);
            //    sanad.SetParameterValue("s5", s5);
            //    sanad.Show();
            //}
            //catch (Exception x)
            //{
            //    FMessageBox.Show(x.Message);
            //}
        }
    }
}
