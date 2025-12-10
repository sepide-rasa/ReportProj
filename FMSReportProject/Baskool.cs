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
    public partial class Baskool : Form
    {
        public Baskool()
        {
            InitializeComponent();
        }

        private void Baskool_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'rasaFMSDBDataSet.spr_GetDate' table. You can move, or remove it, as needed.
            this.spr_GetDateTableAdapter.Fill(this.rasaFMSDBDataSet.spr_GetDate);
            // TODO: This line of code loads data into the 'rasaFMSDBDataSet.sp_GetDate' table. You can move, or remove it, as needed.
            this.sp_GetDateTableAdapter.Fill(this.rasaFMSDBDataSet.sp_GetDate);

        }
    }
}
