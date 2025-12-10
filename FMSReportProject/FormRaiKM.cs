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
    public partial class FormRaiKM : Form
    {
        public FormRaiKM()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            prs_RptSeirTableAdapter.Fill(raiKM.prs_RptSeir,"22020370", "1397/01/01", "1397/07/30");
            KarnameKiluMetrazh.RegisterData(raiKM, "raiKM");
            KarnameKiluMetrazh.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            prs_tblZarayebSharayetManateghSelectTableAdapter.Fill(raiKM.prs_tblZarayebSharayetManateghSelect, "", "", 0);
          
            report25.RegisterData(raiKM, "raiKM");
            report25.Show();
        }
    }
}
