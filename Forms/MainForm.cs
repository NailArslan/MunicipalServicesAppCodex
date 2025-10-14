using System;
using System.Windows.Forms;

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

        // Events Form
        private void btnEvents_Click(object sender, EventArgs e)
        {

            using (var frm = new EventsForm())
            {
                 this.Hide();
                 frm.ShowDialog();
                 this.Show();
            }
        }

        // NEW: Open Service Status Form
        private void btnServiceStatus_Click(object sender, EventArgs e)
        {
            // Placeholder until ServiceStatusForm is created
            MessageBox.Show("Service Request Status coming soon!",
                            "Feature not ready",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            // SR replace with in part 3:
            // using (var frm = new ServiceStatusForm())
            // {
            //     this.Hide();
            //     frm.ShowDialog();
            //     this.Show();
            // }
        }
    }
}
