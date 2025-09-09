using System;
using System.Windows.Forms;
using MunicipalServicesApp;

namespace MunicipalServicesApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnReportIssues_Click(object sender, EventArgs e)
        {
            using (var frm = new ReportIssuesForm())
            {
                this.Hide();
                frm.ShowDialog();
                this.Show();
            }
        }
    }
}
