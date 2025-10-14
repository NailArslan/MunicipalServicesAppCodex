using System.Drawing;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    partial class EventsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblHeader;
        private DataGridView dgvEvents;
        private Button btnClose;
        private Label lblRecommendationsTitle;
        private DataGridView dgvRecommendations;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label lblFilterTitle;
        private Label lblFilterCategory;
        private ComboBox cmbCategoryFilter;
        private Label lblFilterDate;
        private ComboBox cmbDateFilter;
        private Label lblFilterPriority;
        private ComboBox cmbPriorityFilter;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new Label();
            this.dgvEvents = new DataGridView();
            this.btnClose = new Button();
            this.lblRecommendationsTitle = new Label();
            this.dgvRecommendations = new DataGridView();
            this.txtSearch = new TextBox();
            this.btnSearch = new Button();
            this.lblFilterTitle = new Label();
            this.lblFilterCategory = new Label();
            this.cmbCategoryFilter = new ComboBox();
            this.lblFilterDate = new Label();
            this.cmbDateFilter = new ComboBox();
            this.lblFilterPriority = new Label();
            this.cmbPriorityFilter = new ComboBox();

            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecommendations)).BeginInit();
            this.SuspendLayout();

            // === FORM ===
            this.ClientSize = new Size(1100, 950);
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Local Events & Announcements";

            // === HEADER ===
            this.lblHeader.BackColor = Color.FromArgb(0, 102, 204);
            this.lblHeader.ForeColor = Color.White;
            this.lblHeader.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblHeader.Location = new Point(0, 0);
            this.lblHeader.Size = new Size(1100, 70);
            this.lblHeader.Text = "Local Events & Announcements";
            this.lblHeader.UseMnemonic = false;
            this.lblHeader.TextAlign = ContentAlignment.MiddleCenter;

            // === SEARCH BAR ===
            this.txtSearch.Font = new Font("Segoe UI", 12F);
            this.txtSearch.Location = new Point(40, 90);
            this.txtSearch.Size = new Size(850, 35);
            this.txtSearch.ForeColor = Color.Gray;

            this.btnSearch.BackColor = Color.FromArgb(220, 53, 69);
            this.btnSearch.ForeColor = Color.White;
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnSearch.Location = new Point(900, 88);
            this.btnSearch.Size = new Size(140, 40);
            this.btnSearch.Text = "🔍 Search";

            // === FILTER TITLE ===
            this.lblFilterTitle.Text = "Filter Options";
            this.lblFilterTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblFilterTitle.ForeColor = Color.Black;
            this.lblFilterTitle.Location = new Point(40, 140);
            this.lblFilterTitle.AutoSize = true;

            // === FILTERS ===
            int filterTop = 170;

            this.lblFilterCategory.Text = "Category";
            this.lblFilterCategory.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblFilterCategory.Location = new Point(40, filterTop);
            this.cmbCategoryFilter.Font = new Font("Segoe UI", 11F);
            this.cmbCategoryFilter.Location = new Point(40, filterTop + 25);
            this.cmbCategoryFilter.Size = new Size(250, 30);

            this.lblFilterDate.Text = "Date";
            this.lblFilterDate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblFilterDate.Location = new Point(380, filterTop);
            this.cmbDateFilter.Font = new Font("Segoe UI", 11F);
            this.cmbDateFilter.Location = new Point(380, filterTop + 25);
            this.cmbDateFilter.Size = new Size(250, 30);

            this.lblFilterPriority.Text = "Priority";
            this.lblFilterPriority.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblFilterPriority.Location = new Point(720, filterTop);
            this.cmbPriorityFilter.Font = new Font("Segoe UI", 11F);
            this.cmbPriorityFilter.Location = new Point(720, filterTop + 25);
            this.cmbPriorityFilter.Size = new Size(250, 30);

            // === DATAGRID (Events) ===
            this.dgvEvents.Location = new Point(40, 240);
            this.dgvEvents.Size = new Size(1000, 400);
            this.dgvEvents.ReadOnly = true;
            this.dgvEvents.BackgroundColor = Color.White;
            this.dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEvents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEvents.RowHeadersVisible = false;
            this.dgvEvents.DefaultCellStyle.Font = new Font("Segoe UI", 12F);
            this.dgvEvents.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);

            // === RECOMMENDATIONS TITLE ===
            this.lblRecommendationsTitle.Text = "Recommended For You";
            this.lblRecommendationsTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblRecommendationsTitle.ForeColor = Color.Black;
            this.lblRecommendationsTitle.AutoSize = true;
            this.lblRecommendationsTitle.Location = new Point(40, 640);

            // === DATAGRID (Recommendations) ===
            this.dgvRecommendations.Location = new Point(40, 680);
            this.dgvRecommendations.Size = new Size(1000, 170);
            this.dgvRecommendations.ReadOnly = true;
            this.dgvRecommendations.BackgroundColor = Color.WhiteSmoke;
            this.dgvRecommendations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecommendations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecommendations.RowHeadersVisible = false;
            this.dgvRecommendations.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            this.dgvRecommendations.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            // === CLOSE BUTTON ===
            this.btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnClose.Location = new Point(800, 870);
            this.btnClose.Size = new Size(240, 60);
            this.btnClose.Text = "Back to Menu";
            this.btnClose.BackColor = Color.FromArgb(192, 57, 43);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.FlatStyle = FlatStyle.Flat;

            // === ADD CONTROLS ===
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lblFilterTitle);
            this.Controls.Add(this.lblFilterCategory);
            this.Controls.Add(this.cmbCategoryFilter);
            this.Controls.Add(this.lblFilterDate);
            this.Controls.Add(this.cmbDateFilter);
            this.Controls.Add(this.lblFilterPriority);
            this.Controls.Add(this.cmbPriorityFilter);
            this.Controls.Add(this.dgvEvents);
            this.Controls.Add(this.lblRecommendationsTitle);
            this.Controls.Add(this.dgvRecommendations);
            this.Controls.Add(this.btnClose);

            // === EVENT HOOKS ===
            this.Load += new System.EventHandler(this.EventsForm_Load);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecommendations)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
