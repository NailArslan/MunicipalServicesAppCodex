using System;
using System.Drawing;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    partial class ReportIssuesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Controls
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
        private ProgressBar prgEngagement;
        private Label lblThanks;
        private Button btnBack;
        private OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button btnViewIssues;
        private System.Windows.Forms.Button btnFeedback;


        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.rtbDescription = new System.Windows.Forms.RichTextBox();
            this.btnAttach = new System.Windows.Forms.Button();
            this.lblAttachment = new System.Windows.Forms.Label();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.prgEngagement = new System.Windows.Forms.ProgressBar();
            this.lblThanks = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.SuspendLayout();
            // 
            // ReportIssuesForm (Form)
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 520);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Report an Issue";
            // 
            // lblHeader
            // 
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeader.Location = new System.Drawing.Point(16, 12);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(688, 32);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Report an Issue";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Location = new System.Drawing.Point(40, 70);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(57, 15);
            this.lblLocation.TabIndex = 1;
            this.lblLocation.Text = "Location:";
            // 
            // txtLocation
            // 
            this.txtLocation.Location = new System.Drawing.Point(40, 90);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Text = "e.g., 123 Main Rd, Ward 4";
            this.txtLocation.ForeColor = Color.Gray;

            this.txtLocation.GotFocus += (s, e) =>
            {
                if (txtLocation.Text == "e.g., 123 Main Rd, Ward 4") // this.txtLocation.PlaceholderText = "e.g., 123 Main Rd, Ward 4"; this didnt work because 
                {
                    txtLocation.Text = "";
                    txtLocation.ForeColor = Color.Black;
                }
            };

            this.txtLocation.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtLocation.Text))
                {
                    txtLocation.Text = "e.g., 123 Main Rd, Ward 4";
                    txtLocation.ForeColor = Color.Gray;
                }
            };

            this.txtLocation.Size = new System.Drawing.Size(640, 23);
            this.txtLocation.TabIndex = 2;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(40, 130);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(58, 15);
            this.lblCategory.TabIndex = 3;
            this.lblCategory.Text = "Category:";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Items.AddRange(new object[] {
            "Sanitation",
            "Roads",
            "Water & Utilities",
            "Electricity",
            "Public Safety",
            "Other"});
            this.cmbCategory.Location = new System.Drawing.Point(40, 150);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(300, 23);
            this.cmbCategory.TabIndex = 4;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(40, 190);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(70, 15);
            this.lblDescription.TabIndex = 5;
            this.lblDescription.Text = "Description:";
            // 
            // rtbDescription
            // 
            this.rtbDescription.Location = new System.Drawing.Point(40, 210);
            this.rtbDescription.Name = "rtbDescription";
            this.rtbDescription.Size = new System.Drawing.Size(640, 140);
            this.rtbDescription.TabIndex = 6;
            this.rtbDescription.Text = "";
            // 
            // btnAttach
            // 
            this.btnAttach.Location = new System.Drawing.Point(40, 365);
            this.btnAttach.Name = "btnAttach";
            this.btnAttach.Size = new System.Drawing.Size(130, 30);
            this.btnAttach.TabIndex = 7;
            this.btnAttach.Text = "Attach Media…";
            this.btnAttach.UseVisualStyleBackColor = true;
            this.btnAttach.Click += new System.EventHandler(this.btnAttach_Click);
            // 
            // lblAttachment
            // 
            this.lblAttachment.AutoEllipsis = true;
            this.lblAttachment.Location = new System.Drawing.Point(180, 369);
            this.lblAttachment.Name = "lblAttachment";
            this.lblAttachment.Size = new System.Drawing.Size(500, 22);
            this.lblAttachment.TabIndex = 8;
            this.lblAttachment.Text = "No file selected";
            // 
            // btnSubmit
            // 
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSubmit.Location = new System.Drawing.Point(40, 410);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(140, 36);
            this.btnSubmit.TabIndex = 9;
            this.btnSubmit.Text = "Submit Report";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);

            // btnViewIssues
            this.btnViewIssues = new System.Windows.Forms.Button();
            this.btnViewIssues.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnViewIssues.Location = new System.Drawing.Point(190, 410);
            this.btnViewIssues.Name = "btnViewIssues";
            this.btnViewIssues.Size = new System.Drawing.Size(140, 36);
            this.btnViewIssues.TabIndex = 9; // adjust tab order if needed
            this.btnViewIssues.Text = "View Issues";
            this.btnViewIssues.UseVisualStyleBackColor = true;
            this.btnViewIssues.Click += new System.EventHandler(this.btnViewIssues_Click);
            this.Controls.Add(this.btnViewIssues);

            // btnFeedback
            this.btnFeedback = new System.Windows.Forms.Button();
            this.btnFeedback.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnFeedback.Location = new System.Drawing.Point(340, 410);
            this.btnFeedback.Name = "btnFeedback";
            this.btnFeedback.Size = new System.Drawing.Size(140, 36);
            this.btnFeedback.TabIndex = 10;
            this.btnFeedback.Text = "Feedback";
            this.btnFeedback.UseVisualStyleBackColor = true;
            this.btnFeedback.Click += new System.EventHandler(this.btnFeedback_Click);
            this.Controls.Add(this.btnFeedback);



            // 
            // prgEngagement
            // 
            this.prgEngagement.Location = new System.Drawing.Point(190, 416);
            this.prgEngagement.Name = "prgEngagement";
            this.prgEngagement.Size = new System.Drawing.Size(300, 23);
            this.prgEngagement.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgEngagement.TabIndex = 10;
            this.prgEngagement.Visible = false;
            // 
            // lblThanks
            // 
            this.lblThanks.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblThanks.Location = new System.Drawing.Point(40, 455);
            this.lblThanks.Name = "lblThanks";
            this.lblThanks.Size = new System.Drawing.Size(640, 40);
            this.lblThanks.TabIndex = 11;
            this.lblThanks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblThanks.Visible = false;
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(540, 410);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(140, 36);
            this.btnBack.TabIndex = 12;
            this.btnBack.Text = "Back to Main Menu";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "Images|*.png;*.jpg;*.jpeg;*.gif|All files|*.*";
            this.openFileDialog1.Title = "Select a file to attach";
            // 
            // Add controls to form
            // 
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
            this.Controls.Add(this.prgEngagement);
            this.Controls.Add(this.lblThanks);
            this.Controls.Add(this.btnBack);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
