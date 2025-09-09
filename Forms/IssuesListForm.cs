using System;
using System.Linq;
using System.Windows.Forms;
using MunicipalServicesApp.Data;

namespace MunicipalServicesApp
{
    public partial class IssuesListForm : Form
    {
        public IssuesListForm()
        {
            InitializeComponent();
            LoadGrid();
        }

        private void LoadGrid()
        {
            // Project to a display-friendly anonymous type
            var data = IssueRepository.All
                .Select(i => new
                {
                    i.Id,
                    i.Location,
                    i.Category,
                    i.Description,
                    Attachment = string.IsNullOrEmpty(i.AttachmentPath) ? "(none)" : i.AttachmentPath,
                    CreatedAt = i.CreatedAt.ToString("yyyy-MM-dd HH:mm")
                })
                .ToList();

            dgvIssues.DataSource = data;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

