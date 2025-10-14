using System.Drawing;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    partial class ReportIssuesForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblHeader;
        private Label lblLocation;
        private TextBox txtLocation;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblDescription;
        private RichTextBox rtbDescription;
        private Button btnAttach;
        private Label lblAttachment;
        private Button btnSubmit;
        private Button btnViewIssues;
        private Button btnFeedback;
        private Button btnBack;
        private ProgressBar prgEngagement;
        private Label lblThanks;
        private OpenFileDialog openFileDialog1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new Label();
            this.lblLocation = new Label();
            this.txtLocation = new TextBox();
            this.lblCategory = new Label();
            this.cmbCategory = new ComboBox();
            this.lblDescription = new Label();
            this.rtbDescription = new RichTextBox();
            this.btnAttach = new Button();
            this.lblAttachment = new Label();
            this.btnSubmit = new Button();
            this.btnViewIssues = new Button();
            this.btnFeedback = new Button();
            this.btnBack = new Button();
            this.prgEngagement = new ProgressBar();
            this.lblThanks = new Label();
            this.openFileDialog1 = new OpenFileDialog();

            this.SuspendLayout();

            // === FORM ===
            this.ClientSize = new Size(1100, 950);
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Report an Issue";

            // === HEADER ===
            this.lblHeader.BackColor = Color.FromArgb(0, 102, 204);
            this.lblHeader.ForeColor = Color.White;
            this.lblHeader.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblHeader.Text = "Report an Issue";
            this.lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            this.lblHeader.Location = new Point(0, 0);
            this.lblHeader.Size = new Size(1100, 70);

            // === LOCATION ===
            this.lblLocation.Text = "Location";
            this.lblLocation.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblLocation.Location = new Point(40, 100);

            this.txtLocation.Font = new Font("Segoe UI", 12F);
            this.txtLocation.Location = new Point(40, 130);
            this.txtLocation.Size = new Size(1000, 35);
            this.txtLocation.ForeColor = Color.Gray;
            this.txtLocation.Text = "e.g., 123 Main Rd, Ward 4";

            // === CATEGORY ===
            this.lblCategory.Text = "Category";
            this.lblCategory.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblCategory.Location = new Point(40, 180);

            this.cmbCategory.Font = new Font("Segoe UI", 12F);
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCategory.Items.AddRange(new object[] {
                "Sanitation", "Roads", "Water & Utilities", "Electricity", "Public Safety", "Other"
            });
            this.cmbCategory.Location = new Point(40, 210);
            this.cmbCategory.Size = new Size(300, 35);

            // === DESCRIPTION ===
            this.lblDescription.Text = "Description";
            this.lblDescription.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblDescription.Location = new Point(40, 260);

            this.rtbDescription.Font = new Font("Segoe UI", 12F);
            this.rtbDescription.Location = new Point(40, 290);
            this.rtbDescription.Size = new Size(1000, 200);

            // === ATTACH MEDIA ===
            this.btnAttach.Text = "Attach Media…";
            this.btnAttach.Font = new Font("Segoe UI", 11F);
            this.btnAttach.BackColor = Color.LightGray;
            this.btnAttach.Location = new Point(40, 510);
            this.btnAttach.Size = new Size(160, 40);
            this.btnAttach.Click += new System.EventHandler(this.btnAttach_Click);

            this.lblAttachment.Text = "No file selected";
            this.lblAttachment.Font = new Font("Segoe UI", 11F);
            this.lblAttachment.Location = new Point(220, 520);
            this.lblAttachment.Size = new Size(800, 30);

            // === SUBMIT (Green) ===
            this.btnSubmit.Text = "Submit Report";
            this.btnSubmit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnSubmit.BackColor = Color.FromArgb(0, 153, 76);
            this.btnSubmit.ForeColor = Color.White;
            this.btnSubmit.FlatStyle = FlatStyle.Flat;
            this.btnSubmit.Location = new Point(40, 580);
            this.btnSubmit.Size = new Size(220, 60);
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);

            // === VIEW ISSUES (Blue) ===
            this.btnViewIssues.Text = "View Issues";
            this.btnViewIssues.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnViewIssues.BackColor = Color.FromArgb(0, 102, 204);
            this.btnViewIssues.ForeColor = Color.White;
            this.btnViewIssues.FlatStyle = FlatStyle.Flat;
            this.btnViewIssues.Location = new Point(280, 580);
            this.btnViewIssues.Size = new Size(220, 60);
            this.btnViewIssues.Click += new System.EventHandler(this.btnViewIssues_Click);

            // === FEEDBACK (Blue) ===
            this.btnFeedback.Text = "Feedback";
            this.btnFeedback.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnFeedback.BackColor = Color.FromArgb(0, 102, 204);
            this.btnFeedback.ForeColor = Color.White;
            this.btnFeedback.FlatStyle = FlatStyle.Flat;
            this.btnFeedback.Location = new Point(520, 580);
            this.btnFeedback.Size = new Size(220, 60);
            this.btnFeedback.Click += new System.EventHandler(this.btnFeedback_Click);

            // === BACK (Red) ===
            this.btnBack.Text = "Back to Main Menu";
            this.btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnBack.BackColor = Color.FromArgb(192, 57, 43);
            this.btnBack.ForeColor = Color.White;
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.Location = new Point(760, 580);
            this.btnBack.Size = new Size(280, 60);
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // === THANKS LABEL ===
            this.lblThanks.ForeColor = Color.ForestGreen;
            this.lblThanks.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
            this.lblThanks.Location = new Point(40, 660);
            this.lblThanks.Size = new Size(1000, 40);
            this.lblThanks.Visible = false;

            // === PROGRESS BAR ===
            this.prgEngagement.Location = new Point(40, 710);
            this.prgEngagement.Size = new Size(1000, 20);
            this.prgEngagement.Visible = false;

            // === Add controls ===
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblLocation);
            this.Controls.Add(this.txtLocation);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.rtbDescription);
            this.Controls.Add(this.btnAttach);
            this.Controls.Add(this.lblAttachment);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.btnViewIssues);
            this.Controls.Add(this.btnFeedback);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblThanks);
            this.Controls.Add(this.prgEngagement);

            this.ResumeLayout(false);
        }
    }
}
