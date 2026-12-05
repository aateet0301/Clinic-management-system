using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HospitalSystem
{
    public partial class MainMDI : Form
    {
        public MainMDI()
        {
            InitializeComponent();
        }

        private void registrationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RegisterForm reg = new RegisterForm();
            reg.MdiParent = this; 
            reg.Show();
        }

        private void searchBillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchBillForm search = new SearchBillForm();
            search.MdiParent = this;
            search.Show();
        }

        private void settingsToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SettingsForm set = new SettingsForm();
            set.MdiParent = this; 
            set.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void recordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RecordForm rec = new RecordForm();
            rec.MdiParent = this;
            rec.Show();
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text = DateTime.Now.ToString("dd MMM yyyy - hh:mm:ss tt");
        }
    }
}
