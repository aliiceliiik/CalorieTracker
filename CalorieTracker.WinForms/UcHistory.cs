using CalorieTracker.Business;
using System;
using System.Windows.Forms;

namespace CalorieTracker.WinForms
{
    public partial class UcHistory : UserControl
    {
        private ActivityService? _service;

        public UcHistory()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            var context = DbContextFactory.Create();
            _service = new ActivityService(context);

            FrmMain.UserChanged += HandleUserChanged;
            LoadGrid();
        }

        private void HandleUserChanged()
        {
            LoadGrid();
        }

        private void LoadGrid()
        {
            if (_service == null) return;

            int userId = FrmMain.CurrentUserId;

            dgvHistory.DataSource = null;
            if (userId == 0) return;

            dgvHistory.DataSource = _service.GetHistory(userId);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_service == null) return;
            if (dgvHistory.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dgvHistory.SelectedRows[0].Cells["ActivityLogId"].Value);

            _service.DeleteActivity(id);
            LoadGrid();

            MessageBox.Show("Kayıt silindi");
        }

      
    }
}
