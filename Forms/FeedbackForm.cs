using System;
using System.Linq;
using System.Windows.Forms;
using MunicipalServicesApp.Data;

namespace MunicipalServicesApp
{
    public partial class FeedbackForm : Form
    {
        private static readonly string[] AutoReplies = new[]
        {
            "Thanks for the update. We've logged your message.",
            "Team is checking the location details.",
            "We are coordinating with the field team.",
            "This will be escalated to the supervisor.",
            "Thanks for your patience, we’ll update you soon."
        };
        private readonly Random _rand = new Random();

        public FeedbackForm()
        {
            InitializeComponent();
            LoadIssues();
        }

        private void LoadIssues()
        {
            // show recently created first
            var issues = IssueRepository.All.OrderByDescending(i => i.CreatedAt).ToList();
            cmbIssue.Items.Clear();
            foreach (var i in issues)
            {
                // display Id + short location/category
                cmbIssue.Items.Add($"{i.Id}  |  {i.Category} @ {i.Location}");
            }
            if (cmbIssue.Items.Count > 0) cmbIssue.SelectedIndex = 0;
        }

        private string CurrentIssueId
        {
            get
            {
                if (cmbIssue.SelectedItem == null) return null;
                var text = cmbIssue.SelectedItem.ToString();
                // text starts with the ID
                var id = text.Split('|')[0].Trim();
                return id;
            }
        }

        private void RefreshThread()
        {
            lstThread.Items.Clear();
            var issueId = CurrentIssueId;
            if (issueId == null) return;

            var messages = FeedbackRepository.GetThread(issueId);
            foreach (var m in messages)
            {
                lstThread.Items.Add($"{m.SentAt:yyyy-MM-dd HH:mm} [{m.Sender}] {m.Text}");
            }
            if (lstThread.Items.Count > 0)
                lstThread.TopIndex = lstThread.Items.Count - 1; // scroll to bottom
        }

        private void cmbIssue_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshThread();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            var issueId = CurrentIssueId;
            if (issueId == null)
            {
                MessageBox.Show("Please select an issue first.", "No Issue",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var text = txtMessage.Text.Trim();
            if (string.IsNullOrWhiteSpace(text)) return;

            // add user's message
            FeedbackRepository.AddMessage(issueId, "User", text);
            txtMessage.Clear();
            RefreshThread();

            // simulate an employee reply after a short delay
            var timer = new Timer { Interval = 600 };
            timer.Tick += (s, args) =>
            {
                timer.Stop();
                var reply = AutoReplies[_rand.Next(AutoReplies.Length)];
                FeedbackRepository.AddMessage(issueId, "Employee", reply);
                RefreshThread();
            };
            timer.Start();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
