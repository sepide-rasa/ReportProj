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
    public partial class Daramad : Form
    {
        public Daramad()
        {
            InitializeComponent();
        }

        private void Daramad_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'rasaDaramad.spr_GetDate' table. You can move, or remove it, as needed.
            //this.spr_GetDateTableAdapter.Fill(this.rasaDaramad.spr_GetDate);

        }

        private void Daramad_Load_1(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'rasaFMSDaramad.spr_GetDate' table. You can move, or remove it, as needed.
            this.spr_GetDateTableAdapter.Fill(this.rasaFMSDaramad.spr_GetDate);

        }
    }
}
