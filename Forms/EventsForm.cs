using MunicipalServicesApp.Data;
using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public partial class EventsForm : Form
    {
        // Win32: EM_SETCUEBANNER to set placeholder on TextBox using Vista+
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);

        private static void SetCueBanner(TextBox box, string text, bool showWhenFocused = false)
        {
            if (box.IsHandleCreated)
            {
                // wParam: 1 = show even when focused, 0 = hide on focus
                SendMessage(box.Handle, EM_SETCUEBANNER, showWhenFocused ? 1 : 0, text);
            }
            else
            {
                // ensure it runs once handle exists
                box.HandleCreated += (s, e) =>
                    SendMessage(box.Handle, EM_SETCUEBANNER, showWhenFocused ? 1 : 0, text);
            }
        }

        public EventsForm()
        {
            InitializeComponent();
            this.Load += EventsForm_Load; // to make sure form load is connected
        }

        private void LoadEvents()
        {
            dgvEvents.DataSource = EventsRepository.GetAllEvents()
                .Select(ev => new
                {
                    ev.Title,
                    ev.Category,
                    Date = ev.Date.ToString("yyyy-MM-dd"),
                    ev.Priority,
                    ev.Description
                })
                .ToList();
        }

        private void EventsForm_Load(object sender, EventArgs e)
        {
            // to set the visual placeholder so it disappears on focus
            SetCueBanner(txtSearch, "Search events...", showWhenFocused: false);

            // === CATEGORY ===
            cmbCategoryFilter.Items.Clear();
            cmbCategoryFilter.Items.Add(""); // no filter
            foreach (var cat in EventsRepository.GetCategories())
            {
                cmbCategoryFilter.Items.Add(cat);
            }
            cmbCategoryFilter.SelectedIndex = 0;

            // === DATE ===
            cmbDateFilter.Items.Clear();
            cmbDateFilter.Items.Add(""); // no filter
            foreach (var d in EventsRepository.GetDates())
            {
                cmbDateFilter.Items.Add(d);
            }
            cmbDateFilter.SelectedIndex = 0;

            // === PRIORITY ===
            cmbPriorityFilter.Items.Clear();
            cmbPriorityFilter.Items.Add(""); // no filter
            foreach (var p in EventsRepository.GetPriorities())
            {
                cmbPriorityFilter.Items.Add(p);
            }
            cmbPriorityFilter.SelectedIndex = 0;

            // Load data into both grids
            LoadEvents();
            ShowRecommendations();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string query = txtSearch.Text.Trim();
            string category = cmbCategoryFilter.SelectedItem?.ToString();
            string date = cmbDateFilter.SelectedItem?.ToString();
            string priority = cmbPriorityFilter.SelectedItem?.ToString();

            // record this search for weighted recommendations
            EventsRepository.RecordSearch(query, category);

            dgvEvents.DataSource = EventsRepository.SearchEvents(query, category, date, priority)
                .Select(ev => new
                {
                    ev.Title,
                    ev.Category,
                    Date = ev.Date.ToString("yyyy-MM-dd"),
                    ev.Priority,
                    ev.Description
                })
                .ToList();

            // refresh recommendations
            ShowRecommendations();
        }



        private void ShowRecommendations()
        {
            var recs = EventsRepository.GetRecommendations();
            if (recs != null && recs.Any())
            {
                dgvRecommendations.DataSource = recs
                    .Select(ev => new
                    {
                        ev.Title,
                        ev.Category,
                        Date = ev.Date.ToString("yyyy-MM-dd"),
                        ev.Priority,
                        ev.Description
                    })
                    .ToList();
            }
            else
            {
                dgvRecommendations.DataSource = null;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
